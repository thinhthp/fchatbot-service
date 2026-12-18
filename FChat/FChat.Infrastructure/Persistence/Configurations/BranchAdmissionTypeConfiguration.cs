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
    public sealed class BranchAdmissionTypeConfiguration : IEntityTypeConfiguration<BranchAdmissionType>
    {
        public void Configure(EntityTypeBuilder<BranchAdmissionType> builder)
        {
            builder.ToTable("branch_admission_types");
            builder.HasKey(x => new { x.BranchId, x.AdmissionTypeId, x.SchoolYearId });
            builder.Property(x => x.BranchId).HasColumnName("branch_id");
            builder.Property(x => x.AdmissionTypeId).HasColumnName("admission_type_id");
            builder.Property(x => x.SchoolYearId).HasColumnName("school_year_id");

            builder.HasOne(x => x.Branch).WithMany(x => x.BranchAdmissionTypes)
                .HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.AdmissionType).WithMany(x => x.BranchAdmissionTypes)
                .HasForeignKey(x => x.AdmissionTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.SchoolYear).WithMany(x => x.BranchAdmissionTypes)
                .HasForeignKey(x => x.SchoolYearId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.AdmissionTypeId, x.SchoolYearId })
                .HasDatabaseName("ix_branch_admission_types_admission_year");
        }
    }
}
