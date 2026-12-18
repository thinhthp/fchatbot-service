using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Common
{
    public interface IAuditableEntity
    {
        DateTimeOffset CreatedAt { get; set; }
        Guid? CreatedById { get; set; }
        DateTimeOffset? UpdatedAt { get; set; }
        Guid? UpdatedById { get; set; }
    }
}
