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
    public sealed class StudentAdmissionConfiguration : IEntityTypeConfiguration<StudentAdmission>
    {
        public void Configure(EntityTypeBuilder<StudentAdmission> builder)
        {
            builder.ToTable("student_admissions");
            builder.HasKey(x => new { x.StudentId, x.AdmissionTypeId });
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.AdmissionTypeId).HasColumnName("admission_type_id");
            builder.HasOne(x => x.Student).WithMany(x => x.StudentAdmissions)
                .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.AdmissionType).WithMany(x => x.StudentAdmissions)
                .HasForeignKey(x => x.AdmissionTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.AdmissionTypeId).HasDatabaseName("ix_student_admissions_admission_type_id");
        }
    }
}
