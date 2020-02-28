using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_COMPANY_BROKER_TIER")]
    public partial class EMS_COMPANY_BROKER_TIER
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYBROKERID { get; set; }
        public decimal TIERTYPEID { get; set; }
        [Key]
        [Column(Order = 1)]
        public decimal TIERSCHEDULEID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public virtual EMS_TIER_SCHEDULE_TYPE EMS_TIER_SCHEDULE_TYPE { get; set; }
       // public virtual ICollection<EMS_TIER_SCHEDULE> EMS_TIER_SCHEDULES { get; set; }
    }
}
