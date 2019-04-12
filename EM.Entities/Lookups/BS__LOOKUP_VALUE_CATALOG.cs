using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Lookups
{
    [Table("BS__LOOKUP_VALUE_CATALOG")]
    public partial class BS__LOOKUP_VALUE_CATALOG
    {
        [Key]
        [Column(Order = 0)]
        public decimal LOOKUPCATEGORYID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(100)]
        public string VALUE { get; set; }

        [StringLength(100)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__LOOKUP_CATEGORY BS__LOOKUP_CATEGORY { get; set; }
    }
}
