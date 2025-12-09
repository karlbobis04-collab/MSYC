using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class OnlineFormDataView
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<OnlineFormSection> onlineFormSections { get; set; }
        public List<OnlineFormData> onlineFormDatas { get; set; }
    }
}
