using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class Scholarship : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Eligibility { get; set; }
        public string? Coverage { get; set; }
        public string? Note { get; set; }

        public ICollection<BranchScholarship> BranchScholarships { get; set; } = new List<BranchScholarship>();
    }
}
