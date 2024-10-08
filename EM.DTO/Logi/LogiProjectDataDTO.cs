
using System;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Project Data Post Dto
    /// </summary>
    public class LogiProjectDataDto : LogiFileDataDto
    {
        public Guid Id { get; set; }

        public string  Name { get; set; }

        public LogiFileDataDto DashboardsRootFolder { get; set; }

        public LogiFileDataDto DataConnectorsRootFolder { get; set; }

        public LogiFileDataDto DataCubesRootFolder { get; set; }
    }
}
