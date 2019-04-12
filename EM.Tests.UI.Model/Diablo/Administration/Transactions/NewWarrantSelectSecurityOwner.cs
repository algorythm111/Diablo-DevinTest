using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewWarrantSelectSecurityOwner : BaseEmPage<NewWarrantSelectSecurityOwner>
    {
        const string PATH = "/EM/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions/Warrants/New/SelectSecurityOwner";

        public static class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string ParticipantsId = "PARTICIPANT ID";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.nextStep()']")]
        IWebElement nextStep;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public NewWarrantSelectSecurityOwner(IWebDriver driver) : this(driver, null) { }

        public NewWarrantSelectSecurityOwner(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewWarrantSelectSecurityOwner] Spinner is displayed";
                return false;
            }

            //if (Grid.Count == 0)
            //{
            //    UnableToLoadMessage = "[NewWarrantSelectSecurityOwner] Grid.Count == 0";
            //    return false;
            //}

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

        public NewWarrantCompleteDetails Next()
        {
            nextStep.Click();
            return new NewWarrantCompleteDetails(driver).Load();
        }

        public NewWarrantSelectSecurityOwner Select(params string[] codes)
        {
            foreach (var code in codes)
            {
                Grid.FilterReset(Column.ParticipantsId, new[] { code });
                var selected = Grid.SelectAllWhereEquals(Column.ParticipantsId, code);
                if (selected == 0)
                {
                    throw new EquityHolderNotFoundException();
                }
            }
            return this;
        }

        // Conv methods
        public Warrants Create(string participantCode, string securityName, int number,
            decimal sharePrice, decimal shares, DateTime issueDate, DateTime expirationDate)
        {
            Select(participantCode)
                .Next()
                .SelectSecurity(securityName)
                .EnterWarrantNumber(number)
                .EnterSharePrice(sharePrice)
                .EnterShares(shares)
                .EnterIssueDate(issueDate)
                .EnterExpirationDate(expirationDate);

            return new NewWarrantActions(driver).Save();
        }
    }
}
