using System.Collections.Generic;

namespace EM.BusinessLogic.Transactions
{
    public class PerformanceAwardTempData
    {
        public PerformanceAwardTempData()
        {
            GrantTempOptionNums = new List<GrantTempOptionNum>();
            GrantTempPerformanceOptions = new List<GrantTempPerformanceOption>();
        }

        public List<GrantTempOptionNum> GrantTempOptionNums { get; set; }
        public List<GrantTempPerformanceOption> GrantTempPerformanceOptions { get; set; }
    }
}