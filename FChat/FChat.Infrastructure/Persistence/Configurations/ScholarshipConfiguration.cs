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
    public sealed class ScholarshipConfiguration : BaseEntityConfiguration<Scholarship>
    {
        public override void Configure(EntityTypeBuilder<Scholarship> builder)
        {
            base.Configure(builder);
            builder.ToTable("scholarships");
            builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
            builder.Property(x => x.Eligibility).HasColumnName("eligibility").HasColumnType("text");
            builder.Property(x => x.Coverage).HasColumnName("coverage").HasColumnType("text");
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);
            builder.HasIndex(x => x.Name).HasDatabaseName("ix_scholarships_name");
        }
    }
}
