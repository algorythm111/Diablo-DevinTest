namespace EM.BusinessLogic.Companies
{
    public class OtherSettings
    {
        public bool ShowFMVPortfolioInDetailsSummary { get; set; }
        public bool ShowTerminationDetailsOnGrantDetailsView { get; set; }
        public bool ShowRSTaxElectionWizard { get; set; }
        public string PaymentInstructionsForEmployeeExercise { get; set; }
        public bool EnableExerciseVisibility { get; set; }
        public string MarketPriceChoice { get; set; }
        public int? MarketPriceSecurityId { get; set; }

        // EXERCISES
        public bool EnablePublicCompanyExerciseWizard { get; set; }

        // CASH DIVIDENDS
        public bool EnableCashDivVisibility { get; set; }
        public object Decimalization { get; set; }

        public string SignatureAgreementTextForPrivateCompany { get; set; }

        public OtherSettings()
        { }

        public OtherSettings(bool showFMVPortfolioInDetailsSummary, bool showTerminationDetailsOnGrantDetailsView, bool showRSTaxElectionWizard, 
                             string paymentInstructionsForEmployeeExercise, bool enableExerciseVisibility, bool enablePublicCompanyExerciseWizard, 
                             bool enableCashDivVisibility, string marketPriceChoice, int? marketPriceSecurityId, string signatureAgreementTextForPrivateCompany)
        {
            ShowFMVPortfolioInDetailsSummary = showFMVPortfolioInDetailsSummary;
            ShowTerminationDetailsOnGrantDetailsView = showTerminationDetailsOnGrantDetailsView;
            ShowRSTaxElectionWizard = showRSTaxElectionWizard;
            PaymentInstructionsForEmployeeExercise = paymentInstructionsForEmployeeExercise;
            EnableExerciseVisibility = enableExerciseVisibility;
            EnablePublicCompanyExerciseWizard = enablePublicCompanyExerciseWizard;
            EnableCashDivVisibility = enableCashDivVisibility;
            MarketPriceChoice = marketPriceChoice;
            MarketPriceSecurityId = marketPriceSecurityId;
            SignatureAgreementTextForPrivateCompany = signatureAgreementTextForPrivateCompany;
        }
    }
}