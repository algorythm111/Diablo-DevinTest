using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Companies
{
    [Table("EMS_PARTICIPANT_HOME_PAGE_MSG")]
    public partial class EMS_PARTICIPANT_HOME_PAGE_MSG
    {
        [Key]
        public decimal PARTICIPANTHOMEPAGEMSGID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(7)]
        public string PUBLICORPRIVATE { get; set; }

        [Required]
        [StringLength(4000)]
        public string MESSAGE { get; set; }

        public decimal? USERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
