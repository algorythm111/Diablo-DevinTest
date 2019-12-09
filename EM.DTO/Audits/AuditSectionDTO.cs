using System.Collections.Generic;

namespace EM.DTO.Audits
{
    public class AuditSectionDTO
    {
        public AuditTypeDTO Type { get; set; }
        public List<AuditNodeDTO> NodeList { get; set; }
    }
}
