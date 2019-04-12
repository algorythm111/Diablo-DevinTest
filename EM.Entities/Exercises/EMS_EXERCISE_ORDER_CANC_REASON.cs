using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_EXERCISE_ORDER_CANC_REASON")]
    public partial class EMS_EXERCISE_ORDER_CANC_REASON
    {
        public EMS_EXERCISE_ORDER_CANC_REASON()
        {
            BS__EMS_STOCK_OPTION_EXERCISE = new HashSet<BS__EMS_STOCK_OPTION_EXERCISE>();
            //EMS_FIX_ORDER = new HashSet<EMS_FIX_ORDER>();
            EMS_ORDER = new HashSet<EMS_ORDER>();
        }

        [Key]
        public decimal CANCELLATIONREASONID { get; set; }

        [Required]
        [StringLength(50)]
        public string CANCELLATIONREASON { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual ICollection<BS__EMS_STOCK_OPTION_EXERCISE> BS__EMS_STOCK_OPTION_EXERCISE { get; set; }

        //public virtual ICollection<EMS_FIX_ORDER> EMS_FIX_ORDER { get; set; }

        public virtual ICollection<EMS_ORDER> EMS_ORDER { get; set; }
    }
}
