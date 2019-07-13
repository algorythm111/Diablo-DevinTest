using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class ConfigurePortalDashboard : UiAccordeonSection<ConfigurePortalDashboard>
    {
        public ConfigurePortalDashboard(IWebElement element, ILineWriter output) : base(element, output)
        {
        }
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        IWebElement showActionsWidget;
        [FindsBy(How = How.Id)]
        IWebElement showNewsAndUpdatesWidget;
        [FindsBy(How = How.Id)]
        IWebElement showActivityWidget;
        [FindsBy(How = How.Id)]
        IWebElement activityStartDate;
        [FindsBy(How = How.Id)]
        IWebElement showChartWidget;
        [FindsBy(How = How.Id)]
        IWebElement showEstimatedValueColumn;
        [FindsBy(How = How.Id, Using = "methodForEstimatedValueColumn-1")]
        IWebElement methodForEstimatedValueColumn1;
        [FindsBy(How = How.Id, Using = "methodForEstimatedValueColumn-2")]
        IWebElement methodForEstimatedValueColumn2;
        [FindsBy(How = How.Id)]
        IWebElement showFMVEstimatedValueColumnHeader;
        [FindsBy(How = How.Id)]
        IWebElement showFMVModeler;
        [FindsBy(How = How.Id)]
        IWebElement showPortfolioTab;
        [FindsBy(How = How.Id)]
        IWebElement showTransactionsTab;
        [FindsBy(How = How.Id)]
        IWebElement showSharesIssuedTab;
        [FindsBy(How = How.Id)]
        IWebElement sharesOwnedTabText;
        [FindsBy(How = How.Id)]
        IWebElement showESPPTab;
        [FindsBy(How = How.Id)]
        IWebElement showDocumentsTab;
        [FindsBy(How = How.Id)]
        IWebElement showCustomDatesForStatements;
        [FindsBy(How = How.Id)]
        IWebElement showPortfolioStatement;
        [FindsBy(How = How.Id)]
        IWebElement showParticipantHoldings;
        [FindsBy(How = How.Id)]
        IWebElement showRestrictedBasedAwardTransaction;
        [FindsBy(How = How.Id)]
        IWebElement showExerciseStatement;
        [FindsBy(How = How.Id)]
        IWebElement showTaxForm6039Form3921ISOExercises;
        [FindsBy(How = How.Id)]
        IWebElement showTaxForm6039Form3922ESPPTransactions;
        [FindsBy(How = How.Id)]
        IWebElement showESSPPartSummary;
        [FindsBy(How = How.Id)]
        IWebElement showOptionsSARExercise;
        [FindsBy(How = How.Id)]
        IWebElement showOptionsOutstandInTheMoney;
        [FindsBy(How = How.Id)]
        IWebElement showReleaseSummary;
        [FindsBy(How = How.Id)]
        IWebElement showFMVPortfolioInDetailsSummary;
        [FindsBy(How = How.Id)]
        IWebElement showRSTaxElectionWizard;
        [FindsBy(How = How.Id)]
        IWebElement paymentInstructionsForEmployeeExercise;
        [FindsBy(How = How.Id)]
        IWebElement enableExerciseVisibility;
        [FindsBy(How = How.Id)]
        IWebElement enablePublicCompanyExerciseWizard;
#pragma warning restore 649

        public bool ShowActionsWidget { get { return showActionsWidget.Selected; } set { if (value) new RadioButton(showActionsWidget).Select(); else new RadioButton(showActionsWidget).Deselect(); } }
        public bool ShowActivityWidget { get { return showActivityWidget.Selected; } set { if (value) new RadioButton(showActivityWidget).Select(); else new RadioButton(showActivityWidget).Deselect(); } }
        public bool ShowNewsAndUpdatesWidget { get { return showNewsAndUpdatesWidget.Selected; } set { if (value) new RadioButton(showNewsAndUpdatesWidget).Select(); else new RadioButton(showNewsAndUpdatesWidget).Deselect(); } }

        public string ActivityStartDate { get { return activityStartDate.Value(); } set { activityStartDate.ClearAndSendKey(value); } }
        public bool ShowChartWidget { get { return showChartWidget.Selected; } set { if (value) new RadioButton(showChartWidget).Select(); else new RadioButton(showChartWidget).Deselect(); } }
        public bool DisplayEstimatedValueColumn { get { return showEstimatedValueColumn.Selected; } set { if (value) new RadioButton(showEstimatedValueColumn).Select(); else new RadioButton(showEstimatedValueColumn).Deselect(); } }
        public bool UseSpread { get { return methodForEstimatedValueColumn1.Selected; } set { if (value) new RadioButton(methodForEstimatedValueColumn1).Select(); } }
        public bool UseMarketPrice { get { return methodForEstimatedValueColumn2.Selected; } set { if (value) new RadioButton(methodForEstimatedValueColumn2).Select(); } }
        public bool DisplayFMVEstimatedValueColumnHeader { get { return showFMVEstimatedValueColumnHeader.Selected; } set { if (value) new RadioButton(showFMVEstimatedValueColumnHeader).Select(); else new RadioButton(showFMVEstimatedValueColumnHeader).Deselect(); } }
        public bool EnableFMVModeler { get { return showFMVModeler.Selected; } set { if (value) new RadioButton(showFMVModeler).Select(); else new RadioButton(showFMVModeler).Deselect(); } }
        public bool ShowPortfolioTab { get { return showPortfolioTab.Selected; } set { if (value) new RadioButton(showPortfolioTab).Select(); else new RadioButton(showPortfolioTab).Deselect(); } }
        public bool ShowTransactionsTab { get { return showTransactionsTab.Selected; } set { if (value) new RadioButton(showTransactionsTab).Select(); else new RadioButton(showTransactionsTab).Deselect(); } }
        public bool ShowSharesIssuedTab { get { return showSharesIssuedTab.Selected; } set { if (value) new RadioButton(showSharesIssuedTab).Select(); else new RadioButton(showSharesIssuedTab).Deselect(); } }
        public string SharesOwnedTabText { get { return sharesOwnedTabText.Value(); } set { sharesOwnedTabText.ClearAndSendKey(value); } }
        public bool ShowDocumentsTab { get { return showESPPTab.Selected; } set { if (value) new RadioButton(showDocumentsTab).Select(); else new RadioButton(showDocumentsTab).Deselect(); } }
        public bool ShowESPPTab { get { return showESPPTab.Selected; } set { if (value) new RadioButton(showESPPTab).Select(); else new RadioButton(showESPPTab).Deselect(); } }
        public bool ShowCustomDatesForStatements { get { return showCustomDatesForStatements.Selected; } set { if (value) new RadioButton(showCustomDatesForStatements).Select(); else new RadioButton(showCustomDatesForStatements).Deselect(); } }
        public bool EnablePortfolioStatement { get { return showPortfolioStatement.Selected; } set { if (value) new RadioButton(showPortfolioStatement).Select(); else new RadioButton(showPortfolioStatement).Deselect(); } }
        public bool EnableParticipantHoldings { get { return showParticipantHoldings.Selected; } set { if (value) new RadioButton(showParticipantHoldings).Select(); else new RadioButton(showParticipantHoldings).Deselect(); } }
        public bool EnableRestrictedBasedAwardTransaction { get { return showRestrictedBasedAwardTransaction.Selected; } set { if (value) new RadioButton(showRestrictedBasedAwardTransaction).Select(); else new RadioButton(showRestrictedBasedAwardTransaction).Deselect(); } }
        public bool EnableExerciseStatement { get { return showExerciseStatement.Selected; } set { if (value) new RadioButton(showExerciseStatement).Select(); else new RadioButton(showExerciseStatement).Deselect(); } }
        public bool EnableTaxForm6039Form3921ISOExercises { get { return showTaxForm6039Form3921ISOExercises.Selected; } set { if (value) new RadioButton(showTaxForm6039Form3921ISOExercises).Select(); else new RadioButton(showTaxForm6039Form3921ISOExercises).Deselect(); } }
        public bool EnableTaxForm6039Form3922ESPPTransactions { get { return showTaxForm6039Form3922ESPPTransactions.Selected; } set { if (value) new RadioButton(showTaxForm6039Form3922ESPPTransactions).Select(); else new RadioButton(showTaxForm6039Form3922ESPPTransactions).Deselect(); } }
        public bool EnableESSPPartSummary { get { return showESSPPartSummary.Selected; } set { if (value) new RadioButton(showESSPPartSummary).Select(); else new RadioButton(showESSPPartSummary).Deselect(); } }
        public bool EnableOptionsSARExercise { get { return showOptionsSARExercise.Selected; } set { if (value) new RadioButton(showOptionsSARExercise).Select(); else new RadioButton(showOptionsSARExercise).Deselect(); } }
        public bool EnableOptionsOutstandInTheMoney { get { return showOptionsOutstandInTheMoney.Selected; } set { if (value) new RadioButton(showOptionsOutstandInTheMoney).Select(); else new RadioButton(showOptionsOutstandInTheMoney).Deselect(); } }
        public bool EnableReleaseSummary { get { return showReleaseSummary.Selected; } set { if (value) new RadioButton(showReleaseSummary).Select(); else new RadioButton(showReleaseSummary).Deselect(); } }
        public bool EnableFMVPortfolioInDetailsSummary { get { return showFMVPortfolioInDetailsSummary.Selected; } set { if (value) new RadioButton(showFMVPortfolioInDetailsSummary).Select(); else new RadioButton(showFMVPortfolioInDetailsSummary).Deselect(); } }
        public bool ShowRSTaxElectionWizard { get { return showRSTaxElectionWizard.Selected; } set { if (value) new RadioButton(showRSTaxElectionWizard).Select(); else new RadioButton(showRSTaxElectionWizard).Deselect(); } }
        public bool EnableExerciseVisibility { get { return enableExerciseVisibility.Selected; } set { if (value) new RadioButton(enableExerciseVisibility).Select(); else new RadioButton(enableExerciseVisibility).Deselect(); } }
        public bool EnablePublicCompanyExerciseWizard { get { return enablePublicCompanyExerciseWizard.Selected; } set { if (value) new RadioButton(enablePublicCompanyExerciseWizard).Select(); else new RadioButton(enablePublicCompanyExerciseWizard).Deselect(); } }
        public string PaymentInstructionsForEmployeeExercise { get { return paymentInstructionsForEmployeeExercise.Value(); } set { paymentInstructionsForEmployeeExercise.ClearAndSendKey(value); } }

    }
}
