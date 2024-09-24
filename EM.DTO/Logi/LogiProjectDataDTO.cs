using System;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Project Data Post Dto
    /// </summary>
    public class LogiProjectDataDto : LogiFileDataDto
    {

        public LogiFileDataDto CodeLibrariesRootFolder { get; set; }

        public LogiFileDataDto CubePerspectivesRootFolder { get; set; }

        public long CurrentRevision {get; set;}

        public LogiFileDataDto DashboardsRootFolder { get; set; }

        public LogiFileDataDto DataConnectorsRootFolder { get; set; }

        public LogiFileDataDto DataCubesRootFolder { get; set; }

        public LogiFileDataDto DataResourcesRootFolder { get; set; }

        public string DefaultTimeDimensionFriendlyName { get; set; }

        public Guid? DefaultTimeDimensionId { get; set; }

        public LogiFileDataDto HierarchiesRootFolder { get; set; }

        public LogiFileDataDto ImageResourcesRootFolder { get; set; }

        public LogiFileDataDto MapResourcesRootFolder { get; set; }

        public LogiFileDataDto MetricSetsRootFolder { get; set; }

        public LogiFileDataDto ReportsRootFolder { get; set; }

        public LogiFileDataDto ScorecardsRootFolder { get; set; }

        public LogiFileDataDto SlideshowsRootFolder { get; set; }

        public LogiFileDataDto SmallMultiplesRootFolder { get; set; }

        public LogiFileDataDto StylesRootFolder { get; set; }

        public LogiFileDataDto ThemesRootFolder { get; set; }

        public LogiFileDataDto TimeDimensionsRootFolder { get; set; }

        public LogiFileDataDto DiagramResourcesRootFolder { get; set; }
    }
}
