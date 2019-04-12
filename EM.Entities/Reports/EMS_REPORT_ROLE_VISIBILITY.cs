using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_ROLE_VISIBILITY")]
    public partial class EMS_REPORT_ROLE_VISIBILITY
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal GROUPID { get; set; }

        [Required]
        [StringLength(1)]
        public string ISVISIBLE { get; set; }

        public virtual BS__EMS_COMPANY_ROLE BS__EMS_COMPANY_ROLE { get; set; }

        public virtual EMS_REPORT_COLUMN_GROUP EMS_REPORT_COLUMN_GROUP { get; set; }
    }
}
