using EM.Entities.Equityholders;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_SERVICE_PERIOD_OVERRIDE")]
    public partial class EMS_SERVICE_PERIOD_OVERRIDE
    {
        [Key]
        public decimal SERVICEPERIODOVERRIDEID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? AWARDID { get; set; }

        [StringLength(10)]
        public string AWARDTYPE { get; set; }

        public DateTime? SERVICEPERIODBEGINDATE { get; set; }

        public DateTime? SERVICEPERIODENDDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string SOURCE_FLAG { get; set; }

        public DateTime ASOFDATE { get; set; }

        [StringLength(1)]
        public string RECOGNIZEUNAMTEXP { get; set; }

        public short? METRICNUMBER { get; set; }
        public DateTime? VESTINGDATE { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
