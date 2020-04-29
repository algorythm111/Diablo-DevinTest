using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Plans;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_TAX_PMNT_METHOD")]
    public partial class EMS_RS_TAX_PMNT_METHOD
    {
        public EMS_RS_TAX_PMNT_METHOD()
        {
            EMS_TAX_PAYMENT_METHOD_TYPE = new HashSet<EMS_TAX_PAYMENT_METHOD_TYPE>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(5)]
        public string RESTRICTEDSTOCKTYPECODE { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string TRANSACTIONTYPECODE { get; set; }

        [StringLength(10)]
        public string DEFAULTPAYMENTMETHOD { get; set; }

        [StringLength(10)]
        public string BACKUPPAYMENTMETHOD { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string ALLOWPARTELECTION { get; set; }

        public decimal? ELECTIONPERIODOPENDAYS { get; set; }

        public decimal? ELECTIONPERIODCLOSEDAYS { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(1)]
        public string PIUVESTINGTYPE { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual EMS_TRANSACTION_TYPE EMS_TRANSACTION_TYPE { get; set; }

        public virtual ICollection<EMS_TAX_PAYMENT_METHOD_TYPE> EMS_TAX_PAYMENT_METHOD_TYPE { get; set; }
    }
}
