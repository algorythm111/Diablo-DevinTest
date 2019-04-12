using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant
{
    public class NewParticipantContact : BaseEmPage<NewParticipantContact>
    {
        private const string PATH = "/em/Administration/Participants/Detail";
        private const string FRAGMENT = "/Contact";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement rPhone;

        [FindsBy(How = How.Id)]
        private IWebElement raddressLine1;

        [FindsBy(How = How.Id)]
        private IWebElement raddressLine2;

        [FindsBy(How = How.Id)]
        private IWebElement raddressLine3;

        [FindsBy(How = How.Id)]
        private IWebElement raddressLine4;

        [FindsBy(How = How.Id)]
        private IWebElement rstate;

        [FindsBy(How = How.Id)]
        private IWebElement rcountry;

#pragma warning restore 649
        #endregion

        private ILoadableComponent parentPage;

        public NewParticipantContact(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(10))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "invalid path";
                log.Debug(UnableToLoadMessage);
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "invalid fragment";
                log.Debug(UnableToLoadMessage);
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "spinner is displayed";
                log.Debug(UnableToLoadMessage);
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


        #region Getters
        #endregion

        #region Setters

        public NewParticipantContact EnterHomePhone(string value)
        {
            rPhone.Set(value);
            return this;
        }

        public NewParticipantContact EnterHomeAddress1(string value)
        {
            raddressLine1.Set(value);
            return this;
        }

        public NewParticipantContact EnterHomeAddress2(string value)
        {
            raddressLine2.Set(value);
            return this;
        }

        public NewParticipantContact EnterHomeAddress3(string value)
        {
            raddressLine3.Set(value);
            return this;
        }

        public NewParticipantContact EnterHomeAddress4(string value)
        {
            raddressLine4.Set(value);
            return this;
        }

        public NewParticipantContact SelectHomeState(string value)
        {
            rstate.Set(value);
            return this;
        }

        public NewParticipantContact SelectHomeCountry(string value)
        {
            rcountry.Set(value);
            return this;
        }

        #endregion
    }
}
