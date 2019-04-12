using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_AWARD_LABEL")]
    public partial class EMS_AWARD_LABEL
    {
        [Key]
        [Column(Order = 0)]
        public decimal GRANTORAWARDID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal LOOKUPID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(10)]
        public string AWARDTYPE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }
    }
}
