using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants
{
    public class ParticipantsBulkEditModal : Modal<ParticipantsBulkEditModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement bulkeditasof;

        //Profile
        [FindsBy(How = How.Id)]
        IWebElement compensationSource;

        [FindsBy(How = How.Id)]
        IWebElement citizenship;

        [FindsBy(How = How.Id)]
        IWebElement exerciseTaxTreatment;

        [FindsBy(How = How.Id)]
        IWebElement homeCountry;

        [FindsBy(How = How.Id)]
        IWebElement hostCountry;

        [FindsBy(How = How.Id)]
        IWebElement expatriateTaxStatus;

        // Employment status

        [FindsBy(How = How.Id)]
        IWebElement relationship;

        [FindsBy(How = How.Id)]
        IWebElement hireDate;

        [FindsBy(How = How.Id)]
        IWebElement status;

        [FindsBy(How = How.Id)]
        IWebElement terminationType;

        [FindsBy(How = How.Id)]
        IWebElement terminationDate;

        // Employment info
        [FindsBy(How = How.Id)]
        IWebElement title;

        [FindsBy(How = How.Id)]
        IWebElement department;

        [FindsBy(How = How.Id)]
        IWebElement branch;

        [FindsBy(How = How.Id)]
        IWebElement section;

        [FindsBy(How = How.Id)]
        IWebElement subsidiary;

        [FindsBy(How = How.Id)]
        IWebElement annualSalary;

        [FindsBy(How = How.Id)]
        IWebElement taxEntityID;

        [FindsBy(How = How.Id)]
        IWebElement experienceGroup;

        // Checkboxes

        [FindsBy(How = How.Id)]
        IWebElement isBlackoutInsider;

        [FindsBy(How = How.Id)]
        IWebElement isOfficer;

        [FindsBy(How = How.Id)]
        IWebElement isSection16Insider;


        [FindsBy(How = How.Id)]
        IWebElement isNamedExecutive;

        [FindsBy(How = How.Id)]
        IWebElement isOver10PercentOwner;

        [FindsBy(How = How.Id)]
        IWebElement isDirector;

        [FindsBy(How = How.Id)]
        IWebElement suspendAwardVestUponTerm;

#pragma warning restore 649
        #endregion

        public ParticipantsBulkEditModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ParticipantsBulkEditModal] Spinner is displayed";
                return false;
            }

            // TODO need to wait until the data is loaded
            if (!CompensationSources.Any())
            {
                UnableToLoadMessage = "[ParticipantsBulkEditModal] !CompensationSources.Any()";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public ParticipantsBulkEditModal EnterSaveAsOf(string value)
        {
            bulkeditasof.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal EnterSaveAsOf(DateTime value)
        {
            return EnterSaveAsOf(DiabloHelper.Date(value));
        }

        public IReadOnlyList<string> CompensationSources => compensationSource.Values();

        public ParticipantsBulkEditModal SelectCompensationSource(string value)
        {
            compensationSource.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectCitizenship(string value)
        {
            citizenship.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectExerciseTaxTreatment(string value)
        {
            exerciseTaxTreatment.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectHomeCountry(string value)
        {
            homeCountry.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectHostCountry(string value)
        {
            hostCountry.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectExpatriateTaxStatus(string value)
        {
            expatriateTaxStatus.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectRelationship(string value)
        {
            relationship.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal EnterHiredOn(string value)
        {
            hireDate.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectStatus(string value)
        {
            status.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectTerminationType(string value)
        {
            terminationType.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal EnterTerminatedOn(string value)
        {
            terminationDate.Set(value);
            return this;
        }

        // Employment Info

        public ParticipantsBulkEditModal SelectTitle(string value)
        {
            title.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectDepartiment(string value)
        {
            department.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectBranchLocation(string value)
        {
            branch.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectSection(string value)
        {
            section.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectSubsidiary(string value)
        {
            subsidiary.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal EnterAnnualSalary(string value)
        {
            annualSalary.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal EnterAnnualSalary(decimal value)
        {
            return EnterAnnualSalary(value.ToString());
        }

        public ParticipantsBulkEditModal SelectTaxEntryCode(string value)
        {
            taxEntityID.Set(value);
            return this;
        }

        public ParticipantsBulkEditModal SelectExperienceGroup(string value)
        {
            experienceGroup.Set(value);
            return this;
        }

        public CheckboxElement BlackoutInsider => new CheckboxElement(isBlackoutInsider);
        public CheckboxElement Officer => new CheckboxElement(isOfficer);
        public CheckboxElement Section16Insider => new CheckboxElement(isSection16Insider);

        public CheckboxElement NamedExecutive => new CheckboxElement(isNamedExecutive);
        public CheckboxElement Over10PercentOwner => new CheckboxElement(isOver10PercentOwner);
        public CheckboxElement Director => new CheckboxElement(isDirector);
        public CheckboxElement SuspendAwardVestUponTerm => new CheckboxElement(suspendAwardVestUponTerm);

        public ParticipantsList Save()
        {
            ClickSave();
            return new ParticipantsList(driver).Load();
        }

        public ParticipantsList Cancel()
        {
            ClickCancel();
            return new ParticipantsList(driver).Load();
        }
    }
}
