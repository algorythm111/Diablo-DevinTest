using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyParticipantList : BaseEmPage<LegacyParticipantList>
    {
        const string PATH = "/sys/plan_admin/equityholder_list.aspx";

#pragma warning disable 649
        [FindsBy(How = How.Id, Using = "_ctl0_Main_DeleteValButton")]
        IWebElement deleteSelected;
#pragma warning restore 649

        public LegacyParticipantList(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            return driver.CurrentPathEqualsTo(PATH);
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        public bool DeleteSelectedDisplayed => deleteSelected.IsDisplayed();

    }
}
