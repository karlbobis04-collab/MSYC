using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class OnlineFile
    {
        
        public string Cell { get; set; }
        public IList<IFormFile> Value { get; set; }
    }
}
