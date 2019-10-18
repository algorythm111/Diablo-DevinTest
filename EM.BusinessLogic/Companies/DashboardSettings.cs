using System;
using EM.BusinessLogic.Companies.Enums;

namespace EM.BusinessLogic.Companies
{
    public class DashboardSettings
    {
        // SPLASH SCREEN
        public string SplashScreenMessage { get; set; }
        // ACTIONS
        public bool ShowActionsWidget { get; set; }
        public bool ShowNewsAndUpdatesWidget { get; set; }
        // ACTIVITY 
        public DateTime ActivityStartDate { get; set; }
        public bool ShowActivityWidget { get; set; }
        // CHARTS
        public bool ShowChartWidget { get; set; }
        public bool ShowEstimatedValueColumn { get; set; }
        public EstimatedValueMethod MethodForEstimatedValueColumn { get; set; }
        public bool ShowFMVEstimatedValueColumnHeader { get; set; }
        public bool ShowFMVModeler { get; set; }

        public DashboardSettings()
        { }

        public DashboardSettings(string splashScreenMessage, bool showActionsWidget, bool showNewsAndUpdatesWidget, DateTime activityStartDate, 
                                 bool showActivityWidget, bool showChartWidget, bool showEstimatedValueColumn, 
                                 EstimatedValueMethod methodForEstimatedValueColumn, bool showFMVEstimatedValueColumnHeader, 
                                 bool showFMVModeler)
        {
            SplashScreenMessage = splashScreenMessage;
            ShowActionsWidget = showActionsWidget; ;
            ShowNewsAndUpdatesWidget = showNewsAndUpdatesWidget; ;
            ActivityStartDate = activityStartDate;
            ShowActivityWidget = showActivityWidget; ;
            ShowChartWidget = showChartWidget; ;
            ShowEstimatedValueColumn = showEstimatedValueColumn; ;
            MethodForEstimatedValueColumn = methodForEstimatedValueColumn;
            ShowFMVEstimatedValueColumnHeader = showFMVEstimatedValueColumnHeader; ;
            ShowFMVModeler = showFMVModeler; ;
        }
    }
}
