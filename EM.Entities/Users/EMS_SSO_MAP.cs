using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Users
{
    [Table("EMS_SSO_MAP")]
    public partial class EMS_SSO_MAP
    {
        [Key]
        [Column(Order = 0)]
        public decimal USERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(100)]
        public string SSOPARTNER { get; set; }

        [Required]
        [StringLength(500)]
        public string SSOLOGIN { get; set; }

        [StringLength(100)]
        public string SSOROLE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
