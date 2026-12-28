using GrokChat.Application.Interfaces;
using GrokChat.Application.Models;

namespace GrokChat.Application.Services
{
    public sealed class ConversationService : IConversationService
    {
        private readonly List<ChatConversation> _conversations = [];

        public IReadOnlyList<ChatConversation> GetConversations()
        {
            return _conversations.AsReadOnly();
        }

        public ChatConversation CreateConversation()
        {
            var conversation = new ChatConversation();

            _conversations.Add(conversation);

            return conversation;
        }

        public void AddMessage(
            Guid conversationId,
            ChatMessage message)
        {
            var conversation = _conversations.FirstOrDefault(
                conversation => conversation.Id == conversationId);

            if (conversation is null)
            {
                throw new InvalidOperationException(
                    $"Conversation '{conversationId}' was not found.");
            }

            conversation.Messages.Add(message);
            conversation.UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateConversation(ChatConversation conversation)
        {
            var existingConversation = _conversations.FirstOrDefault(
                item => item.Id == conversation.Id);

            if (existingConversation is null)
            {
                throw new InvalidOperationException(
                    $"Conversation '{conversation.Id}' was not found.");
            }

            existingConversation.Title = conversation.Title;
            existingConversation.UpdatedAt = conversation.UpdatedAt;
        }

        public void DeleteConversation(Guid conversationId)
        {
            var conversation = _conversations.FirstOrDefault(
                conversation => conversation.Id == conversationId);

            if (conversation is not null)
            {
                _conversations.Remove(conversation);
            }
        }
    }
}
