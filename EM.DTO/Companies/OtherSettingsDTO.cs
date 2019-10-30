namespace EM.DTO.Companies
{
    public class OtherSettingsDTO
    {
        public bool ShowFMVPortfolioInDetailsSummary { get; set; }
        public bool ShowTerminationDetailsOnGrantDetailsView { get; set; }
        public bool ShowRSTaxElectionWizard { get; set; }
        public string PaymentInstructionsForEmployeeExercise { get; set; }
        public bool EnableExerciseVisibility { get; set; }
        // EXERCISES
        public bool EnablePublicCompanyExerciseWizard { get; set; }
        // CASH DIVIDENDS
        public bool EnableCashDivVisibility { get; set; }
        public string MarketPriceChoice { get; set; }
        public int MarketPriceSecurityId { get; set; }
        public string SignatureAgreementTextForPrivateCompany { get; set; }
        public object Decimalization { get; set; }
    }
}
