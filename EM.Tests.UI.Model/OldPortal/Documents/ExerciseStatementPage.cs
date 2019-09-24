using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.OldPortal.Documents
{
    public class ExerciseStatementPage : BaseEmPage<ExerciseStatementPage>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".card-body.text-center")]
        IWebElement noDataMessage;

#pragma warning restore 649
        #endregion

        public ExerciseStatementPage(IWebDriver driver, string currentHandle)
             : base(driver, TimeSpan.FromSeconds(30), currentHandle)
        {
        }
        public string NoDataMessage => noDataMessage.Text;

        protected override void ExecuteLoad()
        {
            //
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!noDataMessage.Displayed)
            {
                UnableToLoadMessage = "[ExerciseStatementPage] Title not displayed";
                return false;
            }
            return true;
        }
    }
}
