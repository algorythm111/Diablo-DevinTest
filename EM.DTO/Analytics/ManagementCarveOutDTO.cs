using System;
using System.Collections.Generic;

namespace EM.DTO.Analytics
{
    public class ManagementCarveOutDTO
    {
        public DateTime CreateDate { get; set; }
        public DateTime IssueDate { get; set; }
        public decimal RateOrAmount { get; set; }
        public decimal TotalAllocated { get; set; }
        public IList<ManagementCarveOutDetailDTO> EquityDetails { get; set; } = new List<ManagementCarveOutDetailDTO>();
        public int Id { get; set; }
        public string CarveOutBasis { get; set; }
        public string CarveOutName { get; set; }
        public string CreatedBy { get; set; }
        public string PayoutBasis { get; set; }
    }
}
