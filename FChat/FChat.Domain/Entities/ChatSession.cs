using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class ChatSession : BaseEntity
    {
        public Guid StudentId { get; set; }
        public DateTimeOffset SessionStart { get; set; }
        public DateTimeOffset? SessionEnd { get; set; }
        public string? Status { get; set; }
        public string? RecommendedMajors { get; set; }
        public bool IsFlagged { get; set; }
        public string? Note { get; set; }

        public StudentProfile Student { get; set; } = null!;
        public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }
}
