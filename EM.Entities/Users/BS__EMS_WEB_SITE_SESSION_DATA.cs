using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("BS__EMS_WEB_SITE_SESSION_DATA")]
    public partial class BS__EMS_WEB_SITE_SESSION_DATA
    {
        [Key]
        [Column(Order = 0)]
        public decimal SESSIONID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(100)]
        public string DATAGROUP { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(100)]
        public string DATAKEY { get; set; }

        [StringLength(4000)]
        public string DATAVALUE { get; set; }

        [Key]
        [Column(Order = 3)]
        public decimal SEQUENCENUM { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_WEB_SITE_SESSION BS__EMS_WEB_SITE_SESSION { get; set; }
    }
}
