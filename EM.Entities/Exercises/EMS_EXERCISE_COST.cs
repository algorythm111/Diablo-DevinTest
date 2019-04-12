using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_EXERCISE_COST")]
    public partial class EMS_EXERCISE_COST
    {
        [Key]
        [Column(Order = 0)]
        public decimal EXERCISEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal EXERCISECOSTID { get; set; }

        public decimal AMOUNT { get; set; }

        [Required]
        [StringLength(1)]
        public string CHARGEPARTICIPANTFLAG { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1)]
        public string BRKSIDEONLYFLAG { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(1)]
        public string OVERRIDEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string RATEORAMOUNT { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }

        public virtual EMS_EXERCISE_COST_TYPE EMS_EXERCISE_COST_TYPE { get; set; }
    }
}
