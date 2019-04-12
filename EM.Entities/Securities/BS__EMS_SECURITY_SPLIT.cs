using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_SECURITY_SPLIT")]
    public partial class BS__EMS_SECURITY_SPLIT
    {
        public BS__EMS_SECURITY_SPLIT()
        {
            //EMS_SECURITY_SPLIT_CHECKLIST = new HashSet<EMS_SECURITY_SPLIT_CHECKLIST>();
        }

        public decimal SECURITYID { get; set; }

        public DateTime SPLITDATE { get; set; }

        public decimal CONVERSIONFACTOR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal NUMERATOR { get; set; }

        public decimal DENOMINATOR { get; set; }

        [StringLength(1)]
        public string DIVIDENDSPLIT { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal POSTSPLITSHARES { get; set; }

        public decimal PRESPLITSHARES { get; set; }

        [Required]
        [StringLength(5)]
        public string SHAREROUNDING { get; set; }

        [Required]
        [StringLength(5)]
        public string PRICEROUNDING { get; set; }

        public decimal PRICEROUNDINGPRECISION { get; set; }

        [Required]
        [StringLength(1)]
        public string PROCESSED { get; set; }

        public DateTime? PROCESSINGBEGINDATE { get; set; }

        public DateTime? PROCESSINGENDDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string CLIENTSIGNOFF { get; set; }

        [Required]
        [StringLength(1)]
        public string PRESERVEINTRINSICVALUE { get; set; }

        [Required]
        [StringLength(1)]
        public string PRESERVEFAIRVALUE { get; set; }

        public DateTime? DECLARATIONDATE { get; set; }

        public DateTime? PAYABLEDATE { get; set; }

        public DateTime? EXDATE { get; set; }

        public DateTime? RECORDDATE { get; set; }

        public decimal? SOAAPPROVALUSERID { get; set; }

        public DateTime? SOAAPPROVALDATETIME { get; set; }

        [Key]
        public decimal SECURITYSPLITID { get; set; }

        public decimal LEGACYSPLITFLAG { get; set; }

        public decimal? JOBID { get; set; }

        [StringLength(2)]
        public string JOBSTATUS { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        //public virtual ICollection<EMS_SECURITY_SPLIT_CHECKLIST> EMS_SECURITY_SPLIT_CHECKLIST { get; set; }
    }
}
