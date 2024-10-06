using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Project Dto
    /// </summary>
    public class LogiProjectDTO
    {
        public LogiProjectDTO(Guid projectId)
        {
            ProjectId = projectId;
        }

        public Guid ProjectId { get; set; }
    }
}
