using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPSaleRestriction
    {
        public bool Enabled { get; set; }
        public bool TerminationEnabled { get; set; }
        public int Days { get; set; }
        public int Months { get; set; }
        public int Years { get; set; }
    }
}
