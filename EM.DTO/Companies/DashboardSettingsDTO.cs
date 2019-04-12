using System;

namespace EM.DTO.Companies
{
    public class DashboardSettingsDTO
    {
        public string SplashScreenMessage { get; set; }
        public bool ShowActionsWidget { get; set; }
        public bool ShowNewsAndUpdatesWidget { get; set; }
        // ACTIVITY 
        public DateTime ActivityStartDate { get; set; }
        public bool ShowActivityWidget { get; set; }
        // CHARTS
        public bool ShowChartWidget { get; set; }
        public bool ShowEstimatedValueColumn { get; set; }
        public string MethodForEstimatedValueColumn { get; set; }
        public bool ShowFMVEstimatedValueColumnHeader { get; set; }
        public bool ShowFMVModeler { get; set; }
    }
}
