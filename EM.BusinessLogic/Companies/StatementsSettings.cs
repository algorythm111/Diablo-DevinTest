namespace EM.BusinessLogic.Companies
{
    public class StatementsSettings
    {
        public bool ShowCustomDatesForStatements { get; set; }
        public bool ShowPortfolioStatement { get; set; }
        public bool ShowParticipantHoldings { get; set; }
        public bool ShowParticipantGrantStatus { get; set; }
        public bool ShowRestrictedBasedAwardTransaction { get; set; }
        public bool ShowExerciseStatement { get; set; }
        public bool ShowTaxForm6039Form3921ISOExercises { get; set; }
        public bool ShowTaxForm6039Form3922ESPPTransactions { get; set; }
        public bool ShowESSPPartSummary { get; set; }
        public bool ShowOptionsSARExercise { get; set; }
        public bool ShowOptionsOutstandInTheMoney { get; set; }
        public bool ShowReleaseSummary { get; set; }

        public StatementsSettings()
        { }

        public StatementsSettings(bool showCustomDatesForStatements, bool showPortfolioStatement, bool showParticipantHoldings, bool showRestrictedBasedAwardTransaction, 
                                  bool showExerciseStatement, bool showTaxForm6039Form3921ISOExercises, bool showTaxForm6039Form3922ESPPTransactions,
                                  bool showESSPPartSummary, bool showOptionsSARExercise, bool showOptionsOutstandInTheMoney, bool showReleaseSummary, bool showParticipantGrantStatus)
        {
            ShowCustomDatesForStatements = showCustomDatesForStatements;
            ShowPortfolioStatement = showPortfolioStatement;
            ShowParticipantHoldings = showParticipantHoldings;
            ShowParticipantGrantStatus = showParticipantGrantStatus;
            ShowRestrictedBasedAwardTransaction = showRestrictedBasedAwardTransaction;
            ShowExerciseStatement = showExerciseStatement;
            ShowTaxForm6039Form3921ISOExercises = showTaxForm6039Form3921ISOExercises;
            ShowTaxForm6039Form3922ESPPTransactions = showTaxForm6039Form3922ESPPTransactions;
            ShowESSPPartSummary = showESSPPartSummary;
            ShowOptionsSARExercise = showOptionsSARExercise;
            ShowOptionsOutstandInTheMoney = showOptionsOutstandInTheMoney;
            ShowReleaseSummary = showReleaseSummary;
        }
    }
}