using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_VALIDATION_ERRORS")]
    public partial class EMS_INTG_VALIDATION_ERRORS
    {
        [Key]
        public decimal VALIDATIONID { get; set; }

        public decimal INTGID { get; set; }

        [StringLength(100)]
        public string RUNID { get; set; }

        public DateTime? TIMESTAMP { get; set; }

        [StringLength(2000)]
        public string ERRORTEXT { get; set; }

        [StringLength(100)]
        public string RELAVENTKEYNAME { get; set; }

        [StringLength(100)]
        public string RELAVENTKEYVALUE { get; set; }

        public decimal? LINENUMBER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(20)]
        public string SEVERITY { get; set; }

        public virtual EMS_INTG EMS_INTG { get; set; }
    }
}
