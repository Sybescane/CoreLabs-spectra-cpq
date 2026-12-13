using Core.CPQ.Framework.Bus.RabbitMq;
using Core.CPQ.WebPrices.Worker.Consumers;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Contract.Messages;
using Core.CPQ.WebPrices.Worker.Outbox;
using Core.CPQ.WebPrices.Worker.Schedulers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Quartz;

namespace Core.CPQ.WebPrices.Worker;

/// <summary>
/// Методы расширения для регистрации фоновых workers, consumers и schedulers WebPrices.
/// </summary>
public static class WebPricesWorkerServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Добавляет web prices workers.
        /// </summary>
        public IServiceCollection AddWebPricesWorkers(IConfiguration? configuration = null)
        {
            services.AddWebPricesRabbitConsumers(configuration);
            services.AddOptions<WebPricesOutboxPublisherOptions>();
            services.AddWebPricesQuartzJobs();

            return services;
        }

        private IServiceCollection AddWebPricesRabbitConsumers(IConfiguration? configuration)
        {
            services.AddRabbitMqConsumer<WebPriceJobItemsExtractionRequested, WebPriceJobItemsExtractionRequestedConsumer>(options =>
            {
                options.QueueName = WebPricesRabbitMqTopology.JobItemsExtractionRequestedQueue;
                options.ExchangeName = WebPricesRabbitMqTopology.Exchange;
                options.RoutingKey = WebPricesRabbitMqTopology.JobItemsExtractionRequestedRoutingKey;
                options.PrefetchCount = 2;
                options.MaxConcurrency = 1;
                options.MaxAttempts = 5;
                options.RetryDelay = TimeSpan.FromMinutes(1);
                ApplyConsumerSettings(configuration, "JobItemsExtractionRequested", options);
            });

            services.AddRabbitMqConsumer<WebPriceQueryResultProcessingRequested, WebPriceQueryResultProcessingRequestedConsumer>(options =>
            {
                options.QueueName = WebPricesRabbitMqTopology.QueryResultProcessingRequestedQueue;
                options.ExchangeName = WebPricesRabbitMqTopology.Exchange;
                options.RoutingKey = WebPricesRabbitMqTopology.QueryResultProcessingRequestedRoutingKey;
                options.PrefetchCount = 10;
                options.MaxConcurrency = 5;
                options.MaxAttempts = 5;
                options.RetryDelay = TimeSpan.FromMinutes(1);
                ApplyConsumerSettings(configuration, "QueryResultProcessingRequested", options);
            });

            services.AddRabbitMqConsumer<WebPriceQueryResultPollRequested, WebPriceQueryResultPollRequestedConsumer>(options =>
            {
                options.QueueName = WebPricesRabbitMqTopology.QueryResultPollRequestedQueue;
                options.ExchangeName = WebPricesRabbitMqTopology.Exchange;
                options.RoutingKey = WebPricesRabbitMqTopology.QueryResultPollRequestedRoutingKey;
                options.PrefetchCount = 50;
                options.MaxConcurrency = 10;
                options.MaxAttempts = 5;
                options.RetryDelay = TimeSpan.FromSeconds(30);
                ApplyConsumerSettings(configuration, "QueryResultPollRequested", options);
            });

            services.AddRabbitMqConsumer<WebPriceQueryLinksReady, WebPriceQueryLinksReadyConsumer>(options =>
            {
                options.QueueName = WebPricesRabbitMqTopology.QueryLinksReadyQueue;
                options.ExchangeName = WebPricesRabbitMqTopology.Exchange;
                options.RoutingKey = WebPricesRabbitMqTopology.QueryLinksReadyRoutingKey;
                options.PrefetchCount = 3;
                options.MaxConcurrency = 3;
                options.MaxAttempts = 5;
                options.RetryDelay = TimeSpan.FromMinutes(1);
                ApplyConsumerSettings(configuration, "QueryLinksReady", options);
            });

            services.AddRabbitMqConsumer<WebPriceJobFinalizationRequested, WebPriceJobFinalizationRequestedConsumer>(options =>
            {
                options.QueueName = WebPricesRabbitMqTopology.JobFinalizationRequestedQueue;
                options.ExchangeName = WebPricesRabbitMqTopology.Exchange;
                options.RoutingKey = WebPricesRabbitMqTopology.JobFinalizationRequestedRoutingKey;
                options.PrefetchCount = 1;
                options.MaxConcurrency = 1;
                options.MaxAttempts = 5;
                options.RetryDelay = TimeSpan.FromMinutes(1);
                ApplyConsumerSettings(configuration, "JobFinalizationRequested", options);
            });

            return services;
        }

        private IServiceCollection AddWebPricesQuartzJobs()
        {
            services.AddDeferredWebPriceSearchQuartzJob();
            services.AddWebPriceJobFinalizationQuartzJob();
            services.AddWebPricesOutboxPublisherQuartzJob();
            services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true;
            });

            return services;
        }

        private IServiceCollection AddDeferredWebPriceSearchQuartzJob()
        {
            services.AddQuartz((quartz, serviceProvider) =>
            {
                var deferredSearchJobKey = new JobKey("web-price-deferred-search");
                var searchOptions = serviceProvider
                    .GetRequiredService<IOptions<WebPriceSearchProcessingOptions>>()
                    .Value;

                quartz.AddJob<DeferredWebPriceSearchJob>(options => options.WithIdentity(deferredSearchJobKey));
                quartz.AddTrigger(options => options
                    .ForJob(deferredSearchJobKey)
                    .WithIdentity("web-price-deferred-search-trigger")
                    .StartNow()
                    .WithSimpleSchedule(schedule => schedule
                        .WithInterval(GetSchedulerInterval(searchOptions))
                        .RepeatForever()));
            });

            return services;
        }

        private IServiceCollection AddWebPriceJobFinalizationQuartzJob()
        {
            services.AddQuartz((quartz, serviceProvider) =>
            {
                var finalizationJobKey = new JobKey("web-price-job-finalization");
                var searchOptions = serviceProvider
                    .GetRequiredService<IOptions<WebPriceSearchProcessingOptions>>()
                    .Value;

                quartz.AddJob<WebPriceJobFinalizationJob>(options => options.WithIdentity(finalizationJobKey));
                quartz.AddTrigger(options => options
                    .ForJob(finalizationJobKey)
                    .WithIdentity("web-price-job-finalization-trigger")
                    .StartNow()
                    .WithSimpleSchedule(schedule => schedule
                        .WithInterval(GetSchedulerInterval(searchOptions))
                        .RepeatForever()));
            });

            return services;
        }

        private IServiceCollection AddWebPricesOutboxPublisherQuartzJob()
        {
            services.AddQuartz((quartz, serviceProvider) =>
            {
                var outboxPublisherJobKey = new JobKey("web-price-outbox-publisher");
                var outboxOptions = serviceProvider
                    .GetRequiredService<IOptions<WebPricesOutboxPublisherOptions>>()
                    .Value;

                quartz.AddJob<WebPricesOutboxPublisherJob>(options => options.WithIdentity(outboxPublisherJobKey));
                quartz.AddTrigger(options => options
                    .ForJob(outboxPublisherJobKey)
                    .WithIdentity("web-price-outbox-publisher-trigger")
                    .StartNow()
                    .WithSimpleSchedule(schedule => schedule
                        .WithInterval(GetOutboxPollInterval(outboxOptions))
                        .RepeatForever()));
            });

            return services;
        }
    }

    private static TimeSpan GetSchedulerInterval(WebPriceSearchProcessingOptions options)
    {
        return options.SchedulerInterval > TimeSpan.Zero
            ? options.SchedulerInterval
            : TimeSpan.FromSeconds(10);
    }

    private static TimeSpan GetOutboxPollInterval(WebPricesOutboxPublisherOptions options)
    {
        return options.PollInterval > TimeSpan.Zero
            ? options.PollInterval
            : TimeSpan.FromSeconds(1);
    }

    private static void ApplyConsumerSettings(
        IConfiguration? configuration,
        string consumerName,
        Core.CPQ.Framework.Bus.RabbitMq.Consumers.RabbitConsumerOptions options)
    {
        if (configuration is null)
            return;

        var settings = configuration
            .GetSection($"WebPrices:RabbitConsumers:{consumerName}")
            .Get<WebPricesRabbitConsumerSettings>();
        if (settings is null)
            return;

        if (settings.PrefetchCount is { } prefetchCount)
            options.PrefetchCount = prefetchCount;
        if (settings.MaxConcurrency is { } maxConcurrency)
            options.MaxConcurrency = maxConcurrency;
        if (settings.MaxAttempts is { } maxAttempts)
            options.MaxAttempts = maxAttempts;
        if (settings.RetryDelay is { } retryDelay)
            options.RetryDelay = retryDelay;
        if (settings.RetryDelays is { Count: > 0 } retryDelays)
            options.RetryDelays = retryDelays;
        if (settings.Enabled is { } enabled)
            options.Enabled = enabled;
    }
}
