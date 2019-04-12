using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant
{
    public class NewParticipantEmployment : BaseEmPage<NewParticipantEmployment>
    {
        private const string PATH = "/em/Administration/Participants/Detail";
        private const string FRAGMENT = "/Employment";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement isOver10PercentOwner;

        [FindsBy(How = How.Id)]
        IWebElement department;

#pragma warning restore 649
        #endregion

        private ILoadableComponent parentPage;

        public NewParticipantEmployment(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewParticipantEmployment] spinner is displayed";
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
        }

        public CheckboxElement Over10PercentOwner => new CheckboxElement(isOver10PercentOwner);

        public string[] Departments => department.Values().ToArray();
    }
}
