using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class NewCancellationModal : Modal<NewCancellationModal>
    {

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement newCancellationDate;

        [FindsBy(How = How.Name)]
        IWebElement sharesAvailableToCancel;

        [FindsBy(How = How.Name)]
        IWebElement sharesToCancel;

        [FindsBy(How = How.CssSelector, Using = "[ng-show='ctrl.loadingShareBalance']")]
        IWebElement loadingShareBalance;

#pragma warning restore 649
        #endregion

        public NewCancellationModal(IWebDriver driver) :
            base(driver)
        {
        }


        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(newCancellationDate);

            if (loadingShareBalance.IsDisplayed())
            {
                UnableToLoadMessage = "[NewCancellationModal] loadingShareBalance is displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public NewCancellationModal EnterDate(string value)
        {
            var value1 = value.Substring(0, value.Length - 1);
            var value2 = value.Substring(value.Length - 1);
            newCancellationDate.SetValue(value1);
            newCancellationDate.SendKeys(Keys.End);
            newCancellationDate.SendKeys(value2);

            // not working in Firefox
            //newCancellationDate.SetValue(value);
            //newCancellationDate.SendKeys(Keys.Space);

            // regular input method isn't working because of a bug in UI
            //newCancellationDate.Set(value);

            return Load();
        }

        public NewCancellationModal EnterDate(DateTime value)
        {
            return EnterDate(DiabloHelper.Date(value));
        }

        public NewCancellationModal EnterSharesToCancel(decimal value)
        {
            sharesToCancel.Set(value.ToString());
            return this;
        }

        public void SaveAndClose()
        {
            ClickSaveAndClose();
            DiabloHelper.WaitForDiabloSpinner(driver);
            new Alert(driver).ExpectingSucccess().Load();
        }

        public string SharesAvailableToCancel => sharesAvailableToCancel.Value();
        public decimal SharesAvailableToCancelAsDecimal => decimal.Parse(SharesAvailableToCancel);
        public string SharesToCancel => sharesToCancel.Value();
    }
}
