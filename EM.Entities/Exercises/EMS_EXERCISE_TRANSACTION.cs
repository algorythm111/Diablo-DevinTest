using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_EXERCISE_TRANSACTION")]
    public partial class EMS_EXERCISE_TRANSACTION
    {
        [Key, Column(Order = 0)]
        public decimal ID { get; set; }
        [Key, Column(Order = 1)]
        public decimal EXERCISEID { get; set; }
        public decimal? PARENTID { get; set; }
        public DateTime CREATEDDATE { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }

    }
}
