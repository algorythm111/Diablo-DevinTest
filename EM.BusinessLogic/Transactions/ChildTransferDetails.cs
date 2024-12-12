using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Transactions
{
    public class ChildTransferDetails
    {
        public int Id { get; set; }
        public string AwardNumber { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public int CompanyId { get; set; }
        public List<VestingSchedule> SharesVestingSchedules { get; set; }
        public List<VestingSchedule> DEUVestingSchedules { get; set; }


    }
}
