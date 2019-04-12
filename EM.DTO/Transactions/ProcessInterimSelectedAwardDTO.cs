using System;
using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessInterimSelectedAwardDTO
    {
        public ProcessInterimSelectedAwardDTO()
        {
            Awards = new List<ProcessSelectedRsAwardDTO>();
        }

        public ProcessEventsFiltersDTO EventsFilters { get; set; }
        public List<ProcessSelectedRsAwardDTO> Awards { get; set; }

        public DateTime? OverrideEventDate { get; set; }
        public decimal? OverrideTaxCompensationFmv { get; set; }
        public decimal? OverrideWhtcFmv { get; set; }

    }
}