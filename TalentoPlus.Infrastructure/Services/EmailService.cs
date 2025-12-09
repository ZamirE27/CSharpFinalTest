using System.Net.Mail;
using TalentoPlus.Domain.Interfaces.Services;

namespace TalentoPlus.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly string _smtpHost = "smtp.tuservidor.com";
    private readonly int _smtpPort = 587;
    private readonly string _smtpUser = "usuario@correo.com";
    private readonly string _smtpPass = "password";

    public async Task SendAsync(string to, string subject, string body)
    {
        using var client = new SmtpClient(_smtpHost, _smtpPort)
        {
            Credentials = new System.Net.NetworkCredential(_smtpUser, _smtpPass),
            EnableSsl = true
        };

        var mail = new MailMessage(_smtpUser, to, subject, body)
        {
            IsBodyHtml = true
        };

        await client.SendMailAsync(mail);
    }
}