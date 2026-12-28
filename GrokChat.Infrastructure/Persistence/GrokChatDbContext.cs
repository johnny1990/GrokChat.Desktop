using GrokChat.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace GrokChat.Infrastructure.Persistence
{
    public sealed class GrokChatDbContext : DbContext
    {
        public GrokChatDbContext(
            DbContextOptions<GrokChatDbContext> options)
            : base(options)
        {
        }

        public DbSet<ChatConversation> Conversations => Set<ChatConversation>();

        public DbSet<ChatMessage> Messages => Set<ChatMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(GrokChatDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}