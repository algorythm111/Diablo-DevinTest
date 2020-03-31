using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Users;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_EMAIL")]
    public partial class EMS_WORKFLOW_EMAIL
    {
        [Key]
        public decimal EMAILID { get; set; }

        [Required]
        [StringLength(250)]
        public string EMAILTO { get; set; }

        [Required]
        [StringLength(250)]
        public string EMAILFROM { get; set; }

        [Required]
        [StringLength(4000)]
        public string EMAILSUBJECT { get; set; }

        [Required]
        public string EMAILBODYTEXT { get; set; }

        [Required]
        public string EMAILBODYHTML { get; set; }

        [Required]
        [StringLength(250)]
        public string SMTPHOSTNAME { get; set; }

        [Required]
        [StringLength(10)]
        public string SMTPPORTNUM { get; set; }

        public decimal SENDATTEMPTS { get; set; }

        public DateTime? LASTATTEMPT { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUSCODE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? WORKFLOWQUEUEID { get; set; }

        [Required]
        [StringLength(1)]
        public string HASBEENREAD { get; set; }

        public decimal MESSAGETYPEID { get; set; }

        public decimal? USERID { get; set; }

        public decimal? ROLEID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(255)]
        public string SHORTMESSAGE { get; set; }

        [StringLength(255)]
        public string URL { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
