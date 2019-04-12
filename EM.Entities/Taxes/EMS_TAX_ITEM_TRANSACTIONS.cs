using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;

namespace EM.Entities.Taxes
{
    [Table("EMS_TAX_ITEM_TRANSACTIONS")]
    public partial class EMS_TAX_ITEM_TRANSACTIONS
    {
        [Key]
        [Column(Order = 0)]
        public decimal TAXITEMID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string TRANSACTIONTYPECODE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_TAX_ITEM EMS_TAX_ITEM { get; set; }

        public virtual EMS_TRANSACTION_TYPE EMS_TRANSACTION_TYPE { get; set; }
    }
}
