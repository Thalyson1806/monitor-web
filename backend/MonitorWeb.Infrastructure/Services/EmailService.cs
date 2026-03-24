using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace MonitorWeb.Infrastructure.Services;

public class EmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendAsync(string subject, string body)
    {
        if (!bool.TryParse(_config["Email:Enabled"], out var enabled) || !enabled) return;

        var host = _config["Email:SmtpHost"]!;
        if (!int.TryParse(_config["Email:SmtpPort"], out var port)) port = 587;
        var user = _config["Email:Username"]!;
        var pass = _config["Email:Password"]!;
        var from = _config["Email:From"]!;
        var toList = _config["Email:To"]!;

        try
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(from));
            foreach (var to in toList.Split(',', StringSplitOptions.RemoveEmptyEntries))
                message.To.Add(MailboxAddress.Parse(to.Trim()));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(user, pass);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);

            _logger.LogInformation("Email sent: {Subject}", subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email: {Subject}", subject);
        }
    }
}
