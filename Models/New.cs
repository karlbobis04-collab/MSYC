using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class New
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public string PublishDate { get; set; }
        public string Hyperlink { get; set; }
        public string ImageUrl { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? Status { get; set; }
    }
}
