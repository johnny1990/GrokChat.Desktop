namespace GrokChat.Application.Models
{
    public sealed class ChatConversation
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public string Title { get; set; } = "New conversation";

        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public List<ChatMessage> Messages { get; } = [];
    }
}
