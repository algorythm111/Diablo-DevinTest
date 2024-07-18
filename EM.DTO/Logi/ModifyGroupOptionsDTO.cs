using System;

namespace EM.DTO.Logi
{
    public class ModifyGroupOptionsDTO
    {
        public Guid[] AccountIds { get; set; }

        public Guid[] GroupIds { get; set; }
    }
}
