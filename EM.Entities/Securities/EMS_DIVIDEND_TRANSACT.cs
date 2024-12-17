using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;

namespace EM.Entities.Securities
{
    [Table("EMS_DIVIDEND_TRANSACT")]
    public partial class EMS_DIVIDEND_TRANSACT
    {
        public EMS_DIVIDEND_TRANSACT()
        {
            BS__EMS_SECURITY_ISSUE = new HashSet<BS__EMS_SECURITY_ISSUE>();
        }

        [Key]
        public decimal DIVIDENDXACTID { get; set; }

        public decimal SECURITYID { get; set; }

        public DateTime DIVIDENDDATE { get; set; }

        public decimal EQUITYHOLDERID { get; set; }

        public decimal SHARESHELD { get; set; }

        public DateTime ISSUEDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string DIVIDENDTYPE { get; set; }

        public decimal AWARDID { get; set; }

        [Required]
        [StringLength(5)]
        public string AWARDTYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string VESTEDFLAG { get; set; }

        public decimal CASHPERSHARE { get; set; }

        public decimal STOCKPERSHARE { get; set; }

        public decimal MARKETPRICE { get; set; }

        public decimal TOTALSHARESISSUED { get; set; }

        public decimal TOTALCASHPAYMENT { get; set; }

        public decimal TOTALDIVIDENDVALUE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public decimal? DIVIDENDID { get; set; }

        public decimal? VESTED { get; set; }

        public decimal? UNVESTED { get; set; }

        public decimal? VESTEDVALUE { get; set; }

        public decimal? UNVESTEDVALUE { get; set; }

        public decimal? TAXABLECOMP { get; set; }

        public decimal? DIVSEQUENCENUMBER { get; set; }

        [StringLength(1)]
        public string ISINPREVIEW { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual EMS_DIVIDEND EMS_DIVIDEND { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
