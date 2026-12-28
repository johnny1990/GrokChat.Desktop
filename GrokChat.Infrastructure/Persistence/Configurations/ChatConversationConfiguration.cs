using GrokChat.Application.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GrokChat.Infrastructure.Persistence.Configurations
{
    public sealed class ChatConversationConfiguration
        : IEntityTypeConfiguration<ChatConversation>
    {
        public void Configure(
            EntityTypeBuilder<ChatConversation> builder)
        {
            builder.ToTable("Conversations");

            builder.HasKey(conversation => conversation.Id);

            builder.Property(conversation => conversation.Id)
                .ValueGeneratedNever();

            builder.Property(conversation => conversation.Title)
                .IsRequired()
                .HasMaxLength(200)
                .HasField("_title");

            builder.Property(conversation => conversation.CreatedAt)
                .IsRequired();

            builder.Property(conversation => conversation.UpdatedAt)
                .IsRequired();

            builder.HasMany(conversation => conversation.Messages)
            .WithOne()
            .HasForeignKey("ConversationId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}