using System;

namespace EM.DTO.LOGI
{
    /// <summary>
    /// Logi Modify Group Options DTO
    /// </summary>
    public class LogiModifyGroupOptionsDTO
    {
        public Guid[] AccountIds { get; set; }

        public Guid[] GroupIds { get; set; }
    }
}
