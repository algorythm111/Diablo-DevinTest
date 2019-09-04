using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants
{
    public class GrantsList : BaseEmPage<GrantsList>
    {
        private static readonly string PATH = "/em/Administration/Grants/Index";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement uiGridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public GrantsListActions Actions { get; }

        public GrantsList(IWebDriver driver)
            : this(driver, null) { }

        public GrantsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, uiGridContainer);
            Actions = new GrantsListActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(uiGridContainer);

            /*
            if (DiabloHelper.HasPendingRequests(driver))
            {
                UnableToLoadMessage = "[GrantsList] HasPendingRequests";
                return false;
            }*/

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[GrantsList] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
            Grid.Load();
        }

        public GrantDetailsProfile Open(int index)
        {
            Grid.ClickRow(index);
            return new GrantDetailsProfile(driver).Load();
        }

        public GrantDetailsProfile OpenByParticipantId(string value)
        {
            return OpenFirst(Column.ParticipantId, value);
        }

        public GrantDetailsProfile OpenByType(string value)
        {
            return OpenFirst(Column.GrantType, value);
        }

        private int GetIndexOf(string columnName = "", string value = "")
        {
            var index = (string.IsNullOrEmpty(columnName) || string.IsNullOrEmpty(value))
                ? 0 : Grid.IndexOf(columnName, value);

            if (index < 0)
            {
                throw new InvalidOperationException($"No such grant: {columnName} = {value}");
            }

            return index;
        }

        public GrantDetailsProfile OpenFirst(string columnName = "", string value = "")
        {
            Grid.FilterBy(columnName, value);
            return Open(GetIndexOf(columnName, value));
        }

        public GrantDetailsProfile OpenFirst(IDictionary<string, string[]> filters)
        {
            Grid.FilterReset(filters);
            Grid.ClickRow(0);
            return new GrantDetailsProfile(driver).Load();
        }

        public GrantsList SelectFirst(string columnName = "", string value = "")
        {
            Grid.FilterBy(columnName, value);
            Grid.SelectRow(GetIndexOf(columnName, value));
            return this;
        }

        public GrantsList Select(IDictionary<string, string[]> filters)
        {
            Grid.FilterReset(filters);
            Grid.SelectRow(0);
            return this;
        }

        public GrantsList FilterReset()
        {
            Grid.FilterReset();
            return this;
        }


        public GrantsList FilterByName(string value)
        {
            Grid.FilterReset(Column.Name, value);
            return this;
        }

        public GrantsList FilterByParticipantId(string value)
        {
            Grid.FilterReset(Column.ParticipantId, value);
            return this;
        }

        public GrantsList FilterByGrantNumber(string value)
        {
            Grid.FilterReset(Column.GrantNumber, value);
            return this;
        }

        public GrantsList FilterByGrantType(string value)
        {
            Grid.FilterReset(Column.GrantType, value);
            return this;
        }

        public GrantsList FilterByGrantType(AwardType value)
        {
            return FilterByGrantType(value.GetDescription());
        }

        public GrantsList FilterByGrantPrice(string value)
        {
            Grid.FilterReset(Column.GrantPrice, value);
            return this;
        }

        public GrantsList FilterByGrantStatus(string value)
        {
            Grid.FilterReset(Column.GrantStatus, value);
            return this;
        }

        public GrantsList FilterBySharesGranted(string value)
        {
            Grid.FilterReset(Column.SharesGranted, value);
            return this;
        }

        public GrantsList FilterBySharesGranted(int value)
        {
            return FilterBySharesGranted(value.ToString());
        }

        public GrantsList FilterByPlan(string value)
        {
            Grid.FilterReset(Column.Plan, value);
            return this;
        }

        public static class Column
        {
            public const string Name = "NAME";
            public const string ParticipantId = "PARTICIPANT ID";
            public const string GrantNumber = "GRANT NUMBER";
            public const string GrantType = "GRANT TYPE";
            public const string GrantDate = "GRANT DATE";
            public const string GrantPrice = "GRANT PRICE";
            public const string GrantStatus = "GRANT STATUS";
            public const string SharesGranted = "SHARES GRANTED";
            public const string Plan = "PLAN";
            public const string SharesVested = "SHARES VESTED";
            public const string SharesReleased = "SHARES RELEASED";
            public const string ExercisableShares = "EXERCISABLE SHARES";
            public const string OptionsExercised = "OPTIONS EXERCISED";
            public const string OptionsSharesCancelled = "OPTIONS / SHARES CANCELLED";
            public const string Outstanding = "OUTSTANDING";
            public const string UnvestedBalance = "UNVESTED BALANCE";
            public const string Prefix = "PREFIX";
            public const string Suffix = "SUFFIX";
            public const string ExpirationDate = "EXPIRATION DATE";
            public const string RequireExerciseApproval = "REQUIRE EXERCISE APPROVAL";
            public const string AllowEarlyExercise = "ALLOW EARLY EXERCISE";
            public const string PerformanceSchedule = "PERFORMANCE SCHEDULE";
            public const string CancelledShares = "CANCELLED SHARES";
            public const string GrantPackageCode = "GRANT PACKAGE CODE";
            public const string GrantActionSetup = "GRANT ACTION SETUP";
            public const string SpecialInstructions = "SPECIAL INSTRUCTIONS";
            public const string PerformanceType = "PERFORMANCE TYPE";
            public const string ExpenseStartType = "EXPENSE START TYPE";
            public const string FilingDate83b = "83B FILING DATE";
        }
    }
}
