using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Utilities.Extensions;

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

        public bool FirstNameFlagged => DiabloHelper.IsInvalid(firstName);
        public bool LastNameFlagged => DiabloHelper.IsInvalid(lastName);
        public bool OwnerNameFlagged => DiabloHelper.IsInvalid(ownerName);
        public bool ParticipantIdFlagged => DiabloHelper.IsInvalid(participantId);
        public bool HireDateFlagged => DiabloHelper.IsInvalid(hireDate);

        #endregion

        public bool ParticipantIdIsPasswordField => participantId.GetAttribute("type").Equals("password", StringComparison.InvariantCultureIgnoreCase);
        public bool TaxIdIsPasswordField => taxID.GetAttribute("type").Equals("password", StringComparison.InvariantCultureIgnoreCase);

        #region  Getters
        public string FirstName => firstName.Value();
        public string MiddleName => middleName.Value();
        public string LastName => lastName.Value();
        public string OwnerName => ownerName.Value();
        public string ParticipantId => participantId.Value();
        public string BirthDate => birthDate.Value();
        public string RetirementDate => retirementDate.Value();
        public string NickName => nickName.Value();
        public string TaxId => taxID.Value();
        public string TransferAgentAccountNum => transferAgentAccountNum.Value();
        public string SecurityHolderCategory => securityHolderCategory.Value();
        public string SecurityHolderGroup => securityHolderGroup.Value();


        public string CompensationSource => compensationSource.Value();
        public string Status => status.Value();

        public string Citizenship => citizenship.Value();
        public string Relationship => relationship.Value();


        public string ExerciseTaxTreatment => exerciseTaxTreatment.Value();

        public string HomeCountry => homeCountry.Value();

        public string HostCountry => hostCountry.Value();

        public string ExpatriateTaxStatus => expatriateTaxStatus.Value();

        public string AnnualSalary => annualSalary.Value();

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

        public NewParticipantProfile SelectRelationship(EquityHolderRelationship value)
        {
            return SelectRelationship(value.GetDescription());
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
