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
        public ObservableCollection<ChatConversation> Conversations { get; } = [];
        [ObservableProperty] 
        private ChatConversation? selectedConversation; 
        public ObservableCollection<ChatMessage> Messages { get; } = []; 
        public ChatViewModel(IConversationService conversationService) 
        {
            _conversationService = conversationService; 
            foreach (var conversation in _conversationService.GetConversations()) 
            { 
                Conversations.Add(conversation);
            } 

            if (Conversations.Count == 0) 
            { 
                CreateConversation(); 
            } 
            else 
            { 
                SelectedConversation = Conversations[0]; 
            } 
        } 
        
        partial void OnSelectedConversationChanged(ChatConversation? value) 
        { 
            Messages.Clear(); 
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
            _conversationService.DeleteConversation(conversation.Id); 
            Conversations.Remove(conversation);
            if (SelectedConversation?.Id == conversation.Id) 
            { 
                SelectedConversation = Conversations.FirstOrDefault(); 
                if (SelectedConversation is null)
                { 
                    CreateConversation(); 
                } 
            } 
        } 
    }
}
