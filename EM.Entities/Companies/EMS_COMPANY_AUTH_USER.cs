using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_AUTH_USER")]
    public partial class EMS_COMPANY_AUTH_USER
    {
        [Key]
        public decimal USERAUTHID { get; set; }

        public decimal AUTHORIZATIONID { get; set; }

        [Required]
        [StringLength(200)]
        public string FIRSTNAME { get; set; }

        [Required]
        [StringLength(200)]
        public string LASTNAME { get; set; }

        [Required]
        [StringLength(25)]
        public string EQUITYHOLDERCODE { get; set; }

        [Required]
        [StringLength(200)]
        public string AUTH1VALUE { get; set; }

        [StringLength(200)]
        public string AUTH2VALUE { get; set; }

        [StringLength(200)]
        public string AUTH3VALUE { get; set; }

        [StringLength(200)]
        public string AUTH4VALUE { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? ELIGIBILITYID { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUSCODE { get; set; }

        [StringLength(50)]
        public string IPADDRESS { get; set; }

        public virtual EMS_COMPANY_AUTH EMS_COMPANY_AUTH { get; set; }

        public virtual ESPP_ELIGIBILITY ESPP_ELIGIBILITY { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
