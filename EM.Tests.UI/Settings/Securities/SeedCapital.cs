using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Settings.Securities
{
    public class SeedCapital : BaseDiabloTest
    {
        [Test]
        public void CreateConvertibleDebt_TC44596()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assume.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var securityName = GetNextName();
            var boardApprovalDate = DateTime.Today.AddYears(-5);
            const string conversionSecurity = TestData.SecurityName.OptionShares;
            const int conversionPrice = 1;
            const int maxAuthorizedPrincipal = 2;
            const int discountPercentage = 3;
            const int valuationCap = 1000;
            const int interestRate = 4;
            const InterestPaymentMethodType interestPaymentMethod = InterestPaymentMethodType.PaidInCash;
            DateTime defaultInterestStartDate = DateTime.Today.AddYears(-3);
            const InterestCalculationFrequencyType interestCalculationFrequency = InterestCalculationFrequencyType.Quarterly;
            const AccrualDaysType accrualDays = AccrualDaysType.ThreeSixtyFive;
            DateTime debtMaturityDate = DateTime.Today.AddYears(5);
            const int additionalConversionCost = 10;
            const int preMoneyValuation = 5000;
            const int postMoneyValuation = 6000;
            int seedCapitalStartingNumber = StaticRandom.GetInt(1, 1000000000);

            DashboardPage.Load();
            NewSecurity.Load();
            var newConvertibleDebtPage = NewSecurity.SelectConvertibleDebtSecurityType();
            newConvertibleDebtPage.EnterSecurityName(securityName);
            newConvertibleDebtPage.EnterBoardApprovalDate(boardApprovalDate);
            newConvertibleDebtPage.SelectConversionSecurity(conversionSecurity);
            newConvertibleDebtPage.EnterConversionPrice(conversionPrice);
            newConvertibleDebtPage.EnterMaxAuthorizedPrincipal(maxAuthorizedPrincipal);
            newConvertibleDebtPage.EnterDiscountPercentage(discountPercentage);
            newConvertibleDebtPage.EnterValuationCap(valuationCap);
            newConvertibleDebtPage.EnterInterestRate(interestRate);
            newConvertibleDebtPage.SelectInterestPaymentMethod(interestPaymentMethod);
            newConvertibleDebtPage.SelectInterestCalculationFrequency(interestCalculationFrequency);
            newConvertibleDebtPage.SelectAccrualDays(accrualDays);
            newConvertibleDebtPage.EnterDebtMaturityDate(debtMaturityDate);
            newConvertibleDebtPage.EnterAdditionalConversionCost(additionalConversionCost);
            newConvertibleDebtPage.EnterPreMoneyValuation(preMoneyValuation);
            newConvertibleDebtPage.EnterPostMoneyValuation(postMoneyValuation);
            newConvertibleDebtPage.EnterSeedCapitalStartingNumber(seedCapitalStartingNumber);
            newConvertibleDebtPage.Actions.Save();

            SecuritiesList.Load();
            SecuritiesList.FilterBySecurityName(securityName);
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.SecurityName).Single(), Is.EqualTo(securityName));
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.TickerSymbol).Single(), Is.Empty);
            Assert.That(SecuritiesList.Grid.GetColumnOfDates(SecuritiesList.Column.DateCreated).Single(), Is.EqualTo(boardApprovalDate));
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.AuthorizedShares).Single(), Is.Empty);
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.OutstandingShares).Single(), Is.Empty);

            var convertibleDebtPage = SecuritiesList.OpenSeedCapital(securityName);
            Assert.That(convertibleDebtPage.SecurityTypeAsEnum, Is.EqualTo(SecurityType.ConvertibleDebt), "SecurityName");
            Assert.That(convertibleDebtPage.SecurityName, Is.EqualTo(securityName), "SecurityName");
            Assert.That(convertibleDebtPage.BoardApprovalDate, Is.EqualTo(boardApprovalDate), "BoardApprovalDate");
            Assert.That(convertibleDebtPage.ConversionSecurity, Is.EqualTo(conversionSecurity), "ConversionSecurity");
            Assert.That(convertibleDebtPage.ConversionPrice, Is.EqualTo(conversionPrice), "ConversionPrice");
            Assert.That(convertibleDebtPage.MaxAuthorizedPrincipal, Is.EqualTo(maxAuthorizedPrincipal), "MaxAuthorizedPrincipal");
            Assert.That(convertibleDebtPage.DiscountPercentage, Is.EqualTo(discountPercentage), "DiscountPercentage");
            Assert.That(convertibleDebtPage.ValuationCap, Is.EqualTo(valuationCap), "ValuationCap");
            Assert.That(convertibleDebtPage.InterestRate, Is.EqualTo(interestRate), "InterestRate");
            Assert.That(convertibleDebtPage.InterestPaymentMethodAsEnum, Is.EqualTo(interestPaymentMethod), "InterestPaymentMethod");
            Assert.That(convertibleDebtPage.InterestCalculationFrequencyAsEnum, Is.EqualTo(interestCalculationFrequency), "InterestCalculationFrequency");
            Assert.That(convertibleDebtPage.AccrualDaysAsEnum, Is.EqualTo(accrualDays), "AccrualDays");
            Assert.That(convertibleDebtPage.DebtMaturityDate, Is.EqualTo(debtMaturityDate), "DebtMaturityDate");
            Assert.That(convertibleDebtPage.AdditionalConversionCost, Is.EqualTo(additionalConversionCost), "AdditionalConversionCostPerShare");
            Assert.That(convertibleDebtPage.PreMoneyValuation, Is.EqualTo(preMoneyValuation), "PreMoneyValuation");
            Assert.That(convertibleDebtPage.PostMoneyValuation, Is.EqualTo(postMoneyValuation), "PostMoneyValuation");
            Assert.That(convertibleDebtPage.SeedCapitalStartingNumber, Is.EqualTo(seedCapitalStartingNumber), "SeedCapitalStartingNumber");
        }

        [Test]
        public void UpdateConvertibleDebt()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assume.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var securityName = GetNextName();
            var boardApprovalDate = DateTime.Today.AddYears(-5);
            const string conversionSecurity = TestData.SecurityName.OptionShares;
            const int conversionPrice = 1;
            const int maxAuthorizedPrincipal = 2;
            const int discountPercentage = 3;
            const int valuationCap = 1000;
            const int interestRate = 4;
            const InterestPaymentMethodType interestPaymentMethod = InterestPaymentMethodType.PaidInCash;
            DateTime defaultInterestStartDate = DateTime.Today.AddYears(-3);
            const InterestCalculationFrequencyType interestCalculationFrequency = InterestCalculationFrequencyType.Quarterly;
            const AccrualDaysType accrualDays = AccrualDaysType.ThreeSixtyFive;
            DateTime debtMaturityDate = DateTime.Today.AddYears(5);
            const int additionalConversionCost = 10;
            const int preMoneyValuation = 5000;
            const int postMoneyValuation = 6000;
            int seedCapitalStartingNumber = StaticRandom.GetInt(1, 1000000000);

            var seedCapital = SeedCapitalFactory.CreateConvertibleDebt(CompanyId, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var convertibleDebtPage = new SecurityDetailSeedCapital(Driver, seedCapital.Id, SecuredPage).Load();
            convertibleDebtPage.EnterSecurityName(securityName);
            convertibleDebtPage.EnterBoardApprovalDate(boardApprovalDate);
            convertibleDebtPage.SelectConversionSecurity(conversionSecurity);
            convertibleDebtPage.EnterConversionPrice(conversionPrice);
            convertibleDebtPage.EnterMaxAuthorizedPrincipal(maxAuthorizedPrincipal);
            convertibleDebtPage.EnterDiscountPercentage(discountPercentage);
            convertibleDebtPage.EnterValuationCap(valuationCap);
            convertibleDebtPage.EnterInterestRate(interestRate);
            convertibleDebtPage.SelectInterestPaymentMethod(interestPaymentMethod);
            convertibleDebtPage.SelectInterestCalculationFrequency(interestCalculationFrequency);
            convertibleDebtPage.SelectAccrualDays(accrualDays);
            convertibleDebtPage.EnterDebtMaturityDate(debtMaturityDate);
            convertibleDebtPage.EnterAdditionalConversionCost(additionalConversionCost);
            convertibleDebtPage.EnterPreMoneyValuation(preMoneyValuation);
            convertibleDebtPage.EnterPostMoneyValuation(postMoneyValuation);
            convertibleDebtPage.EnterSeedCapitalStartingNumber(seedCapitalStartingNumber);
            convertibleDebtPage.Actions.Save();

            SecuritiesList.Load();
            SecuritiesList.FilterBySecurityName(securityName);
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.SecurityName).Single(), Is.EqualTo(securityName));
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.TickerSymbol).Single(), Is.Empty);
            Assert.That(SecuritiesList.Grid.GetColumnOfDates(SecuritiesList.Column.DateCreated).Single(), Is.EqualTo(boardApprovalDate));
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.AuthorizedShares).Single(), Is.Empty);
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.OutstandingShares).Single(), Is.Empty);

            convertibleDebtPage = SecuritiesList.OpenSeedCapital(securityName);
            Assert.That(convertibleDebtPage.SecurityTypeAsEnum, Is.EqualTo(SecurityType.ConvertibleDebt), "SecurityName");
            Assert.That(convertibleDebtPage.SecurityName, Is.EqualTo(securityName), "SecurityName");
            Assert.That(convertibleDebtPage.BoardApprovalDate, Is.EqualTo(boardApprovalDate), "BoardApprovalDate");
            Assert.That(convertibleDebtPage.ConversionSecurity, Is.EqualTo(conversionSecurity), "ConversionSecurity");
            Assert.That(convertibleDebtPage.ConversionPrice, Is.EqualTo(conversionPrice), "ConversionPrice");
            Assert.That(convertibleDebtPage.MaxAuthorizedPrincipal, Is.EqualTo(maxAuthorizedPrincipal), "MaxAuthorizedPrincipal");
            Assert.That(convertibleDebtPage.DiscountPercentage, Is.EqualTo(discountPercentage), "DiscountPercentage");
            Assert.That(convertibleDebtPage.ValuationCap, Is.EqualTo(valuationCap), "ValuationCap");
            Assert.That(convertibleDebtPage.InterestRate, Is.EqualTo(interestRate), "InterestRate");
            Assert.That(convertibleDebtPage.InterestPaymentMethodAsEnum, Is.EqualTo(interestPaymentMethod), "InterestPaymentMethod");
            Assert.That(convertibleDebtPage.InterestCalculationFrequencyAsEnum, Is.EqualTo(interestCalculationFrequency), "InterestCalculationFrequency");
            Assert.That(convertibleDebtPage.AccrualDaysAsEnum, Is.EqualTo(accrualDays), "AccrualDays");
            Assert.That(convertibleDebtPage.DebtMaturityDate, Is.EqualTo(debtMaturityDate), "DebtMaturityDate");
            Assert.That(convertibleDebtPage.AdditionalConversionCost, Is.EqualTo(additionalConversionCost), "AdditionalConversionCostPerShare");
            Assert.That(convertibleDebtPage.PreMoneyValuation, Is.EqualTo(preMoneyValuation), "PreMoneyValuation");
            Assert.That(convertibleDebtPage.PostMoneyValuation, Is.EqualTo(postMoneyValuation), "PostMoneyValuation");
            Assert.That(convertibleDebtPage.SeedCapitalStartingNumber, Is.EqualTo(seedCapitalStartingNumber), "SeedCapitalStartingNumber");
        }

        [Test]
        public void CreateSafeSecurity_TC44598()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assume.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var securityName = GetNextName();
            var boardApprovalDate = DateTime.Today.AddYears(-5);
            const string conversionSecurity = TestData.SecurityName.OptionShares;
            const int conversionPrice = 1;
            const int maxAuthorizedPrincipal = 2;
            const int discountPercentage = 3;
            const int valuationCap = 1000;
            const int additionalConversionCost = 10;
            const int preMoneyValuation = 5000;
            const int postMoneyValuation = 6000;
            int seedCapitalStartingNumber = StaticRandom.GetInt(1, 1000000000);

            DashboardPage.Load();
            NewSecurity.Load();
            var newSeedCapitalPage = NewSecurity.SelectSafeSecurityType();
            newSeedCapitalPage.EnterSecurityName(securityName);
            newSeedCapitalPage.EnterBoardApprovalDate(boardApprovalDate);
            newSeedCapitalPage.SelectConversionSecurity(conversionSecurity);
            newSeedCapitalPage.EnterConversionPrice(conversionPrice);
            newSeedCapitalPage.EnterMaxAuthorizedPrincipal(maxAuthorizedPrincipal);
            newSeedCapitalPage.EnterDiscountPercentage(discountPercentage);
            newSeedCapitalPage.EnterValuationCap(valuationCap);
            newSeedCapitalPage.EnterAdditionalConversionCost(additionalConversionCost);
            newSeedCapitalPage.EnterPreMoneyValuation(preMoneyValuation);
            newSeedCapitalPage.EnterPostMoneyValuation(postMoneyValuation);
            newSeedCapitalPage.EnterSeedCapitalStartingNumber(seedCapitalStartingNumber);
            newSeedCapitalPage.Actions.Save();

            SecuritiesList.Load();
            SecuritiesList.FilterBySecurityName(securityName);
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.SecurityName).Single(), Is.EqualTo(securityName));
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.TickerSymbol).Single(), Is.Empty);
            Assert.That(SecuritiesList.Grid.GetColumnOfDates(SecuritiesList.Column.DateCreated).Single(), Is.EqualTo(boardApprovalDate));
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.AuthorizedShares).Single(), Is.Empty);
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.OutstandingShares).Single(), Is.Empty);

            var seedCapitalPage = SecuritiesList.OpenSeedCapital(securityName);
            Assert.That(seedCapitalPage.SecurityTypeAsEnum, Is.EqualTo(SecurityType.Safe), "SecurityName");
            Assert.That(seedCapitalPage.SecurityName, Is.EqualTo(securityName), "SecurityName");
            Assert.That(seedCapitalPage.BoardApprovalDate, Is.EqualTo(boardApprovalDate), "BoardApprovalDate");
            Assert.That(seedCapitalPage.ConversionSecurity, Is.EqualTo(conversionSecurity), "ConversionSecurity");
            Assert.That(seedCapitalPage.ConversionPrice, Is.EqualTo(conversionPrice), "ConversionPrice");
            Assert.That(seedCapitalPage.MaxAuthorizedPrincipal, Is.EqualTo(maxAuthorizedPrincipal), "MaxAuthorizedPrincipal");
            Assert.That(seedCapitalPage.DiscountPercentage, Is.EqualTo(discountPercentage), "DiscountPercentage");
            Assert.That(seedCapitalPage.ValuationCap, Is.EqualTo(valuationCap), "ValuationCap");
            Assert.That(seedCapitalPage.AdditionalConversionCost, Is.EqualTo(additionalConversionCost), "AdditionalConversionCostPerShare");
            Assert.That(seedCapitalPage.PreMoneyValuation, Is.EqualTo(preMoneyValuation), "PreMoneyValuation");
            Assert.That(seedCapitalPage.PostMoneyValuation, Is.EqualTo(postMoneyValuation), "PostMoneyValuation");
            Assert.That(seedCapitalPage.SeedCapitalStartingNumber, Is.EqualTo(seedCapitalStartingNumber), "SeedCapitalStartingNumber");
        }

        [Test]
        public void UpdateSafeSecurity()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assume.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var securityName = GetNextName();
            var boardApprovalDate = DateTime.Today.AddYears(-5);
            const string conversionSecurity = TestData.SecurityName.OptionShares;
            const int conversionPrice = 1;
            const int maxAuthorizedPrincipal = 2;
            const int discountPercentage = 3;
            const int valuationCap = 1000;
            const int additionalConversionCost = 10;
            const int preMoneyValuation = 5000;
            const int postMoneyValuation = 6000;
            int seedCapitalStartingNumber = StaticRandom.GetInt(1, 1000000000);

            var seedCapital = SeedCapitalFactory.CreateSafeSecurity(CompanyId, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var convertibleDebtPage = new SecurityDetailSeedCapital(Driver, seedCapital.Id, SecuredPage).Load();
            convertibleDebtPage.EnterSecurityName(securityName);
            convertibleDebtPage.EnterBoardApprovalDate(boardApprovalDate);
            convertibleDebtPage.SelectConversionSecurity(conversionSecurity);
            convertibleDebtPage.EnterConversionPrice(conversionPrice);
            convertibleDebtPage.EnterMaxAuthorizedPrincipal(maxAuthorizedPrincipal);
            convertibleDebtPage.EnterDiscountPercentage(discountPercentage);
            convertibleDebtPage.EnterValuationCap(valuationCap);
            convertibleDebtPage.EnterAdditionalConversionCost(additionalConversionCost);
            convertibleDebtPage.EnterPreMoneyValuation(preMoneyValuation);
            convertibleDebtPage.EnterPostMoneyValuation(postMoneyValuation);
            convertibleDebtPage.EnterSeedCapitalStartingNumber(seedCapitalStartingNumber);
            convertibleDebtPage.Actions.Save();

            SecuritiesList.Load();
            SecuritiesList.FilterBySecurityName(securityName);
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.SecurityName).Single(), Is.EqualTo(securityName));
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.TickerSymbol).Single(), Is.Empty);
            Assert.That(SecuritiesList.Grid.GetColumnOfDates(SecuritiesList.Column.DateCreated).Single(), Is.EqualTo(boardApprovalDate));
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.AuthorizedShares).Single(), Is.Empty);
            Assert.That(SecuritiesList.Grid.GetColumn(SecuritiesList.Column.OutstandingShares).Single(), Is.Empty);

            convertibleDebtPage = SecuritiesList.OpenSeedCapital(securityName);
            Assert.That(convertibleDebtPage.SecurityTypeAsEnum, Is.EqualTo(SecurityType.Safe), "SecurityName");
            Assert.That(convertibleDebtPage.SecurityName, Is.EqualTo(securityName), "SecurityName");
            Assert.That(convertibleDebtPage.BoardApprovalDate, Is.EqualTo(boardApprovalDate), "BoardApprovalDate");
            Assert.That(convertibleDebtPage.ConversionSecurity, Is.EqualTo(conversionSecurity), "ConversionSecurity");
            Assert.That(convertibleDebtPage.ConversionPrice, Is.EqualTo(conversionPrice), "ConversionPrice");
            Assert.That(convertibleDebtPage.MaxAuthorizedPrincipal, Is.EqualTo(maxAuthorizedPrincipal), "MaxAuthorizedPrincipal");
            Assert.That(convertibleDebtPage.DiscountPercentage, Is.EqualTo(discountPercentage), "DiscountPercentage");
            Assert.That(convertibleDebtPage.ValuationCap, Is.EqualTo(valuationCap), "ValuationCap");
            Assert.That(convertibleDebtPage.AdditionalConversionCost, Is.EqualTo(additionalConversionCost), "AdditionalConversionCostPerShare");
            Assert.That(convertibleDebtPage.PreMoneyValuation, Is.EqualTo(preMoneyValuation), "PreMoneyValuation");
            Assert.That(convertibleDebtPage.PostMoneyValuation, Is.EqualTo(postMoneyValuation), "PostMoneyValuation");
            Assert.That(convertibleDebtPage.SeedCapitalStartingNumber, Is.EqualTo(seedCapitalStartingNumber), "SeedCapitalStartingNumber");
        }
    }
}
