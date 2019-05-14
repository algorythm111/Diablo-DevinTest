using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Contact : Portal2BasePage<Portal2Contact>
    {
        private const string FRAGMENT = "/contact";
        private readonly ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "app-contact")]
        private IWebElement appContact;

        [FindsBy(How = How.CssSelector, Using = "app-contact > div:nth-child(1) > div > div > div.card-body > div:nth-child(1)")]
        private IWebElement companyDisplayedLine1;

        [FindsBy(How = How.CssSelector, Using = "app-contact > div:nth-child(1) > div > div > div.card-body > div:nth-child(2)")]
        private IWebElement companyDisplayedLine2;

        [FindsBy(How = How.CssSelector, Using = "app-contact > div:nth-child(1) > div > div > div.card-body > div:nth-child(3)")]
        private IWebElement companyDisplayedLine3;

#pragma warning restore 649
        #endregion

        public Portal2Contact(IWebDriver driver)
            : this(driver, null) { }

        public Portal2Contact(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            FragmentEqual(FRAGMENT);
            ElementDisplayed(appContact);
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                Open(FRAGMENT);
            }
        }

        public string CompanyDisplayedLine1 => companyDisplayedLine1.Value();
        public string CompanyDisplayedLine2 => companyDisplayedLine2.Value();
        public string CompanyDisplayedLine3 => companyDisplayedLine3.Value();
    }
}
