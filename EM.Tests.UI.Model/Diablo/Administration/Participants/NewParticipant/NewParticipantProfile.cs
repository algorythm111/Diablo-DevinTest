using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant
{
    public class NewParticipantProfile : BaseEmPage<NewParticipantProfile>
    {
        private const string PATH = "/em/Administration/Participants/Detail";
        private const string FRAGMENT = "/Profile";

        #region Elements
#pragma warning disable 649

        // Personal Info

        [FindsBy(How = How.Id, Using = "firstName")]
        private IWebElement firstName;

        [FindsBy(How = How.Name, Using = "middleName")]
        private IWebElement middleName;

        [FindsBy(How = How.Id, Using = "lastName")]
        private IWebElement lastName;

        [FindsBy(How = How.Id, Using = "ownerName")]
        private IWebElement ownerName;

        //NOTE: there are two elements with name = equityHolderCode
        [FindsBy(How = How.Id)]
        [FindsBy(How = How.XPath, Using = "//input[@name='equityHolderCode']")] // TODO remove old locator?
        private IWebElement participantId;

        [FindsBy(How = How.Id, Using = "birthDate")]
        private IWebElement birthDate;

        [FindsBy(How = How.Id, Using = "retirementDate")]
        private IWebElement retirementDate;

        [FindsBy(How = How.XPath, Using = "//input[@name='nickName']")]
        private IWebElement nickName;

        [FindsBy(How = How.Id)]
        private IWebElement taxID;

        [FindsBy(How = How.XPath, Using = "//input[@name='transferAgentAccountNum']")]
        private IWebElement transferAgentAccountNum;

        [FindsBy(How = How.Id, Using = "securityHolderCategory")]
        private IWebElement securityHolderCategory;

        [FindsBy(How = How.XPath, Using = "//input[@name='securityHolderGroup']")]
        private IWebElement securityHolderGroup;

        // Status

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-click, 'runTerminationPreview']")]
        protected IWebElement terminationPreviewButton;

        [FindsBy(How = How.Id, Using = "compensationSource")]
        private IWebElement compensationSource;

        [FindsBy(How = How.Id, Using = "status")]
        private IWebElement status;

        [FindsBy(How = How.Id, Using = "hireDate")]
        private IWebElement hireDate;

        [FindsBy(How = How.Id, Using = "citizenship")]
        private IWebElement citizenship;

        [FindsBy(How = How.Id, Using = "relationship")]
        private IWebElement relationship;

        [FindsBy(How = How.Id, Using = "exerciseTaxTreatment")]
        private IWebElement exerciseTaxTreatment;

        [FindsBy(How = How.Id, Using = "homeCountry")]
        private IWebElement homeCountry;

        [FindsBy(How = How.Id, Using = "hostCountry")]
        private IWebElement hostCountry;

        [FindsBy(How = How.Id, Using = "expatriateTaxStatus")]
        private IWebElement expatriateTaxStatus;

        [FindsBy(How = How.Id, Using = "annualSalary")]
        private IWebElement annualSalary;

        [FindsBy(How = How.XPath, Using = "comments")]
        private IWebElement comments;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public NewParticipantProfile(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }


        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(firstName);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewParticipantProfile] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            log.Debug("NewParticipantProfile.ExecuteLoad()");
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        #region Flagged

        public bool FirstNameFlagged { get { return DiabloHelper.IsInvalid(firstName); } }
        public bool LastNameFlagged { get { return DiabloHelper.IsInvalid(lastName); } }
        public bool OwnerNameFlagged { get { return DiabloHelper.IsInvalid(ownerName); } }
        public bool ParticipantIdFlagged { get { return DiabloHelper.IsInvalid(participantId); } }
        public bool HireDateFlagged { get { return DiabloHelper.IsInvalid(hireDate); } }

        #endregion

        public bool ParticipantIdIsPasswordField => participantId.GetAttribute("type").Equals("password", StringComparison.InvariantCultureIgnoreCase);
        public bool TaxIdIsPasswordField => taxID.GetAttribute("type").Equals("password", StringComparison.InvariantCultureIgnoreCase);

        #region  Getters
        public string FirstName { get { return firstName.Value(); } }
        public string MiddleName { get { return middleName.Value(); } }
        public string LastName { get { return lastName.Value(); } }
        public string OwnerName { get { return ownerName.Value(); } }
        public string ParticipantId { get { return participantId.Value(); } }
        public string BirthDate { get { return birthDate.Value(); } }
        public string RetirementDate { get { return retirementDate.Value(); } }
        public string NickName { get { return nickName.Value(); } }
        public string TaxId { get { return taxID.Value(); } }
        public string TransferAgentAccountNum { get { return transferAgentAccountNum.Value(); } }
        public string SecurityHolderCategory { get { return securityHolderCategory.Value(); } }
        public string SecurityHolderGroup { get { return securityHolderGroup.Value(); } }


        public string CompensationSource { get { return compensationSource.Value(); } }
        public string Status { get { return status.Value(); } }

        public string Citizenship { get { return citizenship.Value(); } }
        public string Relationship { get { return relationship.Value(); } }


        public string ExerciseTaxTreatment { get { return exerciseTaxTreatment.Value(); } }

        public string HomeCountry { get { return homeCountry.Value(); } }

        public string HostCountry { get { return hostCountry.Value(); } }

        public string ExpatriateTaxStatus { get { return expatriateTaxStatus.Value(); } }

        public string AnnualSalary { get { return annualSalary.Value(); } }

        #endregion

        #region  Setters
        public NewParticipantProfile EnterFirstName(string value)
        {
            firstName.Set(value);
            return this;
        }

        public NewParticipantProfile EnterMiddleName(string value)
        {
            middleName.Set(value);
            return this;
        }

        public NewParticipantProfile EnterLastName(string value)
        {
            lastName.Set(value);
            return this;
        }

        public NewParticipantProfile EnterOwnerName(string value)
        {
            ownerName.Set(value);
            return this;
        }
        public NewParticipantProfile EnterParticipantId(string value)
        {
            participantId.Set(value);
            return this;
        }
        public NewParticipantProfile SelectBirthDate(string value)
        {
            birthDate.Set(value);
            return this;
        }
        public NewParticipantProfile SelectRetirementDate(string value)
        {
            retirementDate.Set(value);
            return this;
        }
        public NewParticipantProfile EnterNickName(string value)
        {
            nickName.Set(value);
            return this;
        }
        public NewParticipantProfile EnterTaxId(string value)
        {
            taxID.Set(value);
            return this;
        }
        public NewParticipantProfile EnterTransferAgentAccountNum(string value)
        {
            transferAgentAccountNum.Set(value);
            return this;
        }
        public NewParticipantProfile SelectSecurityHolderCategory(string value)
        {
            securityHolderCategory.Set(value);
            return this;
        }
        public NewParticipantProfile EnterSecurityHolderGroup(string value)
        {
            securityHolderGroup.Set(value);
            return this;
        }


        public NewParticipantProfile SelectCompensationSource(string value)
        {
            compensationSource.Set(value);
            return this;
        }

        public NewParticipantProfile EnterHiredOn(string value)
        {
            hireDate.Set(value);
            return this;
        }

        public NewParticipantProfile EnterHiredOn(DateTime value)
        {
            return EnterHiredOn(DiabloHelper.Date(value));
        }

        public NewParticipantProfile SelectStatus(string value)
        {
            status.Set(value);
            return this;
        }


        public NewParticipantProfile SelectCitizenship(string value)
        {
            citizenship.Set(value);
            return this;
        }


        public NewParticipantProfile SelectRelationship(string value)
        {
            relationship.Set(value);
            return this;
        }

        public NewParticipantProfile SelectExerciseTaxTreatment(string value)
        {
            exerciseTaxTreatment.Set(value);
            return this;
        }

        public NewParticipantProfile SelectHomeCountry(string value)
        {
            homeCountry.Set(value);
            return this;
        }

        public NewParticipantProfile SelectHostCountry(string value)
        {
            hostCountry.Set(value);
            return this;
        }

        public NewParticipantProfile SelectExpatriateTaxStatus(string value)
        {
            expatriateTaxStatus.Set(value);
            return this;
        }

        public NewParticipantProfile EnterAnnualSalary(string value)
        {
            annualSalary.Set(value);
            return this;
        }

        public NewParticipantProfile EnterAnnualSalary(decimal value)
        {
            return EnterAnnualSalary(value.ToString());
        }

        public NewParticipantProfile EnterComment(string value)
        {
            comments.Set(value);
            return this;
        }

        #endregion
    }
}
