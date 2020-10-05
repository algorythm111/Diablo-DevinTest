using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Analytics
{
    public class ManagementCarveOut : BaseEntity
    {
        public string CarveOutName { get; set; }
        public CarveOutBasis CarveOutBasis { get; set; }
        public decimal TotalAllocated { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }

        public DateTime IssueDate { get; set; }
        public PayoutBasis PayoutBasis { get; set; }
        public decimal Amount { get; set; }
        public IList<EquityDetail> EquityDetails { get; set; } = new List<EquityDetail>();
    }
}
