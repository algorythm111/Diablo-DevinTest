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
        public bool DisplayBlackoutPeriodBanner { get; set; }
        // ACTIVITY 
        public DateTime ActivityStartDate { get; set; }
        public bool ShowActivityWidget { get; set; }
        // CHARTS
        public bool ShowChartWidget { get; set; }
        public bool ShowEstimatedValueColumn { get; set; }
        public EstimatedValueMethod MethodForEstimatedValueColumn { get; set; }
        public EstimatedPIUValueMethod MethodForEstimatedPIUValueColumn { get; set; }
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

        public DashboardSettings()
        { }

        public DashboardSettings(string splashScreenMessage, bool showActionsWidget, bool showNewsAndUpdatesWidget, bool displayBlackoutPeriodBanner, DateTime activityStartDate, 
                                 bool showActivityWidget, bool showChartWidget, bool showEstimatedValueColumn,
                                 EstimatedValueMethod methodForEstimatedValueColumn, EstimatedPIUValueMethod methodForEstimatedPIUValueColumn, bool showFMVEstimatedValueColumnHeader,
                                 bool showFMVModeler, bool PCWVestedExercisable, bool PCWUnvestedExercisable,
                                 bool PCWUnvestedOptions, bool PCWExercisePending, bool PCWUnvestedAwards,
                                 bool PCWReleasableAwards, bool PCWAwardsDeferredVested, bool PCWEarnablePerfAwards, 
                                 bool PCWEarnablePerfGrants, bool PCWPerfGrantsExercisable, bool PCWRestrictedShareAwards, bool PCWSharesOwned, bool PCWWarrants)
        {
            SplashScreenMessage = splashScreenMessage;
            ShowActionsWidget = showActionsWidget;
            DisplayBlackoutPeriodBanner = displayBlackoutPeriodBanner;
            ActivityStartDate = activityStartDate;
            ShowActivityWidget = showActivityWidget;
            ShowChartWidget = showChartWidget;
            ShowEstimatedValueColumn = showEstimatedValueColumn;
            MethodForEstimatedValueColumn = methodForEstimatedValueColumn;
            MethodForEstimatedPIUValueColumn = methodForEstimatedPIUValueColumn;
            ShowFMVEstimatedValueColumnHeader = showFMVEstimatedValueColumnHeader;
            ShowFMVModeler = showFMVModeler;
            this.PCWVestedExercisable = PCWVestedExercisable;
            this.PCWUnvestedExercisable = PCWUnvestedExercisable;
            this.PCWUnvestedOptions = PCWUnvestedOptions;
            this.PCWExercisePending = PCWExercisePending;
            this.PCWUnvestedAwards = PCWUnvestedAwards;
            this.PCWReleasableAwards = PCWReleasableAwards;
            this.PCWAwardsDeferredVested = PCWAwardsDeferredVested;
            this.PCWEarnablePerfAwards = PCWEarnablePerfAwards;
            this.PCWEarnablePerfGrants = PCWEarnablePerfGrants;
            this.PCWPerfGrantsExercisable = PCWPerfGrantsExercisable;
            this.PCWRestrictedShareAwards = PCWRestrictedShareAwards;
            this.PCWSharesOwned = PCWSharesOwned;
            this.PCWWarrants = PCWWarrants;

        }
    }
}
