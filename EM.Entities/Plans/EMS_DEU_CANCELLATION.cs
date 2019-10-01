using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;

namespace EM.Entities.Plans
{
    [Table("EMS_DEU_CANCELLATION")]
    public partial class EMS_DEU_CANCELLATION
    {
        [Key]
        public decimal DEUCANCELLATIONID { get; set; }

        public DateTime CANCELLATIONDATE { get; set; }

        public decimal SHARESCANCELLED { get; set; }
        public decimal CASHDEUCANCELLED { get; set; }
        public decimal DEUINTERESTCANCELLED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal DIVEQUIVALENTSID { get; set; }

        [Required]
        [StringLength(5)]
        public string CANCELLATIONREASON { get; set; }

        public DateTime VESTDATE { get; set; }

        public DateTime VESTASOFDATE { get; set; }

        public decimal? RSCANCELLATIONID { get; set; }

        public virtual EMS_DIV_EQUIVALENTS EMS_DIV_EQUIVALENTS { get; set; }

        public virtual EMS_RS_AWARD_CANCELLATION EMS_RS_AWARD_CANCELLATION { get; set; }
    }
}
