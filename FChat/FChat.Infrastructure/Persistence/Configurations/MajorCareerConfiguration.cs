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
    public sealed class MajorCareerConfiguration : IEntityTypeConfiguration<MajorCareer>
    {
        public void Configure(EntityTypeBuilder<MajorCareer> builder)
        {
            builder.ToTable("major_careers");
            builder.HasKey(x => new { x.MajorId, x.CareerId });
            builder.Property(x => x.MajorId).HasColumnName("major_id");
            builder.Property(x => x.CareerId).HasColumnName("career_id");
            builder.HasOne(x => x.Major).WithMany(x => x.MajorCareers)
                .HasForeignKey(x => x.MajorId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Career).WithMany()
                .HasForeignKey(x => x.CareerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.CareerId).HasDatabaseName("ix_major_careers_career_id");
        }
    }
}
