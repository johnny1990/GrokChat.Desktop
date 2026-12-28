using GrokChat.Application.Interfaces;
using GrokChat.Application.Models;
using GrokChat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GrokChat.Infrastructure.Persistence.Services
{
    public sealed class SqliteConversationService : IConversationService
    {
        private readonly IDbContextFactory<GrokChatDbContext> _contextFactory;

        public SqliteConversationService(
            IDbContextFactory<GrokChatDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IReadOnlyList<ChatConversation> GetConversations()
        {
            using var context = _contextFactory.CreateDbContext();

            return context.Conversations
                .Include(conversation => conversation.Messages)
                .ToList()
                .OrderBy(conversation => conversation.CreatedAt)
                .ToList();
        }

        public ChatConversation CreateConversation()
        {
            using var context = _contextFactory.CreateDbContext();

            var conversation = new ChatConversation();

            context.Conversations.Add(conversation);
            context.SaveChanges();

            return conversation;
        }

        public void AddMessage(
            Guid conversationId,
            ChatMessage message)
        {
            using var context = _contextFactory.CreateDbContext();

            var conversation = context.Conversations
                .Include(item => item.Messages)
                .FirstOrDefault(item => item.Id == conversationId);

            if (conversation is null)
            {
                throw new InvalidOperationException(
                    $"Conversation '{conversationId}' was not found.");
            }

            conversation.Messages.Add(message);
            conversation.UpdatedAt = DateTimeOffset.UtcNow;

            context.SaveChanges();
        }

        public void UpdateConversation(ChatConversation conversation)
        {
            using var context = _contextFactory.CreateDbContext();

            var existingConversation = context.Conversations
                .FirstOrDefault(item => item.Id == conversation.Id);

            if (existingConversation is null)
            {
                throw new InvalidOperationException(
                    $"Conversation '{conversation.Id}' was not found.");
            }

            existingConversation.Title = conversation.Title;
            existingConversation.UpdatedAt = conversation.UpdatedAt;

            context.SaveChanges();
        }

        public void DeleteConversation(Guid conversationId)
        {
            using var context = _contextFactory.CreateDbContext();

            var conversation = context.Conversations
                .FirstOrDefault(item => item.Id == conversationId);

            if (conversation is null)
            {
                return;
            }

            context.Conversations.Remove(conversation);
            context.SaveChanges();
        }
    }
}