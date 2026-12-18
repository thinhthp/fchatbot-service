using FChat.Domain.Entities;
using FChat.Domain.Entities.Identity;
using FChat.Domain.Enums;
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
    public sealed class KnowledgeChunkConfiguration : BaseEntityConfiguration<KnowledgeChunk>
    {
        private const int EmbeddingDimensions = 768; // 1536

        public override void Configure(EntityTypeBuilder<KnowledgeChunk> builder)
        {
            base.Configure(builder);

            builder.ToTable("knowledge_chunks", table =>
            {
                table.HasCheckConstraint(
                    "ck_knowledge_chunks_chunk_index_nonnegative",
                    "chunk_index >= 0");

                table.HasCheckConstraint(
                    "ck_knowledge_chunks_scope_owner",
                    $"(access_scope = '{nameof(KnowledgeAccessScope.Global)}' AND owner_user_id IS NULL) OR " +
                    $"(access_scope = '{nameof(KnowledgeAccessScope.UserPrivate)}' AND owner_user_id IS NOT NULL)");

                table.HasCheckConstraint(
                    "ck_knowledge_chunks_access_scope_valid",
                    $"access_scope IN ('{nameof(KnowledgeAccessScope.Global)}', '{nameof(KnowledgeAccessScope.UserPrivate)}')");
            });

            builder.Property(x => x.SourceEntityType)
                .HasColumnName("source_entity_type")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.SourceEntityId)
                .HasColumnName("source_entity_id")
                .IsRequired();

            builder.Property(x => x.ChunkIndex)
                .HasColumnName("chunk_index")
                .IsRequired();

            builder.Property(x => x.Content)
                .HasColumnName("content")
                .HasColumnType("text")
                .IsRequired();

            builder.Property(x => x.Embedding)
                .HasColumnName("embedding")
                .HasColumnType($"vector({EmbeddingDimensions})")
                .IsRequired();

            builder.Property(x => x.EmbeddingModel)
                .HasColumnName("embedding_model")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.ContentHash)
                .HasColumnName("content_hash")
                .HasMaxLength(64);

            builder.Property(x => x.AccessScope)
                .HasColumnName("access_scope")
                .HasMaxLength(32)
                .HasDefaultValue(nameof(KnowledgeAccessScope.Global))
                .IsRequired();

            builder.Property(x => x.OwnerUserId)
                .HasColumnName("owner_user_id");

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.OwnerUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.SourceEntityType, x.SourceEntityId, x.ChunkIndex })
                .IsUnique()
                .HasDatabaseName("ux_knowledge_chunks_source_chunk");

            builder.HasIndex(x => new { x.AccessScope, x.OwnerUserId })
                .HasDatabaseName("ix_knowledge_chunks_access_owner");

            // Cosine-distance index
            builder.HasIndex(x => x.Embedding)
                .HasMethod("hnsw")
                .HasOperators("vector_cosine_ops")
                .HasStorageParameter("m", 16)
                .HasStorageParameter("ef_construction", 64)
                .HasDatabaseName("ix_knowledge_chunks_embedding_hnsw");
        }
    }
}
