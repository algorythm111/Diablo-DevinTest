using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Audits
{
    [Table("AH_AUDIT_TYPE_NODE")]
    public partial class AH_AUDIT_TYPE_NODE
    {
        [Key]
        public decimal NODEID { get; set; }
        public decimal TYPEID { get; set; }
        public decimal? PARENTNODEID { get; set; }
        public string NAME { get; set; }
        public string TABLENAME { get; set; }
        public string FILTERS { get; set; }
        public virtual AH_AUDIT_TYPE AH_AUDIT_TYPE { get; set; }
    }
}
