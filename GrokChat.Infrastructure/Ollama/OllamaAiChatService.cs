using GrokChat.Application.Interfaces;
using GrokChat.Application.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace GrokChat.Infrastructure.Ollama
{
    public sealed class OllamaAiChatService : IAiChatService
    {
        private const string ModelName = "qwen2.5:3b";
        private const string ChatEndpoint = "api/chat";

        private readonly HttpClient _httpClient;

        public OllamaAiChatService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:11434/");
        }

        public async Task<string> SendMessageAsync(
            IReadOnlyList<ChatMessage> messages,
            CancellationToken cancellationToken = default)
        {
            var request = new
            {
                model = ModelName,
                messages = messages.Select(message => new
                {
                    role = message.Role,
                    content = message.Content
                }),
                stream = false
            };

            using var response = await _httpClient.PostAsJsonAsync(
                ChatEndpoint,
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            await using var responseStream =
                await response.Content.ReadAsStreamAsync(cancellationToken);

            using var jsonDocument = await JsonDocument.ParseAsync(
                responseStream,
                cancellationToken: cancellationToken);

            var content = jsonDocument.RootElement
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidOperationException(
                    "Ollama returned an empty assistant response.");
            }

            return content;
        }
    }
}
