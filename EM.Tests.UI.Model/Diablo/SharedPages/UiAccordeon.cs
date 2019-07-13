using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    // [Obsolete]
    public abstract class UiAccordeon<T> : SlowLoadableComponentEx<T>
        where T : SlowLoadableComponentEx<T>
    {
#pragma warning disable 649
        [FindsBy(How = How.TagName, Using = "uib-accordion")]
        IWebElement container;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.toggleAll()']")]
        IWebElement expandButton;
#pragma warning restore 649

        public UiAccordeon(IWebDriver driver, ILineWriter output)
             : base(driver, output, TimeSpan.FromSeconds(30))
        {
            PageFactory.InitElements(driver, this);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[UiAccordeon] spinner is displayed";
                output.WriteLine(UnableToLoadMessage);
                return false;
            }
            return container.Displayed && expandButton.Displayed;
        }

        protected override void ExecuteLoad()
        {
            //
        }
    }
}
