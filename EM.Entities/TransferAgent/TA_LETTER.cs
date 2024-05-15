using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.TransferAgent
{
    [Table("TA_LETTER")]
    public partial class TA_LETTER
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LETTERID { get; set; }

        [ForeignKey(nameof(TA_LETTER_TEMPLATE))]
        public long TEMPLATEID { get; set; }

        [Required]
        [StringLength(255)]
        public string LETTERNAME { get; set; }

        [StringLength(3)]
        public string SCHEDULE { get; set; }

        [Required]
        public long CONTROLNUMBER { get; set; }

        [StringLength(10)]
        public string CONTROLNUMBERPREF { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime SYSENTRYDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public long LASTMODUSERID { get; set; }


        public virtual TA_LETTER_TEMPLATE TA_LETTER_TEMPLATE { get; set; }
    }
}
