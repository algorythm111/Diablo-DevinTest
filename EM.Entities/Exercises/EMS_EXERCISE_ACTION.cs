using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_EXERCISE_ACTION")]
    public partial class EMS_EXERCISE_ACTION
    {
        [Key]
        [Column(Order = 0)]
        public decimal EXERCISEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ACTIONTYPEID { get; set; }

        public decimal USERID { get; set; }

        public decimal ROLEID { get; set; }

        public DateTime ACTIONDATE { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }

        public virtual EMS_EXERCISE_ACTION_TYPE EMS_EXERCISE_ACTION_TYPE { get; set; }
    }
}
