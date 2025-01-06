using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("EMS_DIVIDEND")]
    public partial class EMS_DIVIDEND
    {
        public EMS_DIVIDEND()
        {
            EMS_DIVIDEND_TRANSACT = new HashSet<EMS_DIVIDEND_TRANSACT>();
        }

        [Key]
        public decimal DIVIDENDID { get; set; }

        public decimal SECURITYID { get; set; }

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

        [StringLength(25)]
        public string DIVIDENDIDENTIFIER { get; set; }

        [StringLength(5)]
        public string DIVIDENDROUNDINGRULE { get; set; }

        public decimal? STOCKOPTIONPLANID { get; set; }

        [StringLength(5)]
        public string RESTRICTEDSTOCKTYPECODE { get; set; }

        [Required]
        [StringLength(1)]
        public string AWARDORSECURITY { get; set; }

        public decimal? TAXABLECOMPFMV { get; set; }

        [StringLength(1)]
        public string ISINPREVIEW { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<EMS_DIVIDEND_TRANSACT> EMS_DIVIDEND_TRANSACT { get; set; }
    }
}
