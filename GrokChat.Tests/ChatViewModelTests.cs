using GrokChat.Application.Interfaces;
using GrokChat.Application.Models;
using GrokChat.Application.Services;
using GrokChat.Desktop.ViewModels;

namespace GrokChat.Tests
{
    public class ChatViewModelTests
    {
        [Fact]
        public async Task SendMessageAsync_ShouldAddUserAndAssistantMessages()
        {
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService("Hello from Grok!");

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.CreateConversationCommand.Execute(null);
            viewModel.MessageInput = "Hello, Grok!";

            await viewModel.SendMessageCommand.ExecuteAsync(null);

            Assert.Equal(2, viewModel.Messages.Count);
            Assert.Equal("user", viewModel.Messages[0].Role);
            Assert.Equal("Hello, Grok!", viewModel.Messages[0].Content);
            Assert.Equal("assistant", viewModel.Messages[1].Role);
            Assert.Equal("Hello from Grok!", viewModel.Messages[1].Content);
        }

        [Fact]
        public async Task SendMessageAsync_ShouldClearInputAfterSending()
        {
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService("Test response");

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.CreateConversationCommand.Execute(null);
            viewModel.MessageInput = "Test message";

            await viewModel.SendMessageCommand.ExecuteAsync(null);

            Assert.Empty(viewModel.MessageInput);
        }

        [Fact]
        public async Task SendMessageAsync_ShouldDisplayErrorWhenAiServiceFails()
        {
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService(shouldFail: true);

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.CreateConversationCommand.Execute(null);
            viewModel.MessageInput = "Hello, Grok!";

            await viewModel.SendMessageCommand.ExecuteAsync(null);

            Assert.NotNull(viewModel.ErrorMessage);
            Assert.Contains("simulated failure", viewModel.ErrorMessage);
            Assert.Single(viewModel.Messages);
            Assert.Equal("user", viewModel.Messages[0].Role);
        }

        [Fact]
        public async Task SendMessageAsync_ShouldSetConversationTitleFromFirstMessage()
        {
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService();

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.CreateConversationCommand.Execute(null);

            var conversation = viewModel.SelectedConversation!;

            viewModel.MessageInput = "How does dependency injection work?";

            await viewModel.SendMessageCommand.ExecuteAsync(null);

            Assert.Equal(
                "How does dependency injection work?",
                conversation.Title);
        }

        [Fact]
        public async Task SendMessageAsync_ShouldNotChangeTitleAfterFirstMessage()
        {
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService();

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.CreateConversationCommand.Execute(null);

            var conversation = viewModel.SelectedConversation!;

            viewModel.MessageInput = "First message";

            await viewModel.SendMessageCommand.ExecuteAsync(null);

            var originalTitle = conversation.Title;

            viewModel.MessageInput = "This is the second message";

            await viewModel.SendMessageCommand.ExecuteAsync(null);

            Assert.Equal("First message", originalTitle);
            Assert.Equal(originalTitle, conversation.Title);
        }

        [Fact]
        public void Constructor_ShouldNotCreateConversationWhenListIsEmpty()
        {
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService();

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            Assert.Empty(viewModel.Conversations);
            Assert.Null(viewModel.SelectedConversation);
            Assert.Empty(viewModel.Messages);
        }

        [Fact]
        public void DeleteConversation_ShouldAllowDeletingLastConversation()
        {
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService();

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.CreateConversationCommand.Execute(null);

            var conversation = viewModel.SelectedConversation!;

            viewModel.DeleteConversationCommand.Execute(conversation);

            Assert.Empty(viewModel.Conversations);
            Assert.Null(viewModel.SelectedConversation);
            Assert.Empty(viewModel.Messages);
        }

        [Fact]
        public void DeleteConversation_ShouldSelectAnotherConversationWhenSelectedIsDeleted()
        {
            var conversationService = new ConversationService();
            var aiChatService = new FakeAiChatService();

            var viewModel = new ChatViewModel(
                conversationService,
                aiChatService);

            viewModel.CreateConversationCommand.Execute(null);
            var firstConversation = viewModel.SelectedConversation!;

            viewModel.CreateConversationCommand.Execute(null);
            var secondConversation = viewModel.SelectedConversation!;

            viewModel.DeleteConversationCommand.Execute(secondConversation);

            Assert.Single(viewModel.Conversations);
            Assert.Equal(firstConversation.Id, viewModel.SelectedConversation?.Id);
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