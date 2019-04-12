using System;

namespace EM.DTO.Equityholders
{
    public class EquityHolderDataShallowDTO
    {
        public decimal AnnualSalary { get; set; }
        public DateTime AsOfDate { get; set; }
        public int EquityHolderId { get; set; }
        public string Relationship { get; set; }//enum
        public string Status { get; set; }//enum
    }
}
