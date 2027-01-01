using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GrokChat.Application.Interfaces;
using GrokChat.Application.Models;
using System.Collections.ObjectModel;

namespace GrokChat.Desktop.ViewModels
{
    public partial class ChatViewModel : ObservableObject
    {
        private readonly IConversationService _conversationService;
        private readonly IAiChatService _aiChatService;

        public ObservableCollection<ChatConversation> Conversations { get; } = [];

        public ObservableCollection<ChatMessage> Messages { get; } = [];

        [ObservableProperty]
        private ChatConversation? selectedConversation;

        [ObservableProperty]
        private string messageInput = string.Empty;

        [ObservableProperty]
        private bool isSending;

        [ObservableProperty]
        private string? errorMessage;

        public ChatViewModel(
            IConversationService conversationService,
            IAiChatService aiChatService)
        {
            _conversationService = conversationService;
            _aiChatService = aiChatService;

            foreach (var conversation in _conversationService.GetConversations())
            {
                Conversations.Add(conversation);
            }

            // Select the first conversation only if one already exists.
            if (Conversations.Count > 0)
            {
                SelectedConversation = Conversations[0];
            }
        }

        partial void OnSelectedConversationChanged(ChatConversation? value)
        {
            SendMessageCommand.NotifyCanExecuteChanged();

            Messages.Clear();
            ErrorMessage = null;

            if (value is null)
            {
                return;
            }

            foreach (var message in value.Messages)
            {
                Messages.Add(message);
            }
        }

        [RelayCommand]
        private void CreateConversation()
        {
            var conversation = _conversationService.CreateConversation();

            Conversations.Add(conversation);
            SelectedConversation = conversation;
        }

        [RelayCommand]
        private void DeleteConversation(ChatConversation? conversation)
        {
            if (conversation is null)
            {
                return;
            }

            var wasSelected = SelectedConversation?.Id == conversation.Id;

            _conversationService.DeleteConversation(conversation.Id);
            Conversations.Remove(conversation);

            // Allow the conversation list to remain empty.
            if (Conversations.Count == 0)
            {
                SelectedConversation = null;
                return;
            }

            // Select another conversation if the active one was deleted.
            if (wasSelected || SelectedConversation is null)
            {
                SelectedConversation = Conversations[0];
            }
        }

        private bool CanSendMessage()
        {
            return !IsSending
                && SelectedConversation is not null
                && !string.IsNullOrWhiteSpace(MessageInput);
        }

        partial void OnMessageInputChanged(string value)
        {
            SendMessageCommand.NotifyCanExecuteChanged();
        }

        partial void OnIsSendingChanged(bool value)
        {
            SendMessageCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand(CanExecute = nameof(CanSendMessage))]
        private async Task SendMessageAsync()
        {
            var conversation = SelectedConversation;

            if (conversation is null)
            {
                return;
            }

            var content = MessageInput.Trim();

            if (content.Length == 0)
            {
                return;
            }

            ErrorMessage = null;

            var userMessage = new ChatMessage
            {
                Role = "user",
                Content = content
            };

            _conversationService.AddMessage(conversation.Id, userMessage);
            Messages.Add(userMessage);

            // Generate the conversation title from the first user message.
            if (conversation.Title == "New conversation")
            {
                const int maxTitleLength = 40;

                conversation.Title = content.Length <= maxTitleLength
                    ? content
                    : $"{content[..maxTitleLength].TrimEnd()}...";

                conversation.UpdatedAt = DateTimeOffset.UtcNow;

                _conversationService.UpdateConversation(conversation);
            }

            MessageInput = string.Empty;
            IsSending = true;

            try
            {
                // Send the current UI message history to the AI service.
                var response = await _aiChatService.SendMessageAsync(
                    Messages.ToList());

                var assistantMessage = new ChatMessage
                {
                    Role = "assistant",
                    Content = response
                };

                _conversationService.AddMessage(
                    conversation.Id,
                    assistantMessage);

                Messages.Add(assistantMessage);
            }
            catch (Exception ex)
            {
                ErrorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Nu am putut primi un raspuns de la Grok."
                    : $"Eroare la comunicarea cu Grok: {ex.Message}";
            }
            finally
            {
                IsSending = false;
            }
        }
    }
}
