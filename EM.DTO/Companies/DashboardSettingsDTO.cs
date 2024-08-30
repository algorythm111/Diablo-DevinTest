using System;

namespace EM.DTO.Companies
{
    public class DashboardSettingsDTO
    {
        public string SplashScreenMessage { get; set; }
        public bool ShowActionsWidget { get; set; }
        public bool ShowNewsAndUpdatesWidget { get; set; }
        public bool DisplayBlackoutPeriodBanner { get; set; }
        // ACTIVITY 
        public DateTime ActivityStartDate { get; set; }
        public bool ShowActivityWidget { get; set; }
        // CHARTS
        public bool ShowChartWidget { get; set; }
        public bool ShowEstimatedValueColumn { get; set; }
        public string MethodForEstimatedValueColumn { get; set; }
        public string MethodForEstimatedPIUValueColumn { get; set; }
        public bool ShowFMVEstimatedValueColumnHeader { get; set; }
        public bool ShowFMVModeler { get; set; }
        public bool PCWVestedExercisable { get; set; }
        public bool PCWUnvestedExercisable { get; set; }
        public bool PCWUnvestedOptions { get; set; }
        public bool PCWExercisePending { get; set; }
        public bool PCWUnvestedAwards { get; set; }
        public bool PCWReleasableAwards { get; set; }
        public bool PCWAwardsDeferredVested { get; set; }
        public bool PCWEarnablePerfAwards { get; set; }
        public bool PCWEarnablePerfGrants { get; set; }
        public bool PCWPerfGrantsExercisable { get; set; }
        public bool PCWRestrictedShareAwards { get; set; }
        public bool PCWSharesOwned { get; set; }
        public bool PCWWarrants { get; set; }
        public bool PCWNetShares { get; set; }
        public bool PCWSharesWithheldForTaxes { get; set; }
        public bool PCWEsppSharesHeld { get; set; }
        public bool PCWPiuGranted { get; set; }
        public bool PCWPiuVested { get; set; }
        public bool PCWPiuUnvested { get; set; }
        public bool PCWPiuRepurchased { get; set; }
        public bool ShowEstimatedPriceValue { get; set; }
        public decimal? EstimatedPriceValue1 { get; set; }
        public decimal? EstimatedPriceValue2 { get; set; }
    }
}
