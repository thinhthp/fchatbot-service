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
    public sealed class StudentProfileConfiguration : BaseEntityConfiguration<StudentProfile>
    {
        public override void Configure(EntityTypeBuilder<StudentProfile> builder)
        {
            base.Configure(builder);
            builder.ToTable("student_profiles");
            builder.Property(x => x.UserId).HasColumnName("user_id");
            builder.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(100).IsRequired();
            builder.Property(x => x.HighSchoolGpa).HasColumnName("high_school_gpa").HasPrecision(4, 2);
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);
            builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
            builder.Property(x => x.HollandType).HasColumnName("holland_type").HasMaxLength(30);
            builder.Property(x => x.ImageUrl).HasColumnName("image_url").HasMaxLength(512);

            builder.HasOne(x => x.User).WithOne(x => x.StudentProfile)
                .HasForeignKey<StudentProfile>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("ux_student_profiles_user_id");
        }
    }
}
