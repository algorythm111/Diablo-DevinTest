using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Users;

namespace EM.Entities.Reports.Logi
{
    [Table("LOGI_EMS_REPORT_COMPANY_MAP")]
    public partial class LOGI_EMS_REPORT_COMPANY_MAP
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        [Required]
        public decimal REPORTID { get; set; }

        [Required]
        public decimal COMPANYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual LOGI_EMS_REPORT LOGI_EMS_REPORT { get; set; }
    }
}
