using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Data;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs.DividendsAndDeusSummary;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.BusinessLogic.Transactions.Enums;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.Core.WebApi;
using EM.BusinessLogic.Transactions;

namespace EM.Tests.UI.Admin.Transactions
{
    public class DividendsAndDeus : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        // Bug 30892:UX - Cannot process Dividend, the Process Selected menu item is disabled -- fixed?
        public void DividendAndDeuListDeleteSelected_TC19608()
        {
            var identifier = StaticRandom.GetString();
            var recordDate = new DateTime(2017, 1, 1);
            var paymentDate = new DateTime(2017, 1, 2);
            var declarationDate = DateTime.Today;
            var security = TestData.SecurityName.OptionShares;
            var rate = 0.0025m;
            var fmv = 10m;

            var preview = NewDividend.Reload()
                .CreateCashDividend(identifier, recordDate, paymentDate, declarationDate, security, rate, fmv);

            preview.Grid.FilterBy(NewDividendPreview.Column.Name, ApiClient.GetEquityHolder(TestData.EquityHolderId.Lcalresien).LastName);
            preview.Grid.SelectAll();
            var list = NewDividendPreviewActions.ProcessSelected();

            list.Grid.FilterBy(Column.DivDeIdentifier, identifier);
            Assert.That(list.Grid.Count, Is.EqualTo(1));

            list.Grid.SelectWhere(identifier, Column.DivDeIdentifier);
            DividendsAndDeusSummaryActions.DeleteSelectedAndConfirm();
            list.Grid.FilterBy(Column.DivDeIdentifier, identifier);
            Assert.That(list.Grid.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void DividendCashPerShareToDisplay4DecimalPlaces_TC29091()
        {
            var identifier = "Q3 2015";

            var page = DividendsAndDeusSummary.Load();
            page.Grid.FilterBy(Column.DivDeIdentifier, identifier);
            var details = page.OpenFirst();

            Assert.That(details.Identifier, Is.EqualTo(identifier));
            Assume.That(details.CashPerShare, Does.Match("^\\d+\\.\\d{4}$"), "Bug 30893:UX - Dividend Cash Per Share should display 4 decimal places (regression)");
        }

        // [ActiveBug("Bug 28836:UX - IS4182 DEU/Div Add Totals to Dividend Preview and Stock Payment Amount per Unit Rounding issue")] -- fixed
        [Test]
        [Priority(2)]
        public void DEUDivAddTotalsToDividendPreviewAndStockPaymentAmountPerUnitRounding_TC29287()
        {
            var identifier = StaticRandom.GetString();
            var recordDate = new DateTime(2017, 1, 12);
            var paymentDate = new DateTime(2017, 1, 12);
            var amount = 0.25m;
            var fmv = 10m;

            var preview = NewDividend.Reload().CreateStockDeu(identifier, recordDate, paymentDate, amount, fmv);

            Assert.That(preview.Identifier, Is.EqualTo(identifier));
            Assert.That(preview.StockIncentivePlan, Is.EqualTo("ALL"));
            Assert.That(preview.RecordDateAsDateTime, Is.EqualTo(recordDate));
            Assert.That(preview.PaymentDateAsDateTime, Is.EqualTo(paymentDate));
            Assert.That(preview.GrantType, Is.EqualTo("ALL"));
            Assert.That(preview.CashOrStockAsEnum, Is.EqualTo(DividendEquivalentType.Stock));
            Assert.That(preview.CashPerShareAsDecimal, Is.EqualTo(amount));

            //TODO check what's requered per the test case
        }

        [Test]
        [Priority(2)]
        public void DEUDivAddTotalsToDividendPreviewPerUnitRoundingIssue_TC29288()
        {
            var identifier = StaticRandom.GetString();
            var recordDate = new DateTime(2017, 1, 12);
            var paymentDate = new DateTime(2017, 1, 12);
            var amount = 0.25m;
            var fmv = 10m;

            var preview = NewDividend.Reload().CreateStockDeu(identifier, recordDate, paymentDate, amount, fmv);
            Assume.That(preview.CashPerShare, Is.EqualTo("0.2500"),
                "Bug 31026:UX - DEU Cash Per Share Unit should show 4 decimal places instead of two");
        }

        [Test]
        [Priority(1)]
        //[Category(TestCategory.ActiveBug)]// [Ignore("Bug 29136:UX - IS4228 Cash Dividend calculation")]
        public void CashDividendCalculationUsingMethodRate_TC29335()
        {
            var identifier = StaticRandom.GetString();
            var recordDate = new DateTime(2017, 1, 1);
            var paymentDate = new DateTime(2017, 1, 2);
            var declarationDate = DateTime.Today;
            var security = TestData.SecurityName.OptionShares;
            var rate = 0.25m;
            var fmv = 10m;

            var preview = NewDividend.Reload().CreateCashDividend(identifier, recordDate, paymentDate, declarationDate, security, rate, fmv);

            Assert.That(preview.Identifier, Is.EqualTo(identifier));
            Assert.That(preview.RecordDateAsDateTime, Is.EqualTo(recordDate));
            Assert.That(preview.PaymentDateAsDateTime, Is.EqualTo(paymentDate));
            Assert.That(preview.Security, Is.EqualTo(security));
            Assert.That(preview.CashOrStockAsEnum, Is.EqualTo(DividendEquivalentType.Cash));
            Assert.That(preview.RateAsDecimal, Is.EqualTo(rate));

            Assert.That(preview.Grid.Count, Is.GreaterThan(0));
            for (int i = 0; i < preview.Grid.Count; i++)
            {
                var row = preview.Grid.GetRow(i);

                var sharedHeld = decimal.Parse(row[NewDividendPreview.Column.SharesUnitsHeld]);
                var expectedCashValue = Math.Round(sharedHeld * rate * fmv / 100m, 2, MidpointRounding.AwayFromZero);
                var cashValue = decimal.Parse(row[NewDividendPreview.Column.CashValue]);
                Assert.That(cashValue, Is.EqualTo(expectedCashValue));
            }
        }

        // [ActiveBug("Bug 31025:UX - Dividend preview CASH PER SHARE/UNIT field is empty")] - fixed?
        [Priority(1)]
        [TestCase(30478, DividendAppliesTo.Security, DividendEquivalentType.Stock, CalculationMethod.Rate, 2.5, RoundingRule.Standard54)]
        [TestCase(30479, DividendAppliesTo.Grant, DividendEquivalentType.Stock, CalculationMethod.CashPerShare, 0.1, RoundingRule.Standard54)]

        [TestCase(30480, DividendAppliesTo.Grant, DividendEquivalentType.Cash, CalculationMethod.CashPerShare, 0.25, RoundingRule.Standard54)] // fmvForPurchaseDate
        [TestCase(30481, DividendAppliesTo.Grant, DividendEquivalentType.Cash, CalculationMethod.Rate, 0.25, RoundingRule.Standard54)] // CashPerShareAsDecimal empty
        [TestCase(30482, DividendAppliesTo.Security, DividendEquivalentType.Stock, CalculationMethod.CashPerShare, 0.1, RoundingRule.Standard54)]
        //[TestCase(30483, DividendAppliesTo.Security, DividendEquivalentType.Stock, CalculationMethod.CashPerShare, 0.1, RoundingRule.Standard54)] // dupe of 30482 ?
        [TestCase(30484, DividendAppliesTo.Security, DividendEquivalentType.Cash, CalculationMethod.CashPerShare, 0.1, RoundingRule.Standard54)] // fmvForPurchaseDate
        [TestCase(30485, DividendAppliesTo.Security, DividendEquivalentType.Cash, CalculationMethod.Rate, 0.25, RoundingRule.Standard54)] // CashPerShareAsDecimal empty

        [TestCase(30494, DividendAppliesTo.Security, DividendEquivalentType.Stock, CalculationMethod.CashPerShare, 0.1, RoundingRule.Down)]
        [TestCase(30495, DividendAppliesTo.Security, DividendEquivalentType.Stock, CalculationMethod.CashPerShare, 0.1, RoundingRule.Standard54)]
        [TestCase(30496, DividendAppliesTo.Security, DividendEquivalentType.Stock, CalculationMethod.CashPerShare, 0.1, RoundingRule.Up)]

        public void DividendCalc(int TC, DividendAppliesTo to, DividendEquivalentType payment, CalculationMethod calc, decimal rateOrCachPerShare, RoundingRule rounding)
        {
            var date = "12/01/2016";
            var fmv = 25;

            var page = NewDividend.Reload();
            page.EnterIdentifier(date).EnterRecordDate(date).EnterPaymentIssueDate(date);
            page.TypeDividend.Select();
            page.EnterDeclarationDate(date);

            page.SelectDividendAppliesTo(to);
            if (to.Equals(DividendAppliesTo.Security))
            {
                page.SelectSecurity(TestData.SecurityName.OptionShares);
            }

            page.SelectPaymentMethod(payment);
            if (payment == DividendEquivalentType.Stock)
            {
                page.EnterTaxableCompFMV(fmv);
                page.SelectRounding(rounding);
            }

            page.SelectCalculationMethod(calc);
            page.EnterCashAmount(rateOrCachPerShare);

            if (calc == CalculationMethod.Rate || payment == DividendEquivalentType.Stock)
            {
                page.CalculationPriceFmvForPurchaseDate.Select();
                page.EnterFmvForRecordDate(fmv);
            }

            var preview = NewDividendActions.PreviewDividendDeuCreation();

            var totalUnitsHeld = payment == (DividendEquivalentType.Stock) ? preview.TotalSharesOrrUnitHeldStockAsDecimal : preview.TotalSharesOrrUnitHeldCashAsDecimal;
            var expectedTotalCashValue = rateOrCachPerShare * totalUnitsHeld;
            if (calc == CalculationMethod.CashPerShare)
            {
                Assert.That(preview.CashPerShareAsDecimal, Is.EqualTo(rateOrCachPerShare), "Cash Per Share");
                Assert.That(preview.TotalCashValueAsDecimal, Is.EqualTo(expectedTotalCashValue).Within(rateOrCachPerShare), "Total Cash Value");
                Assume.That(preview.TotalCashValueAsDecimal, Is.EqualTo(expectedTotalCashValue).Within(0.01),
                    "The Total Shares field doesn't show fractional shares when previewing a stock-settled DEU");
            }
            else
                Assert.That(preview.RateAsDecimal, Is.EqualTo(rateOrCachPerShare), "Rate");

            Assert.That(preview.Grid.Count, Is.GreaterThan(0));
            for (int i = 0; i < preview.Grid.Count; i++)
            {
                var row = preview.Grid.GetRow(i);

                var sharedHeld = decimal.Parse(row[NewDividendPreview.Column.SharesUnitsHeld]);
                decimal expectedCashValue;
                if (calc == CalculationMethod.CashPerShare)
                    expectedCashValue = Math.Round(sharedHeld * rateOrCachPerShare, 2, MidpointRounding.AwayFromZero);
                else
                    expectedCashValue = Math.Round(sharedHeld * rateOrCachPerShare * fmv / 100m, 2, MidpointRounding.AwayFromZero);
                var cashValue = decimal.Parse(row[NewDividendPreview.Column.CashValue]);

                Assert.That(cashValue, Is.EqualTo(expectedCashValue).Within(calc == CalculationMethod.CashPerShare ? rateOrCachPerShare : rateOrCachPerShare * fmv / 100m), "Cash Value");
                Assume.That(cashValue, Is.EqualTo(expectedCashValue).Within(0.01),
                    "The Shares/Units Held field doesn't show fractional shares");

                if (payment == DividendEquivalentType.Stock)
                {
                    var calculationPrice = decimal.Parse(row[NewDividendPreview.Column.CalculationPrice]);
                    var expectedSharedPaid = DiabloHelper.ApplyRounding(cashValue / calculationPrice, rounding);
                    var sharedPaid = decimal.Parse(row[NewDividendPreview.Column.SharesPaid]);
                    Assert.That(sharedPaid, Is.EqualTo(expectedSharedPaid), "Shares Paid");
                }
            }
        }

        /*
        [Theory]
        [TestCase(30487, "RSU")]
        public void DividendPreviewCalculations(int TC, string award)
        {
            var date = "12/01/2016";

            var page = NewDividend.Reload();
            page.EnterIdentifier(date).EnterRecordDate(date).EnterPaymentIssueDate(date);
            page.TypeDeu.Select();
            page.EnterDeclarationDate(date);
            page.SelectDeuGrantType(award);
            page.PaymentMethodStock.Select();

        }
        */

        [Test]
        [Priority(1)]
        public void DividendEquivalentCreationRounding_TC32857()
        {
            var identifier = GetNextName();
            var date = new DateTime(2018, 4, 1);
            var amount = 0.235978m;
            var fmv = 20.09m;

            NewDividend.Load();
            var preview = NewDividend.CreateStockDeu(identifier, date, date, amount, fmv);
            Assert.That(preview.CashPerShare, Is.EqualTo(amount.ToString()));
            Assert.That(preview.Grid.GetColumn("Calculation Price"), Is.All.EqualTo(fmv.ToString()));
        }

        [Test]
        [Priority(1)]
        public void ColumnsInDEUPreview_TC28154()
        {
            var awardType = AwardType.RSU;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = 180;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(award.VestingStartDate.AddMonths(1));
            NewDividend.EnterPaymentIssueDate(award.VestingStartDate.AddMonths(1));
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(0.5m);
            NewDividend.EnterFmvForExerciseDate(5);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Open the preview page and check the grid hreaders
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            var headers = dividendPreviewPage.Grid.Headers;
            Assert.That(headers, Does.Contain(NewDividendPreview.Column.Name));
            Assert.That(headers, Does.Contain(NewDividendPreview.Column.ParticipantId));
            Assert.That(headers, Does.Contain(NewDividendPreview.Column.GrantType));
            Assert.That(headers, Does.Contain(NewDividendPreview.Column.GrantNumber));
            Assert.That(headers, Does.Contain(NewDividendPreview.Column.SharesUnitsHeld));
            Assert.That(headers, Does.Contain(NewDividendPreview.Column.CashValue));
            Assert.That(headers, Does.Contain(NewDividendPreview.Column.DivDeShares));
            //Assert.That(headers, Does.Contain(NewDividendPreview.Column.VestedDEShares));
            //Assert.That(headers, Does.Contain(NewDividendPreview.Column.UnvestedDEShares));
            //Assert.That(headers, Does.Contain(NewDividendPreview.Column.CancelledDEShares));
        }

        [Test]
        [Priority(1)]
        public void CashValueInDEUPreview_TC28326()
        {
            var awardType = AwardType.RSU;
            var amountPerUnit = 0.25m;
            var fmv = 25;
            var sharesGranted = 200;
            var expectedCashValue = sharesGranted * amountPerUnit;
            var expectedDeShares = expectedCashValue / fmv;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(award.VestingStartDate.AddMonths(1));
            NewDividend.EnterPaymentIssueDate(award.VestingStartDate.AddMonths(1));
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(amountPerUnit);
            NewDividend.EnterFmvForExerciseDate(fmv);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Open the preview page and verify the cash value
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(award.SharesGranted));
            Assert.That(dividendPreviewPage.TotalCashValueAsDecimal, Is.EqualTo(expectedCashValue));
            Assert.That(dividendPreviewPage.TotalDivDeSharesOrUnitsAsDecimal, Is.EqualTo(expectedDeShares));
        }

        [Test]
        [Priority(1)]
        public void OpeningDividendEquivalentVestingScheduleModal_TC27539()
        {
            var awardType = AwardType.RSU;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            var deu = new DEU
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent,
                FmvForRecordDate = 25,
                PaymentAmountPerUnit = 0.25m,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                PaymentMethod = DividendEquivalentType.Stock,
                StockOptionPlanId = plan.Id,
                GrantType = AwardType.ALL,
            };
            deu.Transactions = ApiClient.GetDividendEquivalentPreview(deu);
            TestTemporaryEntities.CreateDividendEquivalent(deu);

            // Open transactions tab in the award detail
            new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var awardTransactionsPage = GrantDetailsTabBar.OpenTransactions();
            Assert.That(awardTransactionsPage.DividendEquivalentsGrid.Count, Is.EqualTo(1));

            // Click on a row in the dividend equivalent grid and wait for the dialog to appear
            awardTransactionsPage.DividendEquivalentsGrid.ClickRow(0);
            var modal = new DividendEquivalentVestingScheduleModal(Driver).Load();

            // Check values in the dialog
            Assert.That(modal.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(modal.RecordDate, Is.EqualTo(deu.RecordDate));
            Assert.That(modal.Deus, Is.EqualTo(deu.Transactions.Single().SharesPaid));
            Assert.That(modal.Segments, Has.Exactly(4).Items);
        }

        [Test]
        [Priority(2)]
        public void DividendEquivalentsGridInAwardProfile_TC22233()
        {
            var awardType = AwardType.RSU;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            var deu = new DEU
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent,
                FmvForRecordDate = 7,
                PaymentAmountPerUnit = 0.25m,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                PaymentMethod = DividendEquivalentType.Stock,
                StockOptionPlanId = plan.Id,
                GrantType = AwardType.ALL,
            };
            deu.Transactions = ApiClient.GetDividendEquivalentPreview(deu);
            Assert.That(deu.Transactions, Has.Exactly(1).Items);
            Assert.That(deu.Transactions.Single().SharesPaid, Is.GreaterThan(0));
            TestTemporaryEntities.CreateDividendEquivalent(deu);

            // Open transactions tab in the award detail
            new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var awardTransactionsPage = GrantDetailsTabBar.OpenTransactions();
            Assert.That(awardTransactionsPage.DividendEquivalentsGrid.Count, Is.EqualTo(1));

            // Verify the values in the grid
            var row = awardTransactionsPage.DividendEquivalentsGridRows.Single();
            Assert.That(row.PaymentDate, Is.EqualTo(deu.PaymentDate));
            Assert.That(row.Fmv, Is.EqualTo(deu.FmvForRecordDate));
            Assert.That(row.SharesAwarded, Is.EqualTo(deu.Transactions.Single().SharesPaid));
        }

        [Test]
        [Priority(1)]
        public void EditingDividendEquivalentVestingSchedule_TC27416()
        {
            var awardType = AwardType.RSU;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = 350;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            var deu = new DEU
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent,
                FmvForRecordDate = 25,
                PaymentAmountPerUnit = 0.25m,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                PaymentMethod = DividendEquivalentType.Stock,
                StockOptionPlanId = plan.Id,
                GrantType = AwardType.ALL,
            };
            deu.Transactions = ApiClient.GetDividendEquivalentPreview(deu);
            TestTemporaryEntities.CreateDividendEquivalent(deu);

            // Open transactions tab in the award detail
            new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var awardTransactionsPage = GrantDetailsTabBar.OpenTransactions();
            Assert.That(awardTransactionsPage.DividendEquivalentsGrid.Count, Is.EqualTo(1));

            // Click on a row in the dividend equivalent grid and wait for the dialog to appear
            awardTransactionsPage.DividendEquivalentsGrid.ClickRow(0);
            var modal = new DividendEquivalentVestingScheduleModal(Driver).Load();

            // Change the Shares values
            Assert.That(modal.Segments, Has.Exactly(4).Items);
            var newDeuShares = new[] { modal.Segments.Sum(s => s.SharesAsDecimal), 0, 0, 0 };
            for (int segmentIndex = 0; segmentIndex < modal.Segments.Count; ++segmentIndex)
                modal.Segments[segmentIndex].EnterShares(newDeuShares[segmentIndex]);

            // Save, reload the page, and reopen the dialog
            Assert.That(modal.Save, Throws.Nothing, "Bug 33595:UX - Unable to modify Dividend Equivalent Vesting Schedule");
            GrantDetailsActions.Save();
            awardTransactionsPage.Reload();
            awardTransactionsPage.DividendEquivalentsGrid.ClickRow(0);
            modal = new DividendEquivalentVestingScheduleModal(Driver).Load();

            // Check that the Shares column contains new values
            var deuShares = modal.Segments.Select(s => s.SharesAsDecimal).ToList();
            Assert.That(deuShares, Is.EqualTo(newDeuShares));
        }

        [Test]
        public void DontAllowToSaveDividendEquivalentVestingSegmentsNotAddingUpToTotal()
        {
            var awardType = AwardType.RSU;

            // Create a plan with DEUs enabled
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateRSU(FixtureEntityBin.EquityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = 2000;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            var deu = DividendFactory.CreateDeu(award, GetNextName(), DividendEquivalentType.Stock);
            deu.Transactions = ApiClient.GetDividendEquivalentPreview(deu);
            TestTemporaryEntities.CreateDividendEquivalent(deu);

            // Open transactions tab in the award detail
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();

            // Click on a row in the dividend equivalent grid and wait for the dialog to appear
            var modal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);

            // Change the Shares values so that their sum exceeds the total, and try to save
            modal.Segments[1].EnterShares(modal.Segments[1].SharesAsDecimal + 1);
            modal.SaveExpectingError().Close();

            // Change the Shares values so that their sum is below of the total, and try to save
            modal.Segments[2].EnterShares(modal.Segments[2].SharesAsDecimal - 4);
            modal.SaveExpectingError().Close();

            // Change the Shares values so that their sum matches the total
            modal.Segments[3].EnterShares(modal.Segments[3].SharesAsDecimal + 3);
            var newDeuShares = modal.Segments.Select(s => s.SharesAsDecimal).ToList();

            // Save, reopen the dialog, and check that the Shares column contains the new values
            modal.Save();
            awardTransactionsPage.DividendEquivalentsGrid.ClickRow(0);
            modal = new DividendEquivalentVestingScheduleModal(Driver).Load();
            var deuShares = modal.Segments.Select(s => s.SharesAsDecimal).ToList();
            Assert.That(deuShares, Is.EqualTo(newDeuShares));
        }

        [Test]
        [Priority(1)]
        public void StockDeuWarning_TC33420()
        {
            var awardType = AwardType.PSU;
            string deIdentifier = GetNextName();

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Start creating a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(deIdentifier);
            NewDividend.EnterRecordDate(award.VestingStartDate.AddMonths(1));
            NewDividend.EnterPaymentIssueDate(award.VestingStartDate.AddMonths(1));
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Select Stock payment method and check that a warning appears
            NewDividend.SelectDeuStockPaymentMethod();
            var modal = new ConfirmDialog(Driver).Load();
            Assert.That(modal.ModalTitle, Is.EqualTo("Warning"));
            modal.CtrlOk();

            // Select PSU award type and check that a warning appears
            NewDividend.SelectDeuGrantType(awardType);
            modal = new ConfirmDialog(Driver).Load();
            Assert.That(modal.ModalTitle, Is.EqualTo("Warning"));
            modal.CtrlOk();

            // Select Cash payment method and check that a warning does not appear
            NewDividend.SelectDeuCashPaymentMethod();
            modal = new ConfirmDialog(Driver, 10);
            Assert.That(modal.Load, Throws.TypeOf<LoadableComponentException>().And.InnerException.TypeOf<WebDriverTimeoutException>());

            // Finish creating the DEU
            NewDividend.EnterCashPaymentAmountPerUnit(35);
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            var summaryPage = dividendPreviewPage.ProcessAll();

            // Find the created DEU in the list on the summary page
            summaryPage.Grid.FilterReset(Column.DivDeIdentifier, deIdentifier);
            Assert.That(summaryPage.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(1)]
        public void DontAllowToCreateDividendForCancelledAward_TC32378()
        {
            var awardType = AwardType.RSA;
            var awardDate = DateTime.Today.AddYears(-3).AddMonths(-6);
            var cancellationDate = DateTime.Today.AddDays(-10);
            var dividendDateBeforeCancellation = DateTime.Today.AddDays(-15);
            var dividendDateAfterCancellation = DateTime.Today.AddDays(-5);
            var sharesPerTranche = 35;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award with 3 out of 4 tranches vested
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerTranche * 4;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Cancel the remaining tranche
            new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Reload();
            var grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            var newCancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            newCancellationPage.EnterCancellationDate(cancellationDate);
            newCancellationPage.EnterEffectiveDate(cancellationDate);
            Assert.That(newCancellationPage.Items.Select(x => x.Unvested), Is.EqualTo(new[] { 0, 0, 0, sharesPerTranche }));
            newCancellationPage.EnterCancellationPercentage(100);
            newCancellationPage.ApplyPercentage();
            Assert.That(newCancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(new[] { 0, 0, 0, sharesPerTranche }));
            newCancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(grantCancellationsPage.CancelledAsDecimal, Is.EqualTo(sharesPerTranche));
            Assert.That(grantCancellationsPage.OutstandingSharesAsDecimal, Is.EqualTo(0));

            // Start creating a DEU for a date after cancellation
            NewDividend.Load();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(dividendDateAfterCancellation);
            NewDividend.EnterPaymentIssueDate(dividendDateAfterCancellation);
            NewDividend.TypeDividend.Select();
            NewDividend.EnterDeclarationDate(dividendDateAfterCancellation);
            NewDividend.AppliesToGrant.Select();
            NewDividend.SelectGrantType(awardType);
            NewDividend.SelectPlan(TestData.PlanName.OptionPlan);
            NewDividend.PaymentMethodCash.Select();
            NewDividend.SelectCalculationMethod(CalculationMethod.CashPerShare);
            NewDividend.EnterCashAmount(0.25m);

            // Open preview and check that the cancelled award does not appear
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            dividendPreviewPage.Grid.FilterReset(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(dividendPreviewPage.Grid.IsEmpty());

            // Start creating a DEU for a date before cancellation
            NewDividend.Load();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(dividendDateBeforeCancellation);
            NewDividend.EnterPaymentIssueDate(dividendDateBeforeCancellation);
            NewDividend.TypeDividend.Select();
            NewDividend.EnterDeclarationDate(dividendDateBeforeCancellation);
            NewDividend.AppliesToGrant.Select();
            NewDividend.SelectGrantType(awardType);
            NewDividend.SelectPlan(TestData.PlanName.OptionPlan);
            NewDividend.PaymentMethodCash.Select();
            NewDividend.SelectCalculationMethod(CalculationMethod.CashPerShare);
            NewDividend.EnterCashAmount(0.25m);

            // Open preview and check that the (not yet cancelled) award appears in the list
            dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            dividendPreviewPage.Grid.FilterReset(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(1)]
        public void DontAllowToCreateDeuForForfeitedAward_TC32858()
        {
            var awardType = AwardType.RSU;
            var awardDate = DateTime.Today.AddYears(-1).AddMonths(-6);
            var terminationDate = DateTime.Today.AddDays(-10);
            var deuDate = DateTime.Today.AddDays(-5);
            var terminationType = TerminationType.Voluntary;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.SetTerminationConfiguration(awardType, terminationType, TerminationAction.Forfeit);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            // Create an award with 1 out of 4 tranches vested
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant (the current termination action is "Forfeit")
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Voluntary);

            // Start creating a DEU for a date after termination
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(deuDate);
            NewDividend.EnterPaymentIssueDate(deuDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(0.25m);
            NewDividend.EnterFmvForExerciseDate(20);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Open preview and check that the award does not appear (since it's forfeited)
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            dividendPreviewPage.Grid.FilterReset(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(dividendPreviewPage.Grid.IsEmpty());

            // Un-terminate the participant
            var statusHistoryDialog = participantDetailsPage.Load().OpenStatusHistory();
            statusHistoryDialog.Items.Last().Delete();
            statusHistoryDialog.Save();

            // Open award profile and change the termination action to "Continue To Vest"
            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            awardProfilePage.SelectTerminationAction(terminationType.ToTermReason(), TerminationAction.ContinueVest);
            awardProfilePage.Actions.Save();

            // Terminate the participant again
            participantDetailsPage.Load().Terminate(terminationDate, terminationType.ToTermReason());

            // Start creating a DEU for a date after termination
            NewDividend.Load();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(deuDate);
            NewDividend.EnterPaymentIssueDate(deuDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(0.25m);
            NewDividend.EnterFmvForExerciseDate(20);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Open preview and check that the award appears (since it continues to vest)
            dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            dividendPreviewPage.Grid.FilterReset(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(1)]
        public void DeuPaymentMethodSelection_TC31106()
        {
            var awardType = AwardType.RSU;
            var awardDate = DateTime.Today.AddYears(-1).AddMonths(-6);
            var terminationDate = DateTime.Today.AddDays(-10);
            var deuDate = DateTime.Today.AddDays(-5);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.Stock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open award detail and set Dividend Equivalent to Stock
            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Reload();
            awardProfilePage.SelectDeuType(DividendEquivalentType.Stock);

            // Start creating a DEU paid in cash
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(deuDate);
            NewDividend.EnterPaymentIssueDate(deuDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuCashPaymentMethod();
            NewDividend.EnterCashPaymentAmountPerUnit(0.25m);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Open preview and check that the award does not appear
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            dividendPreviewPage.Grid.FilterReset(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(dividendPreviewPage.Grid.IsEmpty());

            // Start creating a DEU paid in stock
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(deuDate);
            NewDividend.EnterPaymentIssueDate(deuDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(0.25m);
            NewDividend.EnterFmvForExerciseDate(20);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Open preview and check that the award appears in the list
            dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            dividendPreviewPage.Grid.FilterReset(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
        }

        [ExcludeBrowser(Browser.Firefox)]
        [Test]
        [Priority(1)]
        public void ExportInDividendPreview_TC31846()
        {
            var awardDate = DateTime.Today.AddYears(-1).AddMonths(-6);
            var terminationDate = DateTime.Today.AddDays(-10);
            var deuDate = DateTime.Today.AddDays(-5);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            foreach (DividendEquivalentConfiguration deConfiguration in plan.DividendEquivalentConfigurations)
                deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create two awards
            var award1 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddYears(-1).AddMonths(-6));
            award1.AwardNumber = GetNextName();
            award1.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);
            var award2 = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award2.AwardNumber = GetNextName();
            award2.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            // Start creating a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(deuDate);
            NewDividend.EnterPaymentIssueDate(deuDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(0.25m);
            NewDividend.EnterFmvForExerciseDate(20);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Open preview and check that the two awards appear in the list
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            var awardNumbers = dividendPreviewPage.Grid.GetColumn(NewDividendPreview.Column.GrantNumber);
            Assert.That(awardNumbers, Has.Exactly(2).Items);
            Assert.That(awardNumbers, Does.Contain(award1.AwardNumber));
            Assert.That(awardNumbers, Does.Contain(award2.AwardNumber));

            // Export data and verify values in the CSV file
            dividendPreviewPage.Grid.SelectAll();
            var exportedData = NewDividendPreviewActions.ExportSelected();
            Assert.That(exportedData.Rows, Has.Exactly(2).Items);
            var row1 = exportedData.Select($"[Grant Number] = '{award1.AwardNumber}'").Single();
            var row2 = exportedData.Select($"[Grant Number] = '{award2.AwardNumber}'").Single();
            Assert.Multiple(() =>
            {
                Assert.That(row1["Name"], Is.EqualTo(equityHolder.DisplayName.Trim()));
                Assert.That(row1["Participant ID"], Is.EqualTo(equityHolder.EquityHolderCode));
                Assert.That(row1["Stock Incentive Plan"], Is.EqualTo(plan.PlanName));
                Assert.That(row1["Grant Type"], Is.EqualTo(award1.AwardType.GetDescription()));
                Assert.That(DiabloHelper.ParseDate((string)row1["Grant Date"]), Is.EqualTo(award1.GrantDate));
                Assert.That(row2["Name"], Is.EqualTo(equityHolder.DisplayName.Trim()));
                Assert.That(row2["Participant ID"], Is.EqualTo(equityHolder.EquityHolderCode));
                Assert.That(row2["Stock Incentive Plan"], Is.EqualTo(plan.PlanName));
                Assert.That(row2["Grant Type"], Is.EqualTo(award2.AwardType.GetDescription()));
                Assert.That(DiabloHelper.ParseDate((string)row2["Grant Date"]), Is.EqualTo(award2.GrantDate));
            });
        }

        [Test]
        [Priority(1)]
        public void NavigatingFromDividendToAward_TC22232()
        {
            var awardType = AwardType.PSSM;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreatePSSM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a dividend
            var dividend = new Dividend
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                DeclarationDate = award.VestingStartDate.AddMonths(1),
                AppliesTo = DividendAppliesTo.Grant,
                StockOptionPlanId = plan.Id,
                PlanName = plan.PlanName,
                RestrictedStockTypeCode = awardType.StripPerformanceAwardType(),
                PaymentMethod = DividendEquivalentType.Cash,
                CalculationMethod = CalculationMethod.CashPerShare,
                PaymentAmountPerUnit = 1.25m,
            };
            dividend.Transactions = ApiClient.GetDividendPreview(dividend);
            TestTemporaryEntities.CreateDividend(dividend);

            // Find the dividend on the Summary page
            DividendsAndDeusSummary.Reload();
            DividendsAndDeusSummary.Grid.FilterReset();
            DividendsAndDeusSummary.Grid.FilterBy(DividendsAndDeusSummary.Column.DivDeIdentifier, dividend.Identifier);
            Assert.That(DividendsAndDeusSummary.Grid.Count, Is.EqualTo(1));

            // Open the dividend detail page
            var dividendPage = DividendsAndDeusSummary.OpenFirst();
            Assert.That(dividendPage.Grid.Count, Is.EqualTo(1));

            // Click on the award in the list and check that the award profile page opens in a new tab
            var newHandle = new PopupWindowFinder(Driver, TimeSpan.FromSeconds(10)).Invoke(() => dividendPage.Grid.ClickRow(0));
            Driver.SwitchTo().Window(newHandle);
            var awardProfilePage = new GrantDetailsProfile(Driver).Load();
            Assert.That(awardProfilePage.GrantNumber, Is.EqualTo(award.AwardNumber));
        }

        [Test]
        [Priority(1)]
        public void CashDEUWhenSetToVestedOnly_TC34391()
        {
            var awardDate = DateTime.Today.AddYears(-1).AddMonths(-1);
            var recordDate = DateTime.Today.AddMonths(1);
            var paymentDate = recordDate.AddDays(15);
            var sharesGranted = 1000;
            var expectedUnitsHeld = "250";

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.DividendEquivalentConfigurations.Single(x => x.AwardType == AwardType.RSU).DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(ProcessRsEventsPage.RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.EnterVestStartDate("");
            ProcessRsEventsPage.EnterVestEndDate("");
            ProcessRsEventsPage.ViewRecords();
            ProcessRsEventsPage.Grid.SelectRow(0);
            ProcessRsEventsPage.Actions.ProcessSelectedAndConfirm();

            NewDividend.Load();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(recordDate);
            NewDividend.EnterPaymentIssueDate(paymentDate);
            NewDividend.TypeDeu.Select();
            NewDividend.CalculateCashDesOnVestedOnly.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            Assert.That(NewDividend.CalculateCashDesOnVestedOnly.Selected, Is.False);
            NewDividend.SelectDeuCashPaymentMethod();
            NewDividend.EnterCashPaymentAmountPerUnit(10);
            NewDividend.CalculateCashDesOnVestedOnly.Select();
            var preview = NewDividendActions.PreviewDividendDeuCreation();
            preview.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            var row = preview.Grid.GetRow(0);
            Assert.That(row[NewDividendPreview.Column.SharesUnitsHeld], Is.EqualTo(expectedUnitsHeld));
        }

        [Test]
        [Priority(2)]
        public void DeuPreview_TC29287()
        {
            var awardType = AwardType.RSU;
            var awardDate = DateTime.Today.AddYears(-1).AddMonths(-6);
            var deuDate = DateTime.Today.AddDays(-5);
            var sharesGranted = 132;
            var expectedUnvestedShares = sharesGranted * 3 / 4; // 1 of 4 tranches will be vested on the payment date

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Start creating a DEU paid in cash
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(deuDate);
            NewDividend.EnterPaymentIssueDate(deuDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuCashPaymentMethod();
            NewDividend.EnterCashPaymentAmountPerUnit(0.25m);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Open preview and check the fields
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.TotalDivDeToBeProcessedAsInteger, Is.EqualTo(1));
            Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(expectedUnvestedShares));
        }

        [Test]
        [Priority(1)]
        public void DeuIdentifierCharacterLimit_TC34392()
        {
            const int characterLimit = 25;

            var awardDate = DateTime.Today.AddDays(-14);
            var overlyLongDividendName = GetNextName();
            overlyLongDividendName += new string('a', characterLimit + 1 - overlyLongDividendName.Length);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            foreach (var deConfiguration in plan.DividendEquivalentConfigurations)
                deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateRSU(TestData.EquityHolderId.Aveers, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDividend.Reload();
            NewDividend.EnterIdentifier(overlyLongDividendName);
            var truncatedDividendName = NewDividend.Identifier;
            Assert.That(truncatedDividendName, Is.EqualTo(overlyLongDividendName.Substring(0, characterLimit)));

            NewDividend.EnterRecordDate(DateTime.Today);
            NewDividend.EnterPaymentIssueDate(DateTime.Today);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuCashPaymentMethod();
            NewDividend.EnterCashPaymentAmountPerUnit(0.35m);
            NewDividend.SelectDeuPlan(plan.PlanName);
            var dividendPreviewPage = NewDividend.Actions.PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
            dividendPreviewPage.ProcessAll();

            TestTemporaryEntities.QueueDividendEquivalentDeletion(truncatedDividendName);

            DividendsAndDeusSummary.Grid.FilterReset();
            DividendsAndDeusSummary.Grid.FilterBy(DividendsAndDeusSummary.Column.DivDeIdentifier, truncatedDividendName);
            Assert.That(DividendsAndDeusSummary.Grid.Count, Is.EqualTo(1));
        }

        [TestCase(36584, false)]
        [TestCase(36585, true)]
        [Priority(2)]
        public void NoDuplicateDividendsAreCreated(int tc, bool isCash)
        {
            var date = new DateTime(2018, 10, 1);
            var dividendIdentifier = GetNextName();

            var award = AwardFactory.CreateRSA(TestData.EquityHolderId.Aveers, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, date.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDividend.Reload();
            NewDividend.EnterIdentifier(dividendIdentifier);
            NewDividend.EnterRecordDate(date);
            NewDividend.EnterPaymentIssueDate(date);
            NewDividend.TypeDividend.Select();
            NewDividend.EnterDeclarationDate(date);
            NewDividend.AppliesToGrant.Select();
            if (isCash)
            {
                NewDividend.PaymentMethodCash.Select();
                NewDividend.SelectCalculationMethod(CalculationMethod.CashPerShare);
                NewDividend.EnterCashAmount(0.25m);
            }
            else
            {
                NewDividend.PaymentMethodStock.Select();
                NewDividend.EnterTaxableCompFMV(10);
                NewDividend.SelectRounding(RoundingRule.Standard54);
                NewDividend.SelectCalculationMethod(CalculationMethod.CashPerShare);
                NewDividend.EnterCashAmount(0.25m);
                NewDividend.CalculationPriceUnderlyingSharesPurchasePrice.Select();
            }

            var dividendPreviewPage = NewDividend.Actions.PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.Grid.Count, Is.Positive);

            var planNameAndAwardNumberList = dividendPreviewPage.Grid.GetData().AsEnumerable().Select(r => new Tuple<string, string>(r.StringField(NewDividendPreview.Column.StockIncentivePlan), r.StringField(NewDividendPreview.Column.GrantNumber)));
            var hasDuplicates = planNameAndAwardNumberList.Count() != new HashSet<Tuple<string, string>>(planNameAndAwardNumberList).Count();
            Assert.That(hasDuplicates, Is.False, "The award list has duplicate rows");

            dividendPreviewPage.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));

            dividendPreviewPage.Grid.SelectAllWhere(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            dividendPreviewPage.Actions.ProcessSelected();

            TestTemporaryEntities.QueueDividendDeletion(dividendIdentifier);

            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterReset();
            DividendsAndDeusSummary.Grid.FilterBy(Column.DivDeIdentifier, dividendIdentifier);
            Assert.That(DividendsAndDeusSummary.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(2)]
        public void CreatingDividend_TC37594()
        {
            var dividendName = GetNextName();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Reload();
            var dividendPreviewPage = NewDividend.CreateCashDividend(dividendName, DateTime.Today, DateTime.Today, DateTime.Today, TestData.SecurityName.OptionShares, 2.5m, 33);
            dividendPreviewPage.ProcessParticipant(equityHolder.LastName);

            // Find the created DEU on the Summary page
            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterReset();
            DividendsAndDeusSummary.Grid.FilterBy(Column.DivDeIdentifier, dividendName);
            Assert.That(DividendsAndDeusSummary.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        public void StockDeuVestWithRelease()
        {
            var numSharesGranted = 1000m;
            var sharesPerTranche = numSharesGranted / 4;
            var deuAmount = 11;
            var deuFmv = 250;
            var deuSharesPerTranche = sharesPerTranche * deuAmount / deuFmv;
            var awardDate = DateTime.Today.AddMonths(-15);
            var deuDate = awardDate.AddMonths(1);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == AwardType.RSU);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(deuDate);
            NewDividend.EnterPaymentIssueDate(deuDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuPlan(plan.PlanName);
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(deuAmount);
            NewDividend.EnterFmvForExerciseDate(deuFmv);
            var dividendPreviewPage = NewDividend.Actions.PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
            dividendPreviewPage.ProcessAll();

            ProcessRsEventsPage.Load().Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.VestWithRelease);

            var transactionsPage = new GrantDetailsTransactions(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.AwardSharesTaxed), Is.EqualTo(
                new[] { sharesPerTranche, sharesPerTranche, sharesPerTranche, sharesPerTranche }));
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.DeSharesTaxed), Is.EqualTo(
                new[] { deuSharesPerTranche, deuSharesPerTranche, deuSharesPerTranche, deuSharesPerTranche }));
            Assert.That(transactionsPage.DividendEquivalentsGrid.GetColumnOfDecimals(GrantDetailsTransactions.DividendEquivalentsGridColumn.SharesAwarded), Is.EqualTo(
                new[] { deuSharesPerTranche * 4 }));

            var profilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(profilePage.VestedReleasedAsDecimal, Is.EqualTo(sharesPerTranche + deuSharesPerTranche));
            Assert.That(profilePage.CancelledSharesAsDecimal, Is.Zero);
            Assert.That(profilePage.OutstandingSharesAsDecimal, Is.EqualTo((sharesPerTranche + deuSharesPerTranche) * 3));
            Assume.That(profilePage.VestedBalanceAsDecimal, Is.EqualTo((sharesPerTranche + deuSharesPerTranche) * 4),
                "DE shares are double-counted in Vested Shares calculation");
        }

        [Priority(2)]
        [TestCase(AwardType.RSU, DividendEquivalentType.Cash)]
        [TestCase(AwardType.RSU, DividendEquivalentType.Stock)]
        [TestCase(AwardType.RSA, DividendEquivalentType.Cash)]
        public void CreateDividendAfterWithholdToCover_TC44719(AwardType awardType, DividendEquivalentType dividendEquivalentType)
        {
            var sharesGranted = 400;
            var awardDate = DateTime.Today.AddMonths(-18);
            var dividendName = GetNextName();

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId, securityName: GetNextName());
            security.AddMarketPrices(awardDate.AddMonths(13), 60, 20);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a tax item            
            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Maine, GetNextName());
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.AddRate(DateTime.Today.AddYears(-10), 10);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            // Create a participant the tax item applies to
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(BusinessLogic.Enums.AddressType.Residential, taxItem.Country, taxItem.StateOrProvince);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var firstTrancheDate = award.VestingSchedules.Single().VestingSegments[0].VestDate;

            // Set tax election for Vest with Release to Withhold to Cover
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process Vest with Release
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, firstTrancheDate);
            var transaction = ApiClient.GetRestrictedAwardEventsByAwardId(award.Id).Single();
            Assert.That(transaction.SharesWithheldForTaxes, Is.Positive);
            var expectedSharesOwned =
                awardType == AwardType.RSU ?
                sharesGranted / 4 - transaction.SharesWithheldForTaxes :
                sharesGranted - transaction.SharesWithheldForTaxes;

            // Create a dividend
            NewDividend.Reload();
            NewDividend.EnterIdentifier(dividendName);
            NewDividend.EnterRecordDate(firstTrancheDate.AddMonths(1));
            NewDividend.EnterPaymentIssueDate(firstTrancheDate.AddMonths(1));
            NewDividend.TypeDividend.Select();
            NewDividend.EnterDeclarationDate(firstTrancheDate.AddMonths(1));
            NewDividend.AppliesToSecurity.Select();
            NewDividend.SelectSecurity(security.SecurityName);
            NewDividend.SelectPaymentMethod(dividendEquivalentType);
            if (dividendEquivalentType == DividendEquivalentType.Stock)
            {
                NewDividend.EnterTaxableCompFMV(20);
                NewDividend.SelectRounding(RoundingRule.Standard54);
                NewDividend.CalculationPriceUnderlyingSharesPurchasePrice.Select();
            }
            NewDividend.SelectCalculationMethod(CalculationMethod.CashPerShare);
            NewDividend.EnterCashAmount(0.25m);
            var dividendPreviewPage = NewDividend.Actions.PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1), "Grid.Count");
            Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(expectedSharesOwned), "Total Shares/Units Held");
            Assert.That(dividendPreviewPage.Grid.GetColumnOfDecimals(NewDividendPreview.Column.SharesUnitsHeld).Single(), Is.EqualTo(expectedSharesOwned), "Shares/Units Held");
            dividendPreviewPage.ProcessAll();

            // Check the number of shares held in the dividend list
            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterReset(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            Assert.That(DividendsAndDeusSummary.Grid.GetColumnOfDecimals(DividendsAndDeusSummary.Column.UnderlyingSharesHeld).Single(), Is.EqualTo(expectedSharesOwned), DividendsAndDeusSummary.Column.UnderlyingSharesHeld);
        }

        // See the Bug 36092: Shares held from option exercises are doubled, and therefore the dividend payout is doubled.
        [TestCase(DividendEquivalentType.Cash)]
        [TestCase(DividendEquivalentType.Stock)]
        public void CreateSecurityDividendAfterExercise(DividendEquivalentType dividendEquivalentType)
        {
            var sharesGranted = 400;
            var sharesToExercise = 82;
            var awardDate = DateTime.Today.AddMonths(-18);
            var dividendName = GetNextName();

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId, securityName: GetNextName());
            security.AddMarketPrices(awardDate.AddMonths(13), 60, 20);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var firstTrancheDate = award.VestingSchedules.Single().VestingSegments[0].VestDate;
            var dividendDate = firstTrancheDate.AddMonths(1);

            // Process an exercise
            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.SharesToExercise = sharesToExercise;
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            exerciseSubmission.ExerciseDate = firstTrancheDate;
            ApiClient.SubmitNewExercise(exerciseSubmission);

            // Create a dividend
            NewDividend.Reload();
            NewDividendPreview dividendPreviewPage;
            if (dividendEquivalentType == DividendEquivalentType.Stock)
                dividendPreviewPage = NewDividend.CreateStockDividend(dividendName, dividendDate, dividendDate, dividendDate, security.SecurityName, 0.5m, 30, 30);
            else
                dividendPreviewPage = NewDividend.CreateCashDividend(dividendName, dividendDate, dividendDate, dividendDate, security.SecurityName, 0.5m, 30);
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1), "Grid.Count");
            Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesToExercise), "Total Shares/Units Held");
            Assert.That(dividendPreviewPage.Grid.GetColumnOfDecimals(NewDividendPreview.Column.SharesUnitsHeld).Single(), Is.EqualTo(sharesToExercise), "Shares/Units Held");
            dividendPreviewPage.ProcessAll();

            // Check the number of shares held in the dividend list
            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterReset(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            Assert.That(DividendsAndDeusSummary.Grid.GetColumnOfDecimals(DividendsAndDeusSummary.Column.UnderlyingSharesHeld).Single(), Is.EqualTo(sharesToExercise), DividendsAndDeusSummary.Column.UnderlyingSharesHeld);
        }

        [TestCase(DividendEquivalentType.Cash)]
        [TestCase(DividendEquivalentType.Stock)]
        public void CreateSecurityDividendAfterManualRepurchaseAndTransfer(DividendEquivalentType dividendEquivalentType)
        {
            var sharesToIssue = StaticRandom.GetInt(500, 1000);
            var sharesToRepurchase = StaticRandom.GetInt(100, sharesToIssue - 200);
            var sharesToTransfer = StaticRandom.GetInt(50, sharesToIssue - sharesToRepurchase - 50);
            var expectedSharesOwned = sharesToIssue - sharesToRepurchase - sharesToTransfer;
            var issueDate = DateTime.Today.AddMonths(-18);
            var dividendDate = DateTime.Today;
            var dividendName = GetNextName();

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId, securityName: GetNextName());
            security.AddMarketPrices(issueDate.AddMonths(1), 60, 20);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an security issuance
            var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, security);
            securityTransaction.IssueDate = issueDate;
            securityTransaction.SharesIssued = sharesToIssue;
            securityTransaction.Id = ApiClient.CreateSecurityTransaction(securityTransaction).CreatedId();

            // Repurchase some shares
            var repurchase = TransactionFactory.CreateRepurchase(securityTransaction.Id, issueDate.AddDays(10), sharesToRepurchase, 25);
            ApiClient.RepurchaseSecurityTransaction(repurchase);

            // Transfer some more shares to another participant
            Dictionary<string, List<string>> filters = new Dictionary<string, List<string>> { { "registeredOwner.equityHolderCode", new List<string> { equityHolder.EquityHolderCode } } };
            var activeSecurityTransactionId = ApiClient.GetSecurityTransactions(filters).Single(x => x.IssueStatus == IssueStatus.Active && x.IssueType == IssueType.StockSale).Id;
            var transfer = TransactionFactory.CreateSecurityTransfer(activeSecurityTransactionId, issueDate.AddDays(20), sharesToTransfer, FixtureEntityBin.EquityHolder.Id);
            ApiClient.TransferSecurityTransaction(activeSecurityTransactionId, new List<SecurityTransfer> { transfer });

            // Create a dividend
            NewDividend.Reload();
            NewDividendPreview dividendPreviewPage;
            if (dividendEquivalentType == DividendEquivalentType.Stock)
                dividendPreviewPage = NewDividend.CreateStockDividend(dividendName, dividendDate, dividendDate, dividendDate, security.SecurityName, 0.5m, 30, 30);
            else
                dividendPreviewPage = NewDividend.CreateCashDividend(dividendName, dividendDate, dividendDate, dividendDate, security.SecurityName, 0.5m, 30);
            Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(expectedSharesOwned + sharesToTransfer), "Total Shares/Units Held");

            // Check the number of shares owned by the first participant
            dividendPreviewPage.Grid.FilterReset(NewDividendPreview.Column.Name, equityHolder.LastName);
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1), "Grid.Count");
            Assert.That(dividendPreviewPage.Grid.GetColumnOfDecimals(NewDividendPreview.Column.SharesUnitsHeld).Single(), Is.EqualTo(expectedSharesOwned), "Shares/Units Held");

            // Check the number of shares owned by the second participant
            dividendPreviewPage.Grid.FilterReset(NewDividendPreview.Column.Name, FixtureEntityBin.EquityHolder.BusinessObject.LastName);
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1), "Grid.Count");
            Assert.That(dividendPreviewPage.Grid.GetColumnOfDecimals(NewDividendPreview.Column.SharesUnitsHeld).Single(), Is.EqualTo(sharesToTransfer), "Shares/Units Held");

            dividendPreviewPage.ProcessAll();

            // Check the number of shares held in the dividend list
            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterReset(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            Assert.That(DividendsAndDeusSummary.Grid.GetColumnOfDecimals(DividendsAndDeusSummary.Column.UnderlyingSharesHeld), Is.EquivalentTo(new[] { expectedSharesOwned + sharesToTransfer }), DividendsAndDeusSummary.Column.UnderlyingSharesHeld);
        }

        // See the Bug 36092: Shares owned by terminated participants were being included in the list when issuing dividends. Only shares owned by active participants are now included.
        // Aug 2, 2019: As discussed on the QA meeting, the release notes are incorrect. Terminated participants should be eligible for dividends.
        [TestCase(DividendEquivalentType.Cash)]
        [TestCase(DividendEquivalentType.Stock)]
        public void CreateDividendForTerminatedParticipant(DividendEquivalentType dividendEquivalentType)
        {
            var issueDate = DateTime.Today.AddMonths(-10);
            var terminationDate = DateTime.Today.AddMonths(-5);
            var dividendDate = DateTime.Today;

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId, securityName: GetNextName());
            security.AddMarketPrices(issueDate.AddMonths(1), 60, 20);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an security issuance
            var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, security);
            securityTransaction.IssueDate = issueDate;
            securityTransaction.Id = ApiClient.CreateSecurityTransaction(securityTransaction).CreatedId();

            // Terminate the participant
            ApiClient.TerminateEquityHolder(equityHolder.Id, terminationDate, TermReason.Involuntary);

            // Create a dividend
            NewDividend.Reload();
            NewDividendPreview dividendPreviewPage;
            if (dividendEquivalentType == DividendEquivalentType.Stock)
                dividendPreviewPage = NewDividend.CreateStockDividend(GetNextName(), dividendDate, dividendDate, dividendDate, security.SecurityName, 0.5m, 30, 30);
            else
                dividendPreviewPage = NewDividend.CreateCashDividend(GetNextName(), dividendDate, dividendDate, dividendDate, security.SecurityName, 0.5m, 30);
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1), "Grid.Count");
            Assert.That(dividendPreviewPage.Grid.GetColumnOfDecimals(NewDividendPreview.Column.SharesUnitsHeld).Single(), Is.EqualTo(securityTransaction.SharesIssued), "Shares/Units Held");

            dividendPreviewPage.ProcessAll();
        }

        [TestCase(DividendEquivalentType.Cash)]
        [TestCase(DividendEquivalentType.Stock)]
        public void DontAllowToCreateDividendAfterAllSharesRepurchased(DividendEquivalentType dividendEquivalentType)
        {
            var issueDate = DateTime.Today.AddMonths(-10);
            var repurchaseDate = DateTime.Today.AddMonths(-5);
            var dividendDate = DateTime.Today;

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId, securityName: GetNextName());
            security.AddMarketPrices(issueDate.AddMonths(1), 60, 20);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an security issuance
            var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, security);
            securityTransaction.IssueDate = issueDate;
            securityTransaction.Id = ApiClient.CreateSecurityTransaction(securityTransaction).CreatedId();

            // Repurchase all shares
            var repurchase = TransactionFactory.CreateRepurchase(securityTransaction.Id, repurchaseDate, securityTransaction.SharesIssued, 25);
            ApiClient.RepurchaseSecurityTransaction(repurchase);

            // Try to create a dividend
            NewDividend.Reload();
            NewDividendPreview dividendPreviewPage;
            if (dividendEquivalentType == DividendEquivalentType.Stock)
                dividendPreviewPage = NewDividend.CreateStockDividend(GetNextName(), dividendDate, dividendDate, dividendDate, security.SecurityName, 0.5m, 30, 30);
            else
                dividendPreviewPage = NewDividend.CreateCashDividend(GetNextName(), dividendDate, dividendDate, dividendDate, security.SecurityName, 0.5m, 30);

            // The participant should not be in the list
            Assert.That(dividendPreviewPage.Grid.Count, Is.Zero, "Grid.Count");
        }
    }
}
