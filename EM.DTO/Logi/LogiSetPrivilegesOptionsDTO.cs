using EM.DTO.Logi.Enums;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiSetPrivilegesOptionsDto
    {
        public IList<LogiPrivilegeAssignmentDataDto> PrivilegeAssignments { get; set; }
        public LogiPrivilegeInheritanceBehavior PrivilegeInheritanceBehavior { get; set; }
        public LogiPrivilegePropagationBehavior PrivilegePropagationBehavior { get; set; }
    }

}
