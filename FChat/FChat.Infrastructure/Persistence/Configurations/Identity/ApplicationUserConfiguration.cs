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
    public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("users");
            builder.Property(x => x.Id).HasColumnName("id");
            builder.Property(x => x.UserName).HasColumnName("user_name").HasMaxLength(256);
            builder.Property(x => x.NormalizedUserName).HasColumnName("normalized_user_name").HasMaxLength(256);
            builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(256);
            builder.Property(x => x.NormalizedEmail).HasColumnName("normalized_email").HasMaxLength(256);
            builder.Property(x => x.EmailConfirmed).HasColumnName("email_confirmed");
            builder.Property(x => x.PasswordHash).HasColumnName("password_hash");
            builder.Property(x => x.SecurityStamp).HasColumnName("security_stamp");
            builder.Property(x => x.ConcurrencyStamp).HasColumnName("concurrency_stamp");
            builder.Property(x => x.PhoneNumber).HasColumnName("phone_number");
            builder.Property(x => x.PhoneNumberConfirmed).HasColumnName("phone_number_confirmed");
            builder.Property(x => x.TwoFactorEnabled).HasColumnName("two_factor_enabled");
            builder.Property(x => x.LockoutEnd).HasColumnName("lockout_end");
            builder.Property(x => x.LockoutEnabled).HasColumnName("lockout_enabled");
            builder.Property(x => x.AccessFailedCount).HasColumnName("access_failed_count");

            builder.Property(x => x.Note).HasColumnName("note").HasColumnType("text");
            builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
            builder.Property(x => x.CreatedAt).HasColumnName("created_at")
                .HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
            builder.Property(x => x.CreatedById).HasColumnName("created_by_id");
            builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            builder.Property(x => x.UpdatedById).HasColumnName("updated_by_id");

            builder.HasIndex(x => x.NormalizedUserName).IsUnique().HasDatabaseName("ux_users_normalized_user_name");
            builder.HasIndex(x => x.NormalizedEmail).HasDatabaseName("ix_users_normalized_email");
        }
    }
}
