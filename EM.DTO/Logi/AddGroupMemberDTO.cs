using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Logi
{
    public class AddGroupMemberDTO
    {
        public Guid[] AccountIds {get; set; }
        public Guid[] GroupIds { get; set; }
    }
}
