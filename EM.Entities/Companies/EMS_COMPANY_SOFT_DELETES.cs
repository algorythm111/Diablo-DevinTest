using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_SOFT_DELETES")]
    public partial class EMS_COMPANY_SOFT_DELETES
    {
        [Key]
        public decimal COMPANYBATCHSCHEDULEID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(50)]
        public string JOBREQUESTER { get; set; }

        [Required]
        [StringLength(1)]
        public string POSTEDFLAG { get; set; }

        public DateTime CREATEDATE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [StringLength(1000)]
        public string LASTMODSYSCONTEXT { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
