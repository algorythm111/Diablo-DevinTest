using EM.BusinessLogic.Awards.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Transactions.Queries
{
    public class TransactionQuery
    {
        public int Id { get; set; }
        public string AwardTypeString { get; set; }
        public string TransactionTypeString { get; set; }
        public string GrantNumber { get; set; }
        public DateTime? GrantDate { get; set; }
        public DateTime? EventDate { get; set; }
        public decimal? EventShares { get; set; }
        public string ExerciseStatusString { get; set; }
        public decimal? GrantPrice { get; set; }
        public decimal? SharesGranted { get; set; }
        public decimal? SequenceNumber { get; set; }
    }
}
