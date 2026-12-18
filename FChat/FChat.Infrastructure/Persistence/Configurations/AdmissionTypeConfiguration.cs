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
    public sealed class AdmissionTypeConfiguration : BaseEntityConfiguration<AdmissionType>
    {
        public override void Configure(EntityTypeBuilder<AdmissionType> builder)
        {
            base.Configure(builder);
            builder.ToTable("admission_types");
            builder.Property(x => x.TypeName).HasColumnName("type_name").HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);
            builder.HasIndex(x => x.TypeName).HasDatabaseName("ix_admission_types_type_name");
        }
    }
}
