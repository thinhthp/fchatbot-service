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
    public sealed class HollandResultConfiguration : BaseEntityConfiguration<HollandResult>
    {
        public override void Configure(EntityTypeBuilder<HollandResult> builder)
        {
            base.Configure(builder);
            builder.ToTable("holland_results");
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.Result).HasColumnName("result").HasColumnType("text").IsRequired();
            builder.Property(x => x.TestDate).HasColumnName("test_date")
                .HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);

            builder.HasOne(x => x.Student).WithMany(x => x.HollandResults)
                .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.StudentId, x.TestDate })
                .HasDatabaseName("ix_holland_results_student_test_date");
        }
    }
}
