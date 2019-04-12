using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_EXERCISE_PARAMETER")]
    public partial class EMS_EXERCISE_PARAMETER
    {
        [Key]
        [Column(Order = 0)]
        public decimal EXERCISEID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string PARAMCODE { get; set; }

        [Required]
        [StringLength(200)]
        public string PARAMVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }
    }
}
