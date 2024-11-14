using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Awards
{
    public class ProcessedEventDTO
    {
        public int Id { get; set; }
        public int AwardId { get; set; }
        public int EquityholderId { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityholderCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string Name { get; set; }
        public DateTime? AwardDate { get; set; }
        public string AwardNumber { get; set; }
        public string AwardType { get; set; }        
        public int EventTargetShares { get; set; }
        public int FinalPerformanceFactor { get; set; }
        public int CancelledShares { get; set; }
        public int IncrementalShares { get; set; }
        public int TotalShares { get; set; }
        public bool DeleteFlag { get; set; }        
    }
}
