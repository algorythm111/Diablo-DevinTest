using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_USER_PREFERENCE_TYPE")]
    public partial class EMS_USER_PREFERENCE_TYPE
    {
        public EMS_USER_PREFERENCE_TYPE()
        {
            EMS_USER_PREFERENCE = new HashSet<EMS_USER_PREFERENCE>();
        }

        [Key]
        public decimal USERPREFERENCETYPEID { get; set; }

        [Required]
        [StringLength(100)]
        public string USERPREFERENCEDESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_USER_PREFERENCE> EMS_USER_PREFERENCE { get; set; }
    }
}
