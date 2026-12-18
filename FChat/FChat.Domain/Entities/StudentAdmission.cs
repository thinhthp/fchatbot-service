using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class StudentAdmission
    {
        public Guid StudentId { get; set; }
        public Guid AdmissionTypeId { get; set; }

        public StudentProfile Student { get; set; } = null!;
        public AdmissionType AdmissionType { get; set; } = null!;
    }
}
