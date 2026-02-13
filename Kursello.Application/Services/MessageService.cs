using AutoMapper;
using Kursello.Application.DTOs;
using Kursello.Application.Interfaces;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Common.Exceptions;

namespace Kursello.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public MessageService(
            IMessageRepository messageRepository,
            IUserRepository userRepository,
            IMapper mapper)
        {
            _messageRepository = messageRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<MessageDto?> GetMessageByIdAsync(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            return _mapper.Map<MessageDto>(message);
        }

        public async Task<IEnumerable<ConversationDto>> GetUserConversationsAsync(int userId)
        {
            var messages = await _messageRepository.GetUserMessagesAsync(userId);
            var conversations = messages
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Select(g => new ConversationDto
                {
                    OtherUserId = g.Key,
                    OtherUserName = g.First().SenderId == userId 
                        ? g.First().Receiver.FirstName + " " + g.First().Receiver.LastName
                        : g.First().Sender.FirstName + " " + g.First().Sender.LastName,
                    OtherUserAvatarUrl = g.First().SenderId == userId 
                        ? g.First().Receiver.AvatarUrl 
                        : g.First().Sender.AvatarUrl,
                    Messages = _mapper.Map<List<MessageDto>>(g.OrderBy(m => m.SentAt).ToList()),
                    LastActivity = g.Max(m => m.SentAt)
                })
                .OrderByDescending(c => c.LastActivity)
                .ToList();

            return conversations;
        }

        public async Task<IEnumerable<MessageDto>> GetConversationAsync(int user1Id, int user2Id)
        {
            var messages = await _messageRepository.GetConversationAsync(user1Id, user2Id);
            
            // Mark unread messages as read
            var unreadMessages = messages.Where(m => m.ReceiverId == user1Id && !m.IsRead).ToList();
            foreach (var message in unreadMessages)
            {
                await _messageRepository.MarkAsReadAsync(message.Id);
            }

            return _mapper.Map<IEnumerable<MessageDto>>(messages);
        }

        public async Task<MessageDto> SendMessageAsync(int senderId, CreateMessageDto createMessageDto)
        {
            var sender = await _userRepository.GetByIdAsync(senderId);
            var receiver = await _userRepository.GetByIdAsync(createMessageDto.ReceiverId);

            if (sender == null || receiver == null)
                throw new NotFoundException("User not found");

            var message = _mapper.Map<Message>(createMessageDto);
            message.SenderId = senderId;

            await _messageRepository.AddAsync(message);
            return _mapper.Map<MessageDto>(message);
        }

        public async Task<bool> MarkMessageAsReadAsync(int messageId, int userId)
        {
            var message = await _messageRepository.GetByIdAsync(messageId);
            if (message == null || message.ReceiverId != userId)
                return false;

            await _messageRepository.MarkAsReadAsync(messageId);
            return true;
        }

        public async Task<int> GetUnreadMessageCountAsync(int userId)
        {
            var unreadMessages = await _messageRepository.GetUnreadMessagesAsync(userId);
            return unreadMessages.Count();
        }
    }
}