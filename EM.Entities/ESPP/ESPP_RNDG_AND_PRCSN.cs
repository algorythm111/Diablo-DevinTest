using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ESPP
{
    [Table("ESPP_RNDG_AND_PRCSN")]
    public partial class ESPP_RNDG_AND_PRCSN
    {
        [Key]
        [Column(Order = 0)]
        public decimal PURPOSEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ESPPPLANID { get; set; }
        
        public decimal PRECISION { get; set; }

        public virtual ESPP_PLAN ESPP_PLAN { get; set; }

        public virtual ESPP_RNDG_AND_PRCSN_PURPOSE ESPP_RNDG_AND_PRCSN_PURPOSE { get; set; }
    }
}
