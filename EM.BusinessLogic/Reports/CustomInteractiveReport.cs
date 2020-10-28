namespace EM.BusinessLogic.Reports
{
    public class CustomInteractiveReport
    {
        public string ReportTitle { get; set; }
        public string UserCode { get; set; }
        public string ReportCategory { get; set; }
        public int ReportSubCategory { get; set; }
        public string ReportCode { get; set; }

        //Below 2 properties added by Shravan 4-Sep-2018 for holding customization json
        public string InteractiveJSON { get; set; }
        public bool IsCreateNew { get; set; }
        public bool CapAnalyticsRelative { get; set; } 
    }
}
