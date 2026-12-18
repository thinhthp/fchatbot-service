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
    public sealed class BranchConfiguration : BaseEntityConfiguration<Branch>
    {
        public override void Configure(EntityTypeBuilder<Branch> builder)
        {
            base.Configure(builder);
            builder.ToTable("branches");
            builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
            builder.Property(x => x.Location).HasColumnName("location").HasMaxLength(100);
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);
            builder.HasIndex(x => x.Name).HasDatabaseName("ix_branches_name");
            builder.HasIndex(x => x.Location).HasDatabaseName("ix_branches_location");
        }
    }
}
