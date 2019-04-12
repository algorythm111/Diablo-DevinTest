using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("BS__EMS_PLAN_RESERVE_SHARES")]
    public partial class BS__EMS_PLAN_RESERVE_SHARES
    {
        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime RESERVEDATE { get; set; }

        public decimal? RESERVESHARES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(250)]
        public string COMMENTS { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
