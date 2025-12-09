using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class OnlineFormData
    {
        public int Id { get; set; }
        public int OnlineFormId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<OnlineFormDataDetail> onlineFormDataDetails { get; set; }
    }
}
