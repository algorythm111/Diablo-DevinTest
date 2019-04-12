using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Brokers;
using EM.Entities.Brokers.Configurations;

namespace EM.Entities.Companies
{
    [Table("EMS_ONLINE_TEXT_PURPOSE")]
    public partial class EMS_ONLINE_TEXT_PURPOSE
    {
        public EMS_ONLINE_TEXT_PURPOSE()
        {
            EMS_BROKER_ONLINE_TEXT = new HashSet<EMS_BROKER_ONLINE_TEXT>();
        }

        [Key]
        public decimal ONLINETEXTPURPOSEID { get; set; }

        [Required]
        [StringLength(35)]
        public string ONLINETEXTPURPOSE { get; set; }

        [Required]
        [StringLength(10)]
        public string ONLINETEXTPURPOSECODE { get; set; }

        public virtual ICollection<EMS_BROKER_ONLINE_TEXT> EMS_BROKER_ONLINE_TEXT { get; set; }
    }
}
