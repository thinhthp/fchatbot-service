using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class SchoolYear : BaseEntity
    {
        public string YearLabel { get; set; } = null!;
        public string? Note { get; set; }

        public ICollection<BranchAdmissionType> BranchAdmissionTypes { get; set; } = new List<BranchAdmissionType>();
        public ICollection<BranchScholarship> BranchScholarships { get; set; } = new List<BranchScholarship>();
    }
}
