using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_ALERT")]
    public partial class EMS_WORKFLOW_ALERT
    {
        [Key]
        public decimal WORKFLOWALERTID { get; set; }

        public decimal WORKFLOWALERTTYPEID { get; set; }

        [Required]
        public string WORKFLOWALERTMESSAGE { get; set; }

        public decimal WORKFLOWALERTRESPONSETYPEID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal USERID { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime? WORKFLOWALERTRESPONSEDATETIME { get; set; }
    }
}
