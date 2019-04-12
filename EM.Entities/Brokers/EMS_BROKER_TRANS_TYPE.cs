using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_TRANS_TYPE")]
    public partial class EMS_BROKER_TRANS_TYPE
    {
        public EMS_BROKER_TRANS_TYPE()
        {
            EMS_BROKER_SPRTD_TRANS_TYPE = new HashSet<EMS_BROKER_SPRTD_TRANS_TYPE>();
        }

        [Key]
        public decimal BROKERTRANSTYPEID { get; set; }

        [Required]
        [StringLength(25)]
        public string BROKERTRANSACTIONTYPE { get; set; }

        [Required]
        [StringLength(10)]
        public string BROKERTRANSACTIONTYPECODE { get; set; }

        public virtual ICollection<EMS_BROKER_SPRTD_TRANS_TYPE> EMS_BROKER_SPRTD_TRANS_TYPE { get; set; }
    }
}
