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
    public sealed class StudentPreferredSubjectConfiguration : IEntityTypeConfiguration<StudentPreferredSubject>
    {
        public void Configure(EntityTypeBuilder<StudentPreferredSubject> builder)
        {
            builder.ToTable("student_preferred_subjects");
            builder.HasKey(x => new { x.StudentId, x.SubjectId });
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.SubjectId).HasColumnName("subject_id");
            builder.HasOne(x => x.Student).WithMany(x => x.PreferredSubjects)
                .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Subject).WithMany(x => x.StudentPreferredSubjects)
                .HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.SubjectId).HasDatabaseName("ix_student_preferred_subjects_subject_id");
        }
    }
}
