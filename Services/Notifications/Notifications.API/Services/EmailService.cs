using System.Net.Mail;

public class EmailService : IEmailService
{
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var client = new SmtpClient("smtp.sendgrid.net", 587);
        // Config and send
    }
}