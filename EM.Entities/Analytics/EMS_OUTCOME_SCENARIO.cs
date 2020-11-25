using EM.BusinessLogic.Interfaces;
using EM.Entities.Companies;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EM.Entities.Analytics
{
    [Table("EMS_OUTCOME_SCENARIO")]
    public class EMS_OUTCOME_SCENARIO
    {
        [Key]
        public decimal SCENARIOID { get; set; }
        public string SCENARIOTYPE { get; set; }
        public decimal COMPANYID { get; set; }
        public BS__EMS_COMPANY COMPANY { get; set; }
        public string SCENARIODESCRIPTION { get; set; }
        [StringLength(55)]
        public string SCENARIONAME { get; set; }
        public decimal ENTERPRISEVALUE { get; set; }
        public decimal? INVESTORBUYINVALUE { get; set; }
        public DateTime? EXITDATE { get; set; }
        public decimal? CREATEDBYUSERID { get; set; }
        public BS__EMS_USER CREATEDBYUSER { get; set; }
        public DateTime? CREATEDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public BS__EMS_USER LASTMODUSER { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }

        public ICollection<EMS_SCENARIO_ADJUSTMENT> SCENARIO_ADJUSTMENTS { get; set; } = new HashSet<EMS_SCENARIO_ADJUSTMENT>();

        public ICollection<EMS_OUTCOME_SCENARIO_LINK> EMS_OUTCOME_SCENARIO_LINKS { get; set; } = new HashSet<EMS_OUTCOME_SCENARIO_LINK>();
    }
}
