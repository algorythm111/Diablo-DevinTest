using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyNavBar : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "#horizontalNav ul li a")]
        private IList<IWebElement> items;

        [FindsBy(How = How.Id, Using = "_ctl0_Header_li50101")]
        private IWebElement participants;

        [FindsBy(How = How.Id, Using = "_ctl0_Header_a50093")]
        private IWebElement transactions;

        [FindsBy(How = How.Id, Using = "_ctl0_Header_a22014")]
        private IWebElement optionsGrants;


        // system admin
        [FindsBy(How = How.Id, Using = "a100048")]
        private IWebElement customerService;

        [FindsBy(How = How.Id, Using = "a100047")]
        private IWebElement systemTools;

#pragma warning restore 649
        #endregion

        private readonly IWebDriver driver;

        public LegacyNavBar(IWebDriver driver)
            : base(driver)
        {
            this.driver = driver;
        }

        public IReadOnlyList<string> Items => items.Select(e => e.GetNodeText()).ToList().AsReadOnly();

        public LegacyParticipantList OpenParticipants()
        {
            participants.Click();
            return new LegacyParticipantList(driver).Load();
        }

        public LegacyNavBar ExpandTransactions()
        {
            transactions.Focus();
            new WebDriverWait(driver, TimeSpan.FromSeconds(3))
                .Until(ExpectedConditions.ElementToBeClickable(optionsGrants));
            return this;
        }

        public LegacyGrantList OpenOptionsGrants()
        {
            optionsGrants.Click();
            return new LegacyGrantList(driver).Load();
        }

        // System Administrator
        public T ClickCustomerService<T>() where T : LoadableComponent<T>
        {
            customerService.Click();
            System.Threading.Thread.Sleep(1000);
            var page = (T)Activator.CreateInstance(typeof(T), driver);
            return page.Load();
        }

        public T ClickSystemTools<T>() where T : LoadableComponent<T>
        {
            systemTools.Click();
            System.Threading.Thread.Sleep(1000);
            var page = (T)Activator.CreateInstance(typeof(T), driver);
            return page.Load();
        }
    }
}
