using EM.Entities.EquityHolderAttribute;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EM.Entities.Accounting
{
    [Table("EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING")]
    public partial class EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING
    {
        [Key]
        [Column(Order = 0)]
        public decimal PERFORMANCEFACTORID { get; set; }

        [Key]
        [Column(Order = 1)]
        public long EQUITYHOLDERATTRIBUTEID { get; set; }

        [Key]
        [Column(Order = 2)]
        public string EQUITYHOLDERATTRIBUTEVALUE { get; set; }

        [ForeignKey("PERFORMANCEFACTORID")]
        public virtual EMS_CE_PERFORMANCE EMS_CE_PERFORMANCE { get; set; }

        [ForeignKey("EQUITYHOLDERATTRIBUTEID")]
        public virtual EMS_EQUITYHOLDER_ATTRIBUTE EMS_EQUITYHOLDER_ATTRIBUTE { get; set; }
    }
}