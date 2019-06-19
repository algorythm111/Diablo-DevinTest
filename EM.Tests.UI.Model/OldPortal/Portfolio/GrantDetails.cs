using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.OldPortal.Portfolio;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Awards.Enums;

namespace EM.Tests.UI.Model.OldPortal
{
    public class GrantDetails : BaseEmPage<GrantDetails>
    {
        static readonly string FRAGMENT = "/grants/grant-details/{id}/o";
        readonly string id;
        readonly ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        IWebElement pageTitle;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='schedules']")]
        IWebElement vestingScheduleSection;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='portalMainCtrl'] .ng-scope[ui-view]")]
        IWebElement controllerView;

        [FindsBy(How = How.CssSelector, Using = "[st-table='displayedCollections.docs'] > tbody > tr > td a[href*='pptportal/pptapis.asmx/RetrieveDocumentHttp?']")]
        IList<IWebElement> documentLinks;

        [FindsBy(How = How.CssSelector, Using = "div[src*='grant-summary-bar'] .card-body")]
        IWebElement grantSummaryCard;

        [FindsBy(How = How.CssSelector, Using = "div[src*='grant-summary-bar'] .card-body .table-condensed tr")]
        IList<IWebElement> grantSummaryRows;

#pragma warning restore 649
        #endregion

        private IWebElement GrantSummaryCellElement(string name) => grantSummaryRows
            .FirstOrDefault(r => r.FindElement(By.TagName("td")).Value() == name)
            ?.FindElement(By.CssSelector("td:nth-of-type(2)"));

        public string GrantNumber => GrantSummaryCellElement("Grant Number").Value();
        public DateTime GrantDate => GetDate(GrantSummaryCellElement("Grant Date"));
        public AwardType GrantType => GrantSummaryCellElement("Grant Type").Value().GetValueFromDescription<AwardType>();
        public GrantStatus Status => GrantSummaryCellElement("Status").Value().GetValueFromDescription<GrantStatus>();
        public GrantActionStatus ActionStatus => GrantSummaryCellElement("Action Status").Value().GetValueFromDescription<GrantActionStatus>();
        public string PlanName => GrantSummaryCellElement("Plan Name").Value();
        public string ScheduleType => GrantSummaryCellElement("Schedule Type").Value();
        public decimal AwardPrice => GetDecimal(GrantSummaryCellElement("Award Price"));
        public DateTime AcceptanceDate => GetDate(GrantSummaryCellElement("Acceptance Date"));
        public decimal SharesAwarded => GetDecimal(GrantSummaryCellElement("Shares Awarded"));
        public decimal EarnableShares => GetDecimal(GrantSummaryCellElement("Earnable Shares"));
        public decimal SharesEarned => GetDecimal(GrantSummaryCellElement("Shares Earned"));

        public int DocumentLinkCount => documentLinks.Count;

        public GrantDetails(IWebDriver driver)
            : this(driver, null, null) { }

        public GrantDetails(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.id = id;
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.ElementDisplayed(vestingScheduleSection);
            this.ElementDisplayed(grantSummaryCard);

            if (!pageTitle.Text.EndsWith("Details"))
            {
                UnableToLoadMessage = "[Portal GrandDetails] Title not loaded";
                return false;
            }
            if (getFragment() != null && !driver.CurrentFragmentEqualsTo(getFragment()))
            {
                UnableToLoadMessage = "[Portal GrandDetails] invalid fragment";
                return false;
            }

            var script = @"
                if (!window.$)
                    return false;
                var scope = $(arguments[0]).scope();
                return scope.loadgr && scope.loadgr != 'loading' &&
                       scope.loadgrterm && scope.loadgrterm != 'loading' &&
                       scope.loadpkgdocuments && scope.loadpkgdocuments != 'loading' &&
                       scope.loadgrantdocuments && scope.loadgrantdocuments != 'loading' &&
                       scope.loadexercises && scope.loadexercises != 'loading' &&
                       scope.loadschedules && scope.loadschedules != 'loading';
            ";
            var dataLoaded = driver.ExecuteJavaScript<bool>(script, controllerView.Unwrap());
            if (!dataLoaded)
            {
                UnableToLoadMessage = "[Portal GrandDetails] Data are not loaded";
                return false;
            }

            driver.WaitForPendingRequestsAndDigestCycle();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.OpenPortal(getFragment());
            }
        }

        public AcceptanceDocumentPage OpenDocument(int index)
        {
            if (index < 0 || index >= documentLinks.Count)
                throw new IndexOutOfRangeException($"# of links = {documentLinks.Count}; index = {index}");

            var oldHandle = driver.CurrentWindowHandle;
            var handle = new PopupWindowFinder(driver, TimeSpan.FromSeconds(10)).Click(documentLinks[index]);
            driver.SwitchTo().Window(handle);
            return new AcceptanceDocumentPage(driver, oldHandle).Load();
        }

        private string getFragment()
        {
            if (!string.IsNullOrEmpty(id))
            {
                return FRAGMENT.Replace("{id}", id);
            }
            return null;
        }
    }
}
