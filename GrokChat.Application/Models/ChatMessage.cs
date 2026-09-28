namespace GrokChat.Application.Models
{
    public sealed class ChatMessage
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public string Role { get; init; } = string.Empty;

        public string Content { get; init; } = string.Empty;

        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    }
}
