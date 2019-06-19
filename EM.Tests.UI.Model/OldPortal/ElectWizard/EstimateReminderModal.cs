using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.OldPortal
{
    public class EstimateReminderModal : BaseEmPage<EstimateReminderModal>
    {
        const string PATH = "/sys/participant/option_exercise_process_newppt.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_UserResponsePopup_MsgPanel;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_UserResponsePopup_btnMsgOK;

#pragma warning restore 649
        #endregion

        public EstimateReminderModal(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(ctl00_Main_UserResponsePopup_MsgPanel);
            this.ElementDisplayed(ctl00_Main_UserResponsePopup_btnMsgOK);

            return true;
        }

        protected override void ExecuteLoad()
        {
            // 
        }

        private void ClickCloseWindow()
        {
            ctl00_Main_UserResponsePopup_btnMsgOK.Click();
        }

        public ExerciseDetailFinalStepModal CloseWindow()
        {
            ClickCloseWindow();
            return new ExerciseDetailFinalStepModal(driver).Load();
        }
    }
}
