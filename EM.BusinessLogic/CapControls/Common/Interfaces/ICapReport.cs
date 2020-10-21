using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EM.BusinessLogic.CapControls.Interfaces
{
    public interface ICapReport
    {
        ICapReportParams reportParams { get; set; }
        Object reportData { get; set; }
        void RefreshData();
    }
}

