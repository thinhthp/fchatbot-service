using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Common
{
    public abstract class BaseEntity : IAuditableEntity
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
        public Guid? CreatedById { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public Guid? UpdatedById { get; set; }
    }
}
