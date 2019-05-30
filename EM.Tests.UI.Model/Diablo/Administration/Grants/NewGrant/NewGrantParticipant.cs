using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant
{
    /// <summary>
    /// Administration - Grants - Actions - New Grant - First Tab: 1. SELECT PARTICIPANT
    /// https://beta.easiadmin.com/em/Administration/Grants/Detail#/Grantees
    /// </summary>
    public class NewGrantParticipant : BaseEmPage<NewGrantParticipant>
    {
        private const string PATH = "/em/Administration/Grants/Detail";
        private const string FRAGMENT = "/Grantees";

        public class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string Relationship = "RELATIONSHIP";
            public static readonly string Status = "STATUS";
            public static readonly string Department = "DEPARTMENT";
            public static readonly string HireDate = "HIRE DATE";
            public static readonly string Branch = "BRANCH";
        }

        #region  Elements
#pragma warning disable 649

        // Back-Next buttons
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'previousStep()')]")]
        private IWebElement BackButton;

        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'nextStep()')]")]
        private IWebElement NextButton;

        [FindsBy(How = How.CssSelector, Using = "[name='Participants Selection'] .title-bar h1")]
        private IWebElement Header;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement uiGridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public NewGrantParticipant(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, uiGridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(uiGridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewGrantParticipant] Spinner is displayed";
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

        #region Getters

        public bool BackEnabled => BackButton.Enabled;
        public bool NextEnabled => NextButton.Enabled;
        public string HeaderText => Header.Text;

        #endregion

        /// <summary>
        /// Click on Next button to open the Grant Details Page
        /// </summary>
        public NewGrantBasicInfo Next()
        {
            log.Debug("Click Next button");
            NextButton.Click();
            return new NewGrantBasicInfo(driver).Load();
        }

        /// <summary>
        /// Select the first visible participant that has given relationship.
        /// NOTE! The item must be visible in the grid!
        /// </summary>
        /// <param name="value">Relationship value: Employee or Non-Employee</param>
        /// <returns></returns>
        public string SelectOneByRelationship(string value)
        {
            for (int i = 0; i < Grid.Count; i++)
            {
                var row = Grid.GetRow(i);
                var relationship = row["RELATIONSHIP"];
                if (relationship.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                {
                    Grid.SelectRow(i);
                    return row[Column.ParticipantId];
                }
            }

            throw new ArgumentException($"There is no participants with '{value}' relationship");
        }

        public string SelectEmployee()
        {
            return SelectOneByRelationship("Employee");
        }

        [Obsolete("Create a temporary non-employee and filter by code instead")]
        public string SelectNonEmployee()
        {
            return SelectOneByRelationship("Non-Employee");
        }

        public string SelectEmployeeHiredBefore(DateTime maxHireDate)
        {
            for (int i = 0; i < Grid.Count; i++)
            {
                var row = Grid.GetRow(i);
                var relationship = row["RELATIONSHIP"];
                if (relationship.Equals("Employee", StringComparison.InvariantCultureIgnoreCase))
                {
                    if (maxHireDate >= DiabloHelper.ParseDate(row["HIRE DATE"]))
                    {
                        Grid.SelectRow(i);
                        return row[Column.ParticipantId];
                    }
                }
            }

            throw new ArgumentException($"There is no Employees hired before '{maxHireDate}'");
        }

        public NewGrantParticipant FilterReset()
        {
            Grid.FilterReset();
            return this;
        }

        public NewGrantParticipant FilterByHireDate(string from, string to)
        {
            Grid.FilterReset(Column.HireDate, from, to);
            return this;
        }

        /// <summary>
        /// Select participants by their ParticipantCodes
        /// </summary>
        /// <param name="participantCodes"></param>
        /// <returns></returns>
        public NewGrantParticipant Select(params string[] participantCodes)
        {
            foreach (var code in participantCodes)
            {
                Grid.FilterBy(Column.ParticipantId, code);
                Grid.SelectRow(0);
            }
            return this;
        }

        public NewGrantParticipant SelectMultipleBySubstring(string participantCodeSubstring)
        {
            Grid.FilterBy(Column.ParticipantId, participantCodeSubstring);
            Grid.SelectAll();
            return this;
        }
    }
}
