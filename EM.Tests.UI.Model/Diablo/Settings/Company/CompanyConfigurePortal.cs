using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class CompanyConfigurePortal : BaseEmPage<CompanyConfigurePortal>
    {
        private const string PATH = "/em/Settings/Company/Index";
        private const string FRAGMENT = "/ConfigureParticipantPortal";

        #region Elements
#pragma warning disable 649

        // Company Logo and Messaging
        [FindsBy(How = How.Id, Using = "file-upload")]
        private IWebElement fileUpload;

        [FindsBy(How = How.Id)]
        private IWebElement uploadBtn;

        [FindsBy(How = How.Id)]
        private IWebElement displayLine1;

        [FindsBy(How = How.Id)]
        private IWebElement displayLine2;

        [FindsBy(How = How.Id)]
        private IWebElement displayLine3;

        [FindsBy(How = How.Id)]
        private IWebElement participantPortalMessage;

        // Dashboard Settings
        [FindsBy(How = How.Id)]
        private IWebElement showActionsWidget;
        [FindsBy(How = How.Id)]
        private IWebElement showNewsAndUpdatesWidget;
        [FindsBy(How = How.Id)]
        private IWebElement showActivityWidget;
        [FindsBy(How = How.Id)]
        private IWebElement activityStartDate;
        [FindsBy(How = How.Id)]
        private IWebElement showChartWidget;
        [FindsBy(How = How.Id)]
        private IWebElement showEstimatedValueColumn;
        [FindsBy(How = How.Id, Using = "methodForEstimatedValueColumn-1")]
        private IWebElement methodForEstimatedValueColumn1;
        [FindsBy(How = How.Id, Using = "methodForEstimatedValueColumn-2")]
        private IWebElement methodForEstimatedValueColumn2;
        [FindsBy(How = How.Id)]
        private IWebElement showFMVEstimatedValueColumnHeader;
        [FindsBy(How = How.Id)]
        private IWebElement showFMVModeler;
        [FindsBy(How = How.Id)]
        private IWebElement showDashboardTab;
        [FindsBy(How = How.Id)]
        private IWebElement showPortfolioTab;
        [FindsBy(How = How.Id)]
        private IWebElement showTransactionsTab;
        [FindsBy(How = How.Id)]
        private IWebElement showSharesIssuedTab;
        [FindsBy(How = How.Id)]
        private IWebElement sharesOwnedTabText;
        [FindsBy(How = How.Id)]
        private IWebElement showESPPTab;
        [FindsBy(How = How.Id)]
        private IWebElement showDocumentsTab;
        [FindsBy(How = How.Id)]
        private IWebElement showCustomDatesForStatements;
        [FindsBy(How = How.Id)]
        private IWebElement showPortfolioStatement;
        [FindsBy(How = How.Id)]
        private IWebElement showParticipantHoldings;
        [FindsBy(How = How.Id)]
        private IWebElement showRestrictedBasedAwardTransaction;
        [FindsBy(How = How.Id)]
        private IWebElement showExerciseStatement;
        [FindsBy(How = How.Id)]
        private IWebElement showTaxForm6039Form3921ISOExercises;
        [FindsBy(How = How.Id)]
        private IWebElement showTaxForm6039Form3922ESPPTransactions;
        [FindsBy(How = How.Id)]
        private IWebElement showESSPPartSummary;
        [FindsBy(How = How.Id)]
        private IWebElement showOptionsSARExercise;
        [FindsBy(How = How.Id)]
        private IWebElement showOptionsOutstandInTheMoney;
        [FindsBy(How = How.Id)]
        private IWebElement showReleaseSummary;
        [FindsBy(How = How.Id)]
        private IWebElement showFMVPortfolioInDetailsSummary;
        [FindsBy(How = How.Id)]
        private IWebElement showRSTaxElectionWizard;
        [FindsBy(How = How.Id)]
        private IWebElement paymentInstructionsForEmployeeExercise;
        [FindsBy(How = How.Id)]
        private IWebElement enableExerciseVisibility;
        [FindsBy(How = How.Id)]
        private IWebElement enablePublicCompanyExerciseWizard;

        // Dashboard Pie Chart - Alternate Labels
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_vested_exercisable']")]
        private IWebElement optionsVestedExercisable;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_unvested_exercisable']")]
        private IWebElement optionsUnvestedExercisable;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_unvested']")]
        private IWebElement optionsUnvested;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_exercise_pending']")]
        private IWebElement optionsExercisePending;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.awards_unvested']")]
        private IWebElement awardsUnvested;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.awards_releaseable']")]
        private IWebElement awardsReleaseable;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.awards_deferred_vested']")]
        private IWebElement awardsDeferredVested;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.awards_earnable_perf']")]
        private IWebElement awardsEarnablePerf;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_earnable_perf']")]
        private IWebElement optionsEarnablePerf;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_perf_exercisable']")]
        private IWebElement optionsPerfExercisable;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.shares_owned_rsa']")]
        private IWebElement sharesOwnedRsa;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.shares_owned']")]
        private IWebElement sharesOwned;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        public CompanyActions Actions { get; }

        public CompanyConfigurePortal(IWebDriver driver)
            : this(driver, null) { }

        public CompanyConfigurePortal(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Actions = new CompanyActions(driver);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[CompanyConfigurePortal] Spinner is displayed";
                return false;
            }

            return true;
        }

        // Company Logo and Messaging

        public bool UploadBtnDisplayed => uploadBtn.IsDisplayed();

        public string DisplayLine1 => displayLine1.Value();
        public string DisplayLine2 => displayLine2.Value();
        public string DisplayLine3 => displayLine3.Value();
        public string Message => participantPortalMessage.Value();

        public CompanyConfigurePortal EnterCompanyLogo(string value, bool expectingUploadButtonToBeVisible = true)
        {
            fileUpload.SendKeys(value);

            new WebDriverWait(driver, TimeSpan.FromSeconds(6))
                .Until(d => UploadBtnDisplayed == expectingUploadButtonToBeVisible);

            return this;
        }

        public CompanyConfigurePortal EnterDisplayLine1(string value)
        {
            displayLine1.Set(value);
            return this;
        }

        public CompanyConfigurePortal EnterDisplayLine2(string value)
        {
            displayLine2.Set(value);
            return this;
        }

        public CompanyConfigurePortal EnterDisplayLine3(string value)
        {
            displayLine3.Set(value);
            return this;
        }

        public CompanyConfigurePortal EnterMessage(string value)
        {
            participantPortalMessage.Set(value);
            return this;
        }

        // Dashboard Settings
        public bool ShowActionsWidget { get { return showActionsWidget.Selected; } set { if (value) new CheckboxElement(showActionsWidget).Select(); else new CheckboxElement(showActionsWidget).Deselect(); } }
        public bool ShowActivityWidget { get { return showActivityWidget.Selected; } set { if (value) new CheckboxElement(showActivityWidget).Select(); else new CheckboxElement(showActivityWidget).Deselect(); } }
        public bool ShowNewsAndUpdatesWidget { get { return showNewsAndUpdatesWidget.Selected; } set { if (value) new CheckboxElement(showNewsAndUpdatesWidget).Select(); else new CheckboxElement(showNewsAndUpdatesWidget).Deselect(); } }

        public string ActivityStartDate { get { return activityStartDate.Value(); } set { activityStartDate.Set(value); } }
        public bool ShowChartWidget { get { return showChartWidget.Selected; } set { if (value) new CheckboxElement(showChartWidget).Select(); else new CheckboxElement(showChartWidget).Deselect(); } }
        public bool DisplayEstimatedValueColumn { get { return showEstimatedValueColumn.Selected; } set { if (value) new CheckboxElement(showEstimatedValueColumn).Select(); else new CheckboxElement(showEstimatedValueColumn).Deselect(); } }
        public bool UseSpread { get { return methodForEstimatedValueColumn1.Selected; } set { if (value) new CheckboxElement(methodForEstimatedValueColumn1).Select(); } }
        public bool UseMarketPrice { get { return methodForEstimatedValueColumn2.Selected; } set { if (value) new CheckboxElement(methodForEstimatedValueColumn2).Select(); } }
        public bool DisplayFMVEstimatedValueColumnHeader { get { return showFMVEstimatedValueColumnHeader.Selected; } set { if (value) new CheckboxElement(showFMVEstimatedValueColumnHeader).Select(); else new CheckboxElement(showFMVEstimatedValueColumnHeader).Deselect(); } }
        public bool EnableFMVModeler { get { return showFMVModeler.Selected; } set { if (value) new CheckboxElement(showFMVModeler).Select(); else new CheckboxElement(showFMVModeler).Deselect(); } }
        public bool ShowDashboardTab { get { return showDashboardTab.Selected; } set { if (value) new CheckboxElement(showDashboardTab).Select(); else new CheckboxElement(showDashboardTab).Deselect(); } }
        public bool ShowPortfolioTab { get { return showPortfolioTab.Selected; } set { if (value) new CheckboxElement(showPortfolioTab).Select(); else new CheckboxElement(showPortfolioTab).Deselect(); } }
        public bool ShowTransactionsTab { get { return showTransactionsTab.Selected; } set { if (value) new CheckboxElement(showTransactionsTab).Select(); else new CheckboxElement(showTransactionsTab).Deselect(); } }
        public bool ShowSharesIssuedTab { get { return showSharesIssuedTab.Selected; } set { if (value) new CheckboxElement(showSharesIssuedTab).Select(); else new CheckboxElement(showSharesIssuedTab).Deselect(); } }
        public string SharesOwnedTabText { get { return sharesOwnedTabText.Value(); } set { sharesOwnedTabText.Set(value); } }
        public bool ShowDocumentsTab { get { return showESPPTab.Selected; } set { if (value) new CheckboxElement(showDocumentsTab).Select(); else new CheckboxElement(showDocumentsTab).Deselect(); } }
        public bool ShowESPPTab { get { return showESPPTab.Selected; } set { if (value) new CheckboxElement(showESPPTab).Select(); else new CheckboxElement(showESPPTab).Deselect(); } }
        public bool ShowCustomDatesForStatements { get { return showCustomDatesForStatements.Selected; } set { if (value) new CheckboxElement(showCustomDatesForStatements).Select(); else new CheckboxElement(showCustomDatesForStatements).Deselect(); } }
        public bool EnablePortfolioStatement { get { return showPortfolioStatement.Selected; } set { if (value) new CheckboxElement(showPortfolioStatement).Select(); else new CheckboxElement(showPortfolioStatement).Deselect(); } }
        public bool EnableParticipantHoldings { get { return showParticipantHoldings.Selected; } set { if (value) new CheckboxElement(showParticipantHoldings).Select(); else new CheckboxElement(showParticipantHoldings).Deselect(); } }
        public bool EnableRestrictedBasedAwardTransaction { get { return showRestrictedBasedAwardTransaction.Selected; } set { if (value) new CheckboxElement(showRestrictedBasedAwardTransaction).Select(); else new CheckboxElement(showRestrictedBasedAwardTransaction).Deselect(); } }
        public bool EnableExerciseStatement { get { return showExerciseStatement.Selected; } set { if (value) new CheckboxElement(showExerciseStatement).Select(); else new CheckboxElement(showExerciseStatement).Deselect(); } }
        public bool EnableTaxForm6039Form3921ISOExercises { get { return showTaxForm6039Form3921ISOExercises.Selected; } set { if (value) new CheckboxElement(showTaxForm6039Form3921ISOExercises).Select(); else new CheckboxElement(showTaxForm6039Form3921ISOExercises).Deselect(); } }
        public bool EnableTaxForm6039Form3922ESPPTransactions { get { return showTaxForm6039Form3922ESPPTransactions.Selected; } set { if (value) new CheckboxElement(showTaxForm6039Form3922ESPPTransactions).Select(); else new CheckboxElement(showTaxForm6039Form3922ESPPTransactions).Deselect(); } }
        public bool EnableESSPPartSummary { get { return showESSPPartSummary.Selected; } set { if (value) new CheckboxElement(showESSPPartSummary).Select(); else new CheckboxElement(showESSPPartSummary).Deselect(); } }
        public bool EnableOptionsSARExercise { get { return showOptionsSARExercise.Selected; } set { if (value) new CheckboxElement(showOptionsSARExercise).Select(); else new CheckboxElement(showOptionsSARExercise).Deselect(); } }
        public bool EnableOptionsOutstandInTheMoney { get { return showOptionsOutstandInTheMoney.Selected; } set { if (value) new CheckboxElement(showOptionsOutstandInTheMoney).Select(); else new CheckboxElement(showOptionsOutstandInTheMoney).Deselect(); } }
        public bool EnableReleaseSummary { get { return showReleaseSummary.Selected; } set { if (value) new CheckboxElement(showReleaseSummary).Select(); else new CheckboxElement(showReleaseSummary).Deselect(); } }
        public bool EnableFMVPortfolioInDetailsSummary { get { return showFMVPortfolioInDetailsSummary.Selected; } set { if (value) new CheckboxElement(showFMVPortfolioInDetailsSummary).Select(); else new CheckboxElement(showFMVPortfolioInDetailsSummary).Deselect(); } }
        public bool ShowRSTaxElectionWizard { get { return showRSTaxElectionWizard.Selected; } set { if (value) new CheckboxElement(showRSTaxElectionWizard).Select(); else new CheckboxElement(showRSTaxElectionWizard).Deselect(); } }
        public bool EnableExerciseVisibility { get { return enableExerciseVisibility.Selected; } set { if (value) new CheckboxElement(enableExerciseVisibility).Select(); else new CheckboxElement(enableExerciseVisibility).Deselect(); } }
        public bool EnablePublicCompanyExerciseWizard { get { return enablePublicCompanyExerciseWizard.Selected; } set { if (value) new CheckboxElement(enablePublicCompanyExerciseWizard).Select(); else new CheckboxElement(enablePublicCompanyExerciseWizard).Deselect(); } }
        public string PaymentInstructionsForEmployeeExercise { get { return paymentInstructionsForEmployeeExercise.Value(); } set { paymentInstructionsForEmployeeExercise.Set(value); } }

        // Dashboard Pie Chart - Alternate Labels
        public string OptionsVestedExercisable { get { return optionsVestedExercisable.Value(); } set { optionsVestedExercisable.Set(value); } }
        public string OptionsUnvestedExercisable { get { return optionsUnvestedExercisable.Value(); } set { optionsUnvestedExercisable.Set(value); } }
        public string OptionsUnvested { get { return optionsUnvested.Value(); } set { optionsUnvested.Set(value); } }
        public string OptionsExercisePending { get { return optionsExercisePending.Value(); } set { optionsExercisePending.Set(value); } }
        public string AwardsUnvested { get { return awardsUnvested.Value(); } set { awardsUnvested.Set(value); } }
        public string AwardsReleaseable { get { return awardsReleaseable.Value(); } set { awardsReleaseable.Set(value); } }
        public string AwardsDeferredVested { get { return awardsDeferredVested.Value(); } set { awardsDeferredVested.Set(value); } }
        public string AwardsEarnablePerf { get { return awardsEarnablePerf.Value(); } set { awardsEarnablePerf.Set(value); } }
        public string OptionsEarnablePerf { get { return optionsEarnablePerf.Value(); } set { optionsEarnablePerf.Set(value); } }
        public string OptionsPerfExercisable { get { return optionsPerfExercisable.Value(); } set { optionsPerfExercisable.Set(value); } }
        public string SharesOwnedRsa { get { return sharesOwnedRsa.Value(); } set { sharesOwnedRsa.Set(value); } }
        public string SharesOwned { get { return sharesOwned.Value(); } set { sharesOwned.Set(value); } }
    }
}
