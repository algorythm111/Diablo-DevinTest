using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_TIER_SCHEDULE_TYPE")]
    public partial class EMS_TIER_SCHEDULE_TYPE
    {
        [Key]
        public decimal TIERTYPEID { get; set; }
        [StringLength(20)]
        public string TIERTYPECODE { get; set; }
        [StringLength(200)]
        public string TIERTYPEDESC { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
    }
}
