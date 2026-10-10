using GrokChat.Application.Interfaces;
using GrokChat.Application.Services;
using GrokChat.Desktop.ViewModels;
using GrokChat.Infrastructure.Configuration;
using GrokChat.Infrastructure.Grok;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GrokChat.Desktop.Configuration
{
    public static class DependencyInjection 
    { 
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        { 
            services.Configure<GrokOptions>(configuration.GetSection(GrokOptions.SectionName)); 
            services.AddSingleton<IConversationService, ConversationService>();
            services.AddHttpClient<IGrokApiClient, GrokApiClient>();
            services.AddTransient<IAiChatService, GrokAiChatService>();
            services.AddTransient<ChatViewModel>();
            return services; 
        } 
    }
}
