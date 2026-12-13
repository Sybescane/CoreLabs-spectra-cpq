using System.Text;
using System.Text.Json;
using Core.CPQ.Framework.Bus.RabbitMq.Diagnostics;
using Core.CPQ.Framework.Bus.RabbitMq.Messages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Core.CPQ.Framework.Bus.RabbitMq.Consumers;

internal sealed class RabbitMessageConsumerHostedService<TMessage, TConsumer>(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    RabbitConsumerRegistration<TMessage, TConsumer> registration,
    IRabbitExceptionClassifier exceptionClassifier,
    ILogger<RabbitMessageConsumerHostedService<TMessage, TConsumer>> logger)
    : BackgroundService
    where TConsumer : class, IRabbitMessageConsumer<TMessage>
{
    private const string AttemptHeader = "x-cpq-attempt";
    private const string ErrorHeader = "x-cpq-error";
    private const string FailedAtHeader = "x-cpq-failed-at";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RabbitConsumerOptions _options = registration.Options;
    private readonly SemaphoreSlim _concurrency = new(Math.Max(1, registration.Options.MaxConcurrency));
    private IChannel? _channel;
    private string? _consumerTag;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            logger.LogInformation(
                "RabbitMQ consumer {ConsumerType} for queue {Queue} is disabled.",
                typeof(TConsumer).Name,
                _options.QueueName);
            return;
        }

        ValidateOptions();

        _channel = await connection.CreateChannelAsync(
            new CreateChannelOptions(false, false, null, GetConsumerDispatchConcurrency()),
            stoppingToken);
        await DeclareTopologyAsync(_channel, stoppingToken);
        await _channel.BasicQosAsync(0, _options.PrefetchCount, false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += (_, ea) => OnReceivedAsync(ea, stoppingToken);

        _consumerTag = await _channel.BasicConsumeAsync(
            queue: _options.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        logger.LogInformation(
            "RabbitMQ typed consumer started. Consumer={ConsumerType}, Message={MessageType}, Queue={Queue}, Prefetch={Prefetch}, MaxConcurrency={MaxConcurrency}, MaxAttempts={MaxAttempts}",
            typeof(TConsumer).Name,
            typeof(TMessage).Name,
            _options.QueueName,
            _options.PrefetchCount,
            _options.MaxConcurrency,
            _options.MaxAttempts);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel is not null && !string.IsNullOrWhiteSpace(_consumerTag))
        {
            try
            {
                await _channel.BasicCancelAsync(_consumerTag, false, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "RabbitMQ consumer cancel failed. Queue={Queue}", _options.QueueName);
            }
        }

        await base.StopAsync(cancellationToken);

        if (_channel is not null)
            await _channel.DisposeAsync();
    }

    private async Task OnReceivedAsync(BasicDeliverEventArgs ea, CancellationToken stoppingToken)
    {
        await _concurrency.WaitAsync(stoppingToken);
        try
        {
            await ProcessDeliveryAsync(ea, stoppingToken);
        }
        finally
        {
            _concurrency.Release();
        }
    }

    private async Task ProcessDeliveryAsync(BasicDeliverEventArgs ea, CancellationToken stoppingToken)
    {
        var channel = _channel ?? throw new InvalidOperationException("RabbitMQ channel is not initialized.");
        var attempt = GetAttempt(ea.BasicProperties.Headers);
        var messageId = GetMessageId(ea.BasicProperties.MessageId, ea.Body.Span);
        var correlationId = GetCorrelationId(ea.BasicProperties.CorrelationId, ea.Body.Span);
        var tags = RabbitMqDiagnostics.Tags(_options.QueueName, typeof(TMessage), typeof(TConsumer));
        var startedAt = TimeProvider.System.GetTimestamp();

        TMessage message;
        try
        {
            message = Deserialize(ea.Body.Span);
            RabbitMqDiagnostics.Consumed.Add(1, tags);
        }
        catch (Exception ex)
        {
            RabbitMqDiagnostics.DeserializationFailed.Add(1, tags);
            logger.LogError(
                ex,
                "RabbitMQ message deserialization failed. Queue={Queue}, MessageType={MessageType}, MessageId={MessageId}",
                _options.QueueName,
                typeof(TMessage).Name,
                messageId);

            await PublishToDeadLetterAsync(channel, ea, messageId, attempt, ex, stoppingToken);
            await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
            return;
        }

        var context = new RabbitConsumeContext(
            messageId,
            correlationId,
            _options.QueueName,
            ea.RoutingKey,
            attempt,
            ea.Redelivered,
            ConvertHeaders(ea.BasicProperties.Headers));

        using var loggerScope = logger.BeginScope(new Dictionary<string, object?>
        {
            ["MessageId"] = messageId,
            ["CorrelationId"] = correlationId,
            ["Queue"] = _options.QueueName,
            ["RoutingKey"] = ea.RoutingKey,
            ["Attempt"] = attempt,
            ["Consumer"] = typeof(TConsumer).Name
        });

        try
        {
            await using var serviceScope = scopeFactory.CreateAsyncScope();
            var consumer = serviceScope.ServiceProvider.GetRequiredService<TConsumer>();
            await consumer.Consume(message, context, stoppingToken);

            await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
            RabbitMqDiagnostics.Succeeded.Add(1, tags);
            RabbitMqDiagnostics.ProcessingDuration.Record(
                TimeProvider.System.GetElapsedTime(startedAt).TotalMilliseconds,
                tags);

            logger.LogDebug(
                "RabbitMQ message consumed. Consumer={ConsumerType}, Queue={Queue}, MessageId={MessageId}, Attempt={Attempt}",
                typeof(TConsumer).Name,
                _options.QueueName,
                messageId,
                attempt);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            await channel.BasicNackAsync(ea.DeliveryTag, false, true, CancellationToken.None);
        }
        catch (Exception ex)
        {
            RabbitMqDiagnostics.Failed.Add(1, tags);
            RabbitMqDiagnostics.ProcessingDuration.Record(
                TimeProvider.System.GetElapsedTime(startedAt).TotalMilliseconds,
                tags);
            await HandleProcessingErrorAsync(channel, ea, messageId, attempt, ex, stoppingToken);
        }
    }

    private async Task HandleProcessingErrorAsync(
        IChannel channel,
        BasicDeliverEventArgs ea,
        Guid messageId,
        int attempt,
        Exception ex,
        CancellationToken ct)
    {
        try
        {
            var exceptionAction = exceptionClassifier.Classify(ex);
            if (exceptionAction == RabbitExceptionAction.DeadLetter || attempt >= _options.MaxAttempts)
            {
                await PublishToDeadLetterAsync(channel, ea, messageId, attempt, ex, ct);
                await channel.BasicAckAsync(ea.DeliveryTag, false, ct);
                RabbitMqDiagnostics.DeadLettered.Add(
                    1,
                    RabbitMqDiagnostics.Tags(_options.QueueName, typeof(TMessage), typeof(TConsumer)));

                logger.LogError(
                    ex,
                    "RabbitMQ message moved to DLQ. Queue={Queue}, DLQ={DeadLetterQueue}, MessageId={MessageId}, Attempt={Attempt}, Action={Action}",
                    _options.QueueName,
                    _options.GetDeadLetterQueueName(),
                    messageId,
                    attempt,
                    exceptionAction);
                return;
            }

            await PublishToRetryAsync(channel, ea, messageId, attempt + 1, ex, ct);
            await channel.BasicAckAsync(ea.DeliveryTag, false, ct);
            RabbitMqDiagnostics.Retried.Add(
                1,
                RabbitMqDiagnostics.Tags(_options.QueueName, typeof(TMessage), typeof(TConsumer)));

            logger.LogWarning(
                ex,
                "RabbitMQ message scheduled for retry. Queue={Queue}, RetryQueue={RetryQueue}, MessageId={MessageId}, Attempt={Attempt}, NextAttempt={NextAttempt}",
                _options.QueueName,
                _options.GetRetryQueueName(attempt + 1),
                messageId,
                attempt,
                attempt + 1);
        }
        catch (Exception retryEx) when (retryEx is not OperationCanceledException)
        {
            logger.LogError(
                retryEx,
                "RabbitMQ failed to schedule retry/DLQ. Requeueing original message. Queue={Queue}, MessageId={MessageId}",
                _options.QueueName,
                messageId);

            await channel.BasicNackAsync(ea.DeliveryTag, false, true, CancellationToken.None);
        }
    }

    private async Task DeclareTopologyAsync(IChannel channel, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(_options.ExchangeName))
        {
            await channel.ExchangeDeclareAsync(
                exchange: _options.ExchangeName,
                type: _options.ExchangeType,
                durable: true,
                autoDelete: false,
                arguments: null,
                cancellationToken: ct);
        }

        await channel.QueueDeclareAsync(
            queue: _options.QueueName,
            durable: _options.Durable,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: ct);

        if (!string.IsNullOrWhiteSpace(_options.ExchangeName))
        {
            await channel.QueueBindAsync(
                queue: _options.QueueName,
                exchange: _options.ExchangeName,
                routingKey: _options.GetRoutingKey(),
                cancellationToken: ct);
        }

        await channel.QueueDeclareAsync(
            queue: _options.GetDeadLetterQueueName(),
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: ct);

        foreach (var retryDelay in GetConfiguredRetryDelays())
        {
            var retryArguments = new Dictionary<string, object?>
            {
                ["x-message-ttl"] = GetRetryDelayMilliseconds(retryDelay),
                ["x-dead-letter-exchange"] = string.Empty,
                ["x-dead-letter-routing-key"] = _options.QueueName
            };

            await channel.QueueDeclareAsync(
                queue: _options.GetRetryQueueNameByDelay(retryDelay),
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: retryArguments,
                cancellationToken: ct);
        }
    }

    private async Task PublishToRetryAsync(
        IChannel channel,
        BasicDeliverEventArgs ea,
        Guid messageId,
        int nextAttempt,
        Exception ex,
        CancellationToken ct)
    {
        var properties = CreateRepublishProperties(ea, messageId, nextAttempt, ex);
        var retryQueueName = _options.GetRetryQueueName(nextAttempt);

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: retryQueueName,
            mandatory: false,
            basicProperties: properties,
            body: ea.Body,
            cancellationToken: ct);
    }

    private async Task PublishToDeadLetterAsync(
        IChannel channel,
        BasicDeliverEventArgs ea,
        Guid messageId,
        int attempt,
        Exception ex,
        CancellationToken ct)
    {
        var properties = CreateRepublishProperties(ea, messageId, attempt, ex);

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: _options.GetDeadLetterQueueName(),
            mandatory: false,
            basicProperties: properties,
            body: ea.Body,
            cancellationToken: ct);
    }

    private static BasicProperties CreateRepublishProperties(
        BasicDeliverEventArgs ea,
        Guid messageId,
        int attempt,
        Exception ex)
    {
        var headers = CopyHeaders(ea.BasicProperties.Headers);
        headers[AttemptHeader] = attempt;
        headers[ErrorHeader] = ex.Message;
        headers[FailedAtHeader] = DateTimeOffset.UtcNow.ToString("O");

        return new BasicProperties
        {
            ContentType = ea.BasicProperties.ContentType ?? "application/json",
            Persistent = true,
            MessageId = messageId.ToString("D"),
            CorrelationId = ea.BasicProperties.CorrelationId,
            Headers = headers
        };
    }

    private static TMessage Deserialize(ReadOnlySpan<byte> body)
    {
        return JsonSerializer.Deserialize<TMessage>(
            Encoding.UTF8.GetString(body),
            JsonOptions)!;
    }

    private static Guid GetMessageId(string? messageId, ReadOnlySpan<byte> body)
    {
        if (Guid.TryParse(messageId, out var parsedMessageId))
            return parsedMessageId;

        try
        {
            var message = JsonSerializer.Deserialize<TMessage>(
                Encoding.UTF8.GetString(body),
                JsonOptions);
            if (message is RabbitMqMessage rabbitMessage)
                return rabbitMessage.MessageId;
        }
        catch
        {
            // Deserialization errors are handled by the caller; this fallback is only for logging context.
        }

        return Guid.NewGuid();
    }

    private static Guid? GetCorrelationId(string? correlationId, ReadOnlySpan<byte> body)
    {
        if (Guid.TryParse(correlationId, out var parsedCorrelationId))
            return parsedCorrelationId;

        try
        {
            var message = JsonSerializer.Deserialize<TMessage>(
                Encoding.UTF8.GetString(body),
                JsonOptions);
            if (message is RabbitMqMessage rabbitMessage)
                return rabbitMessage.CorrelationId;
        }
        catch
        {
            // Deserialization errors are handled by the caller; this fallback is only for logging context.
        }

        return null;
    }

    private static int GetAttempt(IDictionary<string, object?>? headers)
    {
        if (headers is null || !headers.TryGetValue(AttemptHeader, out var value))
            return 1;

        return value switch
        {
            byte[] bytes when int.TryParse(Encoding.UTF8.GetString(bytes), out var attempt) => Math.Max(1, attempt),
            int attempt => Math.Max(1, attempt),
            long attempt => (int)Math.Max(1, attempt),
            short attempt => Math.Max(1, (int)attempt),
            string text when int.TryParse(text, out var attempt) => Math.Max(1, attempt),
            _ => 1
        };
    }

    private static Dictionary<string, object?> CopyHeaders(IDictionary<string, object?>? headers)
    {
        return headers is null
            ? new Dictionary<string, object?>()
            : new Dictionary<string, object?>(headers);
    }

    private static IReadOnlyDictionary<string, object?> ConvertHeaders(IDictionary<string, object?>? headers)
    {
        if (headers is null)
            return new Dictionary<string, object?>();

        return headers.ToDictionary(
            x => x.Key,
            x => x.Value is byte[] bytes ? Encoding.UTF8.GetString(bytes) : x.Value);
    }

    private IReadOnlyCollection<TimeSpan> GetConfiguredRetryDelays()
    {
        return _options.RetryDelays.Count == 0
            ? [_options.RetryDelay]
            : _options.RetryDelays;
    }

    private static int GetRetryDelayMilliseconds(TimeSpan retryDelay)
    {
        if (retryDelay <= TimeSpan.Zero)
            return 1000;

        return Math.Max(1000, (int)Math.Min(retryDelay.TotalMilliseconds, int.MaxValue));
    }

    private void ValidateOptions()
    {
        if (string.IsNullOrWhiteSpace(_options.QueueName))
            throw new InvalidOperationException("RabbitMQ consumer queue name is required.");

        if (_options.PrefetchCount == 0)
            throw new InvalidOperationException("RabbitMQ consumer prefetch count must be greater than zero.");

        if (_options.MaxConcurrency <= 0)
            throw new InvalidOperationException("RabbitMQ consumer max concurrency must be greater than zero.");

        if (_options.MaxAttempts <= 0)
            throw new InvalidOperationException("RabbitMQ consumer max attempts must be greater than zero.");

        if (!string.IsNullOrWhiteSpace(_options.ExchangeName) && string.IsNullOrWhiteSpace(_options.GetRoutingKey()))
            throw new InvalidOperationException("RabbitMQ consumer routing key is required when exchange name is configured.");
    }

    private ushort GetConsumerDispatchConcurrency()
    {
        return (ushort)Math.Clamp(_options.MaxConcurrency, 1, ushort.MaxValue);
    }
}
