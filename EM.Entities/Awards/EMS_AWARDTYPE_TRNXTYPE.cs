using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_AWARDTYPE_TRNXTYPE")]
    public partial class EMS_AWARDTYPE_TRNXTYPE
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string TRANSACTIONTYPECODE { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(5)]
        public string AWARDTYPECODE { get; set; }

        public virtual EMS_TRANSACTION_TYPE EMS_TRANSACTION_TYPE { get; set; }
    }
}
