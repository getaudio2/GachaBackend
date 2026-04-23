using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GachaBackend.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public int Gems { get; set; }
        public int PityCounter { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<PullResult> PullHistory { get; set; } = new List<PullResult>();
    }
}
