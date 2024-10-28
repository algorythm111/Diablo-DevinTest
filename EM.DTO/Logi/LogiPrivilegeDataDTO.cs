using EM.DTO.Logi.Enums;
using System;

namespace EM.DTO.Logi
{
    public class LogiPrivilegeDataDto
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string DisplayName { get; set; }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public LogiPrivilegeTraits Traits { get; set; }
        public LogiPrivilegeVisibility Visibility { get; set; }
        public string UIClassName { get; set; }
    }

}
