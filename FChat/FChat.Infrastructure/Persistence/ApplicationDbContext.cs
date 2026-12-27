using FChat.Domain.Common;
using FChat.Domain.Entities;
using FChat.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Infrastructure.Persistence
{
    public sealed class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<AdmissionType> AdmissionTypes => Set<AdmissionType>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<BranchAdmissionType> BranchAdmissionTypes => Set<BranchAdmissionType>();
        public DbSet<BranchScholarship> BranchScholarships => Set<BranchScholarship>();
        public DbSet<Career> Careers => Set<Career>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
        public DbSet<HollandResult> HollandResults => Set<HollandResult>();
        public DbSet<Major> Majors => Set<Major>();
        public DbSet<MajorBranchMapping> MajorBranchMappings => Set<MajorBranchMapping>();
        public DbSet<MajorCareer> MajorCareers => Set<MajorCareer>();
        public DbSet<Scholarship> Scholarships => Set<Scholarship>();
        public DbSet<SchoolYear> SchoolYears => Set<SchoolYear>();
        public DbSet<StudentAdmission> StudentAdmissions => Set<StudentAdmission>();
        public DbSet<StudentPreferredSubject> StudentPreferredSubjects => Set<StudentPreferredSubject>();
        public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<KnowledgeChunk> KnowledgeChunks => Set<KnowledgeChunk>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Ignore<BaseEntity>();

            modelBuilder.HasPostgresExtension("vector");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditTimestamps();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            ApplyAuditTimestamps();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ApplyAuditTimestamps()
        {
            var utcNow = DateTimeOffset.UtcNow;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is not IAuditableEntity auditable)
                    continue;

                if (entry.State == EntityState.Added)
                {
                    if (auditable.CreatedAt == default)
                        auditable.CreatedAt = utcNow;

                    auditable.UpdatedAt = null;
                }
                else if (entry.State == EntityState.Modified)
                {
                    auditable.UpdatedAt = utcNow;
                    entry.Property(nameof(IAuditableEntity.CreatedAt)).IsModified = false;
                    entry.Property(nameof(IAuditableEntity.CreatedById)).IsModified = false;
                }
            }
        }
    }
}