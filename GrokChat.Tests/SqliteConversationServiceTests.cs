using GrokChat.Application.Models;
using GrokChat.Infrastructure.Persistence;
using GrokChat.Infrastructure.Persistence.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GrokChat.Tests
{
    public sealed class SqliteConversationServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly SqliteConversationService _service;

        public SqliteConversationServiceTests()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<GrokChatDbContext>()
                .UseSqlite(_connection)
                .Options;

            using var context = new GrokChatDbContext(options);
            context.Database.EnsureCreated();

            var contextFactory = new TestDbContextFactory(options);

            _service = new SqliteConversationService(contextFactory);
        }

        [Fact]
        public void CreateConversation_ShouldPersistConversation()
        {
            var conversation = _service.CreateConversation();

            var conversations = _service.GetConversations();

            Assert.Single(conversations);
            Assert.Equal(conversation.Id, conversations[0].Id);
        }

        [Fact]
        public void AddMessage_ShouldPersistMessage()
        {
            var conversation = _service.CreateConversation();

            var message = new ChatMessage
            {
                Role = "user",
                Content = "Hello SQLite!"
            };

            _service.AddMessage(conversation.Id, message);

            var savedConversation = Assert.Single(_service.GetConversations());

            var savedMessage = Assert.Single(savedConversation.Messages);

            Assert.Equal(message.Id, savedMessage.Id);
            Assert.Equal("user", savedMessage.Role);
            Assert.Equal("Hello SQLite!", savedMessage.Content);
        }

        [Fact]
        public void UpdateConversation_ShouldPersistChanges()
        {
            var conversation = _service.CreateConversation();

            conversation.Title = "Updated conversation";
            conversation.UpdatedAt = DateTimeOffset.UtcNow;

            _service.UpdateConversation(conversation);

            var savedConversation = Assert.Single(_service.GetConversations());

            Assert.Equal("Updated conversation", savedConversation.Title);
        }

        [Fact]
        public void DeleteConversation_ShouldDeleteConversationAndMessages()
        {
            var conversation = _service.CreateConversation();

            var message = new ChatMessage
            {
                Role = "user",
                Content = "Message to delete"
            };

            _service.AddMessage(conversation.Id, message);

            _service.DeleteConversation(conversation.Id);

            Assert.Empty(_service.GetConversations());
        }

        public void Dispose()
        {
            _connection.Dispose();
        }

        private sealed class TestDbContextFactory
            : IDbContextFactory<GrokChatDbContext>
        {
            private readonly DbContextOptions<GrokChatDbContext> _options;

            public TestDbContextFactory(
                DbContextOptions<GrokChatDbContext> options)
            {
                _options = options;
            }

            public GrokChatDbContext CreateDbContext()
            {
                return new GrokChatDbContext(_options);
            }
        }
    }
}
