using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_CONFIGURATION")]
    public partial class EMS_WORKFLOW_CONFIGURATION
    {
        [Key]
        public decimal CONFIGURATIONID { get; set; }

        [Required]
        [StringLength(255)]
        public string SMTP_SERVER { get; set; }

        [StringLength(255)]
        public string USERNAME { get; set; }

        [StringLength(255)]
        public string PASSWORD { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUSCODE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }
    }
}
