using GrokChat.Application.Models;

namespace GrokChat.Application.Interfaces
{
    public interface IAiChatService
    {
        Task<string> SendMessageAsync(
            IReadOnlyList<ChatMessage> messages,
            CancellationToken cancellationToken = default);
    }
}