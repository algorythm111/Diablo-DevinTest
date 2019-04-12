using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("EMS_BLACKOUT_PERIOD")]
    public partial class EMS_BLACKOUT_PERIOD
    {
        public EMS_BLACKOUT_PERIOD()
        {
            EMS_BLACKOUT_PERIOD_CATEGORIES = new HashSet<EMS_BLACKOUT_PERIOD_CATEGORIES>();
            EMS_BLACKOUT_PERIOD_ELECTION = new HashSet<EMS_BLACKOUT_PERIOD_ELECTION>();
        }

        [Key]
        public decimal BLACKOUTPERIODID { get; set; }

        public decimal SECURITYID { get; set; }

        [Required]
        [StringLength(100)]
        public string BLACKOUTPERIODNAME { get; set; }

        public DateTime BEGINDATE { get; set; }

        public DateTime ENDDATE { get; set; }

        [StringLength(1)]
        public string ALLEQUITYHOLDERS { get; set; }

        [StringLength(1)]
        public string NAMEDEXECUTIVES { get; set; }

        [StringLength(1)]
        public string OFFICERS { get; set; }

        [StringLength(1)]
        public string INSIDERS { get; set; }

        [StringLength(1)]
        public string DIRECTORS { get; set; }

        [StringLength(1)]
        public string TENPERCENTSHAREHOLDERS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string SECTION16INSIDERS { get; set; }

        [StringLength(1)]
        public string IGNORENONSECT16EXEMPS { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<EMS_BLACKOUT_PERIOD_CATEGORIES> EMS_BLACKOUT_PERIOD_CATEGORIES { get; set; }

        public virtual ICollection<EMS_BLACKOUT_PERIOD_ELECTION> EMS_BLACKOUT_PERIOD_ELECTION { get; set; }
    }
}
