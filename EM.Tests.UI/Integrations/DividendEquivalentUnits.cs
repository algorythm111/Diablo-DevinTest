using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Integrations
{
    public class DividendEquivalentUnits : BaseDiabloTest
    {
        static int SecurityId = TestData.SecurityId.OptionShares;
        static string SecurityName = TestData.SecurityName.OptionShares;

        StockIncentivePlan plan;
        EquityHolder equityHolder;

        DividendEquivalents dividendEquivalents;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, SecurityId);
            plan.PlanName = nameof(DividendEquivalentUnits) + "_" + StaticRandom.GetString();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            plan = ApiClient.GetPlan(plan.Id);
            plan.DividendEquivalentConfigurations = new List<DividendEquivalentConfiguration>
            {
                GetConfiguration(AwardType.CPSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.CRSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.PSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.RSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
            };

            plan.ReserveShares = new List<ReserveShares> { new ReserveShares { Shares = 1000000, AsOfDate = new DateTime(2001, 1, 1), Comment = nameof(DividendEquivalentUnits) } };

            ApiClient.UpdatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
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

        [SetUp]
        public void SetUp()
        {
            dividendEquivalents = new DividendEquivalents(Driver, output, plan.Id.ToString(), SecuredPage);
        }

        [Priority(2)]
        [TestCase(19619, true, false)]
        [TestCase(19620, true, true)]
        [TestCase(19621, false, false)]
        [TestCase(19622, false, true)]
        public void CalculateDEonVestedNoCashPaymentAmount(int TC, bool isCash, bool isVestedOnly)
        {
            var objectName = GetNextName();
            var grantDate = DateTime.Now.AddMonths(-6);
            var recordDate = grantDate.AddMonths(3);
            var paymentIssueDate = recordDate.AddDays(15);
            var cashPaymentAmountPerUnit = 0.25m;

            var grant = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = DiabloHelper.Date(grantDate),
                Plan = plan.PlanName,
                //VestingTemplate = AdministrationTestData.Cliff,
                VestingTemplate = TestData.VestingTemplateName.OneYear,
                SharesGranted = "400",
            }.Create(AwardType.RSU);
            var profile = grant.ActivateAndOpen();
            var grantNumber = profile.GrantNumber;


            NewDividend.Load();
            NewDividendPreview details = isCash ?
                NewDividend.CreateCashDeu(objectName, recordDate, paymentIssueDate, cashPaymentAmountPerUnit, isVestedOnly) :
                NewDividend.CreateStockDeu(objectName, recordDate, paymentIssueDate, cashPaymentAmountPerUnit, 50, isVestedOnly);

            var sharesUnitsHeldSum = details.Grid.GetColumn(NewDividendPreview.Column.SharesUnitsHeld).Sum(s => int.Parse(s));
            var actualTotalSharesOrrUnitHeld = details.TotalSharesUnitsHeldAsDecimal;
            var actualCashPerShareAsDecimal = details.CashPerShareAsDecimal;

            Assert.True(actualTotalSharesOrrUnitHeld >= sharesUnitsHeldSum);
            Assert.AreEqual(cashPaymentAmountPerUnit, actualCashPerShareAsDecimal);
            Assert.That(details.TotalCashValueAsDecimal, Is.EqualTo(actualTotalSharesOrrUnitHeld * actualCashPerShareAsDecimal).Within(0.01));

            details.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, grantNumber);
            var row = details.Grid.GetRow(0);
            var calculationPrice = row[NewDividendPreview.Column.CalculationPrice];
            var sharesUnitsHeld = row[NewDividendPreview.Column.SharesUnitsHeld];
            var cashValue = row[NewDividendPreview.Column.CashValue];
            var divDeShares = row[NewDividendPreview.Column.DivDeShares];

            Assert.AreEqual(grant.SharesGranted, row[NewDividendPreview.Column.SharesUnitsHeld]);

            if (isCash)
            {
                Assert.AreEqual("0", row[NewDividendPreview.Column.DivDeShares]);
            }
            else
            {
                var calculationPriceAsDecimal = decimal.Parse(calculationPrice);
                var cashValueAsDecimal = decimal.Parse(cashValue);
                var divDeSharesAsInt = int.Parse(divDeShares);
                Assert.AreEqual(cashValueAsDecimal / calculationPriceAsDecimal, divDeSharesAsInt);
            }
        }

        [Priority(1)]
        [TestCase(30487, "GrantType")]
        [TestCase(30488, "Plan")]
        public void DeuSharesPaidEqualToCashPerShareDevidedByCalculationPrice(int TC, string option)
        {
            var identifier = GetNextName();
            var awardDate = DateTime.Now.AddMonths(-6);
            var recordDate = awardDate.AddMonths(3);
            var paymentIssueDate = recordDate.AddDays(15);
            var amountPerUnit = 0.1m;
            var fmv = 5m;

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var page = NewDividend.Load();
            page.EnterIdentifier(identifier);
            page.EnterRecordDate(recordDate);
            page.EnterPamentIssueDate(paymentIssueDate);
            page.TypeDeu.Select();

            if (option == "GrantType") page.SelectDeuGrantType("RSU");
            if (option == "Plan") page.SelectDeuPlan(plan.PlanName);

            page.SelectDeuStockPaymentMethodAndDismissWarning();
            page.EnterAmount(amountPerUnit);
            page.EnterFmvForExerciseDate(fmv);
            var details = NewDividendActions.PreviewDividendDeuCreation();
            details.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, new[] { award.AwardNumber }, true);

            var row = details.Grid.GetRow(0);

            var sharesUnitsHeld = row[NewDividendPreview.Column.SharesUnitsHeld];
            var divDeShares = row[NewDividendPreview.Column.DivDeShares];
            var calculationPrice = row[NewDividendPreview.Column.CalculationPrice];
            var cashValue = row[NewDividendPreview.Column.CashValue];

            var sharesUnitsHeldAsInt = int.Parse(sharesUnitsHeld);
            var divDeSharesAsInt = int.Parse(divDeShares);
            var calculationPriceAsDecimal = decimal.Parse(calculationPrice);
            var cashValueAsDecimal = decimal.Parse(cashValue);

            Assert.AreEqual(amountPerUnit, details.CashPerShareAsDecimal);
            Assert.AreEqual(fmv, calculationPriceAsDecimal);
            Assert.AreEqual(sharesUnitsHeldAsInt * amountPerUnit, cashValueAsDecimal);
            Assert.AreEqual(cashValueAsDecimal / calculationPriceAsDecimal, divDeSharesAsInt);
        }
    }
}
