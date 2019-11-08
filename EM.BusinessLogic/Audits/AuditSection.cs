using System.Collections.Generic;

namespace EM.BusinessLogic.Audits
{
    public class AuditSection
    {
        public AuditType type { get; set; }
        public List<AuditNode> nodeList { get; set; }
    }
}
