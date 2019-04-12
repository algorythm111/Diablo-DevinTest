using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_DATASET_TYPE")]
    public partial class EMS_INTG_DATASET_TYPE
    {
        public EMS_INTG_DATASET_TYPE()
        {
            EMS_INTG_DATASET = new HashSet<EMS_INTG_DATASET>();
        }

        [Key]
        public decimal DATASETTYPEID { get; set; }

        [Required]
        [StringLength(100)]
        public string NAME { get; set; }

        [Required]
        [StringLength(100)]
        public string MEDIATYPE { get; set; }

        [StringLength(100)]
        public string MEDIASUBTYPE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_INTG_DATASET> EMS_INTG_DATASET { get; set; }
    }
}
