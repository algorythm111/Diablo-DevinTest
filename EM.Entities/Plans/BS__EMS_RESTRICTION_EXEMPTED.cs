using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;

namespace EM.Entities.Plans
{
    [Table("BS__EMS_RESTRICTION_EXEMPTED")]
    public partial class BS__EMS_RESTRICTION_EXEMPTED
    {
        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal STATEID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal LIMITATIONCATEGORYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_NQSO_STATE_LIMITATIONS BS__EMS_NQSO_STATE_LIMITATIONS { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
