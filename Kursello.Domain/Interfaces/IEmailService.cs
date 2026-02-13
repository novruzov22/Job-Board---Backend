namespace Kursello.Domain.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendOrderNotificationAsync(int orderId, string masterEmail);
        Task SendMessageNotificationAsync(int messageId, string recipientEmail);
    }
}