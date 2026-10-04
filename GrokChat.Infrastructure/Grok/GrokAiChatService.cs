using GrokChat.Application.Interfaces;
using GrokChat.Application.Models;

namespace GrokChat.Infrastructure.Grok
{
    public sealed class GrokAiChatService : IAiChatService
    {
        private readonly IGrokApiClient _apiClient;

        public GrokAiChatService(IGrokApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<string> SendMessageAsync(
            IReadOnlyList<ChatMessage> messages,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.SendChatCompletionAsync(
                messages,
                cancellationToken);
        }
    }
}
