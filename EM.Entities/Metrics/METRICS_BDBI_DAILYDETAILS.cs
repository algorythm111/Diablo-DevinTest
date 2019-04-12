using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Metrics
{
    [Table("METRICS_BDBI_DAILYDETAIL")]
    public partial class METRICS_BDBI_DAILYDETAIL
    {
        [Key]
        public DateTime? TIMESEGMENT { get; set; }
        public decimal? CONNECTORCOMPANYID { get; set; }
        public decimal? COMPANYID { get; set; }
        public decimal? CONNECTORTYPEID { get; set; }

        [StringLength(10)]
        public String TRANSFERTYPECODE { get; set; }
        public DateTime? STARTTIME { get; set; }
        public DateTime? ENDTIME { get; set; }
        public decimal? PROCESSINGTIME { get; set; }
        public decimal? PROCESS { get; set; }
    }
}
