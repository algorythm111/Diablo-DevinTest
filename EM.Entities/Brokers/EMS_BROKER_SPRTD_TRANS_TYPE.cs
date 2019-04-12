using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_SPRTD_TRANS_TYPE")]
    public partial class EMS_BROKER_SPRTD_TRANS_TYPE
    {
        [Key]
        public decimal BROKERSPRTDTRANSTYPEID { get; set; }

        public decimal BROKERTRANSTYPEID { get; set; }

        public decimal BROKERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual EMS_BROKER_TRANS_TYPE EMS_BROKER_TRANS_TYPE { get; set; }
    }
}
