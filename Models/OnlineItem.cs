using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class OnlineItem
    {
        
        public string Cell { get; set; }
        public string Value { get; set; }
        public IList<IFormFile> Files { get; set; }
    }
}
