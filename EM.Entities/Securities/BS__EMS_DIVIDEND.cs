using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_DIVIDEND")]
    public partial class BS__EMS_DIVIDEND
    {
        [Key]
        [Column(Order = 0)]
        public decimal SECURITYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime DIVIDENDDATE { get; set; }

        [StringLength(1)]
        public string DIVIDENDPERIOD { get; set; }

        public decimal? TOTALDIVIDENDAMOUNT { get; set; }

        public decimal? TAXDIVIDENDAMOUNT { get; set; }

        public decimal? PROFITDIVIDENDAMOUNT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? DIVIDENDRATE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? DIVIDENDISSUEDATE { get; set; }

        public DateTime? DECLARATIONDATE { get; set; }

        [StringLength(1)]
        public string DIVIDENDTYPE { get; set; }

        public decimal? CASHPERSHARE { get; set; }

        public decimal? STOCKPERSHARE { get; set; }

        public decimal? MARKETPRICE { get; set; }

        public decimal? FISCALPERIODID { get; set; }

        [Key]
        [Column(Order = 2)]
        public string ACCOUNTINGSTANDARD { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
