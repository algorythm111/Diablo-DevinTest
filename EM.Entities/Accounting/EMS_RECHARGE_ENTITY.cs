using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Lookups;

namespace EM.Entities.Accounting
{
    [Table("EMS_RECHARGE_ENTITY")]
    public partial class EMS_RECHARGE_ENTITY
    {
        [Key]
        public decimal LOOKUPID { get; set; }

        [StringLength(1)]
        public string RECHARGEELIGIGLE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
