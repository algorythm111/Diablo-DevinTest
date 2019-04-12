using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Exercises;

namespace EM.Entities.Awards
{
    [Table("EMS_ISO_DD")]
    public partial class EMS_ISO_DD
    {
        [Key]
        public decimal ISODDID { get; set; }

        public decimal GRANTID { get; set; }

        public DateTime DISQUALIFYINGDISPOSITIONDATE { get; set; }

        public decimal? EXERCISEID { get; set; }

        public decimal? MARKETPRICEONDDDATE { get; set; }

        public decimal? NUMBEROFSHARES { get; set; }

        public decimal? TAXABLEGAIN { get; set; }

        public decimal? TRANSACTIONAMOUNT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(30)]
        public string CLIENTSEQUENCENO { get; set; }

        public decimal? DISPOSITIONNUMBER { get; set; }

        [StringLength(50)]
        public string CLIENTDISPOSITIONNUM { get; set; }

        [StringLength(30)]
        public string SOURCE { get; set; }

        public decimal? FMVATEXERCISEDATE { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }
    }
}
