using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
#nullable disable

namespace MYSC.Models
{
    public class SubmitOnlineForm
    {
        public int OnlineFormId { get; set; }

        public IList<OnlineItem> Items { get; set; }

       
    }
}
