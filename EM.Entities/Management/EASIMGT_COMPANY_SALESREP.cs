using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Management
{
    [Table("EASIMGT_COMPANY_SALESREP")]
    public partial class EASIMGT_COMPANY_SALESREP
    {
        public EASIMGT_COMPANY_SALESREP()
        {
            BS__EMS_COMPANY = new HashSet<BS__EMS_COMPANY>();
            EASIMGT_BROKER_REP = new HashSet<EASIMGT_BROKER_REP>();
            EASIMGT_SALESREP_PROD_COMRATE = new HashSet<EASIMGT_SALESREP_PROD_COMRATE>();
        }

        [Key]
        public decimal COMPANYSALESREPID { get; set; }

        [StringLength(25)]
        public string COMPANYSALESREPNAME { get; set; }

        public virtual ICollection<BS__EMS_COMPANY> BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EASIMGT_BROKER_REP> EASIMGT_BROKER_REP { get; set; }

        public virtual ICollection<EASIMGT_SALESREP_PROD_COMRATE> EASIMGT_SALESREP_PROD_COMRATE { get; set; }
    }
}
