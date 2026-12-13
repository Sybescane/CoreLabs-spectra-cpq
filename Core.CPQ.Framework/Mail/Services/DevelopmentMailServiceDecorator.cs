using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Mail.Contracts;
using Core.CPQ.Framework.Mail.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;

namespace Core.CPQ.Framework.Mail.Services;

public class DevelopmentMailServiceDecorator : IMailService
{
    private readonly IMailService _innerService;
    private readonly ICurrentUserAccessor _currentUserAccessor;
    private readonly ILogger<DevelopmentMailServiceDecorator> _logger;
    private readonly bool _isDevelopment;

    public DevelopmentMailServiceDecorator(
        IMailService innerService,
        ICurrentUserAccessor currentUserAccessor,
        ILogger<DevelopmentMailServiceDecorator> logger,
        IHostEnvironment hostEnvironment)
    {
        _innerService = innerService;
        _currentUserAccessor = currentUserAccessor;
        _logger = logger;
        _isDevelopment = hostEnvironment.IsDevelopment() || hostEnvironment.EnvironmentName == "Local";
    }

    public async Task SendAsync(MailData mailData, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(mailData);

        if (mailData.To.Count == 0)
        {
            throw new ArgumentException("At least one recipient is required", nameof(mailData));
        }

        // Сохраняем оригинальных получателей для логирования
        var originalRecipients = mailData.To.ToList();
        
        if (_isDevelopment)
        {
            // Перенаправляем все письма разработчику
            var developerEmail = _currentUserAccessor?.Email;
            if (developerEmail is not null)
            {
                mailData.To = [developerEmail];
            }
            
            _logger.LogInformation("Redirecting email from {OriginalTo} to developer {DeveloperEmail}",
                string.Join(", ", originalRecipients), developerEmail);
        }

        // Вызываем внутренний сервис
        await _innerService.SendAsync(mailData, ct);
    }

    public async Task SendBulkAsync(IEnumerable<MailData> mailDataList, CancellationToken ct = default)
    {
        if (mailDataList == null)
        {
            throw new ArgumentNullException(nameof(mailDataList));
        }

        foreach (var mailData in mailDataList)
        {
            await SendAsync(mailData, ct);
        }
    }
}
