using GrokChat.Application.Models;

namespace GrokChat.Infrastructure.Grok
{
    public interface IGrokApiClient
    {
        Task<string> SendChatCompletionAsync(
            IReadOnlyList<ChatMessage> messages,
            CancellationToken cancellationToken = default);
    }
}
