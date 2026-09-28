using GrokChat.Application.Models;

namespace GrokChat.Application.Interfaces
{
    public interface IConversationService
    {
        IReadOnlyList<ChatConversation> GetConversations();

        ChatConversation CreateConversation();

        void AddMessage(
            Guid conversationId,
            ChatMessage message);

        void DeleteConversation(Guid conversationId);
    }
}
