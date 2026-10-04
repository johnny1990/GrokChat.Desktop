using GrokChat.Application.Models;
using GrokChat.Infrastructure.Grok;

namespace GrokChat.Tests
{
    public class GrokAiChatServiceTests
    {
        [Fact]
        public async Task SendMessageAsync_ShouldReturnResponseFromApiClient()
        {
            // Arrange
            var apiClient = new FakeGrokApiClient();
            var service = new GrokAiChatService(apiClient);

            var messages = new List<ChatMessage>
        {
            new()
            {
                Role = "user",
                Content = "Hello, Grok!"
            }
        };

            // Act
            var result = await service.SendMessageAsync(messages);

            // Assert
            Assert.Equal("Hello from Grok!", result);
        }

        private sealed class FakeGrokApiClient : IGrokApiClient
        {
            public Task<string> SendChatCompletionAsync(
                IReadOnlyList<ChatMessage> messages,
                CancellationToken cancellationToken = default)
            {
                return Task.FromResult("Hello from Grok!");
            }
        }
    }
}