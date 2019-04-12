using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD")]
    public partial class EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD
    {
        [Key]
        [Column(Order = 0)]
        public decimal LIMITORDERCHANGETYPEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal COMPANYBROKERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_LIMIT_ORDER_CHANGE_TYPE EMS_LIMIT_ORDER_CHANGE_TYPE { get; set; }

        public virtual EMS_COMPANY_BROKER EMS_COMPANY_BROKER { get; set; }
    }
}
