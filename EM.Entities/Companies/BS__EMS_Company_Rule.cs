using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using EM.Entities.Awards;
using EM.Entities.Plans;

namespace EM.Entities.Companies
{
    [Table("BS__EMS_COMPANY_RULE")]
    public partial class BS__EMS_COMPANY_RULE
    {
        [Key]
        public Guid RULEUID { get; set; }

        [Required]
        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(10)]
        public string RULEID { get; set; }

        [StringLength(10)]
        public string AGERANGEFROM { get; set; }

        [StringLength(10)]
        public string AGERANGETO { get; set; }

        [StringLength(10)]
        public string YEARSOFSERVICEFROM { get; set; }

        [StringLength(10)]
        public string YEARSOFSERVICETO { get; set; }

        [StringLength(10)]
        public string GRANTHOLDINGPERIODFROM { get; set; }

        [StringLength(10)]
        public string GRANTHOLDINGPERIODTO { get; set; }

        [Required]
        [StringLength(1)]
        public string APPLYTOTAXFICARE { get; set; }

        [Required]
        [StringLength(1)]
        public string APPLYTOFRRE { get; set; }

        [Required]
        [StringLength(1)]
        public string ISDELETED { get; set; }

        [Required]
        public DateTime CREATIONDATE { get; set; } = DateTime.Now;

        [Required]
        public decimal CREATEDBYUSERID { get; set; }

        [Required]
        public decimal LASTMODUSERID { get; set; }

        [Required]
        public DateTime LASTMODDATETIME { get; set; } = DateTime.Now;

        [ForeignKey("COMPANYID")]
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_RULE_GRANT_TYPE_MAPPING> BS__EMS_RULE_GRANT_TYPE_MAPPING { get; set; }
    }
}
