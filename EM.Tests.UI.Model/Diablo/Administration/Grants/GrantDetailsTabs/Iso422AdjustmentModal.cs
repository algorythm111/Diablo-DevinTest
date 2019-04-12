using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class Iso422AdjustmentModal : Modal<Iso422AdjustmentModal>
    {
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.processAdjustment()']")]
        IWebElement processAdjustment;

#pragma warning restore 649

        public Iso422AdjustmentModal(IWebDriver driver)
            : base(driver)
        {
        }

        public Alert ProcessAdjustment()
        {
            processAdjustment.Click();
            var alert = new Alert(driver).ExpectingSucccess("IRC 422 not adjusted").Load();
            DiabloHelper.WaitForDiabloSpinner(driver, 2, 30);
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(30));
            return alert;
        }

        public void Cancel()
        {
            ClickCancel();
        }
    }
}
