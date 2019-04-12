using System;
using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessInterimPerformanceAwardDTO
    {
        public ProcessInterimPerformanceAwardDTO()
        {
            Awards = new List<InterimPerformanceAwardDTO>();
            AwardsOutsideRange = new List<InterimPerformanceAwardDTO>();
        }
        public List<InterimPerformanceAwardDTO> Awards { get; set; }
        public List<InterimPerformanceAwardDTO> AwardsOutsideRange { get; set; }

        public bool AwardsOutsideRangeFlag { get; set; }

        public DateTime? OverrideEventDate { get; set; }
        public decimal? OverrideTaxCompensationFmv { get; set; }
        public decimal? OverrideWhtcFmv { get; set; }
    }
}