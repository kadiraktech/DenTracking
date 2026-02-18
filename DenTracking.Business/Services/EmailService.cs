using System.Net;
using System.Net.Mail;
using System.Text;
using DenTracking.Business.Contracts;
using DenTracking.Business.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DenTracking.Business.Services;

public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtpSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpSettings> smtpOptions, ILogger<EmailService> logger)
    {
        _smtpSettings = smtpOptions.Value;
        _logger = logger;
    }

    public async Task SendHtmlEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        ValidateSmtpSettings(_smtpSettings);
        ConfigureTlsProtocols();

        _logger.LogInformation(
            "SMTP send attempt. Host:{Host} Port:{Port} EnableSsl:{EnableSsl} Username:{Username} From:{FromEmail} To:{ToEmail}",
            _smtpSettings.Host,
            _smtpSettings.Port,
            _smtpSettings.EnableSsl,
            MaskEmail(_smtpSettings.Username),
            MaskEmail(_smtpSettings.FromEmail),
            MaskEmail(toEmail));

        using var message = new MailMessage
        {
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true,
            From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName)
        };
        message.To.Add(toEmail);

        using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
        {
            EnableSsl = _smtpSettings.EnableSsl,
            Timeout = 10_000,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = string.IsNullOrWhiteSpace(_smtpSettings.Username)
                ? CredentialCache.DefaultNetworkCredentials
                : new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password)
        };

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            await client.SendMailAsync(message);
            cancellationToken.ThrowIfCancellationRequested();
            _logger.LogInformation("SMTP send succeeded. To:{ToEmail} Subject:{Subject}", MaskEmail(toEmail), subject);
        }
        catch (Exception ex)
        {
            var smtpStatusCode = ex is SmtpException smtpEx ? smtpEx.StatusCode.ToString() : "N/A";
            _logger.LogError(
                ex,
                "SMTP send failed. To:{ToEmail} Subject:{Subject} ExceptionType:{ExceptionType} SmtpStatusCode:{SmtpStatusCode} Message:{ErrorMessage} Inner:{InnerMessage} InnerChain:{InnerChain} Details:{ErrorDetails}",
                MaskEmail(toEmail),
                subject,
                ex.GetType().FullName,
                smtpStatusCode,
                ex.Message,
                ex.InnerException?.Message,
                BuildInnerExceptionChain(ex),
                ex.ToString());
            throw;
        }
    }

    private static void ValidateSmtpSettings(SmtpSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Host))
        {
            throw new InvalidOperationException("SMTP host is missing.");
        }

        if (settings.Port <= 0)
        {
            throw new InvalidOperationException("SMTP port is invalid.");
        }

        if (string.IsNullOrWhiteSpace(settings.FromEmail))
        {
            throw new InvalidOperationException("SMTP FromEmail is missing.");
        }
    }

    private static string MaskEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return "***";
        }

        var parts = email.Split('@', 2);
        if (parts[0].Length <= 2)
        {
            return $"**@{parts[1]}";
        }

        return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
    }

    private static void ConfigureTlsProtocols()
    {
        var protocols = SecurityProtocolType.Tls12;
        if (Enum.IsDefined(typeof(SecurityProtocolType), "Tls13"))
        {
            protocols |= (SecurityProtocolType)Enum.Parse(typeof(SecurityProtocolType), "Tls13");
        }

        ServicePointManager.SecurityProtocol = protocols;
    }

    private static string BuildInnerExceptionChain(Exception ex)
    {
        var builder = new StringBuilder();
        var current = ex.InnerException;
        var depth = 0;

        while (current is not null && depth < 5)
        {
            if (depth > 0)
            {
                builder.Append(" => ");
            }

            builder.Append(current.GetType().FullName);
            builder.Append(": ");
            builder.Append(current.Message);
            current = current.InnerException;
            depth++;
        }

        return builder.Length == 0 ? "none" : builder.ToString();
    }
}
