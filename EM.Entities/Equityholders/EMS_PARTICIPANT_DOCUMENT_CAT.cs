using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_PARTICIPANT_DOCUMENT_CAT")]
    public partial class EMS_PARTICIPANT_DOCUMENT_CAT
    {
        public EMS_PARTICIPANT_DOCUMENT_CAT()
        {
            EMS_PARTICIPANT_DOCUMENT = new HashSet<EMS_PARTICIPANT_DOCUMENT>();
        }

        [Key]
        public decimal CATEGORYID { get; set; }

        [Required]
        [StringLength(50)]
        public string CATEGORY { get; set; }

        [Required]
        [StringLength(10)]
        public string PREFIX { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_DOCUMENT> EMS_PARTICIPANT_DOCUMENT { get; set; }
    }
}
