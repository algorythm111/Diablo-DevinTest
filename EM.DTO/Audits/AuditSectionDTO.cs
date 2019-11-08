using System.Collections.Generic;

namespace EM.DTO.Audits
{
    public class AuditSectionDTO
    {
        public AuditTypeDTO type { get; set; }
        public List<AuditNodeDTO> nodeList { get; set; }
    }
}
