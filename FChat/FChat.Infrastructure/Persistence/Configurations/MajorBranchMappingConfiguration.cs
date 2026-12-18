using FChat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Infrastructure.Persistence.Configurations
{
    public sealed class MajorBranchMappingConfiguration : IEntityTypeConfiguration<MajorBranchMapping>
    {
        public void Configure(EntityTypeBuilder<MajorBranchMapping> builder)
        {
            builder.ToTable("major_branch_mappings");
            builder.HasKey(x => new { x.BranchId, x.MajorId });
            builder.Property(x => x.BranchId).HasColumnName("branch_id");
            builder.Property(x => x.MajorId).HasColumnName("major_id");
            builder.HasOne(x => x.Branch).WithMany(x => x.MajorBranchMappings)
                .HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Major).WithMany(x => x.MajorBranchMappings)
                .HasForeignKey(x => x.MajorId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.MajorId).HasDatabaseName("ix_major_branch_mappings_major_id");
        }
    }
}
