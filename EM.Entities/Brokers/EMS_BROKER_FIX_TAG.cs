using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_FIX_TAG")]
    public partial class EMS_BROKER_FIX_TAG
    {
        [Key]
        public decimal BROKERFIXTAGID { get; set; }

        public decimal BROKERID { get; set; }

        public decimal TAGNUMBER { get; set; }

        [StringLength(2)]
        public string MESSAGETYPE { get; set; }

        [StringLength(1)]
        public string ORDERTYPE { get; set; }

        [StringLength(1)]
        public string TIMEINFORCE { get; set; }

        [StringLength(100)]
        public string DEFAULTVALUE { get; set; }

        [StringLength(25)]
        public string FORMAT { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }
    }
}
