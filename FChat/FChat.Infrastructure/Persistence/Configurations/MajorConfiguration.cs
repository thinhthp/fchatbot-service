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
    public sealed class MajorConfiguration : BaseEntityConfiguration<Major>
    {
        public override void Configure(EntityTypeBuilder<Major> builder)
        {
            base.Configure(builder);
            builder.ToTable("majors");
            builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
            builder.Property(x => x.RequiredSubjects).HasColumnName("required_subjects").HasMaxLength(255);
            builder.Property(x => x.MinGpa).HasColumnName("min_gpa").HasPrecision(4, 2);
            builder.Property(x => x.HollandType).HasColumnName("holland_type").HasMaxLength(1).IsFixedLength();
            builder.Property(x => x.AdmissionQuantity).HasColumnName("admission_quantity");
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);

            builder.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_majors_code");
            builder.HasIndex(x => x.Name).HasDatabaseName("ix_majors_name");
        }
    }
}
