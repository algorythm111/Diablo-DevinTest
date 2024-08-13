using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.EquityHolderAttribute
{
    public class EquityHolderAttributeUpdateTrackedEntity
    {
        
        public List<long> AttributeId { get; set; }
        public List<string> Value { get; set; }
        public List<DateTime?> AsOfDate { get; set; }
        public EquityHolderAttributeUpdateTrackedEntity()
        {
            AsOfDate = new List<DateTime?>();
            AttributeId = new List<long>();
            Value = new List<string>();
        }

    }
}
