using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class OnlineFormElement
    {
        public int Id { get; set; }
        public int OnlineFormSectionId { get; set; }
        public string Type { get; set; }
        public string Label { get; set; }
        public string Note { get; set; }
        public int Required { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
