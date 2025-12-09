using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class HomeData
    {
        public List<New> News { get; set; }
        public List<Event> Events { get; set; }
        public List<Vision> Visions { get; set; }
        public List<History> Histories { get; set; }
        public List<Philosophy> Philosophies { get; set; }
        public List<Team> Teams { get; set; }
        public List<Division> Divisions { get; set; }
        public List<Slider> Sliders { get; set; }

        public List<WhatToDoDetail> WhatSliders { get; set; }
        public string AboutLogo { get; set; }
        public string AboutSmallLogo { get; set; }
        public string AboutText { get; set; }
        public string WhatTodoLogo { get; set; }
        public string WhatTodoText { get; set; }
        public string PhilosophiesLogo { get; set; }
        public string PhilosophiesSmallLogo { get; set; }
        public string PhilosophiesText { get; set; }

    }
}
