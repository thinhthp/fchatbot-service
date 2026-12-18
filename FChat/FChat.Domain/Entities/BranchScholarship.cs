using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class BranchScholarship
    {
        public Guid BranchId { get; set; }
        public Guid ScholarshipId { get; set; }
        public Guid SchoolYearId { get; set; }

        public Branch Branch { get; set; } = null!;
        public Scholarship Scholarship { get; set; } = null!;
        public SchoolYear SchoolYear { get; set; } = null!;
    }
}
