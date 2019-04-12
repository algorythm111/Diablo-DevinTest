namespace EM.BusinessLogic.Companies
{
    public class LegacyPortalOptions
    {
        public bool SetMarketPriceToZeroOnPortfolio { get; set; }
        public bool ShowSalePriceAsNAOnExerciseDetail { get; set; }
        public bool ShowSecuritiesListOnTransactionPage { get; set; }
        public bool ShowRSElectionsWizard { get; set; }
        public bool AllowSalePriceEntryOnModeling { get; set; }
        public bool ShowFMVOnHeader { get; set; }
        public bool ShowFMVOnGridIfSingle { get; set; }
        public bool ShowCompanyNameOnHeader { get; set; }
        public bool AlwaysShowPlanColumn { get; set; }
        public bool ShowBrokerInfo { get; set; }

        public LegacyPortalOptions()
        { }

        public LegacyPortalOptions(bool setMarketPriceToZeroOnPortfolio, bool showSalePriceAsNAOnExerciseDetail, bool showSecuritiesListOnTransactionPage,
                                   bool showRSElectionsWizard, bool allowSalePriceEntryOnModeling, bool showFMVOnHeader, bool showFMVOnGridIfSingle,
                                   bool showCompanyNameOnHeader, bool alwaysShowPlanColumn, bool showBrokerInfo)
        {
            SetMarketPriceToZeroOnPortfolio = setMarketPriceToZeroOnPortfolio;
            ShowSalePriceAsNAOnExerciseDetail = showSalePriceAsNAOnExerciseDetail;
            ShowSecuritiesListOnTransactionPage = showSecuritiesListOnTransactionPage;
            ShowRSElectionsWizard = showRSElectionsWizard;
            AllowSalePriceEntryOnModeling = allowSalePriceEntryOnModeling;
            ShowFMVOnHeader = showFMVOnHeader;
            ShowFMVOnGridIfSingle = showFMVOnGridIfSingle;
            ShowCompanyNameOnHeader = showCompanyNameOnHeader;
            AlwaysShowPlanColumn = alwaysShowPlanColumn;
            ShowBrokerInfo = showBrokerInfo;
        }
    }

}
