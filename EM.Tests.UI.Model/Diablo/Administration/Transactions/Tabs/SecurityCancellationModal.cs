using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SecurityCancellationModal : Modal<SecurityCancellationModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement newCancellationDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.cancelTransactions()']")]
        IWebElement cancelTransactions;

#pragma warning restore 649
        #endregion

        public SecurityCancellationModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(newCancellationDate);

            return base.EvaluateLoadedStatus();
        }

        public SecurityCancellationModal EnterCancellationDate(DateTime date)
        {
            newCancellationDate.Set(DiabloHelper.Date(date));
            return this;
        }

        public SecurityTransactionsList Save()
        {
            cancelTransactions.ClickOnceReady();
            WaitForClose();
            DiabloHelper.WaitForDiabloSpinner(driver, 2, 30);
            new Alert(driver).ExpectingSucccess().Load();
            return new SecurityTransactionsList(driver).Load();
        }
    }
}
