using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class MajorBranchMapping
    {
        public Guid BranchId { get; set; }
        public Guid MajorId { get; set; }

        public Branch Branch { get; set; } = null!;
        public Major Major { get; set; } = null!;
    }
}
