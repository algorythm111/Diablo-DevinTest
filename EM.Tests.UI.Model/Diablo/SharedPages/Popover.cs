using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class Popover : BaseEmPage<Popover>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "popover-inner")]
        private IWebElement popoverInner;

#pragma warning restore 649
        #endregion


        public Popover(IWebDriver driver, ISearchContext searchContext)
            : base(driver, searchContext, TimeSpan.FromSeconds(5))
        {
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(popoverInner);

            if (string.IsNullOrWhiteSpace(PopoverText))
            {
                UnableToLoadMessage = "[Popover] string.IsNullOrWhiteSpace(PopoverText)";
                return false;
            }

            return true;
        }

        public string PopoverText => popoverInner.Value();

        public static IList<Popover> GetPopovers(IWebDriver driver)
        {
            var locator = By.ClassName("popover");
            return driver.FindElements(locator).Select(e => new Popover(driver, e)).ToList();
        }
    }
}
