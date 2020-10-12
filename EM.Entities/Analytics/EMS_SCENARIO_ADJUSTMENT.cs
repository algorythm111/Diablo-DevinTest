using EM.BusinessLogic.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Analytics
{
    [Table("EMS_SCENARIO_ADJUSTMENT")]
    public class EMS_SCENARIO_ADJUSTMENT
    {
        [Key]
        public decimal ADJUSTMENTID { get; set; }
        public decimal SCENARIOID { get; set; }
        public virtual EMS_OUTCOME_SCENARIO OUTCOME_SCENARIO { get; set; }
        public string ADJUSTMENTNAME { get; set; }
        public decimal ADJUSTMENTAMOUNT { get; set; }

    }
}
