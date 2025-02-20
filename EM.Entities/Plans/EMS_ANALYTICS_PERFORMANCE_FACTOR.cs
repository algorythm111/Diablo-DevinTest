using EM.Entities.Companies;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Plans
{
    [Table("EMS_ANALYTICS_PERFORMANCE_FACTOR")]
    public partial class EMS_ANALYTICS_PERFORMANCE_FACTOR
    {
        [Key]
        public decimal ANALYTICSPERFORMANCEFACTORID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(10)]
        public string AWARDTYPE { get; set; }


        public DateTime? GRANTDATE { get; set; }

        public decimal? AWARDID { get; set; }

        public decimal? ANALYTICSPERFORMANCEFACTOR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(25)]
        public string AWARDNUMBER { get; set; }

        public decimal? STOCKOPTIONPLANID { get; set; }

        public decimal? NOOFSHARES { get; set; }

        [Required]
        [StringLength(1)]
        public string SOURCE_FLAG { get; set; }

        public DateTime? VESTDATE { get; set; }

        public DateTime? CYCLE { get; set; }

        public decimal? METRIC { get; set; }

        public virtual ICollection<EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING> EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING { get; set; }


        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
