using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Menus
{
    [Table("EMS_API_ROUTE_SECURITY")]
    public partial class EMS_API_ROUTE_SECURITY
    {
        [Key]
        public decimal ROUTEID { get; set; }

        [Required]
        [StringLength(200)]
        public string ROUTE { get; set; }

        public decimal ROLEID { get; set; }

        [Required]
        [StringLength(1)]
        public string HTTPGET { get; set; }

        [Required]
        [StringLength(1)]
        public string HTTPPOST { get; set; }

        [Required]
        [StringLength(1)]
        public string HTTPPUT { get; set; }

        [Required]
        [StringLength(1)]
        public string HTTPDELETE { get; set; }
    }
}
