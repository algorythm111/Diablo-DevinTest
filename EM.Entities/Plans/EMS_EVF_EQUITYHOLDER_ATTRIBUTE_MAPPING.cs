using EM.Entities.EquityHolderAttribute;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EM.Entities.Plans
{
    [Table("EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING")]
    public partial class EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING
    {
        [Key]
        [Column(Order = 0)]
        public decimal EXPECTEDVESTFACTORID { get; set; }

        [Key]
        [Column(Order = 1)]
        public long EQUITYHOLDERATTRIBUTEID { get; set; }

        [Key]
        [Column(Order = 2)]
        public string EQUITYHOLDERATTRIBUTEVALUE { get; set; }

        [ForeignKey("EXPECTEDVESTFACTORID")]
        public virtual EMS_EXPECTED_VEST_FACTOR EMS_EXPECTED_VEST_FACTOR { get; set; }

        [ForeignKey("EQUITYHOLDERATTRIBUTEID")]
        public virtual EMS_EQUITYHOLDER_ATTRIBUTE EMS_EQUITYHOLDER_ATTRIBUTE { get; set; }
    }
}