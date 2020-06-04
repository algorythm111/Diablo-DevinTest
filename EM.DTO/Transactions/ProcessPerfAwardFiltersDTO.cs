using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessPerfAwardFiltersDTO : BaseProcessPerfAwardFiltersDTO
    {
        public List<string> GrantTypes { get; set; } // enum

        public ProcessPerfAwardFiltersDTO()
        {
            GrantTypes = new List<string>();
        }
    }
}
