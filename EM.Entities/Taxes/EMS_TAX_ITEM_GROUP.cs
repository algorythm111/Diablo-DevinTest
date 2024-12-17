using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Taxes
{
    [Table("EMS_TAX_ITEM_GROUP")]
    public partial class EMS_TAX_ITEM_GROUP
    {
        [Key]
        [Column(Order = 0)]
        [ForeignKey(nameof(EMS_TAX_ITEM))]
        public decimal TAXITEMID { get; set; }

        [Key]
        [Column(Order = 1)]
        [ForeignKey(nameof(BS__LOOKUP_VALUE))]
        public decimal TAXGROUPLOOKUPID { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_TAX_ITEM EMS_TAX_ITEM { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
