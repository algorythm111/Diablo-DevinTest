using System;
using Newtonsoft.Json;

namespace EM.DTO.CapControls
{
    public class AdjustmentDTO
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
        public byte AdjustmentType { get; set; } //AdjustmentTypes enum
    }
}
