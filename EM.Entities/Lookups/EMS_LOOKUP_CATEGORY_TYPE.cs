using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Lookups
{
    [Table("EMS_LOOKUP_CATEGORY_TYPE")]
    public partial class EMS_LOOKUP_CATEGORY_TYPE
    {
        public decimal? LOOKUPCATEGORYID { get; set; }

        [Key]
        [Column(Order = 0)]
        public decimal LOOKUPID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        public string TYPE { get; set; }

        public virtual BS__LOOKUP_CATEGORY BS__LOOKUP_CATEGORY { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
