using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class NewEligibilityModal : Modal<NewEligibilityModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement participants;

        [FindsBy(How = How.XPath, Using = "//ul[contains(@id, 'typeahead') and contains(@class, 'dropdown-menu') and @role='listbox' and @style]")]
        IWebElement ListOfPossibleParticipants;

        [FindsBy(How = How.CssSelector, Using = "[ng-show*='ctrl.noparticipantFound']")]
        IWebElement noparticipantFound;

        [FindsBy(How = How.Id)]
        IWebElement birthDate;

        [FindsBy(How = How.Id)]
        IWebElement enrollmentPeriodNumber;

#pragma warning restore 649
        #endregion

        public NewEligibilityModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(participants);

            return base.EvaluateLoadedStatus();
        }

        public bool NoParticipantFoundDisplayed => noparticipantFound.IsDisplayed();

        public NewEligibilityModal EnterParticipant(string value)
        {
            participants.Set(value);
            try
            {
                ListOfPossibleParticipants.WaitDisplayed();
            }
            catch (WebDriverTimeoutException)
            {
                if (NoParticipantFoundDisplayed)
                    throw new EquityHolderNotFoundException();
                else
                    throw;
            }
            participants.SendKeys(Keys.Enter);
            DiabloHelper.WaitForUniversalSpinner(driver);
            return this;
        }

        public DateTime BirthDate => DiabloHelper.ParseDate(birthDate.Value());

        public NewEligibilityModal EnterBirthDate(DateTime value)
        {
            birthDate.Set(DiabloHelper.Date(value));
            return this;
        }

        public decimal EnrollmentPeriodNumber => decimal.Parse(new SelectElement(enrollmentPeriodNumber).SelectedOption.GetAttribute("value").Substring(7));

        public NewEligibilityModal SelectEnrollmentPeriodNumber(decimal value)
        {
            new SelectElement(enrollmentPeriodNumber).SelectByValue("number:" + value.ToString());
            return this;
        }

        public OfferingPeriodsDetailEligibility Save()
        {
            ClickSave();
            return new OfferingPeriodsDetailEligibility(driver).Load();
        }
    }
}
