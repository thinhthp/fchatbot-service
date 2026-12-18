using FChat.Domain.Common;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities.Identity
{
    public sealed class ApplicationUser : IdentityUser<Guid>, IAuditableEntity
    {
        public string? Note { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
        public Guid? CreatedById { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public Guid? UpdatedById { get; set; }

        public StudentProfile? StudentProfile { get; set; }
    }
}
