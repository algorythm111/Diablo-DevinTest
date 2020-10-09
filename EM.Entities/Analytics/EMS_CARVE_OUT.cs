using EM.Entities.Companies;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Analytics
{
    [Table("EMS_CARVE_OUT")]
    public class EMS_CARVE_OUT
    {
        public EMS_CARVE_OUT()
        {
            EMS_CARVE_OUT_VALUE_DETAIL = new HashSet<EMS_CARVE_OUT_VALUE_DETAIL>();
            //EMS_CARVE_OUT_ALLOCATION = new HashSet<EMS_CARVE_OUT_ALLOCATION>();
        }

        public DateTime CREATEDATETIME { get; set; }

        public DateTime ISSUEDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [ForeignKey(nameof(BS__EMS_USER))]
        public decimal CREATEDBYUSERID { get; set; }

        [Key]
        public decimal CARVEOUTID { get; set; }

        [ForeignKey(nameof(BS__EMS_COMPANY))]
        public decimal COMPANYID { get; set; }

        [StringLength(1)]
        [RegularExpression("^[ARMT]$")]
        public string CARVEOUTBASIS { get; set; } // A = Fixed Amount ($), R = Fixed Rate (%), M = Variable Amount ($), T = Variable Rates (%)

        [StringLength(255)]
        public string CARVEOUTNAME { get; set; }

        [StringLength(1)]
        [RegularExpression("^[ED]$")]
        public string PAYOUTBASIS { get; set; } // E = Enterprise Value, D = Distributable Equity

        public decimal RATEORAMOUNT { get; set; }

        public virtual ICollection<EMS_CARVE_OUT_VALUE_DETAIL> EMS_CARVE_OUT_VALUE_DETAIL { get; set; }
        
        //public virtual ICollection<EMS_CARVE_OUT_ALLOCATION> EMS_CARVE_OUT_ALLOCATION { get; set; }
        
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
