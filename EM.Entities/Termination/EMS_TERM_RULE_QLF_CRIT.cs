using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_QLF_CRIT")]
    public partial class EMS_TERM_RULE_QLF_CRIT
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CRITERIAID { get; set; }

        [Required]
        [MaxLength(100)]
        [Index(IsUnique = true)]
        public string CRITERIAKEY { get; set; }

        [Required]
        [MaxLength(255)]
        public string DISPLAYVALUE { get; set; }

        [Required]
        [MaxLength(50)]
        public string DATATYPE { get; set; }
    }
}
