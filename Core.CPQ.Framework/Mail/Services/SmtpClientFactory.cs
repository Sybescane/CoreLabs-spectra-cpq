using System.Collections.Concurrent;
using Core.CPQ.Framework.Mail.Config;
using Core.CPQ.Framework.Mail.Contracts;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.CPQ.Framework.Mail.Services;

public class SmtpClientFactory : ISmtpClientFactory
{
    private readonly MailConfig _config;
    private readonly ConcurrentBag<ISmtpClient> _availableClients = new();
    private readonly List<ISmtpClient> _allClients = new();
    private readonly SemaphoreSlim _semaphore;
    private bool _disposed;
    private readonly ILogger<SmtpClientFactory> _logger;

    public SmtpClientFactory(
        IOptions<MailConfig> config, 
        ILogger<SmtpClientFactory> logger)
    {
        _config = config.Value;
        _logger = logger;
        _semaphore = new SemaphoreSlim(_config.MaxConnectionPoolSize, _config.MaxConnectionPoolSize);
    }

    public async Task<ISmtpClient> CreateConnectedClientAsync(CancellationToken ct = default)
    {
        await _semaphore.WaitAsync(ct);

        try
        {
            if (_availableClients.TryTake(out var client) && IsClientHealthyAsync(client))
            {
                _logger?.LogDebug("Reusing existing SMTP connection");
                return client;
            }

            if (_allClients.Count < _config.MaxConnectionPoolSize)
            {
                client = await CreateNewClientAsync(ct);
                _allClients.Add(client);
                _logger?.LogDebug("Created new SMTP connection. Pool size: {PoolSize}", _allClients.Count);
                return client;
            }

            return await WaitForAvailableClientAsync(ct);
        }
        catch
        {
            _semaphore.Release();
            throw;
        }
    }

    private async Task<ISmtpClient> CreateNewClientAsync(CancellationToken ct)
    {
        var client = new SmtpClient();
        var secureSocketOptions = _config.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;

        await client.ConnectAsync(_config.Host, _config.Port, secureSocketOptions, ct);

        if (!string.IsNullOrEmpty(_config.UserName))
        {
            await client.AuthenticateAsync(_config.From, _config.Password, ct);
        }

        return client;
    }

    public void ReturnClientToPool(ISmtpClient client)
    {
        if (!_disposed && client.IsConnected)
        {
            _availableClients.Add(client);
        }
        else
        {
            _allClients.Remove(client);
            client.Dispose();
        }
        _semaphore.Release();
    }

    private bool IsClientHealthyAsync(ISmtpClient client)
    {
        try
        {
            return client.IsConnected;
        }
        catch
        {
            return false;
        }
    }

    private async Task<ISmtpClient> WaitForAvailableClientAsync(CancellationToken ct)
    {
        var waitTime = TimeSpan.FromSeconds(30);
        var startTime = DateTime.UtcNow;

        while (DateTime.UtcNow - startTime < waitTime)
        {
            if (_availableClients.TryTake(out var client) && IsClientHealthyAsync(client))
            {
                return client;
            }
            await Task.Delay(100, ct);
        }

        throw new TimeoutException("No available SMTP connections in pool");
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            _disposed = true;
            foreach (var client in _allClients)
            {
                try
                {
                    if (client.IsConnected)
                    {
                        await client.DisconnectAsync(true);
                    }
                    client.Dispose();
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Error disposing SMTP client");
                }
            }
            _semaphore.Dispose();
            _logger?.LogInformation("SMTP client factory disposed");
        }
    }
}