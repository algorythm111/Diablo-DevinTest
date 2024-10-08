using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiGroupDataDto
    {
        public string GroupKind { get; set; }
        public string DisplayName { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SeatKind { get; set; }
        public IList<string> Warnings { get; set; }
        public DateTime CreatedTime { get; set; }
        public IList<Guid> GrantedApplicationPrivilegeIds { get; }
        public IList<Guid> DeniedApplicationPrivilegeIds { get; }
        public IList<CustomAttributeData> CustomAttributes { get; }
    }
}
