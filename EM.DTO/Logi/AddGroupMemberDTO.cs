using System;

namespace EM.DTO.Logi
{
    public class AddGroupMemberDTO
    {
        public Guid[] AccountIds {get; set; }
        public Guid[] GroupIds { get; set; }
    }
}
