using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class SeedCapitalTransactionDetail : BaseEmPage<SeedCapitalTransactionDetail>
    {
        private const string PATH = "/em/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/Details/{id}/Profile";
        private const string FRAGMENT_REGEXP = "/Details/\\d+/Profile";
        protected override string UrlIdRegexPattern => @"(?<=/Details/)\d+(?=/Profile)";

        #region Elements
#pragma warning disable 649, 169
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #participantId[ng-value='profile.service.issuance.equityHolder.equityHolderCode']")]
        private IWebElement participantId;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #participantName[name='participantName'][ng-value='profile.service.issuance.registeredName']")]
        private IWebElement participantName;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #participantStatus[ng-value='profile.service.issuance.equityHolder.equityHolderCompanyInfo.status']")]
        private IWebElement participantStatus;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #terminationDate[ng-value='profile.service.issuance.equityHolder.equityHolderCompanyInfo.terminationDate']")]
        private IWebElement terminationDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #relationship[ng-value='profile.service.issuance.equityHolder.equityHolderCompanyInfo.relationship']")]
        private IWebElement relationship;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #taxId[ng-value='ctrl.latestTaxIdBuffer']")]
        private IWebElement taxId;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #dateIssued[name='dateIssued'][ng-model='vm.dateModel']")]
        private IWebElement dateIssued;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #boardApprovalDate[name='boardApprovalDate'][ng-model='vm.dateModel']")]
        private IWebElement boardApprovalDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #seedCapIdNumber[ng-model='profile.service.issuance.debtIdNumber']")]
        private IWebElement seedCapIdNumber;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #securityName[ng-value='profile.service.issuance.seedCapitalSecurity.displaySecurityName']")]
        private IWebElement securityName;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #principalIssued[ng-model='profile.service.issuance.principalIssued']")]
        private IWebElement principalIssued;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #conversionPrice[ng-model='profile.service.issuance.conversionPrice']")]
        private IWebElement conversionPrice;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #discountPercentage[ng-model='profile.service.issuance.discountPercentage']")]
        private IWebElement discountPercentage;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #additionalCost[ng-model='profile.service.issuance.additionalConversionCost']")]
        private IWebElement additionalCost;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #interestStartDate[name='interestStartDate'][ng-model='vm.dateModel']")]
        private IWebElement interestStartDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #interestPmtMethod[ng-model='profile.service.issuance.interestPaymentMethod']")]
        private IWebElement interestPmtMethod;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #interestRate[ng-model='profile.service.issuance.interestRate']")]
        private IWebElement interestRate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #interestAccruedToDate[ng-model='profile.service.issuance.interestAccruedToDate']")]
        private IWebElement interestAccruedToDate;
        //[FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #interestPmtAmount[ng-model='ctrl.options.interestPmtAmount']")]
        //private IWebElement interestPmtAmount;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #interestPaymentAmount[ng-model='profile.service.issuance.interestPaymentAmount']")]
        private IWebElement interestPaymentAmount;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #estimatedConversionShares[ng-value='profile.service.issuance.estimatedConversionSharesToDate']")]
        private IWebElement estimatedConversionShares;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #conversionSecurity[name='conversionSecurity'][ng-model='profile.service.issuance.conversionSecurityId']")]
        private IWebElement conversionSecurity;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #conversionAmtToDate[ng-value='profile.service.issuance.conversionAmountToDate']")]
        private IWebElement conversionAmtToDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #debtMaturityDate[name='debtMaturityDate'][ng-model='vm.dateModel']")]
        private IWebElement debtMaturityDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] [ng-model='profile.service.issuance.valuationCap']")]
        private IWebElement valuationCap;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #warrantCoverage[ng-model='profile.service.issuance.warrantCoverage']")]
        private IWebElement warrantCoverage;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #estimatedTotalConversionShares[ng-model='profile.service.issuance.estimatedConversionSharesToMaturityDate']")]
        private IWebElement estimatedTotalConversionShares;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #grantPackage[name='grantPackage'][ng-model='profile.service.issuance.grantPkgCode']")]
        private IWebElement grantPackage;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #grantActionSetup[name='grantActionSetup'][ng-model='profile.service.issuance.grantActionSetupCode']")]
        private IWebElement grantActionSetup;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #grantActionStatus[name='grantActionStatus'][ng-model='profile.service.issuance.grantActionStatusCode']")]
        private IWebElement grantActionStatus;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #specialInstructions[name='specialInstructions'][ng-model='profile.service.issuance.specialInstructionsCode']")]
        private IWebElement specialInstructions;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #grantActionAcceptByDate[name='grantActionAcceptByDate'][ng-model='vm.dateModel']")]
        private IWebElement grantActionAcceptByDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #grantActionStatusChangedByName[name='grantActionStatusChangedByName'][ng-value='profile.service.issuance.grantStatusChangeName']")]
        private IWebElement grantActionStatusChangedByName;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #grantActionChangedByLoginId[name='grantActionChangedByLoginId'][ng-value='profile.service.issuance.grantActionChangedByLoginId']")]
        private IWebElement grantActionChangedByLoginId;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #grantActionStatusChangeTimestmap[name='grantActionStatusChangeTimestmap'][ng-value='profile.service.issuance.grantActionChangeDateTime']")]
        private IWebElement grantActionStatusChangeTimestmap;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #eventDate[name='eventDate'][ng-value='profile.service.issuance.eventDate']")]
        private IWebElement eventDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #eventType[name='eventType'][ng-value='profile.service.issuance.securityTransaction.issueType']")]
        private IWebElement issueType;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #EventDiscount[name='EventDiscount'][ng-value='profile.service.issuance.eventDiscount']")]
        private IWebElement _EventDiscount;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #eventPricePerShare[name='eventPricePerShare'][ng-value='profile.service.issuance.eventPricePerShare']")]
        private IWebElement eventPricePerShare;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #principleConverted[name='principleConverted'][ng-value='profile.service.issuance.principleConverted']")]
        private IWebElement principleConverted;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #interestConverted[name='interestConverted'][ng-value='profile.service.issuance.interestConverted']")]
        private IWebElement interestConverted;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #addlConversionCost[name='addlConversionCost'][ng-value='profile.service.issuance.addlConversionCost']")]
        private IWebElement addlConversionCost;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #totalConversionAmt[name='totalConversionAmt'][ng-value='profile.service.issuance.totalConversionAmt']")]
        private IWebElement totalConversionAmt;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #eventConversionSecurity[name='eventConversionSecurity'][ng-value='profile.service.issuance.eventConversionSecurity']")]
        private IWebElement eventConversionSecurity;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #eventConversionResidual[name='eventConversionResidual'][ng-value='profile.service.issuance.eventConversionResidual']")]
        private IWebElement eventConversionResidual;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #totalSharesConverted[name='totalSharesConverted'][ng-model='profile.service.issuance.conversion.conversionShares']")]
        private IWebElement totalSharesConverted;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #registeredOwner")]
        private IWebElement registeredOwner;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #taxIdOrSsn")]
        private IWebElement taxIdOrSsn;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #address1")]
        private IWebElement address1;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #address2")]
        private IWebElement address2;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #address3")]
        private IWebElement address3;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #address4")]
        private IWebElement address4;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #city")]
        private IWebElement city;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #state")]
        private IWebElement state;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #zipCode")]
        private IWebElement zipCode;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #country")]
        private IWebElement country;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #phone")]
        private IWebElement phone;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #ownerCategory")]
        private IWebElement ownerCategory;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='profile.service.issuanceDetailsForm'] #ownerGroup")]
        private IWebElement ownerGroup;
#pragma warning restore 649, 169
        #endregion

        public string ParticipantId => participantId.Value().Trim();
        //public SeedCapitalTransactionDetail EnterParticipantId(string value) => EnterValue(participantId, value);
        public string ParticipantName => participantName.Value().Trim();
        //public SeedCapitalTransactionDetail EnterParticipantName(string value) => EnterValue(participantName, value);
        public string ParticipantStatus => participantStatus.Value();
        //public SeedCapitalTransactionDetail EnterParticipantStatus(string value) => EnterValue(participantStatus, value);
        public string TerminationDate => terminationDate.Value();
        //public SeedCapitalTransactionDetail EnterTerminationDate(string value) => EnterValue(terminationDate, value);
        public string Relationship => relationship.Value();
        //public SeedCapitalTransactionDetail EnterRelationship(string value) => EnterValue(relationship, value);
        public string TaxId => taxId.Value();
        //public SeedCapitalTransactionDetail EnterTaxId(string value) => EnterValue(taxId, value);
        public DateTime DateIssued => GetDate(dateIssued);
        public SeedCapitalTransactionDetail EnterDateIssued(DateTime value) => EnterDate(dateIssued, value);
        public DateTime BoardApprovalDate => GetDate(boardApprovalDate);
        public SeedCapitalTransactionDetail EnterBoardApprovalDate(DateTime value) => EnterDate(boardApprovalDate, value);
        public string SeedCapIdNumber => seedCapIdNumber.Value();
        public SeedCapitalTransactionDetail EnterSeedCapIdNumber(string value) => EnterValue(seedCapIdNumber, value);
        public string SecurityName => securityName.Value();
        //public SeedCapitalTransactionDetail EnterSecurityName(string value) => EnterValue(securityName, value);
        public decimal PrincipalIssued => GetDecimal(principalIssued);
        public SeedCapitalTransactionDetail EnterPrincipalIssued(decimal value) => EnterDecimal(principalIssued, value);
        public decimal ConversionPrice => GetDecimal(conversionPrice);
        public SeedCapitalTransactionDetail EnterConversionPrice(decimal value) => EnterDecimal(conversionPrice, value);
        public decimal DiscountPercentage => GetDecimal(discountPercentage);
        public SeedCapitalTransactionDetail EnterDiscountPercentage(decimal value) => EnterDecimal(discountPercentage, value);
        public decimal AdditionalCost => GetDecimal(additionalCost);
        public SeedCapitalTransactionDetail EnterAdditionalCost(decimal value) => EnterDecimal(additionalCost, value);
        public DateTime InterestStartDate => GetDate(interestStartDate);
        public SeedCapitalTransactionDetail EnterInterestStartDate(DateTime value) => EnterDate(interestStartDate, value);
        public string InterestPmtMethod => interestPmtMethod.Value();
        public InterestPaymentMethodType InterestPmtMethodAsEnum => interestPmtMethod.Value().GetValueFromDescription<InterestPaymentMethodType>();
        public SeedCapitalTransactionDetail SelectInterestPmtMethod(string value) => EnterValue(interestPmtMethod, value);
        public SeedCapitalTransactionDetail SelectInterestPmtMethod(InterestPaymentMethodType value) => EnterValue(interestPmtMethod, value.GetDescription());
        public decimal InterestRate => GetDecimal(interestRate);
        public SeedCapitalTransactionDetail EnterInterestRate(decimal value) => EnterDecimal(interestRate, value);
        public decimal InterestAccruedToDate => GetDecimal(interestAccruedToDate);
        //public SeedCapitalTransactionDetail EnterInterestAccruedToDate(decimal value) => EnterDecimal(interestAccruedToDate, value);
        //public decimal InterestPmtAmount => GetDecimal(interestPmtAmount);
        //public SeedCapitalTransactionDetail EnterInterestPmtAmount(decimal value) => EnterDecimal(interestPmtAmount, value);
        public decimal InterestPaymentAmount => GetDecimal(interestPaymentAmount);
        //public SeedCapitalTransactionDetail EnterInterestPaymentAmount(decimal value) => EnterDecimal(interestPaymentAmount, value);
        public decimal EstimatedConversionShares => GetDecimal(estimatedConversionShares);
        //public SeedCapitalTransactionDetail EnterEstimatedConversionShares(decimal value) => EnterDecimal(estimatedConversionShares, value);
        public string ConversionSecurity => conversionSecurity.Value();
        public SeedCapitalTransactionDetail SelectConversionSecurity(string value) => EnterValue(conversionSecurity, value);
        public decimal ConversionAmtToDate => GetDecimal(conversionAmtToDate);
        //public SeedCapitalTransactionDetail EnterConversionAmtToDate(decimal value) => EnterDecimal(conversionAmtToDate, value);
        public DateTime DebtMaturityDate => GetDate(debtMaturityDate);
        public SeedCapitalTransactionDetail EnterDebtMaturityDate(DateTime value) => EnterDate(debtMaturityDate, value);
        public decimal ValuationCap => GetDecimal(valuationCap);
        public SeedCapitalTransactionDetail EnterValuationCap(decimal value) => EnterDecimal(valuationCap, value);
        public bool WarrantCoverage => GetCheckBoxSelected(warrantCoverage);
        public SeedCapitalTransactionDetail SetWarrantCoverage(bool value) => SetCheckBoxSelected(warrantCoverage, value);
        public decimal EstimatedTotalConversionShares => GetDecimal(estimatedTotalConversionShares);
        //public SeedCapitalTransactionDetail EnterEstimatedTotalConversionShares(decimal value) => EnterDecimal(estimatedTotalConversionShares, value);
        public string GrantPackage => grantPackage.Value();
        public SeedCapitalTransactionDetail SelectGrantPackage(string value) => EnterValue(grantPackage, value);
        public string GrantActionSetup => grantActionSetup.Value();
        public GrantActionSetup GrantActionSetupAsEnum => grantActionSetup.Value().GetValueFromDescription<GrantActionSetup>();
        public SeedCapitalTransactionDetail SelectGrantActionSetup(string value) => EnterValue(grantActionSetup, value);
        public SeedCapitalTransactionDetail SelectGrantActionSetup(GrantActionSetup value) => EnterValue(grantActionSetup, value.GetDescription());
        public string GrantActionStatus => grantActionStatus.Value();
        public GrantActionStatus GrantActionStatusAsEnum => grantActionStatus.Value().GetValueFromDescription<GrantActionStatus>();
        public SeedCapitalTransactionDetail SelectGrantActionStatus(string value) => EnterValue(grantActionStatus, value);
        public SeedCapitalTransactionDetail SelectGrantActionStatus(GrantActionStatus value) => EnterValue(grantActionStatus, value.GetDescription());
        public string SpecialInstructions => specialInstructions.Value();
        public SpecialInstructions SpecialInstructionsAsEnum => specialInstructions.Value().GetValueFromDescription<SpecialInstructions>();
        public SeedCapitalTransactionDetail SelectSpecialInstructions(string value) => EnterValue(specialInstructions, value);
        public SeedCapitalTransactionDetail SelectSpecialInstructions(SpecialInstructions value) => EnterValue(specialInstructions, value.GetDescription());
        public DateTime GrantActionAcceptByDate => GetDate(grantActionAcceptByDate);
        public SeedCapitalTransactionDetail EnterGrantActionAcceptByDate(DateTime value) => EnterDate(grantActionAcceptByDate, value);
        public string GrantActionStatusChangedByName => grantActionStatusChangedByName.Value();
        //public SeedCapitalTransactionDetail EnterGrantActionStatusChangedByName(string value) => EnterValue(grantActionStatusChangedByName, value);
        public string GrantActionChangedByLoginId => grantActionChangedByLoginId.Value();
        //public SeedCapitalTransactionDetail EnterGrantActionChangedByLoginId(string value) => EnterValue(grantActionChangedByLoginId, value);
        public string GrantActionStatusChangeTimestmap => grantActionStatusChangeTimestmap.Value();
        //public SeedCapitalTransactionDetail EnterGrantActionStatusChangeTimestmap(string value) => EnterValue(grantActionStatusChangeTimestmap, value);
        public DateTime EventDate => GetDate(eventDate);
        //public SeedCapitalTransactionDetail EnterEventDate(string value) => EnterValue(eventDate, value);
        public IssueType? IssueType => issueType.Value().GetNullableValueFromDescription<IssueType>();
        //public SeedCapitalTransactionDetail EnterEventType(string value) => EnterValue(eventType, value);
        public decimal EventDiscount => GetDecimal(_EventDiscount);
        //public SeedCapitalTransactionDetail EnterEventDiscount(decimal value) => EnterDecimal(_EventDiscount, value);
        public decimal EventPricePerShare => GetDecimal(eventPricePerShare);
        //public SeedCapitalTransactionDetail EnterEventPricePerShare(decimal value) => EnterDecimal(eventPricePerShare, value);
        public decimal PrincipleConverted => GetDecimal(principleConverted);
        //public SeedCapitalTransactionDetail EnterPrincipleConverted(decimal value) => EnterDecimal(principleConverted, value);
        public decimal InterestConverted => GetDecimal(interestConverted);
        //public SeedCapitalTransactionDetail EnterInterestConverted(decimal value) => EnterDecimal(interestConverted, value);
        public string AddlConversionCost => addlConversionCost.Value();
        //public SeedCapitalTransactionDetail EnterAddlConversionCost(string value) => EnterValue(addlConversionCost, value);
        public decimal TotalConversionAmt => GetDecimal(totalConversionAmt);
        //public SeedCapitalTransactionDetail EnterTotalConversionAmt(decimal value) => EnterDecimal(totalConversionAmt, value);
        public string EventConversionSecurity => eventConversionSecurity.Value();
        //public SeedCapitalTransactionDetail EnterEventConversionSecurity(string value) => EnterValue(eventConversionSecurity, value);
        public decimal EventConversionResidual => GetDecimal(eventConversionResidual);
        //public SeedCapitalTransactionDetail EnterEventConversionResidual(decimal value) => EnterDecimal(eventConversionResidual, value);
        public decimal TotalSharesConverted => GetDecimal(totalSharesConverted);
        //public SeedCapitalTransactionDetail EnterTotalSharesConverted(decimal value) => EnterDecimal(totalSharesConverted, value);
        public string RegisteredOwner => registeredOwner.Value();
        //public SeedCapitalTransactionDetail EnterRegisteredOwner(string value) => EnterValue(registeredOwner, value);
        public string TaxIdOrSsn => taxIdOrSsn.Value();
        //public SeedCapitalTransactionDetail EnterTaxIdOrSsn(string value) => EnterValue(taxIdOrSsn, value);
        public string Address1 => address1.Value();
        //public SeedCapitalTransactionDetail EnterAddress1(string value) => EnterValue(address1, value);
        public string Address2 => address2.Value();
        //public SeedCapitalTransactionDetail EnterAddress2(string value) => EnterValue(address2, value);
        public string Address3 => address3.Value();
        //public SeedCapitalTransactionDetail EnterAddress3(string value) => EnterValue(address3, value);
        public string Address4 => address4.Value();
        //public SeedCapitalTransactionDetail EnterAddress4(string value) => EnterValue(address4, value);
        public string City => city.Value();
        //public SeedCapitalTransactionDetail EnterCity(string value) => EnterValue(city, value);
        public string State => state.Value();
        //public SeedCapitalTransactionDetail EnterState(string value) => EnterValue(state, value);
        public string ZipCode => zipCode.Value();
        //public SeedCapitalTransactionDetail EnterZipCode(string value) => EnterValue(zipCode, value);
        public string Country => country.Value();
        //public SeedCapitalTransactionDetail EnterCountry(string value) => EnterValue(country, value);
        public string Phone => phone.Value();
        //public SeedCapitalTransactionDetail EnterPhone(string value) => EnterValue(phone, value);
        public string OwnerCategory => ownerCategory.Value();
        //public SeedCapitalTransactionDetail EnterOwnerCategory(string value) => EnterValue(ownerCategory, value);
        public string OwnerGroup => ownerGroup.Value();
        //public SeedCapitalTransactionDetail EnterOwnerGroup(string value) => EnterValue(ownerGroup, value);

        private readonly int? id;
        private readonly ILoadableComponent parentPage;

        public SeedCapitalTransactionDetailActions Actions { get; }

        public SeedCapitalTransactionDetail(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(120))
        {
            this.id = id;
            this.parentPage = parentPage;

            Actions = new SeedCapitalTransactionDetailActions(driver);
        }

        public SeedCapitalTransactionDetail(IWebDriver driver)
            : this(driver, null, null) { }

        public string GetFragment() => FRAGMENT.Replace("{id}", id.ToString());

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentMatch(FRAGMENT_REGEXP);
            if (id != null)
                FragmentEqual(GetFragment());
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && id != null)
            {
                parentPage.Load();
                driver.Open(PATH, GetFragment());
            }
        }
    }
}
