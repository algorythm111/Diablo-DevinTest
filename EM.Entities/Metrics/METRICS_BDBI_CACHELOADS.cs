using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Metrics
{
    [Table("METRICS_BDBI_CACHELOADS")]
    public partial class METRICS_BDBI_CACHELOADS
    {
        [Key]
        [Column(Order=0)]
        public decimal CONNECTORID { get; set; }
        [Key]
        [Column(Order = 1)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(30)]
        public string TABLENAME { get; set; }
        public DateTime? LOADCOMPLETETTIME { get; set; }
        [Key]
        [Column(Order = 3)]
        public System.DateTime LOADSTARTTIME { get; set; }
        public decimal? LOADTIME { get; set; }
    }
}
