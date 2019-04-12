using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_FREQUENCY")]
    public partial class EMS_REPORT_FREQUENCY
    {
        [Key]
        public decimal FREQUENCYID { get; set; }

        [Required]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal LOOKUPID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }
    }
}
