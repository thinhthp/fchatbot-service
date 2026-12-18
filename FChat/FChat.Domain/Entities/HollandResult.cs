using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class HollandResult : BaseEntity
    {
        public Guid StudentId { get; set; }
        public string Result { get; set; } = null!;
        public DateTimeOffset TestDate { get; set; }
        public string? Note { get; set; }

        public StudentProfile Student { get; set; } = null!;
    }
}
