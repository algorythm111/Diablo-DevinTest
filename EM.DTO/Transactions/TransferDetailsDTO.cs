using EM.DTO.Awards;
using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Transactions
{
    public class TransferDetailsDTO
    {
        public decimal TransferId { get; set; }
        public string TransferFromName { get; set; }
        public string TransferFromParticipantId { get; set; }
        public string TransferFromGrantNumber { get; set; }
        public decimal? TransferFromShares { get; set; }
        public decimal? TransferFromDividends { get; set; }
        public string TransferToName { get; set; }
        public string TransferToParticipantId { get; set; }
        public string TransferToGrantNumber { get; set; }
        public decimal? TransferToShares { get; set; }
        public decimal? TransferToDividends { get; set; }
        public TransferDataDTO TransferData { get; set; }
        public decimal TransactionId { get; set; }
        public BaseAwardDTO ParentGrant { get; set; }
        public List<ChildTransferDetailsDTO> ChildGrants { get; set; }
    }
}
