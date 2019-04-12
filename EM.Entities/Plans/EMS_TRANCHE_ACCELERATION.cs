using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.Equityholders;

namespace EM.Entities.Plans
{
    [Table("EMS_TRANCHE_ACCELERATION")]
    public partial class EMS_TRANCHE_ACCELERATION
    {
        [Key]
        public decimal TRANCHEACCID { get; set; }

        public decimal? GRANTID { get; set; }

        public decimal? RSAWARDID { get; set; }

        public decimal? PLANID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal RETELIGIBLEAGE { get; set; }

        public decimal TRANCHESTOACCELERATE { get; set; }

        [StringLength(5)]
        public string AWARDTYPECODE { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
