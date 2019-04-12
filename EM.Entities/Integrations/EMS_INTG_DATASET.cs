using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_DATASET")]
    public partial class EMS_INTG_DATASET
    {
        public EMS_INTG_DATASET()
        {
            EMS_INTG_DATASET_FILE = new HashSet<EMS_INTG_DATASET_FILE>();
        }

        [Key]
        public decimal DATASETID { get; set; }

        public decimal INTGID { get; set; }

        public decimal DATASETTYPEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_INTG EMS_INTG { get; set; }

        public virtual ICollection<EMS_INTG_DATASET_FILE> EMS_INTG_DATASET_FILE { get; set; }

        public virtual EMS_INTG_DATASET_TYPE EMS_INTG_DATASET_TYPE { get; set; }
    }
}
