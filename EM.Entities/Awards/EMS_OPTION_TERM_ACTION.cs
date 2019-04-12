using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_OPTION_TERM_ACTION")]
    public partial class EMS_OPTION_TERM_ACTION
    {
        [Key]
        [Column(Order = 0)]
        public decimal GRANTID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal TERMINATIONTYPELOOKUPID { get; set; }

        [Required]
        [StringLength(1)]
        public string TERMINATIONACTION { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
