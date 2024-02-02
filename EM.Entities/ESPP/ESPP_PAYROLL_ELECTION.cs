using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;

namespace EM.Entities.ESPP
{
    [Table("ESPP_PAYROLL_ELECTION")]
    public partial class ESPP_PAYROLL_ELECTION
    {
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Column(Order = 1)]
        public decimal ESPPPLANID { get; set; }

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
        
        [Column(Order = 3)]
        public decimal ENROLLMENTID { get; set; }

        public int? ENROLLMENTPERIODID { get; set; }
    
        [StringLength(1)]
        public string WITHDRAW { get; set; }

        [Column(Order = 4)]
        [StringLength(1)]
        public string ELECTIONTYPE { get; set; }

        [Key]
        public decimal PAYROLLELECTIONID { get; set; }
        public string EnrollmentCurrency { get; set; }

        [StringLength(3)]
        public string ENROLLMENTCURRENCY { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual ESPP_EMPLOYEE_TRANSACTION ESPP_EMPLOYEE_TRANSACTION { get; set; }

        public virtual ESPP_PLAN ESPP_PLAN { get; set; }
    }
}
