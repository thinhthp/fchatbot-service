using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class StudentPreferredSubject
    {
        public Guid StudentId { get; set; }
        public Guid SubjectId { get; set; }

        public StudentProfile Student { get; set; } = null!;
        public Subject Subject { get; set; } = null!;
    }
}
