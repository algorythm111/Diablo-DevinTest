using System;

namespace EM.DTO.Logi
{
    public class LogiGetMemberInfoDto
    {
        public string DisplayName { get; set; }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsGlobal { get; set; }
        public LogiGroupKindDTO? GroupKind { get; set; }
    }
}
