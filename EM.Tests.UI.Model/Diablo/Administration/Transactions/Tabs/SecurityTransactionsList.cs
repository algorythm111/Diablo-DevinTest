using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SecurityTransactionsList : BaseEmPage<SecurityTransactionsList>
    {
        private const string PATH = "/em/Administration/Transactions/Index";
        private const string FRAGMENT = "/Transactions/SecurityTransactions";

        public static class Column
        {
            public static readonly string NAME = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string CertificateNumber = "CERTIFICATE NUMBER";
            public static readonly string IssueType = "ISSUE TYPE";
            public static readonly string IssueDate = "ISSUE DATE";
            public static readonly string IssuePrice = "ISSUE PRICE";
            public static readonly string SharesIssued = "SHARES ISSUED";
            public static readonly string Security = "SECURITY";
            public static readonly string Status = "STATUS";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }

        private readonly ILoadableComponent parentPage;

        public SecurityTransactionsList(IWebDriver driver)
            : this(driver, null) { }

        public SecurityTransactionsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
            Grid.Load();
        }

        public SecurityTransactionsList FilterByParticipant(string equityHolderCode)
        {
            Grid.FilterReset(Column.ParticipantId, new[] { equityHolderCode });
            return this;
        }

        public SecurityTransactionsList FilterByParticipantAndType(string equityHolderCode, IssueType issueType)
        {
            Grid.FilterReset(Column.ParticipantId, new[] { equityHolderCode });
            Grid.FilterBy(Column.IssueType, new[] { issueType.GetDescription() });
            return this;
        }

        public SecurityTransactionsList FilterByParticipantAndTypeAndStatus(string equityHolderCode, IssueType issueType, IssueStatus status)
        {
            Grid.FilterReset(Column.ParticipantId, new[] { equityHolderCode });
            Grid.FilterBy(Column.IssueType, new[] { issueType.GetDescription() });
            Grid.FilterBy(Column.Status, new[] { status.GetDescription() });
            return this;
        }

        public SecurityTransactionDetails FilterByAndOpen(string columnName, string value)
        {
            Grid.FilterReset(columnName, new[] { value });
            Grid.ClickRowWhere(columnName, value);
            return new SecurityTransactionDetails(driver).Load();
        }

        public SecurityTransactionDetails Open(int index)
        {
            Grid.ClickRow(index);
            return new SecurityTransactionDetails(driver).Load();
        }
    }
}
