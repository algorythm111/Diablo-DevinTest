using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewSeedCapitalIssuanceParticipant : BaseEmPage<NewSeedCapitalIssuanceParticipant>
    {
        private const string PATH = "/em/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/Issuance/Participants";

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

        public NewSeedCapitalIssuanceParticipant(IWebDriver driver, ILoadableComponent parentPage = null)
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
                UnableToLoadMessage = "[NewSeedCapitalIssuanceParticipant] Spinner is displayed";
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

        public bool BackEnabled { get { return BackButton.Enabled; } }
        public bool NextEnabled { get { return NextButton.Enabled; } }
        public string HeaderText { get { return Header.Text; } }

        #endregion

        public NewSeedCapitalIssuanceDetails Next()
        {
            NextButton.Click();
            return new NewSeedCapitalIssuanceDetails(driver).Load();
        }

        /// <summary>
        /// Select participants by their ParticipantCodes
        /// </summary>
        /// <param name="participantCodes"></param>
        /// <returns></returns>
        public NewSeedCapitalIssuanceParticipant Select(params string[] participantCodes)
        {
            foreach (var code in participantCodes)
            {
                Grid.FilterBy(Column.ParticipantId, code);
                Grid.SelectRow(0);
            }
            return this;
        }
    }
}
