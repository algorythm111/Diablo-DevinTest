using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyGrantList : BaseEmPage<LegacyGrantList>
    {
        private const string PATH = "/sys/plan_admin/option_grant_list.aspx";

#pragma warning disable 649
        [FindsBy(How = How.Id, Using = "_ctl0_Main_DeleteButton")]
        private IWebElement deleteSelected;
#pragma warning restore 649

        public LegacyGrantList(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            return true;
        }

        protected override void ExecuteLoad()
        {
            // todo
        }

        public bool DeleteSelectedDisplayed => deleteSelected.IsDisplayed();

    }
}
