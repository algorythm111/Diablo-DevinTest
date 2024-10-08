using System;

namespace EM.DTO.Logi
{
    public class LogiAddGroupMemberDTO
    {
        public Guid[] AccountIds {get; set; }
        public Guid[] GroupIds { get; set; }
    }
}
