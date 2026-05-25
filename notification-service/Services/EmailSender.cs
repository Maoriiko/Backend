using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace NotificationService.Services;

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody);
}

public class EmailSender(IConfiguration config) : IEmailSender
{
    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(config["Email:From"]!));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        using var client = new SmtpClient();
        await client.ConnectAsync(config["Email:Host"]!, int.Parse(config["Email:Port"]!), SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(config["Email:Username"]!, config["Email:Password"]!);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
