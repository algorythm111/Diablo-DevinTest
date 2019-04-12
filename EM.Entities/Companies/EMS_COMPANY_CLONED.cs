using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_CLONED")]
    public partial class EMS_COMPANY_CLONED
    {
        [Key]
        public decimal COMPANYID_PREV { get; set; }

        [Required]
        [StringLength(12)]
        public string CLIENTCOMPANYID_PREV { get; set; }

        public decimal COMPANYID_NEW { get; set; }

        [Required]
        [StringLength(1)]
        public string BLACKOUT_INDICATOR { get; set; }

        [Required]
        [StringLength(50)]
        public string JOBREQUESTER { get; set; }

        public DateTime CREATEDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [StringLength(1000)]
        public string LASTMODSYSCONTEXT { get; set; }

        [StringLength(1)]
        public string NEWDATALOADED { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
