namespace EM.BusinessLogic.Companies
{
    public class OtherSettings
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

    }
}