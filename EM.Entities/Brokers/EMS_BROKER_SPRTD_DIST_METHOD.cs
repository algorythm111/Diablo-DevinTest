using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_SPRTD_DIST_METHOD")]
    public partial class EMS_BROKER_SPRTD_DIST_METHOD
    {
        [Key]
        public decimal BROKERSPRTDDISTMETHODID { get; set; }

        public decimal BROKERDISTRIBUTIONMETHODID { get; set; }

        public decimal BROKERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string DEFAULTMETHOD { get; set; }

        public decimal? MAXGROSSPROCEEDS { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual EMS_BROKER_DIST_METHOD EMS_BROKER_DIST_METHOD { get; set; }
    }
}
