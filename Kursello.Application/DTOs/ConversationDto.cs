namespace Kursello.Application.DTOs;

public class ConversationDto
{
    public int OtherUserId { get; set; }
    public string OtherUserName { get; set; } = string.Empty;
    public string? OtherUserAvatarUrl { get; set; }
    public List<MessageDto> Messages { get; set; } = new();
    public DateTime LastActivity { get; set; }
}
