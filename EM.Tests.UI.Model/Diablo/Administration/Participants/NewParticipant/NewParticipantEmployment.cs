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
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #isBlackoutInsider[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.isBlackoutInsider']")]
        private IWebElement isBlackoutInsider;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #isOfficer[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.isOfficer']")]
        private IWebElement isOfficer;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #isSection16Insider[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.isSection16Insider']")]
        private IWebElement isSection16Insider;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #isNamedExecutive[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.isNamedExecutive']")]
        private IWebElement isNamedExecutive;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #isOver10PercentOwner[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.isOver10PercentOwner']")]
        private IWebElement isOver10PercentOwner;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #isDirector[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.isDirector']")]
        private IWebElement isDirector;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #suspendAwardVestUponTerm[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.suspendAwardVestUponTerm']")]
        private IWebElement suspendAwardVestUponTerm;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #title[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.title']")]
        private IWebElement title;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #department[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.department']")]
        private IWebElement department;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #branch[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.branch']")]
        private IWebElement branch;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #section[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.section']")]
        private IWebElement section;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #subsidiary[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.subsidiary']")]
        private IWebElement subsidiary;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #taxEntityID[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.taxEntityID']")]
        private IWebElement taxEntityID;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm'] #experienceGroup[ng-model='ctrl.participantService.equityHolder.equityHolderCompanyInfo.experienceGroup']")]
        private IWebElement experienceGroup;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='employmentForm']")]
        private IWebElement formemploymentForm;

#pragma warning restore 649, 169
        #endregion

        #region Accessors

        public bool IsBlackoutInsider => GetCheckBoxSelected(isBlackoutInsider);
        public NewParticipantEmployment SetIsBlackoutInsider(bool value) => SetCheckBoxSelected(isBlackoutInsider, value);
        public bool IsOfficer => GetCheckBoxSelected(isOfficer);
        public NewParticipantEmployment SetIsOfficer(bool value) => SetCheckBoxSelected(isOfficer, value);
        public bool IsSection16Insider => GetCheckBoxSelected(isSection16Insider);
        public NewParticipantEmployment SetIsSection16Insider(bool value) => SetCheckBoxSelected(isSection16Insider, value);
        public bool IsNamedExecutive => GetCheckBoxSelected(isNamedExecutive);
        public NewParticipantEmployment SetIsNamedExecutive(bool value) => SetCheckBoxSelected(isNamedExecutive, value);
        public bool IsOver10PercentOwner => GetCheckBoxSelected(isOver10PercentOwner);
        public NewParticipantEmployment SetIsOver10PercentOwner(bool value) => SetCheckBoxSelected(isOver10PercentOwner, value);
        public bool IsDirector => GetCheckBoxSelected(isDirector);
        public NewParticipantEmployment SetIsDirector(bool value) => SetCheckBoxSelected(isDirector, value);
        public bool SuspendAwardVestUponTerm => GetCheckBoxSelected(suspendAwardVestUponTerm);
        public NewParticipantEmployment SetSuspendAwardVestUponTerm(bool value) => SetCheckBoxSelected(suspendAwardVestUponTerm, value);
        public string Title => title.Value();
        public NewParticipantEmployment SelectTitle(string value) => EnterValue(title, value);
        public string Department => department.Value();
        public NewParticipantEmployment SelectDepartment(string value) => EnterValue(department, value);
        public string Branch => branch.Value();
        public NewParticipantEmployment SelectBranch(string value) => EnterValue(branch, value);
        public string Section => section.Value();
        public NewParticipantEmployment SelectSection(string value) => EnterValue(section, value);
        public string Subsidiary => subsidiary.Value();
        public NewParticipantEmployment SelectSubsidiary(string value) => EnterValue(subsidiary, value);
        public string TaxEntity => taxEntityID.Value();
        public NewParticipantEmployment SelectTaxEntity(string value) => EnterValue(taxEntityID, value);
        public string ExperienceGroup => experienceGroup.Value();
        public NewParticipantEmployment SelectExperienceGroup(string value) => EnterValue(experienceGroup, value);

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
            this.ElementDisplayed(formemploymentForm);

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
