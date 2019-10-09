using EM.BusinessLogic.Securities;
using EM.Entities.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Settings.Accounting.ValuationAssumptions;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Accounting
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class ValuationAssumptionsTests : BaseDiabloTest
    {
        [Test]
        [Priority(4)]
        public void ValuationAssumptionsAddNew_TC18135()
        {
            var expGroup = "--ALL--";
            var date = new DateTime(2016, 1, 1);
            var vestPeriod = "--ALL--";
            var expectedTerm = 7;
            // var daysAfterVest = 0; // TODO why field disabled?

            foreach (var id in ApiClient.GetExpectedLives().Select(el => el.Id))
                ApiClient.DeleteExpectedLife(id);

            var page = ValuationAssumptions.Reload().ExpandAll();
            page.AddNewExpectedTerm(expGroup, date, vestPeriod, expectedTerm, null);

            var n = page.ExpectedTermGrid.SelectAllWhere("Experience Group", expGroup);
            Assert.That(n, Is.EqualTo(1));
        }

        [TestCase("--ALL--", 1, null)]
        [TestCase("--ALL--", null, 3)]
        [TestCase("0.67", 5, null)]
        [Priority(2)]
        public void ValuationAssumptionsExpectedTermColumns_TC28851(string vestingPeriods, decimal? expectedTerm, decimal? daysAfterVest)
        {
            string experienceGroupName = GetNextName();
            DateTime asOfDate = new DateTime(2016, 1, 1);

            TestTemporaryEntities.CreateLookup(LookupCategory.ExperienceGroup, experienceGroupName, experienceGroupName);

            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.AddNewExpectedTerm(experienceGroupName, asOfDate, vestingPeriods, expectedTerm, daysAfterVest);

            var row = ValuationAssumptions.ExpectedTermGrid.GetData().FindRow(ExpectedTermGridColumn.ExperienceGroup, experienceGroupName);
            Assert.That(row.DateField(ExpectedTermGridColumn.EffectiveDate), Is.EqualTo(asOfDate));
            Assert.That(row.StringField(ExpectedTermGridColumn.VestingPeriod), Is.EqualTo(vestingPeriods));
            if (expectedTerm != null)
                Assert.That(row.DecimalField(ExpectedTermGridColumn.ExpectedTerm), Is.EqualTo(expectedTerm));
            else
                Assert.That(row.StringField(ExpectedTermGridColumn.ExpectedTerm), Is.Empty);
            if (daysAfterVest != null)
                Assert.That(row.DecimalField(ExpectedTermGridColumn.DaysAfterVest), Is.EqualTo(daysAfterVest));
            else
                Assert.That(row.StringField(ExpectedTermGridColumn.DaysAfterVest), Is.Empty);
        }

        [Test]
        [Priority(4)]
        public void ValuationAssumptionsDelete_TC18136()
        {
            var expGroup = "--ALL--";
            var date = new DateTime(2016, 1, 1);
            var vestPeriod = "--ALL--";
            var expectedTerm = 7;
            // var daysAfterVest = 0; // TODO why field disabled?

            foreach (var id in ApiClient.GetExpectedLives().Select(el => el.Id))
                ApiClient.DeleteExpectedLife(id);

            var page = ValuationAssumptions.Reload().ExpandAll();
            page.AddNewExpectedTerm(expGroup, date, vestPeriod, expectedTerm, null);

            var n = page.ExpectedTermGrid.SelectAllWhere("Experience Group", expGroup);
            Assert.That(n, Is.EqualTo(1));

            page.DeleteSelectedExpectedTermAndConfirm();
            n = page.ExpectedTermGrid.SelectAllWhere("Experience Group", expGroup);
            Assert.That(n, Is.EqualTo(0));
        }

        [Test]
        [Priority(1)]
        public void AddingMultipleVolatilityRates_TC31105()
        {
            // Create a separate security for this test in order to avoid interference 
            // with volatility rates created by other tests. The three volatility rates 
            // created here must be the only ones connected to the security.
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            FixtureTemporaryEntities.CreatePlan(plan);

            // Create a temporary equity holder in order to find the right row in the report by EquityHolderCode.
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // If the Valuation Assumptions page is already opened, the newly created security 
            // will not be present in the combo box. So the page needs to be reloaded.
            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate("1/1/2017");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("80");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            ValuationAssumptions.EnterVolatilityRateEffectiveDate("2/1/2017");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("85");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            ValuationAssumptions.EnterVolatilityRateEffectiveDate("3/1/2017");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("90");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            var awardCreator = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                GrantDate = "3/1/2017"
            };
            awardCreator.CreateNqso();
            awardCreator.Activate();

            ReportsList.Load();
            var reportLaunchPage = ReportsList.Open("Option Grants - Fair Value - by Award Type");
            reportLaunchPage.SelectPeriod("Exact Dates");
            ReportsLauncher report = ReportLaunchActions.RunStandard();
            var participantColumn = report.GetColumn("Participant ID").ToList();
            var volatilityRateColumn = report.GetColumn("VolatilityRate");
            var rowIndex = participantColumn.IndexOf(equityHolder.EquityHolderCode);
            Assert.True(rowIndex >= 0);

            var volatilityRate = decimal.Parse(volatilityRateColumn[rowIndex]);
            Assert.That(volatilityRate, Is.EqualTo(90).Within(0.01));
        }

        [Test]
        [Priority(2)]
        public void AddingMultipleVolatilityRates_TC29261()
        {
            // Create a separate security for this test in order to avoid interference 
            // with volatility rates created by other tests. The two volatility rates 
            // created here must be the only ones connected to the security.
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            FixtureTemporaryEntities.CreatePlan(plan);

            // Create a temporary equity holder in order to find the right row in the report by EquityHolderCode.
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // If the Valuation Assumptions page is already opened, the newly created security 
            // will not be present in the combo box. So the page needs to be reloaded.
            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate("1/1/2010");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("100");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            var awardCreator = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                GrantDate = "1/1/2017"
            };
            awardCreator.CreateNqso();
            awardCreator.Activate();

            ReportsList.Load();
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyAwardType);
            reportLaunchPage.SelectPeriod("Exact Dates");

            ReportsLauncher report = ReportLaunchActions.RunStandard();
            var participantColumn = report.GetColumn("Participant ID").ToList();
            var volatilityRateColumn = report.GetColumn("VolatilityRate");
            var rowIndex = participantColumn.IndexOf(equityHolder.EquityHolderCode);
            Assert.That(rowIndex, Is.AtLeast(0));
            var volatilityRate = decimal.Parse(volatilityRateColumn[rowIndex]);
            Assert.That(volatilityRate, Is.EqualTo(100).Within(0.01));
            report.Dispose();

            ValuationAssumptions.Load().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate("1/1/2015");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("75");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            ReportsList.Load();
            reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyAwardType);
            reportLaunchPage.SelectPeriod("Exact Dates");

            report = ReportLaunchActions.RunStandard();
            participantColumn = report.GetColumn("Participant ID").ToList();
            volatilityRateColumn = report.GetColumn("VolatilityRate");
            rowIndex = participantColumn.IndexOf(equityHolder.EquityHolderCode);
            Assert.That(rowIndex, Is.AtLeast(0));
            volatilityRate = decimal.Parse(volatilityRateColumn[rowIndex]);
            Assert.That(volatilityRate, Is.EqualTo(75).Within(0.01));
            report.Dispose();
        }

        [Test]
        [Priority(1)]
        public void VolatilityRatesOnSameDateButDifferentTerms_TC33961()
        {
            var today = DateTime.Today;
            var term1 = "0.08";
            var term2 = "0.67";

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate(today);
            ValuationAssumptions.EnterVolatilityRateExpectedTerm(term1);
            ValuationAssumptions.EnterVolatilityRatePercentage("2");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate(today);
            ValuationAssumptions.EnterVolatilityRateExpectedTerm(term2);
            ValuationAssumptions.EnterVolatilityRatePercentage("3");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();
        }

        [ExcludeBrowser(Browser.Firefox)]
        [Test]
        [Priority(1)]
        public void CalculatingStatisticalVolatilityRate_TC30387()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            // The security must have at least three prices in the specified date range 
            // in order for the calculated statistical volatility not to be zero.
            security.MarketPrices.Add(new MarketPrice()
            {
                LowPrice = 1,
                AveragePrice = 2,
                ClosePrice = 2,
                DefaultPrice = 2,
                HighPrice = 5,
                PriceDate = new DateTime(2017, 1, 1)
            });
            security.MarketPrices.Add(new MarketPrice()
            {
                LowPrice = 8,
                AveragePrice = 17,
                ClosePrice = 17,
                DefaultPrice = 17,
                HighPrice = 20,
                PriceDate = new DateTime(2015, 1, 1)
            });
            security.MarketPrices.Add(new MarketPrice()
            {
                LowPrice = 3,
                AveragePrice = 5,
                ClosePrice = 5,
                DefaultPrice = 5,
                HighPrice = 10,
                PriceDate = new DateTime(2013, 1, 1)
            });
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            // If the Valuation Assumptions page is already opened, the newly created security 
            // will not be present in the combo box. So the page needs to be reloaded.
            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate("10/2/2017");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("85");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);

            StatisticalVolatilityCalculationDialog dialog = ValuationAssumptions.OpenVolatilityCalculation();
            dialog.SetYearsBeforeAsOfDate("6.0787");
            dialog.Calculate();
            Assert.That(dialog.StatisticalVolatility, Is.Not.EqualTo(""));
            var statisticalVolatility = decimal.Parse(dialog.StatisticalVolatility);
            Assert.That(statisticalVolatility, Is.Not.EqualTo(0));
            Assert.That(int.Parse(dialog.NumberOfPricesConsidered), Is.Not.EqualTo(0));
            Assert.That(decimal.Parse(dialog.AveragePrice), Is.Not.EqualTo(0));
            Assert.That(dialog.DateRangeFrom, Is.Not.EqualTo(""));
            Assert.That(dialog.DateRangeTo, Is.Not.EqualTo(""));

            var pricingCsv = dialog.DownloadPricingDetails();
            Assert.That(pricingCsv.Columns["PRICEDATE"], Is.Not.Null);
            Assert.That(pricingCsv.Columns["PRICE"], Is.Not.Null);
            Assert.That(pricingCsv.Rows.Count, Is.Not.EqualTo(0));

            dialog.UseCalculatedValue();
            Assert.That(decimal.Parse(ValuationAssumptions.VolatilityStatisticalPercentage), Is.EqualTo(statisticalVolatility));

            ValuationAssumptions.AddNewVolatilityRate();
            ValuationAssumptions.VolatilityRateGrid.FilterReset();
            ValuationAssumptions.VolatilityRateGrid.FilterBy("Security", security.SecurityName);
            var cellTexts = ValuationAssumptions.VolatilityRateGrid.GetColumn("Statistical Volatility Percentage");
            Assert.That(cellTexts, Has.Exactly(1).Items);
            Assert.That(decimal.Parse(cellTexts.Single()), Is.EqualTo(statisticalVolatility));

            ValuationAssumptions.VolatilityRateGrid.SelectAllWhereEquals("Security", security.SecurityName);
            ValuationAssumptions.DeleteSelectedVolatilityRate();
        }
    }
}
