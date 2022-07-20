using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP
{
    public class PayrollElectionHistoricInfo
    {
        public int DecreaseCount { get; set; }
        public int IncreaseCount { get; set; }
        public Amount LatestAmount { get; set; }
        public int TotalChangeCount { get; set; }


        public PayrollElectionHistoricInfo()
        {
            DecreaseCount = 0;
            IncreaseCount = 0;
            LatestAmount = new Amount();
            TotalChangeCount = 0;
        }
    }
}
