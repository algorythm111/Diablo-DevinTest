namespace EM.DTO.Companies
{
    public class OtherSettingsDTO
    {
        public bool ShowRSTaxElectionWizard { get; set; }
        public bool EnableGrantAcceptance { get; set; }
        public string PaymentInstructionsForEmployeeExercise { get; set; }
        public bool EnableExerciseVisibility { get; set; }
        // EXERCISES
        public bool EnablePublicCompanyExerciseWizard { get; set; }
        // CASH DIVIDENDS
        public bool EnableCashDivVisibility { get; set; }
        public bool ApplyMaxPerfFactorToEarnableShares { get; set; }
        public string SignatureAgreementTextForPrivateCompany { get; set; }
        public string ExerciseAgreementType { get; set; }

        public DecimalizationSettingsDTO Decimalization { get; set; }
    }
}
