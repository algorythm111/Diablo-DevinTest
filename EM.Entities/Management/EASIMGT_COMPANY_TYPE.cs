using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Management
{
    [Table("EASIMGT_COMPANY_TYPE")]
    public partial class EASIMGT_COMPANY_TYPE
    {
        public EASIMGT_COMPANY_TYPE()
        {
            BS__EMS_COMPANY = new HashSet<BS__EMS_COMPANY>();
        }

        [Key]
        public decimal COMPANYTYPEID { get; set; }

        [StringLength(25)]
        public string COMPANYTYPE { get; set; }

        public virtual ICollection<BS__EMS_COMPANY> BS__EMS_COMPANY { get; set; }
    }
}
