using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal
{
    public class ExerciseWizardStep1 : BaseEmPage<ExerciseWizardStep1>
    {
        private const string PATH = "/sys/participant/option_exercise_process_newppt.aspx";
        private readonly ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        // Buttons
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_btnCancel;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_btnNext;

        //Title
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_lblTitle;

        // Grant List
        [FindsBy(How = How.CssSelector, Using = "#ctl00_Main_gvGrants > tbody > tr")]
        private IList<IWebElement> grants;

#pragma warning restore 649
        #endregion

        public ExerciseWizardStep1(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(ctl00_Main_lblTitle);

            if (ctl00_Main_lblTitle.Text != "Step 1: Select Grant To Exercise")
            {
                UnableToLoadMessage = "[ExerciseWizardStep1] Invalid Title";
                return false;
            }
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.OpenPortal(null, PATH);
            }
        }


        private void ClickCancel()
        {
            ctl00_Main_btnCancel.Click();
        }

        private void ClickNext()
        {
            ctl00_Main_btnNext.Click();
        }

        public PortalDashboard Cancel()
        {
            ClickCancel();
            return new PortalDashboard(driver).Load();
        }

        public ExerciseWizardStep2 Next()
        {
            ClickNext();
            return new ExerciseWizardStep2(driver).Load();
        }

        public ExerciseWizardStep1 SelectGrant(string grantNumber)
        {
            // TODO Here is a problem now in case of long list of grants: if grant in bottom of list - footer clickable instead and get an System.InvalidOperationException 
            var grant = Grants.FirstOrDefault(x => x.GrantNumber == grantNumber);

            if (grant == null)
            {
                throw new InvalidOperationException("[ExerciseWizardStep1] No such grant: Grant Number = " + grantNumber);
            }

            grant.Select();
            return this;
        }

        public IList<GrantItem> Grants => grants.Select(e => new GrantItem(e)).ToList();

        public class GrantItem : BaseComponent
        {
            private readonly IWebElement container;

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.TagName)]
            private IWebElement input;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement grantNumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement grantDate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement grantType;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement grantPrice;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(7)")]
            private IWebElement exercisableShares;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(8)")]
            private IWebElement blockedFromExercise;

#pragma warning restore 649
            #endregion

            public GrantItem(IWebElement container)
                : base(container)
            {
                this.container = container;
            }

            public GrantItem Select()
            {
                input.Click();
                return this;
            }

            public string GrantNumber => grantNumber.Value();
            public string GrantDate => grantDate.Value();
            public string GrantType => grantType.Value();
            public string GrantPrice => grantPrice.Value();
            public string ExercisableShares => exercisableShares.Value();
            public string BlockedFromExercise => blockedFromExercise.Value();
        }
    }
}
