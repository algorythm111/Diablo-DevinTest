using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class NewContributionModal : Modal<NewContributionModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement participants;

        [FindsBy(How = How.Id)]
        private IWebElement contributionDate;

        [FindsBy(How = How.Id)]
        private IWebElement contributionType;

        [FindsBy(How = How.Id)]
        private IWebElement amount;

#pragma warning restore 649
        #endregion

        public NewContributionModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(participants);
            ElementDisplayed(contributionDate);
            ElementDisplayed(contributionType);
            ElementDisplayed(amount);

            return base.EvaluateLoadedStatus();
        }
        public Typeahead Participants => new Typeahead(participants);
        public string ContributionDate => contributionDate.Value();
        public string ContributionType => contributionType.Value();
        public string Amount => amount.Value();

        public NewContributionModal EnterParticipant(string value)
        {
            Participants.Set(value);
            return this;
        }

        public NewContributionModal EnterContributionDate(string value)
        {
            contributionDate.Set(value);
            return this;
        }

        public NewContributionModal EnterContributionDate(DateTime value)
        {
            return EnterContributionDate(DiabloHelper.Date(value));
        }

        public NewContributionModal SelectContributionType(string value)
        {
            contributionType.Set(value);
            return this;
        }

        public NewContributionModal SelectContributionType(ESPPContributionType value)
        {
            return SelectContributionType(value.GetDescription());
        }

        public NewContributionModal EnterAmount(string value)
        {
            amount.Set(value);
            return this;
        }

        public NewContributionModal EnterAmount(decimal value)
        {
            return EnterAmount(value.ToString());
        }

        public OfferingPeriodsPurchasePeriodContributions Save()
        {
            ClickSave();
            return new OfferingPeriodsPurchasePeriodContributions(driver).Load();
        }

        public OfferingPeriodsPurchasePeriodContributions Save(string ppt, DateTime contributionDate, ESPPContributionType type, decimal amount)
        {
            EnterParticipant(ppt);
            EnterContributionDate(contributionDate);
            SelectContributionType(type);
            EnterAmount(amount);
            return Save();
        }

        public OfferingPeriodsPurchasePeriodContributions Cancel()
        {
            ClickCancel();
            return new OfferingPeriodsPurchasePeriodContributions(driver).Load();
        }
    }
}
