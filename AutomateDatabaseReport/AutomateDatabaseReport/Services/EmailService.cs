using AutomateDatabaseReport.Models;
using MailKit.Security;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit;
using Microsoft.Extensions.Options;

namespace AutomateDatabaseReport.Services
{
    public class EmailService
    {
        //from appsettings.json
        private readonly EmailSettings _emailSettings;

        // Get email settings from appsettings.json and User Secrets 
        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        // Method to send email with Excel attachment
        public async Task SendEmail(string toEmail, string ccEmail, string subject, string body, byte[] excelFile, string fileName)
        {
            // Create a new email message
            var email = new MimeMessage();

            // Set sender email address
            email.From.Add(MailboxAddress.Parse(_emailSettings.SenderEmail));

            // Set receiver email address
            email.To.Add(MailboxAddress.Parse(toEmail));

            // Add CC email if provided
            if (!string.IsNullOrWhiteSpace(ccEmail))
            {
                email.Cc.Add(MailboxAddress.Parse(ccEmail));
            }

            //Set email subject
            email.Subject = subject;


            //Set email body
            var builder = new BodyBuilder();
            builder.TextBody = body;

            //attach generated excel
            builder.Attachments.Add(
                fileName,
                excelFile,
                ContentType.Parse(
                     "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));

            email.Body = builder.ToMessageBody();

            // Connect to Gmail SMTP server
            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _emailSettings.SmtpServer,
                _emailSettings.SmtpPort,
                SecureSocketOptions.StartTls);


      


            // Login using Gmail address and App Password
            await smtp.AuthenticateAsync(
              _emailSettings.SenderEmail,
              _emailSettings.SenderPassword);

            // Send the email
            await smtp.SendAsync(email);

            // Disconnect from Gmail
            await smtp.DisconnectAsync(true);

        }
    }
}
