using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{

    [Table("EMS_RS_AWARD_TX_PMNT_METHOD")]
    public partial class EMS_RS_AWARD_TX_PMNT_METHOD
    {
        [Key]
        [Column(Order = 0)]
        public decimal RSAWARDID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string TRANSACTIONTYPECODE { get; set; }

        [StringLength(10)]
        public string TAXPAYMENTMETHOD { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(2)]
        public string SHAREELECTION { get; set; }

        public DateTime? MANUALLYOVERRIDDEN { get; set; }

        public DateTime? SEENBYPARTICIPANT { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }

        public virtual EMS_TRANSACTION_TYPE EMS_TRANSACTION_TYPE { get; set; }
    }
}
