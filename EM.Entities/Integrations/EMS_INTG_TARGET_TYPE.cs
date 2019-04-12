using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_TARGET_TYPE")]
    public partial class EMS_INTG_TARGET_TYPE
    {
        public EMS_INTG_TARGET_TYPE()
        {
            EMS_INTG = new HashSet<EMS_INTG>();
        }

        [Key]
        public decimal INTGTARGETTYPEID { get; set; }

        [Required]
        [StringLength(50)]
        public string INTGTARGETTYPECODE { get; set; }

        [Required]
        [StringLength(100)]
        public string DISPLAYNAME { get; set; }

        [StringLength(1000)]
        public string DESCRIPTION { get; set; }

        [Required]
        [StringLength(25)]
        public string TARGETKEYNAME { get; set; }

        [Required]
        [StringLength(25)]
        public string ARCHIVEKEYNAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_INTG> EMS_INTG { get; set; }
    }
}
