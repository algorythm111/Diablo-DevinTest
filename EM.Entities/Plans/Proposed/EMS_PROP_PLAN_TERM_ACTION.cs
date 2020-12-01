using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Plans
{
    [Table("EMS_PROP_PLAN_TERM_ACTION")]
    public class EMS_PROP_PLAN_TERM_ACTION
    {
        [Key]
        [Column(Order = 0)]
        public decimal PROPOSEDPLANID { get; set; }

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

        public virtual EMS_PROPOSED_PLAN EMS_PROPOSED_PLAN { get; set; }
    }
}
