using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class DividendsRsa : BaseDiabloTest
    {
        static readonly int securityId = TestData.SecurityId.OptionShares;
        static readonly string securityName = TestData.SecurityName.OptionShares;
        static readonly string grantDate = "01/01/2016";
        static readonly AwardType grantType = AwardType.RSA;

        EquityHolder equityHolder;
        StockIncentivePlan plan;
        GrantManager grant;
        PlanDetailsDividendEquivalents dividendEquivalents;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            plan = ApiClient.GetPlan(plan.Id);
            plan.DividendEquivalentConfigurations = new List<DividendEquivalentConfiguration>
            {
                GetConfiguration(AwardType.CPSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.CRSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.PSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.RSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
            };

            plan.ReserveShares = new List<ReserveShares> { new ReserveShares { Shares = 1000000, AsOfDate = new DateTime(2001, 1, 1), Comment = nameof(DividendsRsa) } };
            ApiClient.UpdatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            dividendEquivalents = new PlanDetailsDividendEquivalents(Driver, plan.Id, SecuredPage);
            var page = dividendEquivalents.Load();
            page.SelectCrsuRate(DividendEquivalentType.EitherCashOrStock);
            page.SelectRsuRate(DividendEquivalentType.EitherCashOrStock);
            PlanDetailsActions.Save();

            grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = grantDate,
                Plan = plan.PlanName,
                VestingTemplate = TestData.VestingTemplateName.OneYear,
            }.Create(grantType);
            var grantProfile = grant.ActivateAndOpen();
        }

        DividendEquivalentConfiguration GetConfiguration(AwardType awardType, DividendEquivalentType deType, DividendEquivalentVestingMethod deVestingMethod)
        {
            return new DividendEquivalentConfiguration()
            {
                AwardType = awardType,
                DividendEquivalentType = deType,
                DividendEquivalentVestingMethod = deVestingMethod,
            };
        }

        [Priority(1)]
        [TestCase(19609, DividendAppliesTo.Security, CalculationMethod.CashPerShare, DividendEquivalentType.Cash)]
        [TestCase(19610, DividendAppliesTo.Grant, CalculationMethod.CashPerShare, DividendEquivalentType.Cash)]
        [TestCase(19611, DividendAppliesTo.Security, CalculationMethod.CashPerShare, DividendEquivalentType.Stock)]
        [TestCase(19612, DividendAppliesTo.Grant, CalculationMethod.CashPerShare, DividendEquivalentType.Stock)]
        [TestCase(19613, DividendAppliesTo.Security, CalculationMethod.Rate, DividendEquivalentType.Cash)]
        [TestCase(19614, DividendAppliesTo.Grant, CalculationMethod.Rate, DividendEquivalentType.Cash)]
        [TestCase(19615, DividendAppliesTo.Security, CalculationMethod.Rate, DividendEquivalentType.Stock)]
        [TestCase(19616, DividendAppliesTo.Grant, CalculationMethod.Rate, DividendEquivalentType.Stock)]
        public void DividendsRsaTest(int TC, DividendAppliesTo appliesTo, CalculationMethod calc, DividendEquivalentType payment)
        {
            var testObjectName = GetNextName();
            var divDate = new DateTime(2016, 3, 1);
            var rate = 0.25m;
            var fmv = 100m;

            var newDividend = NewDividend.Load();
            newDividend.EnterIdentifier(testObjectName);
            newDividend.EnterRecordDate(divDate);
            newDividend.EnterPaymentIssueDate(divDate);
            newDividend.TypeDividend.Select();
            newDividend.EnterDeclarationDate(divDate);

            newDividend.SelectDividendAppliesTo(appliesTo);
            if (appliesTo == DividendAppliesTo.Security)
            {
                newDividend.SelectSecurity(securityName);
            }
            else if (appliesTo == DividendAppliesTo.Grant)
            {
                newDividend.SelectPlan(plan.PlanName);
                newDividend.SelectGrantType(grantType);
            }

            newDividend.SelectPaymentMethod(payment);
            if (payment == DividendEquivalentType.Stock)
            {
                newDividend.SelectRoundingStandard54();
            }

            newDividend.SelectCalculationMethod(calc);
            newDividend.EnterCashAmount(rate);

            if (payment == DividendEquivalentType.Stock || calc == CalculationMethod.Rate)
            {
                newDividend.CalculationPriceFmvForPurchaseDate.Select();
                newDividend.EnterFmvForRecordDate(fmv);
            }

            var divDetails = NewDividendActions.PreviewDividendDeuCreation();

            if (calc == CalculationMethod.Rate)
            {
                Assert.That(divDetails.RateAsDecimal, Is.EqualTo(rate));
            }
            else
            {
                Assert.That(divDetails.CashPerShareAsDecimal, Is.EqualTo(rate));
            }

            divDetails.Grid.FilterReset(NewDividendPreview.Column.Name, equityHolder.LastName);
            var row = divDetails.Grid.GetRow(0);
            var sharesUnitsHeld = decimal.Parse(row[NewDividendPreview.Column.SharesUnitsHeld]);
            var sharesPaid = decimal.Parse(row[NewDividendPreview.Column.SharesPaid]);
            var cashValue = decimal.Parse(row[NewDividendPreview.Column.CashValue]);

            Assert.That(sharesUnitsHeld, Is.EqualTo(grant.SharesGrantedAsDecimal));

            if (payment == DividendEquivalentType.Stock)
            {
                var calculationPrice = row[NewDividendPreview.Column.CalculationPrice];
                var calculationPriceAsDecimal = decimal.Parse(calculationPrice);
                Assert.That(sharesPaid, Is.EqualTo(Decimal.Round(cashValue / calculationPriceAsDecimal, MidpointRounding.AwayFromZero)));
            }
            else
            {
                decimal expectedCashValue;
                if (calc == CalculationMethod.CashPerShare)
                    expectedCashValue = Math.Round(sharesUnitsHeld * rate, 2, MidpointRounding.AwayFromZero);
                else
                    expectedCashValue = Math.Round(sharesUnitsHeld * rate * fmv / 100m, 2, MidpointRounding.AwayFromZero);
                Assert.That(cashValue, Is.EqualTo(expectedCashValue));
                Assert.That(sharesPaid, Is.EqualTo(0));
            }
        }

        [Test]
        [Priority(1)]
        public void DividendLoadingMarketPrice_TC19617()
        {
            var divDate = new DateTime(2016, 3, 1);

            var newDividend = NewDividend.Load();
            newDividend.EnterIdentifier(GetNextName());
            newDividend.EnterRecordDate(divDate);
            newDividend.EnterPaymentIssueDate(divDate);
            newDividend.TypeDividend.Select();
            newDividend.EnterDeclarationDate(divDate);
            newDividend.SelectDividendAppliesTo(DividendAppliesTo.Grant);
            newDividend.SelectPaymentMethod(DividendEquivalentType.Stock);
            newDividend.SelectRoundingDown();
            newDividend.SelectCalculationMethod(CalculationMethod.Rate);
            newDividend.EnterCashAmount(0.25m);
            newDividend.CalculationPriceFmvForPurchaseDate.Select();
            newDividend.SelectPlan(plan.PlanName);
            newDividend.LoadFmvForRecordDate();
            decimal expectedCalculationPrice = newDividend.FmvForRecordDateAsDecimal;

            var divDetails = NewDividendActions.PreviewDividendDeuCreation();

            divDetails.Grid.FilterReset(NewDividendPreview.Column.Name, equityHolder.LastName);
            var row = divDetails.Grid.GetRow(0);
            var sharesUnitsHeld = decimal.Parse(row[NewDividendPreview.Column.SharesUnitsHeld]);
            var sharesPaid = decimal.Parse(row[NewDividendPreview.Column.SharesPaid]);
            var cashValue = decimal.Parse(row[NewDividendPreview.Column.CashValue]);
            var calculationPrice = decimal.Parse(row[NewDividendPreview.Column.CalculationPrice]);

            Assert.That(calculationPrice, Is.EqualTo(expectedCalculationPrice));
            Assert.That(sharesUnitsHeld, Is.EqualTo(grant.SharesGrantedAsDecimal));
            Assert.That(sharesPaid, Is.EqualTo(decimal.Floor(cashValue / calculationPrice)));
        }
    }
}
