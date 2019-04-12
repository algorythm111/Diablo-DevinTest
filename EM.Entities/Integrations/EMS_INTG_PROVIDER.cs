using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_PROVIDER")]
    public partial class EMS_INTG_PROVIDER
    {
        public EMS_INTG_PROVIDER()
        {
            EMS_INTG = new HashSet<EMS_INTG>();
        }

        [Key]
        public decimal PROVIDERID { get; set; }

        [Required]
        [StringLength(100)]
        public string PROVIDERNAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_INTG> EMS_INTG { get; set; }
    }
}
