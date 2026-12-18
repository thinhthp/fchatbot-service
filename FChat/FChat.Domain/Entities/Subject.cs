using FChat.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class Subject : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Note { get; set; }

        public ICollection<StudentPreferredSubject> StudentPreferredSubjects { get; set; } = new List<StudentPreferredSubject>();
    }
}
