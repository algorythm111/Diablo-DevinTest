using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_OPTION_DTA_BALANCE")]
    public partial class EMS_OPTION_DTA_BALANCE
    {
        [Key]
        [Column(Order = 0)]
        public decimal GRANTID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        public decimal? FASDTABALANCE { get; set; }

        public decimal? APBDTABALANCE { get; set; }

        public decimal? SUPPLEMENTALEXPENSE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
