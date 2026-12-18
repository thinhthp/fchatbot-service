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
    public sealed class BranchScholarshipConfiguration : IEntityTypeConfiguration<BranchScholarship>
    {
        public void Configure(EntityTypeBuilder<BranchScholarship> builder)
        {
            builder.ToTable("branch_scholarships");
            builder.HasKey(x => new { x.BranchId, x.ScholarshipId, x.SchoolYearId });
            builder.Property(x => x.BranchId).HasColumnName("branch_id");
            builder.Property(x => x.ScholarshipId).HasColumnName("scholarship_id");
            builder.Property(x => x.SchoolYearId).HasColumnName("school_year_id");

            builder.HasOne(x => x.Branch).WithMany(x => x.BranchScholarships)
                .HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Scholarship).WithMany(x => x.BranchScholarships)
                .HasForeignKey(x => x.ScholarshipId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.SchoolYear).WithMany(x => x.BranchScholarships)
                .HasForeignKey(x => x.SchoolYearId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.ScholarshipId, x.SchoolYearId })
                .HasDatabaseName("ix_branch_scholarships_scholarship_year");
        }
    }
}
