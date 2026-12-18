using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class Branch : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? Note { get; set; }

        public ICollection<BranchAdmissionType> BranchAdmissionTypes { get; set; } = new List<BranchAdmissionType>();
        public ICollection<BranchScholarship> BranchScholarships { get; set; } = new List<BranchScholarship>();
        public ICollection<MajorBranchMapping> MajorBranchMappings { get; set; } = new List<MajorBranchMapping>();
    }
}
