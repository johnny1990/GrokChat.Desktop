namespace GrokChat.Infrastructure.Grok
{
    internal sealed class GrokChatRequest
    {
        public string Model { get; init; } = string.Empty;

        public IReadOnlyList<GrokChatMessage> Messages { get; init; } = [];

        public bool Stream { get; init; }
    }
}
