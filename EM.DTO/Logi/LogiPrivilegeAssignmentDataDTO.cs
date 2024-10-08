using EM.DTO.Logi.Enums;
using System;

namespace EM.DTO.Logi
{
    public class LogiPrivilegeAssignmentDataDto
    {
        public LogiGetMemberInfoDto Assignee { get; set; }
        public LogiPrivilegeAssigneeKind AssigneeKind { get; set; }
        public LogiPrivilegeAssignmentKind AssignmentKind { get; set; }
        public Guid? InheritedFrom { get; set; }
        public Guid PrivilegeId { get; set; }
        public string UIClassName { get; set; }
    }

}
