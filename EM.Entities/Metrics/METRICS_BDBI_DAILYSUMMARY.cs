using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Metrics
{
    [Table("METRICS_BDBI_DAILYSUMMARY")]
    public partial class METRICS_BDBI_DAILYSUMMARY
    {
        [Key]
        public System.DateTime TIMESEGMENT { get; set; }
        public decimal? QUEUELENGTH { get; set; }
    }
}
