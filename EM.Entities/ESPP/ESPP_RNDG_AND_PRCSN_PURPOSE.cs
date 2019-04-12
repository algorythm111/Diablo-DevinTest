using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ESPP
{
    [Table("ESPP_RNDG_AND_PRCSN_PURPOSE")]
    public partial class ESPP_RNDG_AND_PRCSN_PURPOSE
    {
        public ESPP_RNDG_AND_PRCSN_PURPOSE()
        {
            ESPP_RNDG_AND_PRCSN = new HashSet<ESPP_RNDG_AND_PRCSN>();
        }

        [Key]
        public decimal PURPOSEID { get; set; }

        [Required]
        [StringLength(50)]
        public string PURPOSE { get; set; }

        public virtual ICollection<ESPP_RNDG_AND_PRCSN> ESPP_RNDG_AND_PRCSN { get; set; }
    }
}
