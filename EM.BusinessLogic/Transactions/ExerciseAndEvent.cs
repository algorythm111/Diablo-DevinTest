using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Transactions
{
    /// <summary>
    /// This class act as an Entity and use to get data for both events and exercises.
    /// </summary>
    public class ExerciseAndEvent
    {
        public int Id { get; set; }
        public decimal? SequenceNumber { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public string GrantNumber { get; set; }
        public DateTime? GrantDate { get; set; }
        public AwardType AwardType { get; set; }
        public string AwardTypeString { get; set; }
        public decimal? GrantPrice { get; set; }
        public decimal? SharesGranted { get; set; }
        public decimal? SharesDistributed { get; set; }
        public string TransactionTypeString { get; set; } // To get the string value from DB 
        public TransactionType TransactionType { get; set; } // Enum conversion for the TransactionTypeString
        public string ExerciseStatusString { get; set; } // To get the string value from DB 
        public ExerciseStatus? ExerciseStatus { get; set; } // Enum conversion for the ExerciseStatuString
        public string ClientSequenceNumber { get; set; }
        public decimal? TransactionReferenceId { get; set; }
        public DateTime? EventDate { get; set; }
        public decimal? EventShares { get; set; }
        public bool IsEvent { get; set; }
        public decimal GrantId { get; set; }
        public bool HasLongSharesLots { get; set; }
        public bool HasCreatedLongSharesLots { get; set; }
        public bool IsPiuPerformance { get; set; }
    }
}
