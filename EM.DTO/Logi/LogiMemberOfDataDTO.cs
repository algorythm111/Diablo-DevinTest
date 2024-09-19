using System;

namespace EM.DTO.Logi
{
    public class LogiMemberOfDataDto
    {
        public Guid Id { get; set; }
        public bool IsExplicit { get; set; }
        public LogiGetMemberInfoDto MemberInfo { get; set; }
        public string UIClassName { get; set; }
    }
}
