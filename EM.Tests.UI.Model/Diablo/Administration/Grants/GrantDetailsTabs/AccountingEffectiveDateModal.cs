using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class AccountingEffectiveDateModal : Modal<AccountingEffectiveDateModal>
    {
        #region Elements
#pragma warning disable 649, 169
        [FindsBy(How = How.CssSelector, Using = "[ng-form='updatePerformanceCycleSegmentForm'] #cycleNumber[name='cycleNumber'][ng-value='ctrl.pcs.cycleNumber']")]
        private IWebElement cycleNumber;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='updatePerformanceCycleSegmentForm'] #cycleBeginDate[name='cycleBeginDate'][ng-value='ctrl.pcs.cycleBeginDate']")]
        private IWebElement cycleBeginDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='updatePerformanceCycleSegmentForm'] #cycleEndDate[name='cycleEndDate'][ng-value='ctrl.pcs.cycleEndDate']")]
        private IWebElement cycleEndDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='updatePerformanceCycleSegmentForm'] #accountEffectiveDate[name='accountEffectiveDate'][ng-model='vm.dateModel']")]
        private IWebElement accountEffectiveDate;
#pragma warning restore 649, 169
        #endregion

        #region Accessors
        public string CycleNumber => cycleNumber.Value();
        public string CycleBeginDate => cycleBeginDate.Value();
        public string CycleEndDate => cycleEndDate.Value();
        public DateTime AccountEffectiveDate => GetDate(accountEffectiveDate);
        public AccountingEffectiveDateModal EnterAccountEffectiveDate(DateTime value) => EnterDate(accountEffectiveDate, value);
        #endregion


        public AccountingEffectiveDateModal(IWebDriver driver) :
            base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(accountEffectiveDate);

            return base.EvaluateLoadedStatus();
        }

        public void Save()
        {
            ClickSaveAndClose();
            driver.WaitForDiabloSpinner();
        }

        public Alert SaveExpectingAlert()
        {
            return ClickSaveAndCloseExpectingAlert();
        }
    }
}
