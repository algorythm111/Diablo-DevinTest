using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class ParticipantDetailsEmpl : BaseEmPage<ParticipantDetailsEmpl>
    {
        private const string PATH = "/em/Administration/Participants/Detail/{id}";
        private const string PATH_REGEXP = "/em/Administration/Participants/Detail/[\\d]+";
        private const string FRAGMENT = "/Employment";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.Id)]
        IWebElement isBlackoutInsider;

        [FindsBy(How = How.Id)]
        IWebElement isBlackoutInsiderAsOf;

        [FindsBy(How = How.Id)]
        IWebElement isBlackoutInsiderHistory;


        [FindsBy(How = How.Id)]
        IWebElement isSection16Insider;

        [FindsBy(How = How.Id)]
        IWebElement isSection16InsiderAsOf;

        [FindsBy(How = How.Id)]
        IWebElement isSection16InsiderHistory;


        [FindsBy(How = How.Id)]
        IWebElement isOver10PercentOwner;

        [FindsBy(How = How.Id)]
        IWebElement isOver10PercentOwnerAsOf;

        [FindsBy(How = How.Id)]
        IWebElement isOver10PercentOwnerHistory;


        [FindsBy(How = How.Id)]
        IWebElement isOfficer;

        [FindsBy(How = How.Id)]
        IWebElement isOfficerAsOf;

        [FindsBy(How = How.Id)]
        IWebElement isOfficerHistory;


        [FindsBy(How = How.Id)]
        IWebElement isNamedExecutive;

        [FindsBy(How = How.Id)]
        IWebElement isNamedExecutiveAsOf;

        [FindsBy(How = How.Id)]
        IWebElement isNamedExecutiveHistory;


        [FindsBy(How = How.Id)]
        IWebElement isDirector;

        [FindsBy(How = How.Id)]
        IWebElement isDirectorAsOf;

        [FindsBy(How = How.Id)]
        IWebElement isDirectorHistory;


        [FindsBy(How = How.Id)]
        IWebElement suspendAwardVestUponTerm;


        [FindsBy(How = How.Id)]
        IWebElement title;

        [FindsBy(How = How.Id)]
        IWebElement titleAsOf;

        [FindsBy(How = How.Id)]
        IWebElement titleHistory;

        [FindsBy(How = How.Id)]
        IWebElement department;

        [FindsBy(How = How.Id)]
        IWebElement departmentAsOf;

        [FindsBy(How = How.Id)]
        IWebElement departmentHistory;

        [FindsBy(How = How.Id)]
        IWebElement branch;

        [FindsBy(How = How.Id)]
        IWebElement branchAsOf;

        [FindsBy(How = How.Id)]
        IWebElement branchHistory;

        [FindsBy(How = How.Id)]
        IWebElement section;

        [FindsBy(How = How.Id)]
        IWebElement sectionAsOf;

        [FindsBy(How = How.Id)]
        IWebElement sectionHistory;

        [FindsBy(How = How.Id)]
        IWebElement subsidiary;

        [FindsBy(How = How.Id)]
        IWebElement subsidiaryAsOf;

        [FindsBy(How = How.Id)]
        IWebElement subsidiaryHistory;

        [FindsBy(How = How.Id)]
        IWebElement taxEntityID;

        [FindsBy(How = How.Id)]
        IWebElement taxEntityIDAsOf;

        [FindsBy(How = How.Id)]
        IWebElement taxEntityCodeHistory;

        [FindsBy(How = How.Id)]
        IWebElement experienceGroup;

        [FindsBy(How = How.Id)]
        IWebElement experienceGroupAsOf;

        [FindsBy(How = How.Id)]
        IWebElement experienceGroupHistory;

#pragma warning restore 649, 169
        #endregion

        private string id;
        private ILoadableComponent parentPage;

        public ParticipantDetailsEmpl(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (GetPath() != null && !driver.CurrentPathEqualsTo(GetPath()))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] Invalid path";
                return false;
            }
            else if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] path does not match regexp";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] Invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] Spinner is displayed";
                return false;
            }

            // check asof dates load
            if (string.IsNullOrEmpty(BlackoutInsiderAsOf))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] BlackoutInsiderAsOf is empty";
                return false;
            }

            if (string.IsNullOrEmpty(OfficerAsOf))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] OfficerAsOf is empty";
                return false;
            }

            if (string.IsNullOrEmpty(Section16InsiderAsOf))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] Section16InsiderAsOf is empty";
                return false;
            }

            if (string.IsNullOrEmpty(NamedExecutiveAsOf))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] NamedExecutiveAsOf is empty";
                return false;
            }

            if (string.IsNullOrEmpty(Over10PercentOwnerAsOf))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] Over10PercentOwnerAsOf is empty";
                return false;
            }

            if (string.IsNullOrEmpty(DirectorAsOf))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] DirectorAsOf is empty";
                return false;
            }

            if (DiabloHelper.HasPendingRequests(driver))
            {
                UnableToLoadMessage = "[ParticipantDetailsEmpl] HasPendingRequests";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && GetPath() != null)
            {
                parentPage.Load();
                driver.Open(GetPath(), FRAGMENT);
            }
        }

        private string GetPath()
        {
            if (!string.IsNullOrEmpty(id))
            {
                return PATH.Replace("{id}", id);
            }
            return null;
        }

        public CheckboxElement BlackoutInsider => new CheckboxElement(isBlackoutInsider);
        public CheckboxElement Officer => new CheckboxElement(isOfficer);
        public CheckboxElement Section16Insider => new CheckboxElement(isSection16Insider);
        public CheckboxElement NamedExecutive => new CheckboxElement(isNamedExecutive);
        public CheckboxElement Over10PercentOwner => new CheckboxElement(isOver10PercentOwner);
        public CheckboxElement Director => new CheckboxElement(isDirector);

        public CheckboxElement SuspendAwardVestUponTerm => new CheckboxElement(suspendAwardVestUponTerm);

        public string BlackoutInsiderAsOf => isBlackoutInsiderAsOf.Value();
        public DateTime BlackoutInsiderAsOfAsDateTime => DiabloHelper.ParseDate(BlackoutInsiderAsOf);
        public string OfficerAsOf => isOfficerAsOf.Value();
        public DateTime OfficerAsOfAsDateTime => DiabloHelper.ParseDate(OfficerAsOf);
        public string Section16InsiderAsOf => isSection16InsiderAsOf.Value();
        public DateTime Section16InsiderAsOfAsDateTime => DiabloHelper.ParseDate(Section16InsiderAsOf);
        public string NamedExecutiveAsOf => isNamedExecutiveAsOf.Value();
        public DateTime NamedExecutiveAsOfAsDateTime => DiabloHelper.ParseDate(NamedExecutiveAsOf);
        public string Over10PercentOwnerAsOf => isOver10PercentOwnerAsOf.Value();
        public DateTime Over10PercentOwnerAsOfAsDateTime => DiabloHelper.ParseDate(Over10PercentOwnerAsOf);
        public string DirectorAsOf => isDirectorAsOf.Value();
        public DateTime DirectorAsOfAsDateTime => DiabloHelper.ParseDate(DirectorAsOf);


        public string Title => title.Value();
        public string Department => department.Value();
        public string BranchLocation => branch.Value();
        public string Section => section.Value();
        public string Subsidiary => subsidiary.Value();
        public string TaxEntityCode => taxEntityID.Value();
        public string ExperienceGroup => experienceGroup.Value();

        public IReadOnlyList<string> Titles => title.Values();
        public IReadOnlyList<string> Departments => department.Values();
        public IReadOnlyList<string> BranchLocations => branch.Values();
        public IReadOnlyList<string> Sections => section.Values();
        public IReadOnlyList<string> Subsidiaries => subsidiary.Values();
        public IReadOnlyList<string> TaxEntityCodes => taxEntityID.Values();
        public IReadOnlyList<string> ExperienceGroups => experienceGroup.Values();

        public string BranchLocationAsOf => branchAsOf.Value();
        public string TaxEntityCodeAsOf => taxEntityIDAsOf.Value();
        public DateTime TaxEntityCodeAsOfAsDateTime => DiabloHelper.ParseDate(TaxEntityCodeAsOf);
        public string ExperienceGroupAsOf => experienceGroupAsOf.Value();
        public DateTime ExperienceGroupAsOfAsDateTime => DiabloHelper.ParseDate(ExperienceGroupAsOf);

        public bool IsBlackoutInsider => new CheckboxElement(isBlackoutInsider).Selected;
        public bool IsOfficer => new CheckboxElement(isOfficer).Selected;
        public bool IsSection16Insider => new CheckboxElement(isSection16Insider).Selected;
        public bool IsNamedExecutive => new CheckboxElement(isNamedExecutive).Selected;
        public bool IsOver10PercentOwner => new CheckboxElement(isOver10PercentOwner).Selected;
        public bool IsDirector => new CheckboxElement(isDirector).Selected;

        public ParticipantDetailsEmpl EnterDepartmentAsOfDate(string value)
        {
            departmentAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterDepartmentAsOfDate(DateTime value)
        {
            return EnterDepartmentAsOfDate(DiabloHelper.Date(value));
        }

        public string DepartmentAsOf => departmentAsOf.Value();
        public DateTime DepartmentAsOfAsDateTime => DiabloHelper.ParseDate(DepartmentAsOf);
        public string SectionAsOf => sectionAsOf.Value();
        public DateTime SectionAsOfAsDateTime => DiabloHelper.ParseDate(SectionAsOf);
        public string SubsidiaryAsOf => subsidiaryAsOf.Value();
        public DateTime SubsidiaryAsOfAsDateTime => DiabloHelper.ParseDate(SubsidiaryAsOf);

        [Obsolete]
        public ParticipantDetailsEmpl SelectSection16Insider()
        {
            new RadioButton(isSection16Insider).Select();
            return this;
        }

        [Obsolete]
        public ParticipantDetailsEmpl DeselectSection16Insider()
        {
            new RadioButton(isSection16Insider).Deselect();
            return this;
        }

        [Obsolete]
        public ParticipantDetailsEmpl SelectNamedExecutive()
        {
            new RadioButton(isNamedExecutive).Select();
            return this;
        }

        [Obsolete]
        public ParticipantDetailsEmpl DeselectNamedExecutive()
        {
            new RadioButton(isNamedExecutive).Deselect();
            return this;
        }

        [Obsolete]
        public ParticipantDetailsEmpl SelectOver10PercentOwner()
        {
            new RadioButton(isOver10PercentOwner).Select();
            return this;
        }

        [Obsolete]
        public ParticipantDetailsEmpl DeselectOver10PercentOwner()
        {
            new RadioButton(isOver10PercentOwner).Deselect();
            return this;
        }

        [Obsolete]
        public ParticipantDetailsEmpl SelectDirector()
        {
            new RadioButton(isDirector).Select();
            return this;
        }

        [Obsolete]
        public ParticipantDetailsEmpl DeselectDirector()
        {
            new RadioButton(isDirector).Deselect();
            return this;
        }

        public ParticipantDetailsEmpl EnterBlackoutInsiderAsOfDate(string value)
        {
            isBlackoutInsiderAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterBlackoutInsiderAsOfDate(DateTime value)
        {
            return EnterBlackoutInsiderAsOfDate(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl EnterOfficerAsOfDate(string value)
        {
            isOfficerAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterSection16InsiderAsOfDate(string value)
        {
            isSection16InsiderAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterSection16InsiderAsOfDate(DateTime value)
        {
            return EnterSection16InsiderAsOfDate(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl EnterNamedExecutiveAsOfDate(string value)
        {
            isNamedExecutiveAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterNamedExecutiveAsOfDate(DateTime value)
        {
            return EnterNamedExecutiveAsOfDate(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl EnterOver10PercentOwnerAsOfDate(string value)
        {
            isOver10PercentOwnerAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterOver10PercentOwnerAsOfDate(DateTime value)
        {
            return EnterOver10PercentOwnerAsOfDate(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl EnterDirectorAsOfDate(string value)
        {
            isDirectorAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterDirectorAsOfDate(DateTime value)
        {
            return EnterDirectorAsOfDate(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl SelectDepartment(string value)
        {
            new SelectElement(department).SelectByText(value);
            return this;
        }

        public ParticipantDetailsEmpl SelectDepartment(string value, DateTime asOfDate)
        {
            return SelectDepartment(value).EnterDepartmentAsOfDate(asOfDate);
        }

        public ParticipantDetailsEmpl SelectAnyBranchLocation()
        {
            new SelectElement(branch).SelectAny();
            return this;
        }

        public ParticipantDetailsEmpl SelectAnyDepartment()
        {
            new SelectElement(department).SelectAny();
            return this;
        }

        public ParticipantDetailsEmpl EnterBranchLocationAsOfDate(string value)
        {
            branchAsOf.Set(value);
            return this;
        }

        public HistoricalItems OpenBlackoutInsiderHistory()
        {
            isBlackoutInsiderHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenNamedExecutiveHistory()
        {
            isNamedExecutiveHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenDepartmentHistory()
        {
            departmentHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenBranchLocationHistory()
        {
            branchHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenExperienceGroupHistory()
        {
            experienceGroupHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenDirectorHistory()
        {
            isDirectorHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public ParticipantDetailsEmpl SelectExperienceGroup(string value)
        {
            experienceGroup.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterExperienceGroupAsOf(string value)
        {
            experienceGroupAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterExperienceGroupAsOf(DateTime value)
        {
            return EnterExperienceGroupAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl SelectExperienceGroup(string value, DateTime asOf)
        {
            return SelectExperienceGroup(value).EnterExperienceGroupAsOf(asOf);
        }

        public ParticipantDetailsEmpl SelectSection(string value)
        {
            section.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl SelectSection(string value, DateTime asOfDate)
        {
            return SelectSection(value).EnterSectionAsOf(asOfDate);
        }

        public ParticipantDetailsEmpl EnterSectionAsOf(string value)
        {
            sectionAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterSectionAsOf(DateTime value)
        {
            return EnterSectionAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl SelectSubsidiary(string value)
        {
            subsidiary.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl SelectSubsidiary(string value, DateTime asOfDate)
        {
            return SelectSubsidiary(value).EnterSubsidiaryAsOf(asOfDate);
        }

        public ParticipantDetailsEmpl EnterSubsidiaryAsOf(string value)
        {
            subsidiaryAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterSubsidiaryAsOf(DateTime value)
        {
            return EnterSubsidiaryAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl SelectTaxEntityCode(string value)
        {
            taxEntityID.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterTaxEntityCodeAsOf(string value)
        {
            taxEntityIDAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsEmpl EnterTaxEntityCodeAsOf(DateTime value)
        {
            return EnterTaxEntityCodeAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsEmpl SelectTaxEntityCode(string value, DateTime asOf)
        {
            SelectTaxEntityCode(value);
            return EnterTaxEntityCodeAsOf(asOf);
        }
    }
}
