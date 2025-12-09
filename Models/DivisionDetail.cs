using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class DivisionDetail
    {
        public int Id { get; set; }
        public string Photo { get; set; }
        public string Title { get; set; }
        public string HyperLink { get; set; }
        public int DivisionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
