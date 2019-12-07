using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Audits
{
    [Table("AH_AUDIT_TYPE")]
    public partial class AH_AUDIT_TYPE
    {
        [Key]
        public decimal TYPEID { get; set; }
        public decimal TYPEORDER { get; set; }
        public string TYPENAME { get; set; }
        [StringLength(1)]
        public string ISVISIBLE { get; set; }
    }
}
