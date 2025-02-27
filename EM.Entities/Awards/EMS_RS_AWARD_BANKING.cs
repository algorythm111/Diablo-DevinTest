using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Accounting;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_AWARD_BANKING")]
    public partial class EMS_RS_AWARD_BANKING
    {
        public decimal? RSAWARDID { get; set; }

        [Key]
        [Column(Order = 0)]
        public decimal SEGMENTMETRICID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime CYCLEBEGINDATE { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime CYCLEENDDATE { get; set; }

        [Key]
        [Column(Order = 3)]
        public decimal MINPERFFACTOR { get; set; }

        [Key]
        [Column(Order = 4)]
        public decimal MAXPERFFACTOR { get; set; }

        [Key]
        [Column(Order = 5)]
        public decimal ACTUALPERFFACTOR { get; set; }

        [Key]
        [Column(Order = 6)]
        public decimal CANCELLEDSHARES { get; set; }

        [Key]
        [Column(Order = 7)]
        public decimal INCREMENTALSHARES { get; set; }

        [Key]
        [Column(Order = 8)]
        public decimal TARGETSHARESFORMETRIC { get; set; }

        public DateTime? DATEPROCESSED { get; set; }

        [Key]
        [Column(Order = 9)]
        public DateTime LASTMODDATETIME { get; set; }

        [Key]
        [Column(Order = 10)]
        public decimal LASTMODUSERID { get; set; }

        public decimal? GRANTID { get; set; }

        [Key]
        [Column(Order = 11)]
        public decimal CANCELLEDDEUS { get; set; }

        [Key]
        [Column(Order = 12)]
        public decimal INCREMENTALDEUS { get; set; }

        [Key]
        [Column(Order = 13)]
        public decimal TARGETDEUSFORMETRIC { get; set; }

        [Key]
        [Column(Order = 14)]
        public decimal EVENTTARGETSHARES { get; set; }

        [Key]
        [Column(Order = 15)]
        public decimal EVENTDEUSHARES { get; set; }

        public DateTime? VESTDATE { get; set; }

        public decimal? POSTPERFTARGETDEUSFORMETRIC { get; set; }
        public decimal? POSTPERFINCREMENTALDEUS { get; set; }
        public decimal? POSTPERFCANCELLEDDEUS { get; set; }
        public decimal? POSTPERFEVENTDEUSHARES { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }

        public virtual EMS_PERF_SEGMENT_METRIC EMS_PERF_SEGMENT_METRIC { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
