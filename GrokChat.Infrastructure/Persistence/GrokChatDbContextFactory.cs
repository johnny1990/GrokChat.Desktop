using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GrokChat.Infrastructure.Persistence
{
    public sealed class GrokChatDbContextFactory
        : IDesignTimeDbContextFactory<GrokChatDbContext>
    {
        public GrokChatDbContext CreateDbContext(string[] args)
        {
            var databaseFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "GrokChat");

            Directory.CreateDirectory(databaseFolder);

            var databasePath = Path.Combine(
                databaseFolder,
                "grokchat.db");

            var optionsBuilder =
                new DbContextOptionsBuilder<GrokChatDbContext>();

            optionsBuilder.UseSqlite(
                $"Data Source={databasePath}");

            return new GrokChatDbContext(optionsBuilder.Options);
        }
    }
}