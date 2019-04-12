using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_SUPPORT")]
    public partial class EMS_BROKER_SUPPORT
    {
        [Key]
        public decimal BROKERID { get; set; }

        public byte[] BROKERLOGO { get; set; }

        [StringLength(50)]
        public string DISPLAYLINE1 { get; set; }

        [StringLength(50)]
        public string DISPLAYLINE2 { get; set; }

        [StringLength(50)]
        public string DISPLAYLINE3 { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }
    }
}
