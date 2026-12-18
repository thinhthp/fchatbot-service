using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class AdmissionType : BaseEntity
    {
        public string TypeName { get; set; } = null!;
        public string? Description { get; set; }
        public string? Note { get; set; }

        public ICollection<BranchAdmissionType> BranchAdmissionTypes { get; set; } = new List<BranchAdmissionType>();
        public ICollection<StudentAdmission> StudentAdmissions { get; set; } = new List<StudentAdmission>();
    }
}
