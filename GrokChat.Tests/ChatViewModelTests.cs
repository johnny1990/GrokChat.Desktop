using GrokChat.Application.Interfaces;
using GrokChat.Application.Models;
using GrokChat.Application.Services;
using GrokChat.Desktop.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GrokChat.Tests
{
    public class ChatViewModelTests
    {
        [Fact]
        public async Task SendMessageAsync_ShouldAddUserAndAssistantMessages()
        {
            // Arrange
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService("Hello from Grok!");

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.MessageInput = "Hello, Grok!";

            // Act
            await viewModel.SendMessageCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(2, viewModel.Messages.Count);

            Assert.Equal("user", viewModel.Messages[0].Role);
            Assert.Equal("Hello, Grok!", viewModel.Messages[0].Content);

            Assert.Equal("assistant", viewModel.Messages[1].Role);
            Assert.Equal("Hello from Grok!", viewModel.Messages[1].Content);
        }

        [Fact]
        public async Task SendMessageAsync_ShouldClearInputAfterSending()
        {
            // Arrange
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService("Test response");

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.MessageInput = "Test message";

            // Act
            await viewModel.SendMessageCommand.ExecuteAsync(null);

            // Assert
            Assert.Empty(viewModel.MessageInput);
        }

        [Fact]
        public async Task SendMessageAsync_ShouldDisplayErrorWhenAiServiceFails()
        {
            // Arrange
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService(
                shouldFail: true);

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.MessageInput = "Hello, Grok!";

            // Act
            await viewModel.SendMessageCommand.ExecuteAsync(null);

            // Assert
            Assert.NotNull(viewModel.ErrorMessage);
            Assert.Contains("simulated failure", viewModel.ErrorMessage);

            // The user's message remains in the conversation.
            Assert.Single(viewModel.Messages);
            Assert.Equal("user", viewModel.Messages[0].Role);
        }

        private sealed class FakeAiChatService : IAiChatService
        {
            private readonly string _response;
            private readonly bool _shouldFail;

            public FakeAiChatService(
                string response = "Hello from Grok!",
                bool shouldFail = false)
            {
                _response = response;
                _shouldFail = shouldFail;
            }

            public Task<string> SendMessageAsync(
                IReadOnlyList<ChatMessage> messages,
                CancellationToken cancellationToken = default)
            {
                if (_shouldFail)
                {
                    return Task.FromException<string>(
                        new InvalidOperationException("simulated failure"));
                }

                return Task.FromResult(_response);
            }
        }
    }
}