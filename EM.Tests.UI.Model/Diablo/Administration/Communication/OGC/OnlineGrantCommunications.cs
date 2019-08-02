using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using Retry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.OGC
{
    public class OnlineGrantCommunications : BaseEmPage<OnlineGrantCommunications>
    {
        private const string PATH = "/EM/Administration/Communication/Index";
        private const string FRAGMENT = "/OGC";
        private const string FRAGMENT_WITH_GRANTS_REGEX = "/OGC/Grants/\\d+";
        private const string FRAGMENT_WITH_SEED_CAPITAL_REGEX = "/OGC/SeedCapital/\\d+";

        public static class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string GrantNumber = "GRANT NUMBER";
            public static readonly string GrantActionStatus = "GRANT ACTION STATUS";
            public static readonly string SeedCapitalId = "SEED CAPITAL ID";
            public static readonly string SecurityName = "SECURITY NAME";
            public static readonly string PricipalIssued = "PRICIPAL ISSUED";
            public static readonly string GrantActionSetup = "GRANT ACTION SETUP";
            public static readonly string Released = "RELEASED";
            public static readonly string IssueDate = "ISSUE DATE";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.grantPackageSection.open']")]
        private IWebElement grantPackageSection;

        [FindsBy(How = How.Id)]
        private IWebElement grantPackageCode;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat=\"document in ctrl.packageCodeDocuments.documents | orderBy: 'documentName' track by $index\"]")]
        private IList<IWebElement> packageCodeDocuments;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.resetSelectedGrantStatus()']")]
        private IWebElement resetSelectedGrantStatus;

        [FindsBy(How = How.CssSelector, Using = ".card-body [ng-show='ctrl.selectedPackageCode !== null'] .nav-tabs-title")]
        private IWebElement detailListTabBar;

        [FindsBy(How = How.CssSelector, Using = ".card-body [ng-show='ctrl.selectedPackageCode !== null'] .nav-tabs-title [ui-sref^='OnlineGrantCommunications.Grants']")]
        private IWebElement grantsTab;

        [FindsBy(How = How.CssSelector, Using = ".card-body [ng-show='ctrl.selectedPackageCode !== null'] .nav-tabs-title [ui-sref^='OnlineGrantCommunications.SeedCapital']")]
        private IWebElement seedCapitalTab;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public OnlineGrantCommunications(IWebDriver driver) : this(driver, null) { }

        public OnlineGrantCommunications(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentMatch(FRAGMENT);
            this.ElementDisplayed(grantPackageCode);

            if (GrantPackageCodes.Count < 2)
            {
                UnableToLoadMessage = "[OnlineGrantCommunications] No Grant Package Codes";
                return false;
            }

            // Do not check for spinner on load because the treasure-overlay-spinner with active class is attached to the DOM but placed inside a hidden element

            if (DiabloHelper.IsSpinnerDisplayed(grantPackageSection))
            {
                UnableToLoadMessage = "[OnlineGrantCommunications] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public IReadOnlyList<Item> PackageCodeDocuments => packageCodeDocuments.Select(e => new Item(e)).ToList().AsReadOnly();

        public IReadOnlyList<string> GrantPackageCodes => grantPackageCode.Values();

        public bool DetailListTabBarDisplayed => detailListTabBar.IsDisplayed();

        public OnlineGrantCommunications SelectGrantPackageCode(string value)
        {
            log.Debug($"OnlineGrantCommunications.SelectGrantPackageCode({value})");
            grantPackageCode.Set(value);

            RetryHelper.Instance
                .Try(() => new UriBuilder(driver.Url).Fragment)
                .WithTimeLimit(TimeSpan.FromSeconds(30))
                .Until(f => new Regex(FRAGMENT_WITH_GRANTS_REGEX).IsMatch(f));

            Grid.Load();
            return this;
        }

        // ---
        public OnlineGrantCommunications ReleaseGrantsInPackageForViewing(string grantPackageCode, params string[] awardNumbers)
        {
            SelectGrantPackageCode(grantPackageCode);

            Grid.FilterReset();
            foreach (var awardNumber in awardNumbers)
            {
                Grid.FilterBy(Column.GrantNumber, awardNumber);
                int selected = Grid.SelectAllWhereEquals(Column.GrantNumber, awardNumber);

                if (selected == 0)
                {
                    throw new AwardNotFoundException($"Grant doesn't exist: {awardNumber}");
                }
            }

            return new OnlineGrantCommunicationsActions(driver).ReleaseGrantsInPackageForViewing();
        }

        public OnlineGrantCommunications UnreleaseAllGrantsInPackage(string grantPackageCode)
        {
            SelectGrantPackageCode(grantPackageCode);
            return new OnlineGrantCommunicationsActions(driver).UnreleaseAllGrantsInPackage();
        }

        public void ResetSelectedGrantStatus()
        {
            resetSelectedGrantStatus.Click();
            new Alert(driver).ExpectingSuccess().Load();
            driver.WaitForDiabloSpinner(2, 30);
        }

        public void OpenGrants()
        {
            grantsTab.Click();
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(d => grantsTab.ClassContains("tab-title-active")
                && new Regex(FRAGMENT_WITH_GRANTS_REGEX).IsMatch(new UriBuilder(driver.Url).Fragment));
            driver.WaitForDiabloSpinner();
        }

        public void OpenSeedCapital()
        {
            seedCapitalTab.Click();
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(d => seedCapitalTab.ClassContains("tab-title-active")
                && new Regex(FRAGMENT_WITH_SEED_CAPITAL_REGEX).IsMatch(new UriBuilder(driver.Url).Fragment));
            driver.WaitForDiabloSpinner();
        }

        public class Item : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'document-')]")]
            private IWebElement document;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.ogcService.getDocumentFile(document.id)']")]
            private IWebElement getDocumentFile;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'fileName-')]")]
            private IWebElement fileName;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'mergeTypeDocument-')]")]
            private IWebElement mergeTypeDocument;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'acceptanceDocument-')]")]
            private IWebElement acceptanceDocument;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteDocument(document.id)']")]
            private IWebElement deleteDocument;

#pragma warning restore 649
            #endregion

            private IWebDriver driver;

            public Item(IWebElement container)
                : base(container)
            {
                this.driver = container.GetDriver();
            }

            public string DocumentName => document.Value();
            public string FileName => fileName.Value();
            public string MergeTypeDocument => mergeTypeDocument.Value();
            public string AcceptanceDocument => acceptanceDocument.Value();

            public void Download()
            {
                getDocumentFile.Click();
            }

            public ConfirmDialog Delete()
            {
                deleteDocument.Click();
                return new ConfirmDialog(driver).Load();
            }

            public OnlineGrantCommunications DeleteAndConfirm()
            {
                Delete().Ok();
                Alert.WaitSpinning(driver);
                DiabloHelper.WaitForUniversalSpinner(driver);
                return new OnlineGrantCommunications(driver);
            }
        }
    }
}
