using EM.Entities.Plans;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_AWARD_CANCELLATION")]
    public partial class EMS_RS_AWARD_CANCELLATION
    {
        public EMS_RS_AWARD_CANCELLATION()
        {
            EMS_DEU_CANCELLATION = new HashSet<EMS_DEU_CANCELLATION>();
        }

        public decimal RSAWARDID { get; set; }

        public DateTime CANCELLATIONDATE { get; set; }

        public decimal? SHARESCANCELLED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(30)]
        public string CLIENTSEQUENCENO { get; set; }

        [Key]
        public decimal RSCANCELLATIONID { get; set; }

        public DateTime? ENTRYDATE { get; set; }

        [StringLength(5)]
        public string CANCELLATIONREASON { get; set; }

        public decimal? DESHARESCANCELLED { get; set; }

        public DateTime? SYSENTRYDATE { get; set; }

        public DateTime? VESTDATE { get; set; }

        public DateTime? VESTASOFDATE { get; set; }

        public decimal? CANCTRANSACTIONNUMBER { get; set; }

        [StringLength(1000)]
        public string CANCELLATIONCOMMENT { get; set; }

        [StringLength(1)]
        public string DEUISSUEDPOSTPERFEVENT { get; set; }
        public string EXPENSETREATMENTCODE { get; set; }

        public virtual ICollection<EMS_DEU_CANCELLATION> EMS_DEU_CANCELLATION { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
