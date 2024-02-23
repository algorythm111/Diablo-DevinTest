using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;

namespace EM.Entities.ESPP
{
    [Table("ESPP_PAYROLL_ELECTION_HISTORY")]
    public partial class ESPP_PAYROLL_ELECTION_HISTORY
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ESPPPLANID { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime ASOFDATE { get; set; }

        [StringLength(1)]
        public string PERCENTORDOLLAR { get; set; }

        public decimal? ELECTIONAMT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(10)]
        public string SYSENTRYSOURCE { get; set; }

        public decimal? REFUNDTXNID { get; set; }

        [StringLength(1)]
        public string SUSPEND { get; set; }

        [StringLength(1)]
        public string MODIFICATION { get; set; }

        [StringLength(1)]
        public string REFUND { get; set; }

        public decimal ENROLLMENTID { get; set; }

        [StringLength(1)]
        public string WITHDRAW { get; set; }

        [StringLength(200)]
        public string ENROLLMENTTYPE { get; set; }
        [StringLength(1)]
        public string ROLLOVERPERCENTORDOLLAR { get; set; }
        public string ENROLLMENTCURRENCY { get; set; }

        public decimal? ROLLOVERAMT { get; set; }
        public int? ENROLLMENTPERIODID { get; set; }

        /// <summary>
        /// E - EnrollmentPeriod change, M- Midcycle change
        /// </summary>
        [StringLength(1)]
        public string ELECTIONTYPE { get; set; }

        [StringLength(1)]
        public string ISDELETED { get; set; }
        public string ENROLLMENTCURRENCY { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual ESPP_EMPLOYEE_TRANSACTION ESPP_EMPLOYEE_TRANSACTION { get; set; }

        public virtual ESPP_PLAN ESPP_PLAN { get; set; }
    }

}
