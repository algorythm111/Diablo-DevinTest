using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal
{
    public class ExerciseWizardStep2 : BaseEmPage<ExerciseWizardStep2>
    {
        const string PATH = "/sys/participant/option_exercise_process_newppt.aspx";

        #region Elements
#pragma warning disable 649

        // Buttons
        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_btnCancel;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_btnPrevious;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_btnNext;

        //Title
        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_lblTitle;

        // Grant info
        [FindsBy(How = How.CssSelector, Using = "#ctl00_Main_pnlGrantInfo table > tbody > tr:nth-child(1) > td:nth-child(2)")]
        IWebElement grantsNumber;

        [FindsBy(How = How.CssSelector, Using = "#ctl00_Main_pnlGrantInfo table > tbody > tr:nth-child(1) > td:nth-child(3)")]
        IWebElement grantsDate;

        [FindsBy(How = How.CssSelector, Using = "#ctl00_Main_pnlGrantInfo table > tbody > tr:nth-child(1) > td:nth-child(4)")]
        IWebElement grantsType;

        [FindsBy(How = How.CssSelector, Using = "#ctl00_Main_pnlGrantInfo table > tbody > tr:nth-child(1) > td:nth-child(5)")]
        IWebElement grantsPrice;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_lblGIExerciseable;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_lblGIExerciseDate;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_txtExerciseShares;

#pragma warning restore 649
        #endregion

        public ExerciseWizardStep2(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(ctl00_Main_lblTitle);

            if (ctl00_Main_lblTitle.Text != "Step 2: Exercise Information")
            {
                UnableToLoadMessage = "[ExerciseWizardStep2] Invalid Title";
                return false;
            }
            return true;
        }

        protected override void ExecuteLoad()
        {
            // -
        }


        private void ClickCancel()
        {
            ctl00_Main_btnCancel.Click();
        }

        private void ClickPrevious()
        {
            ctl00_Main_btnPrevious.Click();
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

        public ExerciseWizardStep1 Previous()
        {
            ClickNext();
            return new ExerciseWizardStep1(driver, null).Load();
        }


        public ExerciseWizardStep3 Next()
        {
            ClickNext();
            return new ExerciseWizardStep3(driver).Load();
        }

        public string GrantNumber => grantsNumber.GetNodeText();
        public string GrantDate => grantsDate.GetNodeText();
        public string GrantType => grantsType.GetNodeText();
        public string GrantPrice => grantsPrice.GetNodeText();
        public string Exercisable => ctl00_Main_lblGIExerciseable.Value();
        [Obsolete]
        public int ExercisableAsInt => int.Parse(Exercisable);
        public decimal ExercisableAsDecimal => decimal.Parse(Exercisable);

        public string ExerciseDate => ctl00_Main_lblGIExerciseDate.Value();
        public DateTime ExerciseDateAsDateTime;

        public ExerciseWizardStep2 EnterSharesToExercise(string value)
        {
            ctl00_Main_txtExerciseShares.Set(value);
            return this;
        }

        public ExerciseWizardStep2 EnterSharesToExercise(decimal value)
        {
            return EnterSharesToExercise(value.ToString());
        }
        
    }
}
