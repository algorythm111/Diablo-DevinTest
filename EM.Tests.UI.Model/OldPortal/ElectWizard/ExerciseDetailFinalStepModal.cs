using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal
{
    public class ExerciseDetailFinalStepModal : BaseEmPage<ExerciseDetailFinalStepModal>
    {
        const string PATH = "/sys/participant/option_exercise_detail_newppt.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_pnlWizardFinalStep;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_btnConfirmWizard;

#pragma warning restore 649
        #endregion

        public ExerciseDetailFinalStepModal(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(ctl00_Main_pnlWizardFinalStep);
            this.ElementDisplayed(ctl00_Main_btnConfirmWizard);

            return true;
        }

        protected override void ExecuteLoad()
        {
            // 
        }


        private void ClickContinue()
        {
            ctl00_Main_btnConfirmWizard.Click();

            // wait until modal disappears
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d =>
            {
                var elements = new List<IWebElement>();
                elements.AddRange(d.FindElements(By.ClassName("msgPopupStyle")));
                elements.AddRange(d.FindElements(By.ClassName("modalBackground")));
                return elements.All(e => !e.Displayed);
            });
        }


        public ExerciseDetail Continue()
        {
            ClickContinue();
            return new ExerciseDetail(driver).Load();
        }
    }
}
