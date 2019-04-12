using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Plans;

namespace EM.Entities.Awards
{
    [Table("BS__EMS_OPTION_GRANT_NEXT_NUM")]
    public partial class BS__EMS_OPTION_GRANT_NEXT_NUM
    {
        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(5)]
        public string OPTIONTYPECODE { get; set; }

        public decimal NEXTNUMBER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
