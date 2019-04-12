using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_ALLOWABLE_LOGIN_IP_ADDR")]
    public partial class EMS_ALLOWABLE_LOGIN_IP_ADDR
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ROLEID { get; set; }

        [StringLength(20)]
        public string ALLOWABLELOGINIPADDRESS { get; set; }
    }
}
