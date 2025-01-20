using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Taxes
{
    [Table("EMS_TAX_ITEM_DETAIL")]
    public partial class EMS_TAX_ITEM_DETAIL
    {
        [Key]
        [Column(Order = 0)]
        public decimal TAXITEMID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime EFFECTIVEDATE { get; set; }

        public decimal RATEORAMOUNT { get; set; }

        [Required]
        [StringLength(1)]
        public string RATEORAMOUNTCODE { get; set; }

        public decimal? ANNUALSALARYLIMIT { get; set; }
        public decimal? TAXITEMPAIDAMOUNT { get; set; }
        public decimal? TAXITEMDUEAMOUNT { get; set; }
        public decimal? TAXITEMRESIDUALAMOUNT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_TAX_ITEM EMS_TAX_ITEM { get; set; }
    }
}
