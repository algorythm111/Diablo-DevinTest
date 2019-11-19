using System.Collections.Generic;

namespace EM.BusinessLogic.Audits
{
    public class AuditSection
    {
        public AuditType Type { get; set; }
        public List<AuditNode> NodeList { get; set; }
    }
}
