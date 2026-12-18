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
    public sealed class ChatSessionConfiguration : BaseEntityConfiguration<ChatSession>
    {
        public override void Configure(EntityTypeBuilder<ChatSession> builder)
        {
            base.Configure(builder);
            builder.ToTable("chat_sessions");
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.SessionStart).HasColumnName("session_start")
                .HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            builder.Property(x => x.SessionEnd).HasColumnName("session_end").HasColumnType("timestamp with time zone");
            builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(50);
            builder.Property(x => x.RecommendedMajors).HasColumnName("recommended_majors").HasMaxLength(500);
            builder.Property(x => x.IsFlagged).HasColumnName("is_flagged").HasDefaultValue(false).IsRequired();
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);

            builder.HasOne(x => x.Student).WithMany(x => x.ChatSessions)
                .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.StudentId, x.SessionStart })
                .HasDatabaseName("ix_chat_sessions_student_started_at");
        }
    }
}
