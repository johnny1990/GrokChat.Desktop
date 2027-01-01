using GrokChat.Application.Interfaces;
using GrokChat.Desktop.ViewModels;
using GrokChat.Infrastructure.Configuration;
using GrokChat.Infrastructure.Grok;
using GrokChat.Infrastructure.Persistence;
using GrokChat.Infrastructure.Persistence.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using GrokChat.Infrastructure.Ollama;

namespace GrokChat.Desktop.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<GrokOptions>(
                configuration.GetSection(GrokOptions.SectionName));

            // Configure SQLite database location.
            var databaseFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "GrokChat");

            Directory.CreateDirectory(databaseFolder);

            var databasePath = Path.Combine(
                databaseFolder,
                "grokchat.db");

            // Register Entity Framework Core.
            services.AddDbContextFactory<GrokChatDbContext>(options =>
                options.UseSqlite($"Data Source={databasePath}"));

            // Register application services.
            services.AddSingleton<IConversationService, SqliteConversationService>();

            services.AddHttpClient<IGrokApiClient, GrokApiClient>();

            //services.AddTransient<IAiChatService, GrokAiChatService>();
            services.AddHttpClient<IAiChatService, OllamaAiChatService>();

            services.AddTransient<ChatViewModel>();

            return services;
        }
    }
}