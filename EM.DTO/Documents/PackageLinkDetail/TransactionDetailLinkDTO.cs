using EM.DTO.Equityholders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.PackageLinkDetail
{
    public class TransactionDetailLinkDTO
    {
        public int Id { get; set; }
        public string AwardType { get; set; }
        public LinkedEquityHolderDetailDTO EquityHolder { get; set; }
        public DateTime? EventDate { get; set; }
        public decimal? EventShares { get; set; }
        public string ExerciseStatus { get; set; } // To get the string value from DB 
        public DateTime? GrantDate { get; set; }
        public string GrantNumber { get; set; }
        public decimal? GrantPrice { get; set; }
        public bool IsEvent { get; set; }
        public decimal? SharesGranted { get; set; }
        public string TransactionType { get; set; } // To get the string value from DB \
    }
}
