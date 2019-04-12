using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_DIST_METHOD")]
    public partial class EMS_BROKER_DIST_METHOD
    {
        public EMS_BROKER_DIST_METHOD()
        {
            EMS_BROKER_SPRTD_DIST_METHOD = new HashSet<EMS_BROKER_SPRTD_DIST_METHOD>();
        }

        [Key]
        public decimal BROKERDISTRIBUTIONMETHODID { get; set; }

        [Required]
        [StringLength(1)]
        public string BROKERDISTRIBUTIONMETHODCATEG { get; set; }

        [Required]
        [StringLength(25)]
        public string BROKERDISTRIBUTIONMETHOD { get; set; }

        public virtual ICollection<EMS_BROKER_SPRTD_DIST_METHOD> EMS_BROKER_SPRTD_DIST_METHOD { get; set; }
    }
}
