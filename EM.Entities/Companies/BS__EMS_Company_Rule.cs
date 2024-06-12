using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using EM.Entities.Awards;
using EM.Entities.Plans;
using EM.Entities.Analytics;

namespace EM.Entities.Companies
{
    [Table("BS__EMS_COMPANY_RULE")]
    public partial class BS__EMS_COMPANY_RULE
    {
        [Key]
        public Guid RULEUID { get; set; }

        [Required]
        public decimal? COMPANYID { get; set; }

        [Required]
        [StringLength(10)]
        public string RULEID { get; set; }

        [StringLength(1)]
        public string AGERANGETYPE { get; set; }

        public decimal? AGERANGEFROM { get; set; }

        public decimal? AGERANGETO { get; set; }

        [StringLength(1)]
        public string YEARSOFSERVICETYPE { get; set; }

        public decimal? YEARSOFSERVICEFROM { get; set; }

        public decimal? YEARSOFSERVICETO { get; set; }

        [StringLength(1)]
        public string GRANTHOLDINGPERIODTYPE { get; set; }

        public decimal? GRANTHOLDINGPERIODFROM { get; set; }

        public decimal? GRANTHOLDINGPERIODTO { get; set; }

        public DateTime? GRANTDATE { get; set; }

        [StringLength(1)]
        public string GRANTDATESELECTIONTYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string APPLYTOTAXATIONRE { get; set; }

        [Required]
        [StringLength(1)]
        public string APPLYTOFRRE { get; set; }

        [Required]
        [StringLength(1)]
        public string ISDELETED { get; set; }

        [Required]
        public DateTime CREATIONDATE { get; set; } = DateTime.Now;

        [Required]
        public decimal? CREATEDBYUSERID { get; set; }

        [Required]
        public decimal? LASTMODUSERID { get; set; }

        [Required]
        public DateTime LASTMODDATETIME { get; set; } = DateTime.Now;

        public decimal? AGERANGEDERIVATION { get; set; }

        [StringLength(1)]
        public string AGERANGETYPEDERIVATION { get; set; }

        public decimal? YEARSOFSERVICEDERIVATION { get; set; }

        [StringLength(1)]
        public string YEARSOFSERVICETYPEDERIVATION { get; set; }

        public decimal? GRANTHOLDINGPERIODDERIVATION { get; set; }

        [StringLength(1)]
        public string GRANTHOLDINGPERIODTYPEDERIVATION { get; set; }

        [ForeignKey("COMPANYID")]
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_PLAN_COMPANY_RULE> BS__EMS_PLAN_COMPANY_RULE { get; set; }

        public virtual ICollection<BS__EMS_RULE_GRANT_TYPE_MAPPING> BS__EMS_RULE_GRANT_TYPE_MAPPING { get; set; }

        public virtual ICollection<BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING> BS__EMS_RULE_PA_MAPPING { get; set; }
        
        public virtual ICollection<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT_RE { get; set; }
        public virtual ICollection<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT_TaxRE { get; set; }


    }
}
