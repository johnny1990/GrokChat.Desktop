using GrokChat.Application.Models;
using GrokChat.Application.Services;

namespace GrokChat.Tests
{
    public class ConversationServiceTests
    {
        [Fact]
        public void CreateConversation_ShouldAddConversation()
        {
            // Arrange
            var service = new ConversationService();

            // Act
            var conversation = service.CreateConversation();

            // Assert
            Assert.NotEqual(Guid.Empty, conversation.Id);
            Assert.Equal("New conversation", conversation.Title);
            Assert.Single(service.GetConversations());
        }

        [Fact]
        public void AddMessage_ShouldAddMessageToConversation()
        {
            // Arrange
            var service = new ConversationService();
            var conversation = service.CreateConversation();

            var message = new ChatMessage
            {
                Role = "user",
                Content = "Hello, Grok!"
            };

            // Act
            service.AddMessage(conversation.Id, message);

            // Assert
            Assert.Single(conversation.Messages);
            Assert.Equal("user", conversation.Messages[0].Role);
            Assert.Equal("Hello, Grok!", conversation.Messages[0].Content);
        }

        [Fact]
        public void DeleteConversation_ShouldRemoveConversation()
        {
            // Arrange
            var service = new ConversationService();
            var conversation = service.CreateConversation();

            // Act
            service.DeleteConversation(conversation.Id);

            // Assert
            Assert.Empty(service.GetConversations());
        }
    }
}
