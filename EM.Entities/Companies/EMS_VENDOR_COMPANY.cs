using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_VENDOR_COMPANY")]
    public partial class EMS_VENDOR_COMPANY
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal VENDOR_SERVICE_ID { get; set; }

        [StringLength(45)]
        public string COMPANY_VENDOR_TOKEN { get; set; }

        [Required]
        [StringLength(128)]
        public string APIKEY { get; set; }

        [Required]
        [StringLength(25)]
        public string STATUS { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_VENDOR_SERVICE EMS_VENDOR_SERVICE { get; set; }
    }
}
