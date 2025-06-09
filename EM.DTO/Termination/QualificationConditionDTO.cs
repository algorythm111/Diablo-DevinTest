using System;
using System.Collections.Generic;

namespace EM.DTO.Termination
{
    public class QualificationConditionDTO
    {
        public string Logic { get; set; } // enum
        public CriteriaMetadataDTO Criteria { get; set; }
        public string Operator { get; set; } // enum
        public DateTime? DateAValue { get; set; }
        public DateTime? DateBValue { get; set; }
        public decimal? NumberValue { get; set; }
        public string NumberValueUnit { get; set; } // enum
        public string TextValue { get; set; }
        public long? EquityHolderAttributeId { get; set; }
        public long? GrantAttributeId { get; set; }
        public List<CriteriaMetadataDTO> FuncArguments { get; set; }
    }
}
