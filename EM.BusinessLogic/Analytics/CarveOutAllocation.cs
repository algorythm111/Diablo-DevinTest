using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Analytics
{
    public class CarveOutAllocation
    {
        public decimal AllocationId { get; set; }
        public decimal CompanyId { get; set; }
        public decimal CarveOutId { get; set; }
        public string CarveOutName { get; set; }
        public decimal Allocation { get; set; }
        public string AllocationName { get; set; }
        public decimal EquityHolderId { get; set; }
        public string EquityHolderCode { get; set; }
        public string EquityHolderName { get; set; }
        public string RelationShip { get; set; }
        public decimal PercentAllocated { get; set; }
        public DateTime AllocationDate { get; set; }
        public string Comment { get; set; }
        public decimal CreatedByUserId { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime CreateDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public string LastModUser { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
