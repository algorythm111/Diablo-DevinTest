using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Audits
{
    [Table("AH_AUDIT_JOIN_INFO")]
    public partial class AH_AUDIT_JOIN_INFO
    {
        [Key]
        public decimal ID { get; set; }
        public decimal NODEID { get; set; }
        public string ALIAS { get; set; }
        public string TABLENAME { get; set; }
        public string AUDITTABLENAME { get; set; }
        public string DEFAULTSELECT { get; set; }
        public string JOINSTRING { get; set; }
        public string OVERRIDEAUDITJOIN { get; set; }
        public virtual AH_AUDIT_TYPE_NODE AH_AUDIT_TYPE_NODE { get; set; }
    }
}
