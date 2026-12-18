using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class Major : BaseEntity
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? RequiredSubjects { get; set; }
        public decimal? MinGpa { get; set; }
        public string? HollandType { get; set; }
        public int? AdmissionQuantity { get; set; }
        public string? Note { get; set; }

        public ICollection<Career> Careers { get; set; } = new List<Career>();
        public ICollection<MajorBranchMapping> MajorBranchMappings { get; set; } = new List<MajorBranchMapping>();
        public ICollection<MajorCareer> MajorCareers { get; set; } = new List<MajorCareer>();
    }
}
