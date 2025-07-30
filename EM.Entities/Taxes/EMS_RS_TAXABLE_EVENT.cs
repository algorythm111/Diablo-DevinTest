using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Accounting;
using EM.Entities.Awards;

namespace EM.Entities.Taxes
{
    [Table("EMS_RS_TAXABLE_EVENT")]
    public partial class EMS_RS_TAXABLE_EVENT
    {
        public EMS_RS_TAXABLE_EVENT()
        {
            //CDI_EXPORT_INDICATOR = new HashSet<CDI_EXPORT_INDICATOR>();
        }

        [Key]
        public decimal RSTAXABLEEVENTID { get; set; }

        public decimal? RSAWARDID { get; set; }

        public decimal? RSUDEFERRALID { get; set; }

        public DateTime? EVENTDATE { get; set; }

        [StringLength(15)]
        public string RSTAXEVENTTYPECODE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? SHARESTAXED { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? MARKETPRICEATTAXABLEEVENT { get; set; }

        public decimal? SHARESWITHHELDFORTAXES { get; set; }

        public decimal? SHARESWITHHELDFORTAXESAPPLIED { get; set; }

        [StringLength(2)]
        public string SHAREELECTION { get; set; }

        [StringLength(10)]
        public string TAXPAYMENTMETHOD { get; set; }

        public decimal? TRADEPRICE { get; set; }

        public decimal TAXABLECOMP { get; set; }

        [StringLength(10)]
        public string SHPAYRESCODE { get; set; }

        public decimal? ADDITIONALTAX { get; set; }

        public decimal? SHARESWHFMV { get; set; }

        public decimal? SHARESSOLD { get; set; }

        public DateTime? EVENTSCHEDULEDDATE { get; set; }

        [StringLength(30)]
        public string RSCLIENTRELEASEID { get; set; }

        [StringLength(1)]
        public string RECALCWHTC { get; set; }

        public decimal? DESHARESTAXED { get; set; }

        public DateTime? SYSENTRYDATE { get; set; }

        public decimal? BROKERFEES { get; set; }

        public decimal? RESIDUALCASHPAID { get; set; }

        public decimal? TRANSACTIONREFERENCEID { get; set; }

        public decimal? DIVEQUIVALENTSID { get; set; }
        public decimal? TRANCHEID { get; set; }
        public DateTime? VESTINGSCHEDULEASOFDATE { get; set; }

        public decimal? NONRETAXABLECOMP { get; set; }

        public decimal? PARENTEVENTID { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }

        public virtual EMS_RSU_DEFERRAL EMS_RSU_DEFERRAL { get; set; }

        public virtual BS__EMS_VESTING_SCHED_SEGMENT BS__EMS_VESTING_SCHED_SEGMENT { get; set; }

        //public virtual ICollection<CDI_EXPORT_INDICATOR> CDI_EXPORT_INDICATOR { get; set; }
        public virtual EMS_RS_TAXABLE_EVENT RE_WHTC_RELEASE_EVENT { get; set; }

    }
}
