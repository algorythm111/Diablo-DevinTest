using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants
{
    public class ParticipantsList : BaseEmPage<ParticipantsList>
    {
        private const string PATH = "/em/Administration/Participants/Index";

        public static class Column
        {
            public const string Name = "NAME";
            public const string ParticipantId = "PARTICIPANT ID";
            public const string Relationship = "RELATIONSHIP";
            public const string Status = "STATUS";
            public const string Department = "DEPARTMENT";
            public const string HireDate = "HIRE DATE";
            public const string TerminationDate = "TERMINATION DATE";
            public const string Section16Insider = "SECTION 16 INSIDER";
            public const string AnnualSalary = "ANNUAL SALARY";
            public const string NickName = "NICK NAME";
            public const string FirstName = "FIRST NAME";
            public const string LastName = "LAST NAME";
            public const string CompensationSource = "COMPENSATION SOURCE";
            public const string ExperienceGroup = "EXPERIENCE GROUP";
            public const string OwnershipPercent = "OWNERSHIP PERCENT";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = "date-picker-input[date-model='vm.currentSelectedDate']")]
        private IWebElement currentDatePicker;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public ParticipantsListActions Actions { get; }
        public DropdownCalendar CurrentDateCalendar => new DropdownCalendar(currentDatePicker);

        public ParticipantsList(IWebDriver driver)
            : this(driver, null) { }

        public ParticipantsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Actions = new ParticipantsListActions(driver);
            this.Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ParticipantsList] spinner is displayed";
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

        public int Count => Grid.Count;

        public ParticipantDetailsProfile Open(int index)
        {
            Grid.ClickRow(index);
            return new ParticipantDetailsProfile(driver, null, null).Load();
        }

        public ParticipantDetailsProfile OpenFirst(string columnName, string value)
        {
            Grid.ClickRowWhere(columnName, value);
            return new ParticipantDetailsProfile(driver).Load();
        }

        public ParticipantsList Select(int index)
        {
            Grid.SelectRow(index);
            return this;
        }

        public ParticipantsList SelectAll()
        {
            Grid.SelectAll();
            return this;
        }

        #region Filter Methods
        public ParticipantsList FilterReset()
        {
            Grid.FilterReset();
            return this;
        }

        public ParticipantsList FilterByName(string value)
        {
            Grid.FilterReset(Column.Name, value);
            return this;
        }

        public ParticipantsList FilterById(string value)
        {
            Grid.FilterReset(Column.ParticipantId, value);
            return this;
        }

        public ParticipantsList FilterByRelationship(string value)
        {
            Grid.FilterReset(Column.Relationship, value);
            return this;
        }

        public ParticipantsList FilterByStatus(string value)
        {
            Grid.FilterReset(Column.Status, value);
            return this;
        }

        public ParticipantsList FilterByDepartment(string value)
        {
            Grid.FilterReset(Column.Department, value);
            return this;
        }

        public ParticipantsList FilterByHireDate(string from, string to)
        {
            Grid.FilterReset(Column.HireDate, from, to);
            return this;
        }

        public ParticipantsList FilterByTerminationDate(string from, string to)
        {
            Grid.FilterReset(Column.TerminationDate, from, to);
            return this;
        }

        public ParticipantsList FilterBySection16Insider(string value)
        {
            Grid.FilterReset(Column.Section16Insider, value);
            return this;
        }
        #endregion

        public ParticipantsList Select(params string[] participantCodes)
        {
            log.Debug($"ParticipantsList.Select ( {string.Join(", ", participantCodes)} )");
            Grid.FilterReset();
            foreach (var code in participantCodes)
            {
                Grid.FilterBy(Column.ParticipantId, new[] { code });
                Grid.SelectAllWhereEquals(Column.ParticipantId, code);
            }
            return this;
        }
    }
}
