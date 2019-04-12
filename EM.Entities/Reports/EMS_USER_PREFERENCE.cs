using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Reports
{
    [Table("EMS_USER_PREFERENCE")]
    public partial class EMS_USER_PREFERENCE
    {
        [Key]
        public decimal USERPREFERENCEID { get; set; }

        public decimal USERID { get; set; }

        public decimal ROLEID { get; set; }

        public decimal USERPREFERENCETYPEID { get; set; }

        [Required]
        [StringLength(200)]
        public string USERPREFERENCEKEY { get; set; }

        [StringLength(500)]
        public string USERPREFERENCEVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual EMS_USER_PREFERENCE_TYPE EMS_USER_PREFERENCE_TYPE { get; set; }
    }
}
