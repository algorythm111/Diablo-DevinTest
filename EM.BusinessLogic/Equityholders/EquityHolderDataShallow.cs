using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderDataShallow : BaseEntity
    {
        public decimal AnnualSalary { get; set; }
        public DateTime AsOfDate { get; set; }
        public int EquityHolderId { get; set; }
        public EquityHolderRelationship Relationship { get; set; }
        public EquityHolderStatus Status { get; set; }
    }
}
