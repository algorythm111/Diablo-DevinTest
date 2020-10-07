using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.Analytics
{
    public class ManagementCarveOut : BaseEntity
    {
        public CarveOutBasis CarveOutBasis { get; set; }
        public DateTime CreateDate { get; set; }
        public decimal TotalAllocated { get; set; }
        public string CarveOutName { get; set; }
        public string CreatedBy { get; set; }
    }
}
