using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class ExerciseSummaryModal : Modal<ExerciseSummaryModal>
    {
        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog [ng-click='ctrl.print()']")]
        private IWebElement printButton;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.participantDetail.open']")]
        private IWebElement participantDetailPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.grantDetail.open']")]
        private IWebElement grantDetailPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.exerciseDetail.open']")]
        private IWebElement exerciseDetailPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.taxes.open']")]
        private IWebElement taxesPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.exerciseSettlementDetails.open']")]
        private IWebElement exerciseSettlementDetailsPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.securityIssuances.open']")]
        private IWebElement securityIssuancesPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.brokerageFirmInformation.open']")]
        private IWebElement brokerageFirmInformationPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.saleInformation.open']")]
        private IWebElement saleInformationPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.participantTransactionCosts.open']")]
        private IWebElement participantTransactionCostsPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.distributedMethod.open']")]
        private IWebElement distributedMethodPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.generalInformation.open']")]
        private IWebElement generalInformationPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .panel[is-open='ctrl.otherInformation.open']")]
        private IWebElement otherInformationPanel;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog #grantNumber")]
        private IWebElement grantNumber;

#pragma warning restore 649, 169
        #endregion

        public bool PrintButtonEnabled => printButton.IsEnabled();

        public string GrantNumber => grantNumber.Value();

        public ExerciseSummaryModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(printButton);
            this.ElementDisplayed(participantDetailPanel);
            this.ElementDisplayed(grantDetailPanel);
            this.ElementDisplayed(exerciseDetailPanel);
            this.ElementDisplayed(exerciseSettlementDetailsPanel);

            return base.EvaluateLoadedStatus();
        }
    }
}
