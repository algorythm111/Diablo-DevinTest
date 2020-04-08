using System;

namespace EM.Entities.Exercises
{
    public partial class EMS_EXERCISE_TRANSACTION
    {
        public decimal ID { get; set; }
        public decimal EXERCISEID { get; set; }
        public decimal? PARENTID { get; set; }
        public DateTime CREATEDDATE { get; set; }
        public string FUNDING { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }
    }
}
