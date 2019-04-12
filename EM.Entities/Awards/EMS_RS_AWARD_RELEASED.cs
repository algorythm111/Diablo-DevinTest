using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_AWARD_RELEASED")]
    public partial class EMS_RS_AWARD_RELEASED
    {
        [Key]
        public decimal RSRELEASEDID { get; set; }

        public decimal RSAWARDID { get; set; }

        public DateTime? RELEASEDATE { get; set; }

        public decimal? SHARESRELEASED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(30)]
        public string CLIENTSEQUENCENO { get; set; }

        public DateTime? ENTRYDATE { get; set; }

        public DateTime? SYSENTRYDATE { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
