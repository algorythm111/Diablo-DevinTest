using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_ONLINE_TEXT")]
    public partial class EMS_BROKER_ONLINE_TEXT
    {
        [Key]
        public decimal BROKERONLINETEXTID { get; set; }

        public decimal ONLINETEXTPURPOSEID { get; set; }

        public decimal? BROKERID { get; set; }

        [Required]
        [StringLength(2000)]
        public string ONLINETEXT { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual EMS_ONLINE_TEXT_PURPOSE EMS_ONLINE_TEXT_PURPOSE { get; set; }
    }
}
