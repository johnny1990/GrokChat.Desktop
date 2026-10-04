namespace GrokChat.Infrastructure.Grok
{
    public sealed class GrokChatMessage
    {
        public string Role { get; init; } = string.Empty;

        public string Content { get; init; } = string.Empty;
    }
}
