using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_TAX_PAYMENT_METHOD_TYPE")]
    public partial class EMS_TAX_PAYMENT_METHOD_TYPE
    {
        public EMS_TAX_PAYMENT_METHOD_TYPE()
        {
            EMS_RS_TAX_PMNT_METHOD = new HashSet<EMS_RS_TAX_PMNT_METHOD>();
            EMS_PROP_RS_TAX_PMNT_METHOD = new HashSet<EMS_PROP_RS_TAX_PMNT_METHOD>();
        }

        [Key]
        public decimal TAXPAYMENTMETHODID { get; set; }

        [StringLength(50)]
        public string TAXPAYMENTMETHODDESCRIPTION { get; set; }

        [StringLength(10)]
        public string TAXPAYMENTMETHOD { get; set; }

        public virtual ICollection<EMS_RS_TAX_PMNT_METHOD> EMS_RS_TAX_PMNT_METHOD { get; set; }
        public virtual ICollection<EMS_PROP_RS_TAX_PMNT_METHOD> EMS_PROP_RS_TAX_PMNT_METHOD { get; set; }
    }
}
