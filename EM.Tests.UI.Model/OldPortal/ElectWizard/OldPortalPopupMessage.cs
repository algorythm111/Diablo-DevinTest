using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.OldPortal.ElectWizard
{
    public class OldPortalPopupMessage : BaseEmPage<OldPortalPopupMessage>
    {
        const string PATH = "/sys/participant/option_exercise_detail_newppt.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_UserResponsePopup_MsgPanel;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_UserResponsePopup_btnMsgOK;

        [FindsBy(How = How.Id)]
        IWebElement ctl00_Main_UserResponsePopup_lblTitle;

#pragma warning restore 649
        #endregion

        public string Title => ctl00_Main_UserResponsePopup_lblTitle.Value();

        public OldPortalPopupMessage(IWebDriver driver)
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
        
        private void ClickYes()
        {
            ctl00_Main_UserResponsePopup_btnMsgOK.Click();
        }
        
        public ExerciseDetail Yes()
        {
            ClickYes();
            return new ExerciseDetail(driver).Load();
        }
    }
}
