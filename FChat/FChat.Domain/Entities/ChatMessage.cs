using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class ChatMessage : BaseEntity
    {
        public Guid SessionId { get; set; }
        public string Sender { get; set; } = null!;
        public string MessageText { get; set; } = null!;
        public bool IsFlagged { get; set; }
        public string? Note { get; set; }

        public ChatSession Session { get; set; } = null!;
    }
}
