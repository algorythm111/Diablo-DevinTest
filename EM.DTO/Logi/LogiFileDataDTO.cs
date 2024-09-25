using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiFileDataDto
    {
        public Guid Id { get; set; }
        public IList<LogiPrivilegeAssignmentDataDto> Privileges { get; set; }
    }
}
