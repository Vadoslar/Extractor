using System;
using System.Collections.Generic;
using System.Text;

namespace ExtractorMaui.Services
{
    public class TimerControlService
    {
        public GlobalTimer TimerVbs { get; set; }
        public GlobalTimer TimerMove { get; set; }
        public GlobalTimer TimerEmails { get; set; }
        public GlobalTimer TimerCheck { get; set; }
        public GlobalTimer TimerDelete { get; set; }
        public GlobalTimer TimerSmartsheet { get; set; }
    }
}
