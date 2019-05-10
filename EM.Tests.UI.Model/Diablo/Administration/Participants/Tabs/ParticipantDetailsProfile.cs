using EM.BusinessLogic.Equityholders.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class ParticipantDetailsProfile : BaseEmPage<ParticipantDetailsProfile>
    {
        private const string PATH = "/em/Administration/Participants/Detail/{id}";
        private const string PATH_REGEXP = "/em/Administration/Participants/Detail/[\\d]+";
        private const string FRAGMENT = "/Profile";

        #region Elements
#pragma warning disable 649

        // Personal Info SECTION

        [FindsBy(How = How.Id, Using = "firstName")]
        private IWebElement firstName;

        [FindsBy(How = How.XPath, Using = "//input[@name='middleName']")]
        private IWebElement middleName;

        [FindsBy(How = How.Id, Using = "lastName")]
        private IWebElement lastName;

        [FindsBy(How = How.Id, Using = "ownerName")]
        private IWebElement ownerName;

        [FindsBy(How = How.Id)]
        [FindsBy(How = How.XPath, Using = "//input[@name='equityHolderCode']")] // TODO remove old locator?
        private IWebElement participantId;

        [FindsBy(How = How.Id, Using = "birthDate")]
        private IWebElement birthDate;

        [FindsBy(How = How.Id, Using = "retirementDate")]
        private IWebElement retirementDate;

        [FindsBy(How = How.XPath, Using = "//input[@name='nickName']")]
        private IWebElement nickName;

        [FindsBy(How = How.CssSelector, Using = "input#taxID")]
        private IWebElement taxId;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.revealPassword()']")]
        private IWebElement revealTaxId;

        [FindsBy(How = How.XPath, Using = "//input[@name='transferAgentAccountNum']")]
        private IWebElement transferAgentAccountNum;

        [FindsBy(How = How.Id, Using = "securityHolderCategory")]
        private IWebElement securityHolderCategory;

        [FindsBy(How = How.XPath, Using = "//input[@name='securityHolderGroup']")]
        private IWebElement securityHolderGroup;

        // Status SECTION

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-click, 'runTerminationPreview']")]
        private IWebElement terminationPreviewButton;

        [FindsBy(How = How.Id, Using = "compensationSource")]
        private IWebElement compensationSource;

        [FindsBy(How = How.Id, Using = "compensationSourceAsOf")]
        private IWebElement compensationSourceAsOf;

        [FindsBy(How = How.Id, Using = "compensationSourceHistory")]
        private IWebElement compensationSourceHistory;

        [FindsBy(How = How.Id, Using = "status")]
        private IWebElement status;

        // Hire Date
        [FindsBy(How = How.Id, Using = "statusAsOf")]
        private IWebElement statusAsOf;

        [FindsBy(How = How.Id, Using = "statusHistory")]
        private IWebElement statusHistory;

        [FindsBy(How = How.Id, Using = "citizenship")]
        private IWebElement citizenship;

        [FindsBy(How = How.Id, Using = "citizenshipHistory")]
        private IWebElement citizenshipHistory;

        [FindsBy(How = How.Id, Using = "citizenshipAsOf")]
        private IWebElement citizenshipAsOf;

        [FindsBy(How = How.Id, Using = "relationship")]
        private IWebElement relationship;

        [FindsBy(How = How.Id)]
        private IWebElement referenceField;

        [FindsBy(How = How.Id, Using = "relationshipAsOf")]
        private IWebElement relationshipAsOf;

        [FindsBy(How = How.Id, Using = "relationshipHistory")]
        private IWebElement relationshipHistory;

        [FindsBy(How = How.Id, Using = "exerciseTaxTreatment")]
        private IWebElement exerciseTaxTreatment;

        [FindsBy(How = How.Id, Using = "exerciseTaxTreatmentHistory")]
        private IWebElement ExerciseTaxTreatmentHistory;

        [FindsBy(How = How.Id, Using = "exerciseTaxTreatmentAsOf")]
        private IWebElement exerciseTaxTreatmentAsOf;

        [FindsBy(How = How.Id)]
        private IWebElement terminationType;

        [FindsBy(How = How.Id, Using = "terminationTypeAsOf")]
        private IWebElement terminationTypeAsOf;

        [FindsBy(How = How.Id, Using = "terminationTypeHistory")]
        private IWebElement terminationTypeHistory;

        [FindsBy(How = How.Id, Using = "homeCountry")]
        private IWebElement homeCountry;

        [FindsBy(How = How.Id, Using = "homeCountryHistory")]
        private IWebElement homeCountryHistory;

        [FindsBy(How = How.Id, Using = "homeCountryAsOf")]
        private IWebElement homeCountryAsOf;

        [FindsBy(How = How.Id, Using = "hostCountry")]
        private IWebElement hostCountry;

        [FindsBy(How = How.XPath, Using = "//button[@id='hostCountryHistory']")]
        private IWebElement hostCountryHistory;

        [FindsBy(How = How.Id, Using = "hostCountryAsOf")]
        private IWebElement hostCountryAsOf;

        [FindsBy(How = How.Id, Using = "expatriateTaxStatus")]
        private IWebElement expatriateTaxStatus;

        [FindsBy(How = How.XPath, Using = "//button[@id='expatriateTaxStatusHistory']")]
        private IWebElement expatriateTaxStatusHistory;

        [FindsBy(How = How.Id, Using = "expatriateTaxStatusAsOf")]
        private IWebElement expatriateTaxStatusAsOf;

        [FindsBy(How = How.Id, Using = "annualSalary")]
        private IWebElement annualSalary;

        [FindsBy(How = How.Id, Using = "annualSalaryHistory")]
        private IWebElement annualSalaryHistory;

        [FindsBy(How = How.Id, Using = "annualSalaryAsOf")]
        private IWebElement annualSalaryAsOf;

        [FindsBy(How = How.Id, Using = "comments")]
        private IWebElement comments;

        private IList<IWebElement> userCodes => driver.FindElements(By.CssSelector("[id^='userCode.objectKey-']"));

#pragma warning restore 649
        #endregion

        private readonly int? id;
        private readonly ILoadableComponent parentPage;

        public ParticipantDetailsActions Actions { get; }

        public ParticipantDetailsProfile(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(120))
        {
            this.id = id;
            this.parentPage = parentPage;

            Actions = new ParticipantDetailsActions(driver);
        }

        public ParticipantDetailsProfile(IWebDriver driver)
            : this(driver, null, null) { }

        protected override bool EvaluateLoadedStatus()
        {
            if (GetPath() != null) this.PathEqual(GetPath());
            this.PathMatch(PATH_REGEXP);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ParticipantDetailsProfile] Spinner is displayed";
                return false;
            }

            // added Feb 19
            if (string.IsNullOrWhiteSpace(StatusAsOf))
            {
                UnableToLoadMessage = "[ParticipantDetailsProfile] StatusAsOf is empty";
                return false;
            }

            /*
#warning Remove this portion of code when the bug is resolved. See http://tfs15.certent.com:8080/tfs/EM/EM/_workitems/edit/35304
            if ((!string.IsNullOrWhiteSpace(FirstName) || !string.IsNullOrWhiteSpace(OwnerName)) && string.IsNullOrWhiteSpace(ParticipantId))
            {
                UnableToLoadMessage = "[ParticipantDetailsProfile] ParticipantId is empty";
                driver.Navigate().Refresh();
                System.Threading.Thread.Sleep(500);
                return false;
            }
            */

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
            if (id != null)
            {
                return PATH.Replace("{id}", id.Value.ToString());
            }
            return null;
        }

        // Personal Info
        public string FirstName => firstName.Value();
        public string MiddleName => middleName.Value();
        public string LastName => lastName.Value();
        public string OwnerName => ownerName.Value();

        /// <summary>
        /// ParticipantId aka EquityHolderCode
        /// </summary>
        public string ParticipantId => participantId.Value();
        public string BirthDate => birthDate.Value();
        public DateTime BirthDateAsDateTime => DiabloHelper.ParseDate(BirthDate);
        public string RetirementDate => retirementDate.Value();
        public DateTime RetirementDateAsDateTime => DiabloHelper.ParseDate(RetirementDate);
        public string NickName => nickName.Value();
        public string TaxId => taxId.Value();
        public string TransferAgentAccountNum => transferAgentAccountNum.Value();
        public string SecurityHolderCategory => securityHolderCategory.Value();
        public string SecurityHolderGroup => securityHolderGroup.Value();

        // Status
        public string CompensationSource => compensationSource.Value();
        public string CompensationSourceAsOf => compensationSourceAsOf.Value();
        public DateTime CompensationSourceAsOfAsDateTime => DiabloHelper.ParseDate(CompensationSourceAsOf);
        public string Status => status.Value();
        public EquityHolderStatus EquityHolderStatus => Status.GetValueFromDescription<EquityHolderStatus>();
        public string StatusAsOf => statusAsOf.Value();
        public DateTime HireDateAsDateTime => DiabloHelper.ParseDate(StatusAsOf);

        public string Citizenship => citizenship.Value();
        public string CitizenshipAsOf => citizenshipAsOf.Value();
        public string Relationship => relationship.Value();
        public EquityHolderRelationship RelationshipAsEnum => Relationship.GetValueFromDescription<EquityHolderRelationship>();
        public string RelationshipAsOf => relationshipAsOf.Value();
        public DateTime RelationshipAsOfAsDateTime => DiabloHelper.ParseDate(RelationshipAsOf);
        public string Reference => referenceField.Value();
        public string ExerciseTaxTreatment => exerciseTaxTreatment.Value();
        public string ExerciseTaxTreatmentAsOf => exerciseTaxTreatmentAsOf.Value();
        public string TerminationType => terminationType.Value();
        public TermReason TerminationTypeAsEnum => TerminationType.GetValueFromDescription<TermReason>();
        public string TerminationTypeAsOf => terminationTypeAsOf.Value();

        public string HomeCountry => homeCountry.Value();
        public string HomeCountryAsOf => homeCountryAsOf.Value();
        public string HostCountry => hostCountry.Value();
        public string HostCountryAsOf => hostCountryAsOf.Value();
        public string ExpatriateTaxStatus => expatriateTaxStatus.Value();
        public string ExpatriateTaxStatusAsOf => expatriateTaxStatusAsOf.Value();
        public string AnnualSalary => annualSalary.Value();
        public decimal AnnualSalaryAsDecimal => decimal.Parse(AnnualSalary);
        public string AnnualSalaryAsOf => annualSalaryAsOf.Value();
        public DateTime AnnualSalaryAsOfAsDateTIme => DiabloHelper.ParseDate(AnnualSalaryAsOf);
        public string UserDefinedField(int index) => userCodes[index].Value();
        public IList<string> UserDefinedFields => userCodes.Select(e => e.Value()).ToList();

        #region  Setters
        public ParticipantDetailsProfile EnterFirstName(string value)
        {
            firstName.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterMiddleName(string value)
        {
            middleName.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterLastName(string value)
        {
            lastName.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterOwnerName(string value)
        {
            ownerName.Set(value);
            return this;
        }
        public ParticipantDetailsProfile EnterParticipantId(string value)
        {
            participantId.Set(value);
            return this;
        }
        public ParticipantDetailsProfile EnterBirthDate(string value)
        {
            birthDate.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterBirthDate(DateTime value)
        {
            return EnterBirthDate(DiabloHelper.Date(value));
        }

        public ParticipantDetailsProfile EnterRetirementDate(string value)
        {
            retirementDate.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterRetirementDate(DateTime value)
        {
            return EnterRetirementDate(DiabloHelper.Date(value));
        }

        public ParticipantDetailsProfile EnterNickName(string value)
        {
            nickName.Set(value);
            return this;
        }
        public ParticipantDetailsProfile EnterTaxId(string value)
        {
            taxId.Set(value);
            return this;
        }

        private void ClickRevealTaxIdButton()
        {
            revealTaxId.Click();
        }

        public ParticipantDetailsProfile ViewTaxId()
        {
            if (!TaxIdVisible)
            {
                ClickRevealTaxIdButton();
            }
            return this;
        }

        public ParticipantDetailsProfile HideTaxId()
        {
            if (TaxIdVisible)
            {
                ClickRevealTaxIdButton();
            }
            return this;
        }

        public bool TaxIdVisible => taxId.GetAttribute("disabled") == null;

        public ParticipantDetailsProfile EnterTransferAgentAccountNum(string value)
        {
            transferAgentAccountNum.Set(value);
            return this;
        }
        public ParticipantDetailsProfile SelectSecurityHolderCategory(string value)
        {
            securityHolderCategory.Set(value);
            return this;
        }
        public ParticipantDetailsProfile EnterSecurityHolderGroup(string value)
        {
            securityHolderGroup.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterReferenceField(string value)
        {
            referenceField.Set(value);
            return this;
        }

        public ParticipantDetailsProfile SelectCompensationSource(string value)
        {
            compensationSource.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterCompensationSourceAsOf(string value)
        {
            compensationSourceAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile SelectStatus(string value)
        {
            status.Set(value);
            return this;
        }

        public ParticipantDetailsProfile SelectStatus(EquityHolderStatus value)
        {
            return SelectStatus(value.GetDescription());
        }

        public ParticipantDetailsProfile EnterStatusAsOf(string value)
        {
            statusAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterStatusAsOf(DateTime value)
        {
            return EnterStatusAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsProfile SelectCitizenship(string value)
        {
            citizenship.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterCitizenshipAsOf(string value)
        {
            citizenshipAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile SelectRelationship(string value)
        {
            relationship.Set(value);
            return this;
        }

        public ParticipantDetailsProfile SelectRelationship(EquityHolderRelationship value)
        {
            return SelectRelationship(value.GetDescription());
        }

        public ParticipantDetailsProfile EnterRelationshipAsOf(string value)
        {
            relationshipAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterRelationshipAsOf(DateTime value)
        {
            return EnterRelationshipAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsProfile SelectExerciseTaxTreatment(string value)
        {
            exerciseTaxTreatment.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterExerciseTaxTreatmentAsOf(string value)
        {
            exerciseTaxTreatmentAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterExerciseTaxTreatmentAsOf(DateTime value)
        {
            return EnterExerciseTaxTreatmentAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsProfile SelectTerminationType(string value)
        {
            terminationType.Set(value);
            return this;
        }

        public ParticipantDetailsProfile SelectAnyTerminationType()
        {
            new SelectElement(terminationType).SelectAny();
            return this;
        }

        public ParticipantDetailsProfile SelectTerminationType(TermReason value)
        {
            SelectTerminationType(value.GetDescription());
            return this;
        }

        public ParticipantDetailsProfile EnterTerminationTypeAsOf(string value)
        {
            terminationTypeAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile SelectHomeCountry(string value)
        {
            homeCountry.Set(value);
            return this;
        }
        public ParticipantDetailsProfile EnterHomeCountryAsOf(string value)
        {
            homeCountryAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterHomeCountryAsOf(DateTime value)
        {
            return EnterHomeCountryAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsProfile SelectHostCountry(string value)
        {
            hostCountry.Set(value);
            return this;
        }
        public ParticipantDetailsProfile EnterHostCountryAsOf(string value)
        {
            hostCountryAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterHostCountryAsOf(DateTime value)
        {
            return EnterHostCountryAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsProfile SelectExpatriateTaxStatus(string value)
        {
            expatriateTaxStatus.Set(value);
            return this;
        }
        public ParticipantDetailsProfile EnterExpatriateTaxStatusAsOf(string value)
        {
            expatriateTaxStatusAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterAnnualSalary(string value)
        {
            annualSalary.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterAnnualSalary(decimal value)
        {
            return EnterAnnualSalary(value.ToString());
        }

        public ParticipantDetailsProfile EnterAnnualSalaryAsOf(string value)
        {
            annualSalaryAsOf.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterAnnualSalaryAsOf(DateTime value)
        {
            return EnterAnnualSalaryAsOf(DiabloHelper.Date(value));
        }

        public ParticipantDetailsProfile EnterAnnualSalary(decimal salary, string asOf)
        {
            EnterAnnualSalary(salary.ToString());
            EnterAnnualSalaryAsOf(asOf);
            return this;
        }

        public string Comments => comments.Value();

        public ParticipantDetailsProfile EnterComments(string value)
        {
            comments.Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterUserDefinedField(int index, string value)
        {
            userCodes[index].Set(value);
            return this;
        }

        public ParticipantDetailsProfile EnterUserDefinedFields(IEnumerable<string> values)
        {
            foreach (var valueAndIndex in values.Select((Value, Index) => new { Value, Index }))
            {
                EnterUserDefinedField(valueAndIndex.Index, valueAndIndex.Value);
            }
            return this;
        }

        #endregion

        #region Flagged

        public bool CompensationSourceAsOfFlagged => DiabloHelper.IsInvalid(compensationSourceAsOf);
        public bool AnnualSalaryAsOfFlagged => DiabloHelper.IsInvalid(annualSalaryAsOf);
        public bool FirstNameFlagged => DiabloHelper.IsInvalid(firstName);
        public bool LastNameFlagged => DiabloHelper.IsInvalid(lastName);
        public bool ParticipantIdFlagged => DiabloHelper.IsInvalid(participantId);

        #endregion

        #region Enabled

        public bool StatusAsOfEnabled => statusAsOf.Enabled;

        #endregion

        #region History

        public HistoricalItems OpenStatusHistory()
        {
            statusHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenCompensationSourceHistory()
        {
            compensationSourceHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenCitizenshipHistory()
        {
            citizenshipHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenRelationshipHistory()
        {
            relationshipHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenExerciseTaxTreatmentHistory()
        {
            ExerciseTaxTreatmentHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenTerminationTypeHistory()
        {
            terminationTypeHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenHomeCountryHistory()
        {
            homeCountryHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenHostCountryHistory()
        {
            hostCountryHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenExpatriateTaxStatusHistory()
        {
            expatriateTaxStatusHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        public HistoricalItems OpenAnnualSalaryHistory()
        {
            annualSalaryHistory.Click();
            return new HistoricalItems(driver).Load();
        }

        #endregion

        public TerminationPreview OpenTerminationPreview()
        {
            terminationPreviewButton.Click();
            return new TerminationPreview(driver).Load();
        }

        #region Convenience Methods

        public ParticipantDetailsProfile Terminate(string date = null, string type = null)
        {
            date = string.IsNullOrEmpty(date) ? DiabloHelper.Yesterday() : date;

            // Select status, termination date and type
            SelectStatus("Terminated");
            EnterStatusAsOf(date);

            if (type == null) SelectAnyTerminationType();
            else SelectTerminationType(type);

            // Save
            new ParticipantDetailsActions(driver).Load().SaveAndContinue();
            return this;
        }

        public ParticipantDetailsProfile Terminate(DateTime date, TermReason reason)
        {
            // Select status, termination date and type
            SelectStatus(EquityHolderStatus.Terminated);
            EnterStatusAsOf(date);
            SelectTerminationType(reason);

            // Save
            new ParticipantDetailsActions(driver).Load().SaveAndContinue();
            return new ParticipantDetailsProfile(driver).Load();
        }

        /// <summary>
        /// Rehire participant
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public ParticipantDetailsProfile Activate(string date = null)
        {
            date = string.IsNullOrEmpty(date) ? DiabloHelper.Today() : date;

            if (Status.Equals("Active", StringComparison.InvariantCultureIgnoreCase))
            {
                return this;
            }

            // Enter status and hire date
            SelectStatus("Active");
            EnterStatusAsOf(date);

            // Save
            new ParticipantDetailsActions(driver).Load().Save();
            return this;
        }

        public ParticipantDetailsProfile Activate(DateTime date)
        {
            return Activate(DiabloHelper.Date(date));
        }

        #endregion
    }
}
