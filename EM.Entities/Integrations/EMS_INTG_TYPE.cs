using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_TYPE")]
    public partial class EMS_INTG_TYPE
    {
        public EMS_INTG_TYPE()
        {
            EMS_INTG = new HashSet<EMS_INTG>();
        }

        [Key]
        public decimal INTGTYPEID { get; set; }

        [Required]
        [StringLength(100)]
        public string INTGTYPENAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_INTG> EMS_INTG { get; set; }
    }
}
