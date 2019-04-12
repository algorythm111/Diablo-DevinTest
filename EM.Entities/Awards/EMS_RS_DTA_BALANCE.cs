using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_DTA_BALANCE")]
    public partial class EMS_RS_DTA_BALANCE
    {
        [Key]
        [Column(Order = 0)]
        public decimal RSAWARDID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        public decimal? FASDTABALANCE { get; set; }

        public decimal? SUPPLEMENTALEXPENSE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
