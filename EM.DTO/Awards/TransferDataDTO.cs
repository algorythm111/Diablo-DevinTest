using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EM.DTO.Awards
{
    public class TransferDataDTO
    {
        public decimal? TransferId { get; set; }
        public decimal? ParentOptionId { get; set; }
        public decimal? ParentAwardId { get; set; }
        public decimal SharesTransferred { get; set; }
        public decimal DividendsTransferred { get; set; }
        public DateTime TransferDate { get; set; }
        public string TransferReason { get; set; }
        public bool TransferType { get; set; }
        public CancellationDTO Cancellation { get; set; }
        public List<VestingScheduleDTO> VestingSchedules { get; set; }
        public List<CancellationSegmentDTO> DeuCancellationSegments { get; set; }
        public decimal TransactionId { get; set; }
        public decimal TotalSharesTransferred { get; set; }
        public decimal TotalDividendsTransferred { get; set; }
        public byte[] referenceId { get; set; }
        public decimal? CancellationTranNumber { get; set; }
        public decimal? ParentId { get; set; }
        public decimal? ChildId { get; set; }
    }
}
