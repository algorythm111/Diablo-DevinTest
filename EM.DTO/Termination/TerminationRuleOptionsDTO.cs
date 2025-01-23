using System.Collections.Generic;
using EM.DTO.Lookup;

namespace EM.DTO.Termination
{
    public class TerminationRuleOptionsDTO
    {
        public List<LookupValueDTO> Plans { get; set; } = new List<LookupValueDTO>();
        public List<LookupValueDTO> TerminationReasons { get; set; } = new List<LookupValueDTO>();
    }
}
