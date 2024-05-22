using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_FILE_FILTER")]
    public partial class EMS_COMPANY_FILE_FILTER
    {
        [Key]
        public decimal COMPANYFILEFILTERID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(250)]
        public string FILTERNAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [Required]
        [StringLength(25)]
        public string FILTERTYPE { get; set; }

        [Required]
        [StringLength(50)]
        public string FILTERCATEGORY { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string ACTIVEFLAG { get; set; }

        public DateTime? GRANTDATESTART { get; set; }

        public DateTime? GRANTDATEEND { get; set; }

        public string BRANCHES { get; set; }

        public string COMPENSATIONSOURCES { get; set; }

        public string DEPARTMENTS { get; set; }

        public string SECTIONS { get; set; }

        public string SECURITYHOLDERCATEGORIES { get; set; }

        public string SUBSIDIARIES { get; set; }

        public string USERCODE1 { get; set; }

        public string USERCODE2 { get; set; }

        public string USERCODE3 { get; set; }

        public string USERCODE4 { get; set; }

        public string USERCODE5 { get; set; }

        public string USERCODE6 { get; set; }

        public string USERCODE7 { get; set; }

        public string USERCODE8 { get; set; }

        public string USERCODE9 { get; set; }

        public string USERCODE10 { get; set; }

        public string PLANS { get; set; }

        public string AWARDTYPES { get; set; }

        public string AWARDLABELS { get; set; }

        public string GRANTSTATUSES { get; set; }

        public string GRANTFIELD1 { get; set; }
    }
}
