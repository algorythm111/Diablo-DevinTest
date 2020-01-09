using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Audits
{
    [Table("AH_AUDIT_TYPE_NODE")]
    public partial class AH_AUDIT_TYPE_NODE
    {
        public AH_AUDIT_TYPE_NODE()
        {
            AH_AUDIT_JOIN_INFO_LIST = new HashSet<AH_AUDIT_JOIN_INFO>();
        }
        [Key]
        public decimal NODEID { get; set; }
        public decimal TYPEID { get; set; }
        public decimal? PARENTNODEID { get; set; }
        public string NAME { get; set; }
        public string TABLENAME { get; set; }
        public string AUDITTABLENAME { get; set; }
        public string FILTERS { get; set; }
        public string KEYS { get; set; }
        public string PARENTJOIN { get; set; }
        [StringLength(1)]
        public string ISCOMPANYFILTER { get; set; }
        public virtual ICollection<AH_AUDIT_JOIN_INFO> AH_AUDIT_JOIN_INFO_LIST { get; set; }
        public virtual AH_AUDIT_TYPE TYPE { get; set; }
        public virtual AH_AUDIT_TYPE_NODE PARENTNODE { get; set; }
        public virtual ICollection<AH_AUDIT_TYPE_NODE> CHILDRENNODES { get; set; }
    }
}
