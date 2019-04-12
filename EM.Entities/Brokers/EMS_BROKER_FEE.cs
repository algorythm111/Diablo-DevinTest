using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_FEE")]
    public partial class EMS_BROKER_FEE
    {
        public EMS_BROKER_FEE()
        {
            EMS_COMPANY_BROKER_FEE = new HashSet<EMS_COMPANY_BROKER_FEE>();
        }

        [Key]
        public decimal BROKERFEEID { get; set; }

        [Required]
        [StringLength(50)]
        public string FEEDESCRIPTION { get; set; }

        public virtual ICollection<EMS_COMPANY_BROKER_FEE> EMS_COMPANY_BROKER_FEE { get; set; }
    }
}
