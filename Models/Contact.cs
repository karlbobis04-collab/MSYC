using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public partial class Contact
    {
        public int ContactId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ToEmail { get; set; }
        
        public string Message { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Subject { get; set; }
        public string Phone { get; set; }
    }
}
