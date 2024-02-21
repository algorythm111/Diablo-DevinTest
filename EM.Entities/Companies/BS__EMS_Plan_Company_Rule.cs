using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using EM.Entities.Awards;
using EM.Entities.Plans;

namespace EM.Entities.Companies
{
    [Table("BS__EMS_PLAN_COMPANY_RULE")]
    public partial class BS__EMS_PLAN_COMPANY_RULE
    {
        [Key]
        [Column(Order = 0)]
        public Guid RULEUID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Required]
        public decimal PRIORITYOFRULE { get; set; }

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

        [ForeignKey("RULEUID")]
        public virtual BS__EMS_COMPANY_RULE BS__EMS_Company_Rule { get; set; }

        [ForeignKey("STOCKOPTIONPLANID")]
        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
