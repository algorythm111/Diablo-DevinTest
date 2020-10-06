using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EM.Entities.Analytics
{
    [Table("EMS_CLIENT_OUTCOME_SCENARIO")]
    public class EMS_CLIENT_OUTCOME_SCENARIO
    {
        [Key]
        public decimal SCENARIOID { get; set; }
        public decimal COMPANYID { get; set; }
        public string SCENARIODESCRIPTION { get; set; }
        public string SCENARIONAME { get; set; }
        public decimal ENTERPRISEVALUE { get; set; }
        public DateTime? EXITDATE { get; set; }
        public decimal? CREATEDBYUSERID { get; set; }
        public DateTime? CREATEDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
    }
}
