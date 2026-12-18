using FChat.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Infrastructure.Persistence.Configurations.Identity
{
    public sealed class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.ToTable("roles");
            builder.Property(x => x.Id).HasColumnName("id");
            builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(256);
            builder.Property(x => x.NormalizedName).HasColumnName("normalized_name").HasMaxLength(256);
            builder.Property(x => x.ConcurrencyStamp).HasColumnName("concurrency_stamp");
            builder.HasIndex(x => x.NormalizedName).IsUnique().HasDatabaseName("ux_roles_normalized_name");
        }
    }
}
