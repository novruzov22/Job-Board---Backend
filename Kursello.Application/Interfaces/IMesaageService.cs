using Kursello.Application.DTOs;

namespace Kursello.Application.Interfaces
{
    public interface IMessageService
    {
        Task<MessageDto?> GetMessageByIdAsync(int id);
        Task<IEnumerable<ConversationDto>> GetUserConversationsAsync(int userId);
        Task<IEnumerable<MessageDto>> GetConversationAsync(int user1Id, int user2Id);
        Task<MessageDto> SendMessageAsync(int senderId, CreateMessageDto createMessageDto);
        Task<bool> MarkMessageAsReadAsync(int messageId, int userId);
        Task<int> GetUnreadMessageCountAsync(int userId);
    }
}