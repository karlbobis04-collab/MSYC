using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class OnlineFormSection
    {
        public int Id { get; set; }
        public int OnlineFormId { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<OnlineFormElement> Elements { get; set; }
    }
}
