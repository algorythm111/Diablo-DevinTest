using System.Collections.Generic;
using EM.DTO.Lookup;

namespace EM.DTO.Termination
{
    public class TerminationRuleOptionsDTO
    {
        public List<LookupValueDTO> Plans { get; set; } = new List<LookupValueDTO>();
        public List<LookupValueDTO> TerminationReasons { get; set; } = new List<LookupValueDTO>();
        public List<LookupValueDTO> Countries { get; set; } = new List<LookupValueDTO>();
        public List<LookupValueDTO> UserCodes { get; set; } = new List<LookupValueDTO>();
        public List<LookupValueDTO> GrantCodes { get; set; } = new List<LookupValueDTO>();
    }
}
