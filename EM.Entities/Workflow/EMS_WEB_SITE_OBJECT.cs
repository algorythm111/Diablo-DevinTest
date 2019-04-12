using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_WEB_SITE_OBJECT")]
    public partial class EMS_WEB_SITE_OBJECT
    {
        public EMS_WEB_SITE_OBJECT()
        {
            EMS_WEB_SITE_OBJECT_CTL = new HashSet<EMS_WEB_SITE_OBJECT_CTL>();
        }

        [Key]
        public decimal OBJECTID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(100)]
        public string OBJECTGROUP { get; set; }

        [Required]
        [StringLength(1)]
        public string OBJECTTYPE { get; set; }

        [Required]
        [StringLength(100)]
        public string OBJECTKEY { get; set; }

        [Required]
        [StringLength(250)]
        public string OBJECTVALUE { get; set; }

        public virtual ICollection<EMS_WEB_SITE_OBJECT_CTL> EMS_WEB_SITE_OBJECT_CTL { get; set; }
    }
}