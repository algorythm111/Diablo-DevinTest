using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.DTO.Companies;
using EM.Entities.Plans;

namespace EM.Entities.Accounting
{
    [Table("EMS_PERFORMANCE_FLAG")]
    public partial class EMS_PERFORMANCE_FLAG
    {
        public decimal COMPANYID { get; set; }

        [Key]
        public decimal PERFORMANCEFLAGID { get; set; }

        public decimal? AWARDID { get; set; }

        [StringLength(4)]
        public string AWARDTYPE { get; set; }

        [StringLength(50)]
        public string AWARDNUMBER { get; set; }

        public decimal? STOCKOPTIONPLANID { get; set; }

        [Required]
        [StringLength(1)]
        public string FLAG { get; set; }

        public DateTime? CYCLEDATE { get; set; }

        public int? METRIC { get; set; }

        public virtual ICollection<EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING> EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING { get; set; }
        public DateTime ASOFDATE { get; set; }

        public DateTime? GRANTDATE { get; set; }

        public DateTime? LASTMODIFIED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }
    }
}