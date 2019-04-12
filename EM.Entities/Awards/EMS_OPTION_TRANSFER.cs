using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_OPTION_TRANSFER")]
    public partial class EMS_OPTION_TRANSFER
    {
        [Key]
        public decimal TRANSFERID { get; set; }

        public decimal GRANTID { get; set; }

        public decimal? SHARESTRANSFERRED { get; set; }

        public DateTime? TRANFERDATE { get; set; }

        public decimal? FMVONTRANSACTIONDATE { get; set; }

        public decimal? TRANSFERPRICE { get; set; }

        [StringLength(15)]
        public string CLIENTSEQUENCENO { get; set; }

        public DateTime? ENTRYDATETIME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
