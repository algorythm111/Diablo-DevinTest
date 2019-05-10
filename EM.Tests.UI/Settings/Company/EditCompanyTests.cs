using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Company
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EditCompanyTests : BaseDiabloTempCompanyTest
    {
        [Test]
        [Priority(4)]
        public void CompanyGeneralEditProfile_TC18458()
        {
            var publiclyTraded = true;
            var website = "diabloauto.com";
            var address1 = "1234 Main";
            var address2 = "Suite 850";
            var state = TestData.State.Utah;
            var stateCode = TestData.StateCode.Utah;
            var city = "Roseville";
            var zip = "36849";

            ApiClient.CreateOrGetStateLookup(TestData.CountryCode.UnitedStates, stateCode, state);

            CompanyGeneral.Reload();
            CompanyGeneral.PubliclyTraded.SetSelect(publiclyTraded);
            CompanyGeneral.EnterWebSite(website);
            CompanyGeneral.EnterAddress1(address1);
            CompanyGeneral.EnterAddress2(address2);
            CompanyGeneral.SelectState(state);
            CompanyGeneral.EnterCity(city);
            CompanyGeneral.EnterZip(zip);
            CompanyActions.SaveAndExit();

            CompanyGeneral.Load();
            Assert.That(CompanyGeneral.PubliclyTraded.Selected, Is.EqualTo(publiclyTraded));
            Assert.That(CompanyGeneral.WebSite, Is.EqualTo(website));
            Assert.That(CompanyGeneral.AddressLine1, Is.EqualTo(address1));
            Assert.That(CompanyGeneral.AddressLine2, Is.EqualTo(address2));
            Assert.That(CompanyGeneral.State, Is.EqualTo(state));
            Assert.That(CompanyGeneral.City, Is.EqualTo(city));
            Assert.That(CompanyGeneral.Zip, Is.EqualTo(zip));
        }

        [Test]
        [Priority(4)]
        public void CompanyGeneralEditPrimaryContact_TC18458()
        {
            var firstName = "Sally";
            var middleName = "B";
            var lastName = "Jones";
            var address1 = "7896 Center";
            var address2 = "Suite #9";
            var city = "Pleasanton";
            var state = TestData.State.California;
            var stateCode = TestData.StateCode.California;
            var zip = "56789";
            var email = "Companyemail@anyemail.com";
            var phone = "8234567896";

            ApiClient.CreateOrGetStateLookup(TestData.CountryCode.UnitedStates, stateCode, state);

            CompanyGeneral.Reload();
            CompanyGeneral.EnterPrimaryContactFirstName(firstName);
            CompanyGeneral.EnterPrimaryContactMiddleName(middleName);
            CompanyGeneral.EnterPrimaryContactLastName(lastName);
            CompanyGeneral.EnterPrimaryContactAddress1(address1);
            CompanyGeneral.EnterPrimaryContactAddress2(address2);
            CompanyGeneral.EnterPrimaryContactCity(city);
            CompanyGeneral.EnterPrimaryContactState(state);
            CompanyGeneral.EnterPrimaryContactZip(zip);
            CompanyGeneral.EnterPrimaryContactEmail(email);
            CompanyGeneral.EnterPrimaryContactOfficePhone(phone);
            CompanyActions.SaveAndExit();

            CompanyGeneral.Load();
            Assert.That(CompanyGeneral.PrimaryContactFirstName, Is.EqualTo(firstName));
            Assert.That(CompanyGeneral.PrimaryContactMiddleName, Is.EqualTo(middleName));
            Assert.That(CompanyGeneral.PrimaryContactLastName, Is.EqualTo(lastName));
            Assert.That(CompanyGeneral.PrimaryContactAddressLine1, Is.EqualTo(address1));
            Assert.That(CompanyGeneral.PrimaryContactAddressLine2, Is.EqualTo(address2));
            Assert.That(CompanyGeneral.PrimaryContactCity, Is.EqualTo(city));
            Assert.That(CompanyGeneral.PrimaryContactState, Is.EqualTo(state));
            Assert.That(CompanyGeneral.PrimaryContactZip, Is.EqualTo(zip));
            Assert.That(CompanyGeneral.PrimaryContactEmail, Is.EqualTo(email));
            Assert.That(CompanyGeneral.PrimaryContactOfficePhone, Is.EqualTo(phone));
        }

        [Test]
        [Priority(4)]
        public void CompanyGeneralEditGeneralSettings_TC18458()
        {
            var dateFormat = DateFormatEnum.Ddmmyyyy;
            var currency = "United States Dollar ($)";
            var transferAgent = EnvironmentManager.Instance.IsBaml ? "" : "Computershare";
            var dtcId = "XYZ67891";
            var cusip = "98765432";
            var stateOfIncorporation = TestData.State.California;
            var stateCode = TestData.StateCode.California;
            var countryOfIncorporation = TestData.Country.UnitedStates;
            var taxId = "98-7654567";
            var useBankingForIncremental = true;

            var fixSecurityId = "STWD";
            var participantTaxLocation = ParticipantTaxLocation.Business;
            var reportParametersOnCsv = "Include on Top";
            var deuPrecision = 2;
            var revertSSOonTermination = true;

            ApiClient.CreateOrGetStateLookup(TestData.CountryCode.UnitedStates, stateCode, stateOfIncorporation);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.TickerSymbol = fixSecurityId;
            TestTemporaryEntities.CreateSecurity(security);

            CompanyGeneral.Reload();
            CompanyGeneral.SelectDateFormat(dateFormat);
            CompanyGeneral.SelectCurrency(currency);
            CompanyGeneral.SelectTransferAgent(transferAgent);
            CompanyGeneral.EnterDtcIdentifier(dtcId);
            CompanyGeneral.EnterCusip(cusip);
            CompanyGeneral.SelectStateOfIncorporation(stateOfIncorporation);
            CompanyGeneral.SelectCountryOfIncorporation(countryOfIncorporation);
            CompanyGeneral.EnterTaxId(taxId);
            CompanyGeneral.SelectUseBankingForIncremental(useBankingForIncremental);
            CompanyGeneral.SelectFixSecurityId(fixSecurityId);
            CompanyGeneral.SelectParticipantTaxLocation(participantTaxLocation);
            CompanyGeneral.SelectReportParametersOnCsv(reportParametersOnCsv);
            CompanyGeneral.EnterDeuPrecision(deuPrecision);
            CompanyGeneral.RevertSSOonTermination.SetSelect(revertSSOonTermination);

            CompanyActions.SaveAndExit();
            CompanyGeneral.Load();
            Assert.That(CompanyGeneral.DateFormatAsEnum, Is.EqualTo(dateFormat));
            Assert.That(CompanyGeneral.Currency, Is.EqualTo(currency));
            Assert.That(CompanyGeneral.TransferAgent.Trim(), Is.EqualTo(transferAgent));
            Assert.That(CompanyGeneral.DtcIdentifier, Is.EqualTo(dtcId));
            Assert.That(CompanyGeneral.Cusip, Is.EqualTo(cusip));
            Assert.That(CompanyGeneral.StateOfIncorporation, Is.EqualTo(stateOfIncorporation));
            Assert.That(CompanyGeneral.CountryOfIncorporation, Is.EqualTo(countryOfIncorporation));
            Assert.That(CompanyGeneral.TaxId, Is.EqualTo(taxId));
            Assert.That(CompanyGeneral.UseBankingForIncrementalAsBool, Is.EqualTo(useBankingForIncremental));
            Assert.That(CompanyGeneral.FixTicker, Is.EqualTo(fixSecurityId));
            Assert.That(CompanyGeneral.ParticipantTaxLocationAsEnum, Is.EqualTo(participantTaxLocation));
            Assert.That(CompanyGeneral.ReportParametersOnCsv, Is.EqualTo(reportParametersOnCsv));
            Assert.That(CompanyGeneral.DeuPrecisionAsInt, Is.EqualTo(deuPrecision));
            Assert.That(CompanyGeneral.RevertSSOonTermination.Selected, Is.EqualTo(revertSSOonTermination));
        }

        [Test]
        [Priority(2)]
        public void CompanyGeneralEditFtpPasswordShouldBeHidden_TC28761()
        {
            var newPassword = "Password123";

            CompanyGeneral.Reload();
            CompanyGeneral.EnterFtpPassword(newPassword);
            CompanyActions.Save();
            CompanyGeneral.Reload();

            var password = ApiClient.GetCompany(CompanyId).FtpProfile.Password;
            Assert.That(password, Is.EqualTo(newPassword));
            Assert.That(CompanyGeneral.FtpPassword, Is.Empty);
        }

        [Test]
        [Priority(4)]
        public void CompanyGeneralEditExecutiveCompensationDisclosureInformation_TC18458()
        {
            var fmvBasis = FMVBasis.Average;
            var priceDay = PriceDay.PriorDay;
            var exchangeClosedRule = ExchangeClosedRule.NextBusinessDayAfter;

            CompanyGeneral.Reload();
            CompanyGeneral.SelectUseMarketPrice();
            CompanyGeneral.SelectBasis(fmvBasis);
            CompanyGeneral.SelectPriceDay(priceDay);
            CompanyGeneral.SelectExchangeClosedRule(exchangeClosedRule);
            CompanyActions.SaveAndExit();

            CompanyGeneral.Load();
            Assert.That(CompanyGeneral.UseTaxableGainFmvFromTransactionSelected, Is.False);
            Assert.That(CompanyGeneral.UseMarketPrice, Is.True);
            Assert.That(CompanyGeneral.FMVBasis, Is.EqualTo(fmvBasis));
            Assert.That(CompanyGeneral.PriceDayAsEnum, Is.EqualTo(priceDay));
            Assert.That(CompanyGeneral.ExchangeClosedRuleAsEnum, Is.EqualTo(exchangeClosedRule));
        }

        [Test]
        [Priority(1)]
        public void NoPasswordFieldsInCompanyProfile_TC28545()
        {
            CompanyGeneral.Reload();
            Assert.That(CompanyGeneral.FtpPasswordIsPasswordField, Is.False);
            Assert.That(CompanyGeneral.TaxIdIsPasswordField, Is.False);
        }

        [Priority(4)]
        [Test]
        public void CompanyBrokersEditFixExerciseSettings_TC18461()
        {
            const int SaleMinTransactionSpreadAmt = 5;
            const int NonSaleMinTransactionSpreadAmt = 15;
            const int SaleMinSaleProceedsAmt = 35;
            const string ExerciseDateNonSaleMarketClosedRule = "Set exercise date to next exchange open date";

            CompanyBrokers.Reload();
            CompanyBrokers.CompanyAttestation.Select();
            CompanyBrokers.AllowElectionSDSFixOrdersWhenExchClosed.Select();
            CompanyBrokers.ExerciseDateNonSaleMarketClosedRule.SelectByText(ExerciseDateNonSaleMarketClosedRule);
            CompanyBrokers.SaleRequireSOAReleaseForSettlement.Select();
            CompanyBrokers.NonSaleRequireSOAReleaseForSettlement.Select();
            CompanyBrokers.EnterSaleMinTransactionSpreadAmt(SaleMinTransactionSpreadAmt);
            CompanyBrokers.EnterNonSaleMinTransactionSpreadAmt(NonSaleMinTransactionSpreadAmt);
            CompanyBrokers.EnterSaleMinSaleProceedsAmt(SaleMinSaleProceedsAmt);
            CompanyActions.Save();

            CompanyBrokers.Reload();
            Assert.That(CompanyBrokers.AllowElectionSDSFixOrdersWhenExchClosed.Selected);
            Assert.That(CompanyBrokers.ExerciseDateNonSaleMarketClosedRule.SelectedOption.Text, Is.EqualTo(ExerciseDateNonSaleMarketClosedRule));
            Assert.That(CompanyBrokers.SaleRequireSOAReleaseForSettlement.Selected);
            Assert.That(CompanyBrokers.NonSaleRequireSOAReleaseForSettlement.Selected);
            Assert.That(CompanyBrokers.SaleMinTransactionSpreadAmtAsDecimal, Is.EqualTo(SaleMinTransactionSpreadAmt));
            Assert.That(CompanyBrokers.NonSaleMinTransactionSpreadAmtAsDecimal, Is.EqualTo(NonSaleMinTransactionSpreadAmt));
            Assert.That(CompanyBrokers.SaleMinSaleProceedsAmtAsDecimal, Is.EqualTo(SaleMinSaleProceedsAmt));
        }

        [Priority(2)]
        [TestCase("logo.png", true)]
        [TestCase("logo.jpg", true)]
        [TestCase("logo.gif", true)]
        [TestCase("logo.exe", false)]
        [TestCase("document.doc", false)]
        [TestCase("document.txt", false)]
        [TestCase("document.pdf", false)]
        public void CompanyLogoUpload_TC32985(string fileName, bool expectation)
        {
            var file = EnvironmentManager.Instance.GetInputFile(fileName);

            CompanyConfigurePortal.Reload();
            CompanyConfigurePortal.EnterCompanyLogo(file, expectation);
        }
    }
}
