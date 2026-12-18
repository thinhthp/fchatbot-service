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
    public sealed class CareerConfiguration : BaseEntityConfiguration<Career>
    {
        public override void Configure(EntityTypeBuilder<Career> builder)
        {
            base.Configure(builder);
            builder.ToTable("careers");
            builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
            builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
            builder.Property(x => x.MajorId).HasColumnName("major_id");
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);

            builder.HasOne(x => x.Major).WithMany(x => x.Careers)
                .HasForeignKey(x => x.MajorId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_careers_code");
            builder.HasIndex(x => x.MajorId).HasDatabaseName("ix_careers_major_id");
        }
    }
}
