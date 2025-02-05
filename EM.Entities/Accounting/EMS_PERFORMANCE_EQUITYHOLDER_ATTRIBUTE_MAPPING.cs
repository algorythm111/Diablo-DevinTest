using EM.Entities.EquityHolderAttribute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Accounting;

namespace EM.Entities.Plans
{
    [Table("EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING")]
    public class EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING
    {
        [Key]
        [Column(Order = 0)]
        public decimal EMSPERFORMANCEFLAGID { get; set; }

        [Key]
        [Column(Order = 1)]
        public long EQUITYHOLDERATTRIBUTEID { get; set; }

        [Key]
        [Column(Order = 2)]
        public string EQUITYHOLDERATTRIBUTEVALUE { get; set; }

        [ForeignKey("EMSPERFORMANCEFLAGID")]
        public virtual EMS_PERFORMANCE_FLAG EMS_EXPECTED_VEST_FACTOR { get; set; }

        [ForeignKey("EQUITYHOLDERATTRIBUTEID")]
        public virtual EMS_EQUITYHOLDER_ATTRIBUTE EMS_EQUITYHOLDER_ATTRIBUTE
        {
            get; set;
        }
    }
}
