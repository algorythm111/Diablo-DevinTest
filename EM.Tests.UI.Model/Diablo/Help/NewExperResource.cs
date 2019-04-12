using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Help
{
    public class NewExperResource : BaseEmPage<NewExperResource>
    {
        private const string PATH = "/em/help/Content/Linked%20Topics/new_exper_resource.htm";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName)]
        IWebElement h1;
        /*
        [FindsBy(How = How.CssSelector, Using = "[href='welcome_new_experience.htm'")]
        [FindsBy(How = How.XPath, Using = "//a[contains(@href, 'New Experience Introduction')]")] // old locator, remove?
        IWebElement newExperienceIntroductionLink;
        */
        [FindsBy(How = How.CssSelector, Using = "a[title='Quick Tour']")]
        IWebElement quickTourLink;

        /*
        [FindsBy(How = How.CssSelector, Using = "[title='Getting Started Guide']")]
        [FindsBy(How = How.XPath, Using = "//a[contains(@href,'EM_Getting_Started')]")] // old locator, remove?
        IWebElement gettingStartedLink;
        */

        [FindsBy(How = How.CssSelector, Using = "a[href='menu_map.htm']")]
        IWebElement menuMapLink;

        [FindsBy(How = How.CssSelector, Using = "a[title='Training Videos']")]
        IWebElement trainingVideosLink;

        /*
        [FindsBy(How = How.CssSelector, Using = "a[title='Summit Presentations']")]
        IWebElement submitLink;
        */

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public NewExperResource(IWebDriver driver, string parentHandle, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(10), parentHandle)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            //this.ElementDisplayed(newExperienceIntroductionLink);
            this.ElementDisplayed(quickTourLink);
            //this.ElementDisplayed(gettingStartedLink);
            this.ElementDisplayed(menuMapLink);
            this.ElementDisplayed(trainingVideosLink);
            //this.ElementDisplayed(submitLink);

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
        }

        public string Title => h1.Text;
    }
}
