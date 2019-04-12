using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Taxes;

namespace EM.Entities.Awards
{
    [Table("EMS_TRANSACTION_TYPE")]
    public partial class EMS_TRANSACTION_TYPE
    {
        public EMS_TRANSACTION_TYPE()
        {
            EMS_AWARDTYPE_TRNXTYPE = new HashSet<EMS_AWARDTYPE_TRNXTYPE>();
            EMS_RS_AWARD_TX_PMNT_METHOD = new HashSet<EMS_RS_AWARD_TX_PMNT_METHOD>();
            EMS_RS_TAX_PMNT_METHOD = new HashSet<EMS_RS_TAX_PMNT_METHOD>();
            EMS_TAX_ITEM_TRANSACTIONS = new HashSet<EMS_TAX_ITEM_TRANSACTIONS>();
            EMS_TRANSACTION_TAX_LIST = new HashSet<EMS_TRANSACTION_TAX_LIST>();
        }

        [Key]
        [StringLength(50)]
        public string TRANSACTIONTYPECODE { get; set; }

        [Required]
        [StringLength(500)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(4)]
        public string TAXABLEEVENTCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string MODIFYYTDTOTALCOMP { get; set; }

        public virtual ICollection<EMS_AWARDTYPE_TRNXTYPE> EMS_AWARDTYPE_TRNXTYPE { get; set; }

        public virtual ICollection<EMS_RS_AWARD_TX_PMNT_METHOD> EMS_RS_AWARD_TX_PMNT_METHOD { get; set; }

        public virtual ICollection<EMS_RS_TAX_PMNT_METHOD> EMS_RS_TAX_PMNT_METHOD { get; set; }

        public virtual ICollection<EMS_TAX_ITEM_TRANSACTIONS> EMS_TAX_ITEM_TRANSACTIONS { get; set; }

        public virtual ICollection<EMS_TRANSACTION_TAX_LIST> EMS_TRANSACTION_TAX_LIST { get; set; }
    }
}
