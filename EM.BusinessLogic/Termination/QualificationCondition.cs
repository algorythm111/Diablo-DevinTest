using System;
using System.Collections.Generic;
using EM.BusinessLogic.Common.Enums;

namespace EM.BusinessLogic.Termination
{
    public class QualificationCondition
    {
        public /*LogicalOperator*/ string Logic { get; set; } // TODO convert to Enum
        public CriteriaMetadata Criteria { get; set; }
        public /*ComparisonOperator*/ string Operator { get; set; } // TODO convert to Enum
        public DateTime? DateAValue { get; set; }
        public DateTime? DateBValue { get; set; }
        public decimal? NumberValue { get; set; }
        public CommonDateType? NumberValueUnit { get; set; }
        public string TextValue { get; set; }
        public long? EquityHolderAttributeId { get; set; }
        public long? GrantAttributeId { get; set; }
        public List<CriteriaMetadata> FuncArguments { get; set; }
    }
}
