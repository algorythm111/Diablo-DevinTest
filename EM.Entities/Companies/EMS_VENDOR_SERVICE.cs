using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_VENDOR_SERVICE")]
    public partial class EMS_VENDOR_SERVICE
    {
        public EMS_VENDOR_SERVICE()
        {
            EMS_VENDOR_COMPANY = new HashSet<EMS_VENDOR_COMPANY>();
        }

        public decimal ID { get; set; }

        [Required]
        [StringLength(25)]
        public string SERVICENAME { get; set; }

        [StringLength(255)]
        public string SERVICEDESCRIPTION { get; set; }

        [Required]
        [StringLength(255)]
        public string SERVICEENDPOINTURL { get; set; }

        [StringLength(255)]
        public string SERVICEAPIKEY { get; set; }

        [Required]
        [StringLength(25)]
        public string STATUS { get; set; }

        [StringLength(25)]
        public string VERSION { get; set; }

        [Required]
        [StringLength(25)]
        public string SERVICETYPE { get; set; }

        public virtual ICollection<EMS_VENDOR_COMPANY> EMS_VENDOR_COMPANY { get; set; }
    }
}
