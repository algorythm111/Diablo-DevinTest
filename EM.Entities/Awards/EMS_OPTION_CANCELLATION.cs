using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_OPTION_CANCELLATION")]
    public partial class EMS_OPTION_CANCELLATION
    {
        [Key]
        public decimal TRANSACTIONID { get; set; }

        public decimal GRANTID { get; set; }

        public DateTime TRANSACTIONDATE { get; set; }

        public decimal? SHARESTRANSACTED { get; set; }

        [StringLength(4)]
        public string TRANSACTIONCODE { get; set; }

        public DateTime? ENTRYDATE { get; set; }

        [StringLength(30)]
        public string CLIENTSEQUENCENO { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? VESTDATE { get; set; }

        public DateTime? VESTASOFDATE { get; set; }

        public decimal? CANCTRANSACTIONNUMBER { get; set; }

        [StringLength(1000)]
        public string CANCELLATIONCOMMENT { get; set; }

        public DateTime? SYSENTRYDATE { get; set; }
        public string EXPENSETREATMENTCODE { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
