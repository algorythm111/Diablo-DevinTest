using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class ContactHistory : Modal<ContactHistory>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='item in ctrl.historicalItems track by $index']")]
        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='item in ctrl.historicalItems']")] // TODO old locator, remove
        IList<IWebElement> historicalItems;

#pragma warning restore 649
        #endregion

        public ContactHistory(IWebDriver driver)
            : base(driver)
        {
        }

        public ParticipantDetailsContact Cancel()
        {
            ClickCancel();
            return new ParticipantDetailsContact(driver).Load();
        }

        public IReadOnlyList<Address> Addresses => historicalItems.Select(e => new Address(e)).ToList().AsReadOnly();

        public class Address : BaseComponent
        {

            #region Elements
#pragma warning disable 649, 169

            [FindsBy(How = How.Name)]
            IWebElement addressLine1;

            [FindsBy(How = How.Name)]
            IWebElement addressLine2;

            [FindsBy(How = How.Name)]
            IWebElement addressLine3;

            [FindsBy(How = How.Name)]
            IWebElement city;

            [FindsBy(How = How.Name)]
            IWebElement postalCode;

            [FindsBy(How = How.Name)]
            IWebElement country;

            [FindsBy(How = How.Name)]
            IWebElement state;

            [FindsBy(How = How.Name)]
            IWebElement district;

            [FindsBy(How = How.Name)]
            IWebElement phone;

            [FindsBy(How = How.Name, Using = "residentialAddressAsOf")]
            IWebElement addressAsOf;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.delete(item)']")]
            IWebElement delete;

#pragma warning restore 649, 169
            #endregion

            readonly IWebElement context;

            public Address(IWebElement context)
                : base(context)
            {
                this.context = context;
            }

            public string AsOf => addressAsOf.Value();
            public DateTime AsOfAsDateTime => DiabloHelper.ParseDate(AsOf);
            public string AddressLine1 => addressLine1.Value();
            public string AddressLine2 => addressLine2.Value();
            public string AddressLine3 => addressLine3.Value();
        }
    }
}
