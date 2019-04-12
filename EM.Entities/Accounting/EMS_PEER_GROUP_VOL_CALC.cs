using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Companies;

namespace EM.Entities.Accounting
{
    [Table("EMS_PEER_GROUP_VOL_CALC")]
    public partial class EMS_PEER_GROUP_VOL_CALC
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EMS_PEER_GROUP_VOL_CALC()
        {
            EMS_PEER_GRP_CALC_TICKERS = new HashSet<EMS_PEER_GRP_CALC_TICKERS>();
        }

        [Key]
        public decimal PEERGROUPVOLCALCID { get; set; }

        public decimal COMPANYID { get; set; }

        public DateTime CALCULATIONASOFDATE { get; set; }

        public decimal LOOKBACKPERIOD { get; set; }

        [Required]
        [StringLength(2)]
        public string FREQUENCY { get; set; }

        public DateTime BEGINDATE { get; set; }

        public DateTime ENDDATE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_PEER_GRP_CALC_TICKERS> EMS_PEER_GRP_CALC_TICKERS { get; set; }
    }
}
