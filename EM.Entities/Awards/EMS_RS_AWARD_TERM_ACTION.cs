using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_AWARD_TERM_ACTION")]
    public partial class EMS_RS_AWARD_TERM_ACTION
    {
        [Key]
        [Column(Order = 0)]
        public decimal RSAWARDID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal TERMINATIONTYPELOOKUPID { get; set; }

        [Required]
        [StringLength(1)]
        public string TERMINATIONACTION { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
