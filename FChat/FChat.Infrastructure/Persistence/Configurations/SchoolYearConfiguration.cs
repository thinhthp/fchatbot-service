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
    public sealed class SchoolYearConfiguration : BaseEntityConfiguration<SchoolYear>
    {
        public override void Configure(EntityTypeBuilder<SchoolYear> builder)
        {
            base.Configure(builder);
            builder.ToTable("school_years");
            builder.Property(x => x.YearLabel).HasColumnName("school_year").HasMaxLength(9).IsRequired();
            builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(255);
            builder.HasIndex(x => x.YearLabel).IsUnique().HasDatabaseName("ux_school_years_school_year");
        }
    }
}
