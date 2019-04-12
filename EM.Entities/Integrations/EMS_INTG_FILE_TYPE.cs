using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_FILE_TYPE")]
    public partial class EMS_INTG_FILE_TYPE
    {
        public EMS_INTG_FILE_TYPE()
        {
            EMS_INTG_DATASET_FILE = new HashSet<EMS_INTG_DATASET_FILE>();
        }

        [Key]
        public decimal FILETYPEID { get; set; }

        [Required]
        [StringLength(100)]
        public string FILETYPECODE { get; set; }

        [StringLength(1000)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_INTG_DATASET_FILE> EMS_INTG_DATASET_FILE { get; set; }
    }
}
