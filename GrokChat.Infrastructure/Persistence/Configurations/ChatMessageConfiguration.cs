using GrokChat.Application.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GrokChat.Infrastructure.Persistence.Configurations
{
    public sealed class ChatMessageConfiguration
        : IEntityTypeConfiguration<ChatMessage>
    {
        public void Configure(
            EntityTypeBuilder<ChatMessage> builder)
        {
            builder.ToTable("Messages");

            builder.HasKey(message => message.Id);

            builder.Property(message => message.Id)
                .ValueGeneratedNever();

            builder.Property(message => message.Role)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(message => message.Content)
                .IsRequired();

            builder.Property(message => message.CreatedAt)
                .IsRequired();
        }
    }
}