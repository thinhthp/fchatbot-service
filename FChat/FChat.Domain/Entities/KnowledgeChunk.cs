using FChat.Domain.Common;
using FChat.Domain.Enums;
using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class KnowledgeChunk : BaseEntity
    {
        public string SourceEntityType { get; set; } = null!;
        public Guid SourceEntityId { get; set; }
        public int ChunkIndex { get; set; }
        public string Content { get; set; } = null!;
        public Vector Embedding { get; set; } = null!;
        public string EmbeddingModel { get; set; } = null!;
        public string? ContentHash { get; set; }

        // private info
        public string AccessScope { get; set; } = nameof(KnowledgeAccessScope.Global);
        public Guid? OwnerUserId { get; set; }
    }
}
