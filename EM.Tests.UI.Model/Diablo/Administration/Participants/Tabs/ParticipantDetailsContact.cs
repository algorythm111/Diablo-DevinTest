using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class ParticipantDetailsContact : BaseEmPage<ParticipantDetailsContact>
    {
        private const string PATH = "/em/Administration/Participants/Detail";
        private const string FRAGMENT = "/Contact";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "input[name='emailAddress']")]
        IWebElement emailAddress;

        [FindsBy(How = How.Id)]
        IWebElement rPhone;

        [FindsBy(How = How.Id)]
        IWebElement bPhone;

        [FindsBy(How = How.Id)]
        private IWebElement raddressLine1;

        [FindsBy(How = How.Id)]
        private IWebElement raddressLine2;

        [FindsBy(How = How.Id)]
        private IWebElement raddressLine3;

        [FindsBy(How = How.Id)]
        private IWebElement raddressLine4;

        [FindsBy(How = How.Id)]
        private IWebElement baddressLine1;

        [FindsBy(How = How.Id)]
        private IWebElement baddressLine2;

        [FindsBy(How = How.Id)]
        private IWebElement baddressLine3;

        [FindsBy(How = How.Id)]
        private IWebElement rcity;

        [FindsBy(How = How.Id)]
        IWebElement bcity;

        [FindsBy(How = How.Id)]
        private IWebElement rstate;

        [FindsBy(How = How.Id)]
        IWebElement bstate;

        [FindsBy(How = How.Id)]
        IWebElement rzip;

        [FindsBy(How = How.Id)]
        IWebElement bzip;

        [FindsBy(How = How.Id)]
        IWebElement rregion;

        [FindsBy(How = How.Id)]
        IWebElement bregion;

        [FindsBy(How = How.Id)]
        IWebElement rcountry;

        [FindsBy(How = How.Id)]
        IWebElement bcountry;

        [FindsBy(How = How.Id)]
        IWebElement residentialAddressAsOf;

        [FindsBy(How = How.Id)]
        IWebElement residenceAddressHistory;

        [FindsBy(How = How.Id)]
        IWebElement businessAddressAsOf;

#pragma warning restore 649, 169
        #endregion

        readonly string id;
        readonly ILoadableComponent parentPage;
        readonly string path;

        public ParticipantDetailsContact(IWebDriver driver) : this(driver, null, null) { }

        public ParticipantDetailsContact(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;

            this.path = string.IsNullOrEmpty(id) ? PATH : PATH + "/" + id;
        }


        protected override bool EvaluateLoadedStatus()
        {
            this.PathMatch(path);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ParticipantDetailsContact] Spinner is displayed";
                return false;
            }

            // sometimes state/country doesn't appear instantly after spinner is hidden
            System.Threading.Thread.Sleep(1000);

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        public ParticipantDetailsContact EnterEmail(string value)
        {
            emailAddress.Set(value);
            return this;
        }

        public ParticipantDetailsContact EnterHomePhone(string value)
        {
            rPhone.Set(value);
            return this;
        }
        public ParticipantDetailsContact EnterWorkPhone(string value)
        {
            bPhone.Set(value);
            return this;
        }

        public string HomeCountry => rcountry.Value();
        public string HomeState => rstate.Value();
        public string Email => emailAddress.Value();
        public string HomePhone => rPhone.Value();
        public string WorkPhone => bPhone.Value();
        public string HomeAddress1 => raddressLine1.Value();
        public string HomeAddress2 => raddressLine2.Value();
        public string HomeAddress3 => raddressLine3.Value();
        public string HomeAddress4 => raddressLine4.Value();
        public string WorkAddress1 => baddressLine1.Value();
        public string WorkAddress2 => baddressLine2.Value();
        public string WorkAddress3 => baddressLine3.Value();
        public string WorkState => bstate.Value();
        public string WorkCountry => bcountry.Value();
        public string ResidentialAddressAsOf => residentialAddressAsOf.Value();
        public DateTime ResidentialAddressAsOfAsDateTime => DiabloHelper.ParseDate(ResidentialAddressAsOf);

        public IReadOnlyList<string> HomeCountries => rcountry.Values();
        public IReadOnlyList<string> HomeStates => rstate.Values();
        public IReadOnlyList<string> HomeRegions => rregion.Values();
        public IReadOnlyList<string> WorkCountries => bcountry.Values();
        public IReadOnlyList<string> WorkStates => bstate.Values();
        public IReadOnlyList<string> WorkRegions => bregion.Values();

        #region Setters

        // Home Address

        public ParticipantDetailsContact EnterHomeAddress1(string value)
        {
            raddressLine1.Set(value);
            return this;
        }

        public ParticipantDetailsContact EnterHomeAddress2(string value)
        {
            raddressLine2.Set(value);
            return this;
        }

        public ParticipantDetailsContact EnterHomeAddress3(string value)
        {
            raddressLine3.Set(value);
            return this;
        }

        public ParticipantDetailsContact EnterHomeAddress4(string value)
        {
            raddressLine4.Set(value);
            return this;
        }

        public ParticipantDetailsContact SelectHomeState(string value)
        {
            rstate.SelectOptionOnceReady(value);
            return this;
        }

        public ParticipantDetailsContact SelectHomeCountry(string value)
        {
            rcountry.SelectOptionOnceReady(value);
            return this;
        }

        public ParticipantDetailsContact EnterResidentialAddressAsOf(string value)
        {
            residentialAddressAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsContact EnterResidentialAddressAsOf(DateTime value)
        {
            return EnterResidentialAddressAsOf(DiabloHelper.Date(value));
        }

        public ContactHistory OpenResidenceAddressHistory()
        {
            residenceAddressHistory.Click();
            return new ContactHistory(driver).Load();
        }

        // Work Address

        public ParticipantDetailsContact EnterWorkAddress1(string value)
        {
            baddressLine1.Set(value);
            return this;
        }

        public ParticipantDetailsContact SelectWorkState(string value)
        {
            bstate.SelectOptionOnceReady(value);
            return this;
        }

        public ParticipantDetailsContact SelectWorkCountry(string value)
        {
            bcountry.SelectOptionOnceReady(value);
            return this;
        }

        public ParticipantDetailsContact EnterWorkAddressAsOf(string value)
        {
            businessAddressAsOf.Set(value);
            return this;
        }

        #endregion
    }
}
