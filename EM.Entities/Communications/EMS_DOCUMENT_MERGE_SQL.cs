using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Communications
{
    [Table("EMS_DOCUMENT_MERGE_SQL")]
    public partial class EMS_DOCUMENT_MERGE_SQL
    {
        [Key]
        public int DOCUMENTMERGEID { get; set; }

        [Required]
        [StringLength(1)]
        public string MERGESQL { get; set; }

        [Required]
        [StringLength(1)]
        public string BEGINMARKER { get; set; }

        [Required]
        [StringLength(1)]
        public string ENDMARKER { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public int LASTMODUSERID { get; set; }



    }
}
