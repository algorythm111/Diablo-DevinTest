using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;

namespace EM.Entities.ESPP
{
    [Table("ESPP_EMPLOYEE_ENROLLMENT")]
    public partial class ESPP_EMPLOYEE_ENROLLMENT
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal OFFERINGPERIODID { get; set; }

        [StringLength(1)]
        public string ENROLLMENTSTATUS { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime ASOFDATE { get; set; }

        public decimal? SHAREPURCHASELIMIT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string ENROLLMENTTYPE { get; set; }

        public decimal? PURCHASEPERIODID { get; set; }

        [Required]
        [StringLength(10)]
        public string SYSENTRYSOURCE { get; set; }

        public decimal? ROLLFWDTOOP { get; set; }

        public decimal? ROLLFWDFROMOP { get; set; }

        public decimal? FMVATGRANT { get; set; }

        public DateTime? GRANTDATE { get; set; }

        public decimal ENROLLMENTID { get; set; }

        [StringLength(1)]
        public string OVERLIMITREFUND { get; set; }

        [StringLength(1)]
        public string FRACTIONREFUND { get; set; }

        public DateTime? WITHDRAWDATE { get; set; }

        public DateTime? ORIGINALENROLLDATE { get; set; }

        public DateTime? SIGNEDDATE { get; set; }

        [StringLength(1)]
        public string ONLYDDREPORT { get; set; }

        public decimal ENROLLMENTPERIODID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual ESPP_OFFERING_PERIOD ESPP_OFFERING_PERIOD { get; set; }
        [StringLength(1)]
        public string TERMCONTRIBTREATMENT { get; set; }
    }
}
