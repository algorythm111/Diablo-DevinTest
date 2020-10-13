using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Analytics
{
    public class ManagementCarveOut : BaseEntity
    {
        public CarveOutBasis CarveOutBasis { get; set; }
        public DateTime CreateDate { get; set; }
        public decimal TotalAllocated { get; set; }
        public string CarveOutName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime IssueDate { get; set; }
        public decimal Amount { get; set; }
        public IList<ManagementCarveOutDetail> Details { get; set; } = new List<ManagementCarveOutDetail>();
        public PayoutBasis PayoutBasis { get; set; }
    }
}
