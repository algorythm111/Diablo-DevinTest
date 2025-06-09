using System.Collections.Generic;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.GrantAttribute;
using EM.DTO.Lookup;

namespace EM.DTO.Termination
{
    public class TerminationRuleOptionsDTO
    {
        public List<LookupValueDTO> Plans { get; set; } = new List<LookupValueDTO>();
        public List<LookupValueDTO> TerminationReasons { get; set; } = new List<LookupValueDTO>();
        public List<LookupValueDTO> Countries { get; set; } = new List<LookupValueDTO>();
        public List<EquityHolderAttributeGetDto> EquityHolderAttributes { get; set; } = new List<EquityHolderAttributeGetDto>();
        public List<GrantAttributeGetDto> GrantAttributes { get; set; } = new List<GrantAttributeGetDto>();
        public List<CriteriaMetadataDTO> CriteriaMetadata { get; set; } = new List<CriteriaMetadataDTO>();
    }
}
