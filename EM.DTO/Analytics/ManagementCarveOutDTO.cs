using System;
using System.Collections.Generic;

namespace EM.DTO.Analytics
{
    public class ManagementCarveOutDTO
    {
        public string CarveOutName { get; set; }
        public string CarveOutBasis { get; set; }
        public decimal TotalAllocated { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }

        public DateTime IssueDate { get; set; }
        public string PayoutBasis { get; set; }
        public decimal Amount { get; set; }
        public IList<EquityDetailDTO> EquityDetails { get; set; } = new List<EquityDetailDTO>();
    }
}
