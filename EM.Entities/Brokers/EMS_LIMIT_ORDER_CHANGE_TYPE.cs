using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_LIMIT_ORDER_CHANGE_TYPE")]
    public partial class EMS_LIMIT_ORDER_CHANGE_TYPE
    {
        public EMS_LIMIT_ORDER_CHANGE_TYPE()
        {
            EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD = new HashSet<EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD>();
        }

        [Key]
        public decimal LIMITORDERCHANGETYPEID { get; set; }

        [Required]
        [StringLength(50)]
        public string LIMITORDERCHANGETYPE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD> EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD { get; set; }
    }
}
