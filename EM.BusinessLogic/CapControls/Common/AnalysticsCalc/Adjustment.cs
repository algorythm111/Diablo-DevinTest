using System;
using Newtonsoft.Json;
using EM.BusinessLogic.CapControls.Enum;

namespace EM.BusinessLogic.CapControls.Common

{
    [Serializable]
    public class Adjustment
    {
        [JsonIgnore]
        public int? AdjustmentID { get; set; }
        [JsonIgnore]
        public Guid InternalID { get; set; }
        [JsonIgnore]
        public bool MarkForDelete { get; set; }
        public string Description { get; set; }
        public decimal AdjustmentAmount { get; set; }
        [JsonIgnore]
        public AdjustmentTypes AdjustmentType { get; set; } //AdjustmentTypes enum
        public Adjustment()
        {
            MarkForDelete = false;
        }
        public Adjustment(int? curAdjustmentID, string curDescription, decimal curAdjustment, AdjustmentTypes curAdjType)
        {
            MarkForDelete = false;
            AdjustmentID = curAdjustmentID;
            InternalID = Guid.NewGuid();
            Description = curDescription;
            AdjustmentAmount = curAdjustment;
            AdjustmentType = curAdjType;
        }
    }
}
