using System;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Transactions
{
    public class PiuRepurchaseEvent : BaseEntity
    {
        public int EquityholderId { get; set; }
        public int AwardId { get; set; }
        public DateTime? RepurchaseDate { get; set; }
        public TransactionType TransactionType { get; set; }
        public DateTime? ProcessedEventDate => RepurchaseDate;
        public DateTime? ScheduledDate { get; set; }
        public decimal SharesRepurchased { get; set; }
        public decimal EventShares => SharesRepurchased;
        public decimal RepurchasePrice { get; set; }
        public decimal? RepurchaseDateFmv { get; set; }
        public decimal? FMVonEventDate => RepurchaseDateFmv;
        public decimal  RepurchaseCost { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public IRestrictedAward RestrictedAward { get; set; }

        public PiuRepurchaseEvent()
        {
            EquityHolder = new EquityHolder();
            RestrictedAward = new PIU();
        }
    }
}