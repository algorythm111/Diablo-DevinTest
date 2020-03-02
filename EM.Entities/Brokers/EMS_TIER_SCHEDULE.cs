using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
namespace EM.Entities.Brokers
{
    [Table("EMS_TIER_SCHEDULE")]
    public partial class EMS_TIER_SCHEDULE
    {
        [Key]
        [Column(Order = 0)]
        public decimal TIERSCHEDULEID { get; set; }
        [Key]
        [Column(Order = 1)]
        public decimal TIERLBOUND { get; set; }
        public decimal? COST { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
    }
}
