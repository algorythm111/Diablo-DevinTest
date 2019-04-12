using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Metrics
{
    [Table("METRICS_BDBI_FILETRANSFERS")]
    public partial class METRICS_BDBI_FILETRANSFERS
    {
        [Key]
        [Column(Order = 1)]
        public decimal CONNECTORCOMPANYID { get; set; }
        [Key]
        [Column(Order = 2)]
        public decimal COMPANYID { get; set; }
        [Key]
        [Column(Order = 3)]
        public decimal CONNECTORTYPEID { get; set; }
        [Key]
        [Column(Order = 4)]
        [StringLength(10)]
        public string TRANSFERTYPECODE { get; set; }
        [Key]
        [Column(Order = 0)]
        public System.DateTime STARTTIME { get; set; }
        public DateTime? ENDTIME { get; set; }
        public double? PROCESSINGTIME { get; set; }
    }
}
