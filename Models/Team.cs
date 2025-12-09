using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Photo { get; set; }
        public string FacebookUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string LinkedinUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
