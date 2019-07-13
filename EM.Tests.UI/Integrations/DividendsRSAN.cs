using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Integrations
{
    public class DividendsRSAN : BaseDiabloTest
    {
        readonly static int securityId = TestData.SecurityId.OptionShares;
        readonly static string securityName = TestData.SecurityName.OptionShares;
        static readonly string grantDate = "01/01/2016";
        static readonly AwardType grantType = AwardType.RSA;

        EquityHolder equityHolder;
        StockIncentivePlan plan;
        GrantManager grant;
        DividendEquivalents dividendEquivalents;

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

            plan.ReserveShares = new List<ReserveShares> { new ReserveShares { Shares = 1000000, AsOfDate = new DateTime(2001, 1, 1), Comment = nameof(DividendsRSAN) } };
            ApiClient.UpdatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            dividendEquivalents = new DividendEquivalents(Driver, output, plan.Id.ToString(), SecuredPage);
            var page = dividendEquivalents.Load();
            page.SelectCrsuRate(DividendEquivalentType.EitherCashOrStock);
            page.SelectRsuRate(DividendEquivalentType.EitherCashOrStock);
            PlanDetailsActions.Save();

            grant = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = grantDate,
                Plan = plan.PlanName,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
            }.Create(grantType);
            var grantProfile = grant.ActivateAndOpen();
            var grantNumber = grantProfile.GrantNumber;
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
        [TestCase(19609, DividendAppliesTo.Security, CalculationMethod.CashPerShare, "cash")]
        [TestCase(19610, DividendAppliesTo.Grant, CalculationMethod.CashPerShare, "cash", Category = TestCategory.Unstable, Reason = "Incomplete")]
        [TestCase(19611, DividendAppliesTo.Security, CalculationMethod.CashPerShare, "stock")]
        [TestCase(19612, DividendAppliesTo.Grant, CalculationMethod.CashPerShare, "stock", Category = TestCategory.Unstable, Reason = "Incomplete")]
        [TestCase(19613, DividendAppliesTo.Security, CalculationMethod.Rate, "cash")]
        [TestCase(19614, DividendAppliesTo.Grant, CalculationMethod.Rate, "cash", Category = TestCategory.Unstable, Reason = "Incomplete")]
        [TestCase(19615, DividendAppliesTo.Security, CalculationMethod.Rate, "stock")]
        [TestCase(19616, DividendAppliesTo.Grant, CalculationMethod.Rate, "stock", Category = TestCategory.Unstable, Reason = "Incomplete")]
        public void DividendsRsaTest(int TC, DividendAppliesTo appliesTo, CalculationMethod calc, string payment)
        {
            var testObjectName = GetNextName();
            var divDate = new DateTime(2016, 3, 1);
            var rate = 0.25m;
            var fmv = 100m;

            var newDividend = NewDividend.Load();
            newDividend.EnterIdentifier(testObjectName);
            newDividend.EnterRecordDate(divDate);
            newDividend.EnterPamentIssueDate(divDate);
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
            if (payment.Equals("stock"))
            {
                newDividend.SelectRoundingStandard54();
            }

            newDividend.SelectCalcumationMethod(calc);
            newDividend.EnterCashAmount(rate);

            if (payment == "stock" || calc == CalculationMethod.Rate)
            {
                newDividend.CalculationPriceFmvForPurchaseDate.Select();
                newDividend.EnterFmvForRecordDate(fmv);
            }

            var divDetails = NewDividendActions.PreviewDividendDeuCreation();

            if (calc == CalculationMethod.Rate)
            {
                Assert.AreEqual(rate, divDetails.RateAsDecimal);
            }
            else
            {
                Assert.AreEqual(rate, divDetails.CashPerShareAsDecimal);
            }

            divDetails.Grid.FilterBy(NewDividendPreview.Column.Name, new[] { equityHolder.LastName }, true);
            var row = divDetails.Grid.GetRow(0);
            var sharesUnitsHeld = row[NewDividendPreview.Column.SharesUnitsHeld];
            var sharesPaid = row[NewDividendPreview.Column.SharesPaid];
            var sharesPaidAsInt = int.Parse(sharesPaid);

            Assert.AreEqual(grant.SharesGranted, sharesUnitsHeld);

            if (payment.Equals("stock"))
            {
                var calculationPrice = row[NewDividendPreview.Column.CalculationPrice];
                var cashValue = row[NewDividendPreview.Column.CashValue];
                var calculationPriceAsDecimal = decimal.Parse(calculationPrice);
                var cashValueAsDecimal = decimal.Parse(cashValue);
                Assert.AreEqual(Decimal.Round(cashValueAsDecimal / calculationPriceAsDecimal), sharesPaidAsInt);
            }
            else
            {
                Assert.AreEqual(0, sharesPaidAsInt);
            }
        }
    }
}
