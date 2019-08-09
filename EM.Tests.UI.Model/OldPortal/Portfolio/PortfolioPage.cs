using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.OldPortal.Portfolio;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Tests.UI.Model.OldPortal
{
    public class PortfolioPage : BaseEmPage<PortfolioPage>
    {
        private static readonly string FRAGMENT = "/grants";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.XPath, Using = "//*[text()='No Data to Display']")]
        private IWebElement noDataToDisplay;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='theGrantsCtrl.acctSvc.company.enableLegacyExercise']")]
        private IWebElement exerciseOptions;

        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        private IWebElement pageTitle;

        //[FindsBy(How = How.CssSelector, Using = "loading[model='loadexerciseWizardSvc'] table.table-condensed tr:nth-child(1) td:nth-child(2)")]
        //private IWebElement Step2Label;

        //[FindsBy(How = How.CssSelector, Using = "tr[ng-repeat='gr in grants'] a")]
        //private IList<IWebElement> Exercisetrs;

        //[FindsBy(How = How.CssSelector, Using = "tr[ng-repeat*='ex in exercises']:first-child a")]
        //private IWebElement ExerciseNumber;

        //[FindsBy(How = How.Id)]
        //private IWebElement sharesIpt;

        //[FindsBy(How = How.CssSelector, Using = "a[ng-click*='exerciseCreate']")]
        //private IWebElement Step1BtnProceed;

        //[FindsBy(How = How.CssSelector, Using = "a[ng-click*='onFormSubmit']")]
        //private IWebElement Step2BtnIAgree;

        //[FindsBy(How = How.CssSelector, Using = "button[ng-click*='exerciseCommit']")]
        //private IWebElement Step3BtnConfirm;

        //[FindsBy(How = How.CssSelector, Using = "#grantExercised a")]
        //private IWebElement PaymentInfobtn;

        //[FindsBy(How = How.CssSelector, Using = "[st-safe-src='theGrantsCtrl.grants']")]
        //private IWebElement PortfolioGrantstable;

        // [FindsBy(How = How.CssSelector, Using = "tr[ng-repeat='gr in theGrantsCtrl.displayedCollections.perfawards']")]
        // [FindsBy(How = How.CssSelector, Using = "tr[ng-repeat='gr in theGrantsCtrl.displayedCollections.awards']")]

        [FindsBy(How = How.XPath, Using = "//*[contains(@st-table, 'theGrantsCtrl.displayedCollections.')]")]
        private IList<IWebElement> awardTables;

#pragma warning restore 649, 169
        #endregion

        private readonly ILoadableComponent parentPage;

        public PortfolioPage(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();

                // driver.OpenPortal(FRAGMENT);

                new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d =>
                {
                    d.OpenPortal(FRAGMENT);
                    System.Threading.Thread.Sleep(1000);
                    return new UriBuilder(d.Url).Fragment.EndsWith("/grants");
                });


            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentEqual(FRAGMENT);

            var modal = new WelcomeModal(driver);
            if (modal.Displayed())
            {
                UnableToLoadMessage = "[Portal PortfolioPage] WelcomeModal is displayed";
                modal.ClickContinueToSite();
                return false;
            }

            if (pageTitle.Text.Trim() != "Portfolio")
            {
                UnableToLoadMessage = "[Portal PortfolioPage] Invalid Title: " + pageTitle.Text;
                return false;
            }

            if (PortalHelper.IsPortalSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Portal PortfolioPage] Spinner is displayed";
                return false;
            }

            var grants = Grants;
            if (!grants.Any() && !noDataToDisplay.IsDisplayed())
            {
                UnableToLoadMessage = "[Portal PortfolioPage] !GrantsList.Any() && !noDataToDisplay.IsDisplayed()";
                return false;
            }

            log.Debug($"[PortfolioPage] Listed grants: {string.Join("; ", grants.Select(x => x.GrantNumber))}");
            System.Threading.Thread.Sleep(1000);
            log.Debug($"[PortfolioPage] Listed grants after 1 sec delay: {string.Join("; ", Grants.Select(x => x.GrantNumber))}");
            return true;
        }


        public ExerciseWizardStep1 ExerciseOptionsWizard()
        {
            exerciseOptions.Click();
            return new ExerciseWizardStep1(driver, null).Load();
        }

        public IReadOnlyList<AssignedGrant> Grants
        {
            get
            {
                var grants = new List<AssignedGrant>();
                foreach (var awardTable in awardTables)
                {
                    var headers = awardTable.FindElements(By.CssSelector("thead > tr > th")).Select(e => e.Value()).ToList();
                    var grantsInTable = awardTable.FindElements(By.CssSelector("tbody > tr"))
                        .Select(e => new AssignedGrant(e, headers, driver));
                    grants.AddRange(grantsInTable);
                }

                return grants;
            }
        }

        // convenience methods
        public AssignedGrant GetGrant(string awardNumber)
        {
            var grants = Grants.Where(x => x.GrantNumber == awardNumber);
            if (grants.Count() != 1)
            {
                throw new AwardNotFoundException("GrantNumber = " + awardNumber);
            }
            return grants.Single();
        }

        public PortalDashboard Accept(string grantNumber, string signature)
        {
            return GetGrant(grantNumber).Accept().AcceptGrant(signature).GoToDashboard();
        }

        public class AssignedGrant : BaseEmComponent<AssignedGrant>
        {
            #region Elements
#pragma warning disable 649
            private IList<IWebElement> cellElements => context.FindElements(By.TagName("td")).Where(e => e.Displayed).ToList();
#pragma warning restore 649
            #endregion

            private IWebElement grantNumber => (FindCell("Award No.") ?? FindCell("Grant Number") ?? FindCell("Option No."))
                .FindElement(By.CssSelector("[ui-sref='grant-details({grantid:gr.grantid,awardtype:gr.awardtype})']"));
            private IWebElement accept => FindCell("Action").FindElement(By.XPath(".//a[contains(@id, 'btn-grant-accept-')]"));
            private IWebElement taxElection => FindCell("Action").FindElement(By.XPath(".//*[contains(@ui-sref, 'grant-taxelection') and contains(text(),'Tax Election')]"));
            private IWebElement editTaxElection => FindCell("Action").FindElement(By.XPath(".//*[contains(@ui-sref, 'grant-taxelection') and contains(text(),'Edit Election')]"));

            private readonly IWebDriver driver;
            private readonly IWebElement rowElement;
            private readonly IList<string> headers;

            private IWebElement FindCell(string header) => headers.Contains(header) ? cellElements.ElementAt(headers.IndexOf(header)) : null;

            public AwardType AwardType => (FindCell("Type") ?? FindCell("Grant Type")).Value().GetValueFromDescription<AwardType>();
            public DateTime AwardDate => GetDate(FindCell("Award Date") ?? FindCell("Grant Date"));
            public decimal SharesAwarded => GetDecimal(FindCell("Shares Awarded") ?? FindCell("Shares Granted") ?? FindCell("Granted"));
            public decimal EarnableShares => GetDecimal(FindCell("Earnable Shares"));
            public decimal SharesEarned => GetDecimal(FindCell("Shares Earned"));
            public decimal DeferredVested => GetDecimal(FindCell("Deferred Vested"));
            public decimal SharesCancelled => GetDecimal(FindCell("Shares Cancelled") ?? FindCell("Cancelled"));
            public decimal GrantPrice => GetDecimal(FindCell("Grant Price"));
            public decimal SharesVested => GetDecimal(FindCell("Vested"));
            public decimal SharesUnvested => GetDecimal(FindCell("Unvested"));
            public decimal SharesExercised => GetDecimal(FindCell("Exercised"));
            public decimal SharesExercisable => GetDecimal(FindCell("Exercisable"));
            public string Plan => FindCell("Plan").Value();

            public AssignedGrant(IWebElement rowElement, IList<string> headers, IWebDriver driver)
                : base(rowElement)
            {
                this.rowElement = rowElement;
                this.headers = headers;
                this.driver = driver;
            }

            public string GrantNumber => grantNumber.Text.Trim();
            public bool TaxElectionDisplayed => taxElection.IsDisplayed();
            public bool EditElectionDisplayed => editTaxElection.IsDisplayed();
            public bool TaxElectionOrEditElectionDisplayed => TaxElectionDisplayed || EditElectionDisplayed;
            public bool AcceptDisplayed => accept.IsDisplayed();

            public GrantAccept Accept()
            {
                accept.Click();
                return new GrantAccept(driver).Load();
            }

            public TaxPaymentElection EditElection()
            {
                ClickEditElectionButton();
                return new TaxPaymentElection(driver).Load();
            }

            public TaxPaymentElection TaxElection()
            {
                ClickTaxElectionButton();
                return new TaxPaymentElection(driver).Load();
            }

            public TaxPaymentElection TaxElectionOrEditElection()
            {
                if (TaxElectionDisplayed)
                    return TaxElection();
                else
                    return EditElection();
            }

            public GrantDetails OpenDetails()
            {
                grantNumber.Click();
                return new GrantDetails(driver).Load();
            }

            private void ClickTaxElectionButton()
            {
                taxElection.ScrollToCenter().Click();
            }

            private void ClickEditElectionButton()
            {
                editTaxElection.ScrollToCenter().Click();
            }
        }
    }
}
