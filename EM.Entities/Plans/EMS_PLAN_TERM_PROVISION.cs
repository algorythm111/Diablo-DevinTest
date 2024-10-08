using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Plans
{
    [Table("EMS_PLAN_TERM_PROVISION")]
    public partial class EMS_PLAN_TERM_PROVISION
    {
        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(25)]
        public string AWARDTYPECODE { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal TERMINATIONTYPELOOKUPID { get; set; }

        public int TERMEXPDAYS { get; set; }

        public int TERMEXPMOS { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        [ForeignKey(nameof(TERMINATIONTYPELOOKUPID))]
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
