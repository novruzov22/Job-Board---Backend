using Kursello.Domain.Interfaces;
using Kursello.Common.Exceptions;
using Microsoft.Extensions.Logging;

namespace Kursello.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                // TODO: Integrate with real email service (SendGrid, SMTP, etc.)
                // For now, just log the email
                _logger.LogInformation($"Email sent to {to}: {subject}");
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}", to);
                throw new AppException("Failed to send email");
            }
        }

        public async Task SendOrderNotificationAsync(int orderId, string masterEmail)
        {
            var subject = "New Order Response Notification";
            var body = $"You have a new response to your order #{orderId}. Please check your account for details.";
            
            await SendEmailAsync(masterEmail, subject, body);
        }

        public async Task SendMessageNotificationAsync(int messageId, string recipientEmail)
        {
            var subject = "New Message Notification";
            var body = $"You have received a new message. Please check your account to view it.";
            
            await SendEmailAsync(recipientEmail, subject, body);
        }
    }
}