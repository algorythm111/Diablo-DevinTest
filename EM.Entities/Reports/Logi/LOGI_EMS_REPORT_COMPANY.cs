using EM.Entities.Companies;
using EM.Entities.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports.Logi
{
    [Table("LOGI_EMS_REPORT_COMPANY")]
    public partial class LOGI_EMS_REPORT_COMPANY
    {
        [Key]
        [Column(Order = 0)]
        [Required]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        [Required]
        public decimal REPORTID { get; set; }

        [Key]
        [Column(Order = 2)]
        [Required]
        public decimal ROLEID { get; set; }

        public decimal USERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
       
        [StringLength(1)]
        public string REPORTPRIVILEGESYNCHEDTOLOGI { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual LOGI_EMS_REPORT LOGI_EMS_REPORT { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

    }

}
