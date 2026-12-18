using FChat.Domain.Common;
using FChat.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class StudentProfile : BaseEntity
    {
        public Guid? UserId { get; set; }
        public string FullName { get; set; } = null!;
        public decimal? HighSchoolGpa { get; set; }
        public string? Note { get; set; }
        public string? Description { get; set; }
        public string? HollandType { get; set; }
        public string? ImageUrl { get; set; }

        public ApplicationUser? User { get; set; }
        public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
        public ICollection<HollandResult> HollandResults { get; set; } = new List<HollandResult>();
        public ICollection<StudentAdmission> StudentAdmissions { get; set; } = new List<StudentAdmission>();
        public ICollection<StudentPreferredSubject> PreferredSubjects { get; set; } = new List<StudentPreferredSubject>();
    }
}
