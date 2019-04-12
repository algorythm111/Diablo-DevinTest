using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_PLAN_TERM_ACTION")]
    public partial class EMS_PLAN_TERM_ACTION
    {
        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(25)]
        public string EMSAWARDTYPECODE { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal TERMINATIONTYPELOOKUPID { get; set; }

        [Required]
        [StringLength(1)]
        public string TERMINATIONACTION { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
