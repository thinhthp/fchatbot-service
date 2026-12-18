using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FChat.Domain.Entities
{
    public sealed class MajorCareer
    {
        public Guid MajorId { get; set; }
        public Guid CareerId { get; set; }

        public Major Major { get; set; } = null!;
        public Career Career { get; set; } = null!;
    }
}
