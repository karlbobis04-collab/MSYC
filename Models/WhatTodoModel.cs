using System.Collections.Generic;
#nullable disable
namespace MYSC.Models
{
    
    public partial class WhatTodoModel
    {      
        public string WhatTodoLogo { get; set; }
        public string WhatTodoText { get; set; }
        public List<WhatToDoDetail> Sliders { get; set; }
    }
}
