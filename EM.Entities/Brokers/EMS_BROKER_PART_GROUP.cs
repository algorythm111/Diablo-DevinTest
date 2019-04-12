using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_PART_GROUP")]
    public partial class EMS_BROKER_PART_GROUP
    {
        public EMS_BROKER_PART_GROUP()
        {
            EMS_COMP_BROKER_REL_SETTING = new HashSet<EMS_COMP_BROKER_REL_SETTING>();
        }

        [Key]
        public decimal BROKERPARTICIPANTGROUPID { get; set; }

        [StringLength(10)]
        public string PARTICIPANTGROUPCODE { get; set; }

        [Required]
        [StringLength(25)]
        public string PARTICIPANTGROUP { get; set; }

        public virtual ICollection<EMS_COMP_BROKER_REL_SETTING> EMS_COMP_BROKER_REL_SETTING { get; set; }
    }
}
