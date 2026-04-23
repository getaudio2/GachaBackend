using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GachaBackend.Domain.Entities
{
    public class PullResult
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid CharacterId { get; set; }
        public Guid BannerId { get; set; }
        public DateTime PulledAt { get; set; }

        public User User { get; set; } = null!;
        public Character Character { get; set; } = null!;
        public Banner Banner { get; set; } = null!;
    }
}
