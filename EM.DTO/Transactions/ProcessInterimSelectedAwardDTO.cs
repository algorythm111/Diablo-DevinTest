using System;
using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessInterimSelectedAwardDTO : ProcessOverrideDTO
    {
        public ProcessInterimSelectedAwardDTO()
        {
            Awards = new List<ProcessSelectedRsAwardDTO>();
        }

        public ProcessEventsFiltersDTO EventsFilters { get; set; }
        public List<ProcessSelectedRsAwardDTO> Awards { get; set; }
    }
}