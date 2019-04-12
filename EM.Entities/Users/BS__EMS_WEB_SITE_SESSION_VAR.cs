using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("BS__EMS_WEB_SITE_SESSION_VAR")]
    public partial class BS__EMS_WEB_SITE_SESSION_VAR
    {
        [Key]
        [Column(Order = 0)]
        public decimal SESSIONID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(100)]
        public string KEY { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        public string VALUE { get; set; }

        public virtual BS__EMS_WEB_SITE_SESSION BS__EMS_WEB_SITE_SESSION { get; set; }
    }
}
