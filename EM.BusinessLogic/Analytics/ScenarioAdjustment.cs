using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Analytics
{
    public class ScenarioAdjustment
    {
        public decimal AdjustmentId { get; set; }
        public decimal CompanyId { get; set; }
        public string AdjustmentName { get; set; }
        public decimal AdjustmentAmount { get; set; }
    }
}
