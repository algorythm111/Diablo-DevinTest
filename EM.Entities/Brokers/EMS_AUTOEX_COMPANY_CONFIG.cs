using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_AUTOEX_COMPANY_CONFIG")]
    public partial class EMS_AUTOEX_COMPANY_CONFIG
    {
        [Key]
        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(100)]
        public string FTPADDRESS { get; set; }

        [Required]
        [StringLength(25)]
        public string FTPPASSWORD { get; set; }

        public decimal? DEFAULTFILTERID { get; set; }

        [Required]
        [StringLength(25)]
        public string FTPUSERNAME { get; set; }

        [Required]
        [StringLength(1)]
        public string FTPSFLAG { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_AUTOEX_COMPANY_FILTER EMS_AUTOEX_COMPANY_FILTER { get; set; }
    }
}
