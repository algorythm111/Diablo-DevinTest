using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyCompanyList : BaseLegacyPage<LegacyCompanyList>
    {
        private const string PATH = "/sys/system_admin/companylist.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement AddNewButton;

        [FindsBy(How = How.Id)]
        private IWebElement txtSearchText;

        [FindsBy(How = How.Id)]
        private IWebElement btnView;

        [FindsBy(How = How.CssSelector, Using = "#gvCompanyList tr[class^='RRecCell']")]
        private IList<IWebElement> companies;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public LegacyCompanyList(IWebDriver driver)
            : this(driver, null)
        { }


        public LegacyCompanyList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(5))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            ElementDisplayed(txtSearchText);
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                Open(PATH);
            }
        }

        public LegacyCompanyDetail AddNew()
        {
            AddNewButton.Click();
            return new LegacyCompanyDetail(driver).Load();
        }

        public LegacyCompanyList EnterSearch(string value)
        {
            txtSearchText.Set(value);
            return this;
        }

        public LegacyCompanyList View()
        {
            btnView.Click();
            return new LegacyCompanyList(driver).Load();
        }


        public IList<CompanyRecord> Companies => companies.Select(e => new CompanyRecord(driver, e)).ToList();

        public class CompanyRecord : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1) > a")]
            private IWebElement companyName;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2) > a")]
            private IWebElement roles;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3) > a")]
            private IWebElement users;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement companyType;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement contractStartDate;

#pragma warning restore 649
            #endregion

            private IWebDriver driver;

            public CompanyRecord(IWebDriver driver, IWebElement container)
                : base(container)
            {
                this.driver = driver;
            }

            public string CompanyName => companyName.Value();
            public string Roles => roles.Value();
            public string Users => users.Value();
            public string CompanyType => companyType.Value();
            public string ContractStartDate => contractStartDate.Value();

            public LegacyCompanyDetail ClickCompanyName()
            {
                companyName.Click();
                return new LegacyCompanyDetail(driver).Load();
            }
        }
    }
}
