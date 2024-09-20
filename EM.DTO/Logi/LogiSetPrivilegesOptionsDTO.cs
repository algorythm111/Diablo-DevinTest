using EM.DTO.Logi.Enums;
using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiSetPrivilegesOptionsDto
    {
        public IList<PrivilegeAssignmentData> PrivilegeAssignments { get; set; }
        public LogiPrivilegeInheritanceBehavior PrivilegeInheritanceBehavior { get; set; }
        public LogiPrivilegePropagationBehavior PrivilegePropagationBehavior { get; set; }
    }
    public class PrivilegeAssignmentData
    {
        public LogiGetMemberInfoDto Assignee { get; set; }
        public LogiPrivilegeAssigneeKind AssigneeKind { get; set; }
        public LogiPrivilegeAssignmentKind AssignmentKind { get; set; }
        public Guid? InheritedFrom { get; set; }
        public Guid PrivilegeId { get; set; }
        public string UIClassName { get; set; }
    }

}
