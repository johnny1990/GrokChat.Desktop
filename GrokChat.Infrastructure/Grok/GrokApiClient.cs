using GrokChat.Application.Models;
using GrokChat.Infrastructure.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace GrokChat.Infrastructure.Grok
{
    public sealed class GrokApiClient : IGrokApiClient
    {
        private const string ChatCompletionsEndpoint = "chat/completions";

        private readonly HttpClient _httpClient;
        private readonly GrokOptions _options;

        public GrokApiClient(
    HttpClient httpClient,
    IOptions<GrokOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;

            _httpClient.BaseAddress = new Uri(_options.BaseUrl);

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    _options.ApiKey);
        }

        public async Task<string> SendChatCompletionAsync(
    IReadOnlyList<ChatMessage> messages,
    CancellationToken cancellationToken = default)
        {
            var grokMessages = messages
                .Select(message => new GrokChatMessage
                {
                    Role = message.Role,
                    Content = message.Content
                })
                .ToList();

            var request = new GrokChatRequest
            {
                Model = _options.Model,
                Messages = grokMessages,
                Stream = false
            };

            using var response = await _httpClient.PostAsJsonAsync(
                ChatCompletionsEndpoint,
                request,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(
                    cancellationToken);

                throw new HttpRequestException(
                    $"Grok API returned {(int)response.StatusCode} " +
                    $"({response.ReasonPhrase}). Details: {errorContent}");
            }

            var result = await response.Content.ReadFromJsonAsync<GrokChatResponse>(
                cancellationToken);

            var content = result?.Choices.FirstOrDefault()?.Message.Content;

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidOperationException(
                    "Grok API returned an empty assistant response.");
            }

            return content;
        }
    }
}
