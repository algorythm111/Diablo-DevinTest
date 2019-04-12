using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("BS__EMS_WEB_SITE_SESSION_SSO")]
    public partial class BS__EMS_WEB_SITE_SESSION_SSO
    {
        [Key]
        public decimal SESSIONID { get; set; }

        [Required]
        [StringLength(32)]
        public string SUID { get; set; }

        [Required]
        [StringLength(500)]
        public string UNIQUENAMEIDENTIFIER { get; set; }

        public decimal? COMPANYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }
    }
}
