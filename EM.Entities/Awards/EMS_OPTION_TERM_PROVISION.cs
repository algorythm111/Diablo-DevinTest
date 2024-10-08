using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Awards
{
    [Table("EMS_OPTION_TERM_PROVISION")]
    public partial class EMS_OPTION_TERM_PROVISION
    {
        [Key]
        [Column(Order = 0)]
        public decimal GRANTID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal TERMINATIONTYPELOOKUPID { get; set; }

        public int TERMEXPDAYS { get; set; }
        
        public int TERMEXPMOS { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }

        [ForeignKey(nameof(TERMINATIONTYPELOOKUPID))]
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
