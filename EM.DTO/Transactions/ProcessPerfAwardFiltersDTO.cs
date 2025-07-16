using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessPerfAwardFiltersDTO : BaseProcessPerfAwardFiltersDTO
    {
        public List<string> GrantTypes { get; set; } // enum
        public List<CustomAttributeFilterDTO> ParticipantAttributeFilters { get; set; }
        public List<CustomAttributeFilterDTO> GrantAttributeFilters { get; set; }

        public ProcessPerfAwardFiltersDTO()
        {
            GrantTypes = new List<string>();
        }
    }
}
