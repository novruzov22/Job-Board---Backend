using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Kursello.Application.Interfaces;
using Kursello.Application.DTOs;
using Kursello.Common.Models;
using System.Security.Claims; 

namespace Kursello.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("conversations")]
        public async Task<ActionResult<ApiResponse<IEnumerable<ConversationDto>>>> GetConversations()
        {
            try
            {
                // 2. ИСПРАВЬТЕ "nameid" НА ClaimTypes.NameIdentifier
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var conversations = await _messageService.GetUserConversationsAsync(userId);
                return Ok(ApiResponse<IEnumerable<ConversationDto>>.Ok(conversations, "Conversations retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<ConversationDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("conversation/{otherUserId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<MessageDto>>>> GetConversation(int otherUserId)
        {
            try
            {
                // 3. ИСПРАВЬТЕ "nameid" НА ClaimTypes.NameIdentifier
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var messages = await _messageService.GetConversationAsync(userId, otherUserId);
                return Ok(ApiResponse<IEnumerable<MessageDto>>.Ok(messages, "Conversation retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<MessageDto>>.Fail(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<MessageDto>>> SendMessage(CreateMessageDto createMessageDto)
        {
            try
            {
                // 4. ИСПРАВЬТЕ "nameid" НА ClaimTypes.NameIdentifier
                var senderId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var message = await _messageService.SendMessageAsync(senderId, createMessageDto);
                return Ok(ApiResponse<MessageDto>.Ok(message, "Message sent successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<MessageDto>.Fail(ex.Message));
            }
        }

        [HttpPost("{messageId}/read")]
        public async Task<ActionResult<ApiResponse>> MarkAsRead(int messageId)
        {
            try
            {
                // 5. ИСПРАВЬТЕ "nameid" НА ClaimTypes.NameIdentifier
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _messageService.MarkMessageAsReadAsync(messageId, userId);
                return Ok(ApiResponse.Ok("Message marked as read"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<ApiResponse<int>>> GetUnreadCount()
        {
            try
            {
                // 6. ИСПРАВЬТЕ "nameid" НА ClaimTypes.NameIdentifier
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var count = await _messageService.GetUnreadMessageCountAsync(userId);
                return Ok(ApiResponse<int>.Ok(count, "Unread count retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<int>.Fail(ex.Message));
            }
        }
    }
}
