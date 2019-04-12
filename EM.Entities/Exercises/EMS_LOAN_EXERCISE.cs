using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;

namespace EM.Entities.Exercises
{
    [Table("EMS_LOAN_EXERCISE")]
    public partial class EMS_LOAN_EXERCISE
    {
        [Key]
        [Column(Order = 0)]
        public decimal LOANID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal EXERCISEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }

        public virtual EMS_LOAN EMS_LOAN { get; set; }
    }
}
