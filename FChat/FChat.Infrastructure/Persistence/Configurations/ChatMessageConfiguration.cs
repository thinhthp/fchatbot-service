using FChat.Domain.Entities;
using FChat.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Infrastructure.Persistence.Configurations
{
    public sealed class ChatMessageConfiguration : BaseEntityConfiguration<ChatMessage>
    {
        public override void Configure(EntityTypeBuilder<ChatMessage> builder)
        {
            base.Configure(builder);
            builder.ToTable("chat_messages");
            builder.Property(x => x.SessionId).HasColumnName("session_id");
            builder.Property(x => x.Sender).HasColumnName("sender").HasMaxLength(100).IsRequired();
            builder.Property(x => x.MessageText).HasColumnName("message_text").HasColumnType("text").IsRequired();
            builder.Property(x => x.IsFlagged).HasColumnName("is_flagged").HasDefaultValue(false).IsRequired();
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);

            builder.HasOne(x => x.Session).WithMany(x => x.Messages)
                .HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.SessionId, x.CreatedAt })
                .HasDatabaseName("ix_chat_messages_session_created_at");
        }
    }
}
