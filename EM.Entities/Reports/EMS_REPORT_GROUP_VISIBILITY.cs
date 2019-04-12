using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_GROUP_VISIBILITY")]
    public partial class EMS_REPORT_GROUP_VISIBILITY
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal GROUPID { get; set; }

        [Required]
        [StringLength(1)]
        public string ISVISIBLEDEFAULT { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }

        public virtual EMS_REPORT_COLUMN_GROUP EMS_REPORT_COLUMN_GROUP { get; set; }
    }
}
