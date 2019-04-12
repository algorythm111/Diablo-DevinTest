using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ESPP
{
    [Table("ESPP_ENROLLMENT_PERIOD_CNTR")]
    public partial class ESPP_ENROLLMENT_PERIOD_CNTR
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal NEXTNUMBER { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }
    }
}
