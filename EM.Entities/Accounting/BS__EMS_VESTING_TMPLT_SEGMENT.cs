using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting
{
    [Table("BS__EMS_VESTING_TMPLT_SEGMENT")]
    public partial class BS__EMS_VESTING_TMPLT_SEGMENT
    {
        [Key]
        [Column(Order = 0)]
        public decimal VESTINGTEMPLATEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal SEGMENTID { get; set; }

        public decimal? PERCENTVESTED { get; set; }

        [StringLength(1)]
        public string UNITTYPE { get; set; }

        public decimal? NBRUNITS { get; set; }

        [StringLength(1)]
        public string FREQUENCY { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_VESTING_TEMPLATE BS__EMS_VESTING_TEMPLATE { get; set; }
    }
}
