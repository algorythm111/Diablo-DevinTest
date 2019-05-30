using System;
using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessInterimPerformanceAwardDTO : ProcessOverrideDTO
    {
        public ProcessInterimPerformanceAwardDTO()
        {
            Awards = new List<InterimPerformanceAwardDTO>();
            AwardsOutsideRange = new List<InterimPerformanceAwardDTO>();
        }
        public List<InterimPerformanceAwardDTO> Awards { get; set; }
        public List<InterimPerformanceAwardDTO> AwardsOutsideRange { get; set; }

        public bool AwardsOutsideRangeFlag { get; set; }
    }
}