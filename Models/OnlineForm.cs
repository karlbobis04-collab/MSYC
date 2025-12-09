using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class OnlineForm
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public string Photo { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<OnlineFormSection> Sections { get; set; }
    }
}
