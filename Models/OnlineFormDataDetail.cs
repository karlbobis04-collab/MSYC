using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class OnlineFormDataDetail
    {
        public int Id { get; set; }
        public int OnlineFormDataId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
