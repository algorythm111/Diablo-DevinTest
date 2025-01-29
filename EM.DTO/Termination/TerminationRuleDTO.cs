using System.Collections.Generic;
using EM.DTO.Lookup;

namespace EM.DTO.Termination
{
    public class TerminationRuleDTO
    {
        public long Id { get; set; }

        public string TerminationRuleName { get; set; }

        public List<string> AwardTypes { get; set; }

        public List<LookupValueDTO> Plans { get; set; }

        public List<LookupValueDTO> TerminationReasons { get; set; }
    }
}
