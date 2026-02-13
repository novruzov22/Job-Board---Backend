using Kursello.Domain.Entities;

namespace Kursello.Domain.Interfaces
{
    public interface IMessageRepository
    {
        Task<Message?> GetByIdAsync(int id);
        Task<IEnumerable<Message>> GetConversationAsync(int user1Id, int user2Id);
        Task<IEnumerable<Message>> GetUserMessagesAsync(int userId);
        Task<IEnumerable<Message>> GetUnreadMessagesAsync(int userId);
        Task AddAsync(Message message);
        Task UpdateAsync(Message message);
        Task MarkAsReadAsync(int messageId);
    }
}