using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_COLUMN_GROUP")]
    public partial class EMS_REPORT_COLUMN_GROUP
    {
        public EMS_REPORT_COLUMN_GROUP()
        {
            EMS_REPORT_ROLE_VISIBILITY = new HashSet<EMS_REPORT_ROLE_VISIBILITY>();
            EMS_REPORT_GROUP_VISIBILITY = new HashSet<EMS_REPORT_GROUP_VISIBILITY>();
        }

        [Key]
        public decimal GROUPID { get; set; }

        [Required]
        [StringLength(50)]
        public string GROUPNAME { get; set; }

        [Required]
        [StringLength(4000)]
        public string COLUMNLIST { get; set; }

        public virtual ICollection<EMS_REPORT_ROLE_VISIBILITY> EMS_REPORT_ROLE_VISIBILITY { get; set; }

        public virtual ICollection<EMS_REPORT_GROUP_VISIBILITY> EMS_REPORT_GROUP_VISIBILITY { get; set; }
    }
}
