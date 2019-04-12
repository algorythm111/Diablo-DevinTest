using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_DATASET_FILE")]
    public partial class EMS_INTG_DATASET_FILE
    {
        [Key]
        public decimal DATASETFILEID { get; set; }

        public decimal DATASETID { get; set; }

        public decimal FILETYPEID { get; set; }

        [Required]
        [StringLength(500)]
        public string FILETEMPLATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_INTG_DATASET EMS_INTG_DATASET { get; set; }

        public virtual EMS_INTG_FILE_TYPE EMS_INTG_FILE_TYPE { get; set; }
    }
}
