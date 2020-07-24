using System;
using EM.DTO.Awards;
using EM.DTO.Equityholders;

namespace EM.DTO.Transactions
{
    public class PiuRepurchaseEventDTO
    {
        public int Id { get; set; }
        public int EquityholderId { get; set; }
        public int AwardId { get; set; }
        public DateTime? RepurchaseDate { get; set; }
        public string TransactionType { get; set; } // enum
        public DateTime? ProcessedEventDate { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public decimal SharesRepurchased { get; set; }
        public decimal EventShares { get; set; }
        public decimal RepurchasePrice { get; set; }
        public decimal? RepurchaseDateFmv { get; set; }
        public decimal? FMVonEventDate { get; set; }
        public decimal  RepurchaseCost { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }
        public RestrictedAwardDTO RestrictedAward { get; set; }

        public PiuRepurchaseEventDTO()
        {
            EquityHolder = new EquityHolderDTO();
            RestrictedAward = new RestrictedAwardDTO();
        }
    }
}