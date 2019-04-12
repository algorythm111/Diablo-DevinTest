using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_PSU_PLAN_PARAMETERS")]
    public partial class EMS_PSU_PLAN_PARAMETERS
    {
        [Key]
        public decimal EMSPLANID { get; set; }

        public decimal? PERFORMANCEYEARS { get; set; }

        public decimal? PAYOUTYEARS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_PLAN EMS_PLAN { get; set; }
    }
}
