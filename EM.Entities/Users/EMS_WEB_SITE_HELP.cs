using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Users
{
    [Table("EMS_WEB_SITE_HELP")]
    public partial class EMS_WEB_SITE_HELP
    {
        [Key]
        public decimal HELPID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(400)]
        public string HELPKEY { get; set; }

        [StringLength(100)]
        public string HELPSUBKEY { get; set; }

        public decimal WIDTH { get; set; }

        public decimal HEIGHT { get; set; }

        [Required]
        [StringLength(100)]
        public string CONTENTTYPE { get; set; }

        public string CHARDATA { get; set; }

        public byte[] BINARYDATA { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
