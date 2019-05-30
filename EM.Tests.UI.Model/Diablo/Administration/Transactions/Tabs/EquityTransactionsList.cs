using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    /// <summary>
    /// Administration -> Transactions -> 'Equity Transactions' tab
    /// </summary>
    public class EquityTransactionsList : BaseEmPage<EquityTransactionsList>
    {
        const string PATH = "/em/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions";

        public static class Column
        {
            public static readonly string EventDate = "EVENT DATE";
            public static readonly string EventShares = "EVENT SHARES";
            public static readonly string EventType = "EVENT TYPE";
            public static readonly string GrantDate = "GRANT DATE";
            public static readonly string GrantNumber = "GRANT NUMBER";
            public static readonly string GrantPrice = "GRANT PRICE";
            public static readonly string GrantType = "GRANT TYPE";
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string SequenceNumber = "SEQUENCE NUMBER";
            public static readonly string SharesGranted = "SHARES GRANTED";
            public static readonly string Status = "STATUS";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public EquityTransactionsActions Actions;

        public EquityTransactionsList(IWebDriver driver)
            : this(driver, null) { }

        public EquityTransactionsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
            Actions = new EquityTransactionsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EquityTransactionsList] Spinner is displayed";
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
            Grid.Load();
        }

        private void OpenOnlyByGrantNumber(string grantNumber)
        {
            var wait = new DefaultWait<EquityTransactionsList>(this);
            wait.Timeout = TimeSpan.FromSeconds(30);
            wait.Until(p =>
            {
                FilterByGrantNumber(grantNumber);
                var count = Grid.GetColumn(EquityTransactionsList.Column.GrantNumber).Count(n => n.Equals(grantNumber));
                wait.Message = $"There are {count} transactions for grant {grantNumber}";
                if (count == 1) return true;
                driver.Navigate().Refresh();
                new EquityTransactionsList(driver).Load();
                return false;
            });
            Grid.ClickRowWhere(EquityTransactionsList.Column.GrantNumber, grantNumber);
        }

        /// <summary>
        /// Opens transaction by grant number. Waits until there is one transaction per given grant.
        /// Will throw timeout when there are 0 or more than one transaction per given grant.
        /// </summary>
        /// <param name="grantNumber"></param>
        /// <returns></returns>
        public TransactionDetails OpenTransaction(string grantNumber)
        {
            OpenOnlyByGrantNumber(grantNumber);
            return new TransactionDetails(driver).Load();
        }

        public TransactionDetails OpenTransaction(string grantNumber, TransactionType transactionType)
        {
            FilterByGrantNumberAndTransactionType(grantNumber, transactionType);
            if (Grid.Count == 0)
            {
                throw new TransactionNotFoundException($"There is no transaction of type {transactionType.GetDescription()} for the award {grantNumber}");
            }
            Grid.ClickRow(0);
            return new TransactionDetails(driver).Load();
        }

        public TransactionDetails OpenTransactionDetails(int index = 0)
        {
            if (Grid.Count == 0)
            {
                throw new TransactionNotFoundException("The list of transactions is empty");
            }
            Grid.ClickRow(index);
            return new TransactionDetails(driver).Load();
        }

        public TransactionDetails OpenTransactionWhere(string columnName, string value)
        {
            try
            {
                Grid.ClickRowWhere(columnName, value);
            }
            catch (Exception)
            {
                driver.Navigate().Refresh();
                driver.WaitForDiabloSpinner();
                try
                {
                    Grid.ClickRowWhere(columnName, value);
                }
                catch (Exception exception)
                {
                    throw new TransactionNotFoundException("Transaction not found", exception);
                }
            }
            return new TransactionDetails(driver).Load();
        }

        public TransactionDetails OpenTransactionWhere(Func<IDictionary<string, string>, bool> predicate)
        {
            Grid.ClickRow(predicate);
            return new TransactionDetails(driver).Load();
        }

        public EquityTransactionsList FilterByGrantNumber(string grantNumber)
        {
            Grid.FilterReset(EquityTransactionsList.Column.GrantNumber, grantNumber);
            return this;
        }

        public EquityTransactionsList FilterByGrantNumberAndTransactionType(string grantNumber, TransactionType transactionType)
        {
            Grid.FilterReset(EquityTransactionsList.Column.GrantNumber, grantNumber);
            Grid.FilterBy(EquityTransactionsList.Column.EventType, transactionType.GetDescription());
            return this;
        }

        public EquityTransactionsList FilterByName(string name)
        {
            Grid.FilterReset(EquityTransactionsList.Column.Name, name);
            return this;
        }

        public EquityTransactionsList FilterByParticipantId(string participantId)
        {
            Grid.FilterReset(EquityTransactionsList.Column.ParticipantId, participantId);
            return this;
        }

        public EquityTransactionsList FilterByGrantType(string grantType)
        {
            Grid.FilterReset(EquityTransactionsList.Column.GrantType, grantType);
            return this;
        }

        public int Delete(string awardNumber)
        {
            Grid.FilterReset(EquityTransactionsList.Column.GrantNumber, awardNumber);
            int numSelected = Grid.SelectAllWhere(EquityTransactionsList.Column.GrantNumber, awardNumber);
            new EquityTransactionsActions(driver).DeleteSelectedAction().Ok();
            new Alert(driver).ExpectingSuccess().Load();
            return numSelected;
        }
    }
}
