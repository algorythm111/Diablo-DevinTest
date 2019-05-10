using EM.BusinessLogic.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Accounting
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class FiscalPeriodTests : BaseDiabloTest
    {
        [Test]
        [Priority(4)]
        public void FiscalPeriodCreateAndVerify_TC18041()
        {
            var code = StaticRandom.GetString().Substring(0, 8);
            var startDate = new DateTime(2011, 1, 1);
            var endDate = new DateTime(2011, 11, 11);
            var period = FiscalPeriodFrequency.Monthly;

            FiscalPeriodSetup.Reload();
            FiscalPeriodSetup.AddNew(code, startDate, endDate, period);

            TestTemporaryEntities.QueueDisposal(c => c.DeleteFiscalPeriod(code));

            FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.Code, code);
            Assert.That(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Code), Is.EqualTo(code));
            Assert.That(DiabloHelper.ParseDate(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.StartDate)), Is.EqualTo(startDate));
            Assert.That(DiabloHelper.ParseDate(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.EndDate)), Is.EqualTo(endDate));
            Assert.That(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Period), Is.EqualTo(period.GetDescription()));
        }

        [Test]
        [Priority(4)]
        public void FiscalPeriodUpdate_TC18042()
        {
            var code = StaticRandom.GetString().Substring(0, 8);
            var startDate1 = new DateTime(2011, 1, 1);
            var endDate1 = new DateTime(2011, 11, 11);
            var period1 = FiscalPeriodFrequency.Monthly;

            var startDate2 = new DateTime(2017, 2, 2);
            var endDate2 = new DateTime(2017, 12, 12);
            var period2 = FiscalPeriodFrequency.Quarterly;

            FiscalPeriodSetup.Reload();
            FiscalPeriodSetup.AddNew(code, startDate1, endDate1, period1);

            TestTemporaryEntities.QueueDisposal(c => c.DeleteFiscalPeriod(code));

            FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.Code, code);
            FiscalPeriodSetup.Grid.Set(2, 0, DiabloHelper.Date(endDate2));
            FiscalPeriodSetup.Grid.Set(1, 0, DiabloHelper.Date(startDate2));
            FiscalPeriodSetup.Grid.Set(3, 0, period2.GetDescription());

            var actualCode = FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Code);
            var actualStartDate = DiabloHelper.ParseDate(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.StartDate));
            var actualEndDate = DiabloHelper.ParseDate(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.EndDate));
            var actualPeriod = FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Period).GetValueFromDescription<FiscalPeriodFrequency>();

            Assert.That(actualCode, Is.EqualTo(code));
            Assert.That(actualStartDate, Is.EqualTo(startDate2));
            Assert.That(actualEndDate, Is.EqualTo(endDate2));
            Assert.That(actualPeriod, Is.EqualTo(period2));
        }

        [Test]
        [Priority(4)]
        public void FiscalPeriodSearchFieldsTest_TC18043()
        {
            FiscalPeriodSetup.Reload();
            var expectedResult = "Month2";
            FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.Code, expectedResult);
            var actualResult = FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Code);
            Assert.True("Month2".ToLower() == actualResult.ToLower(), $"Expected Result = {expectedResult}, Actual Result = {actualResult}");
            expectedResult = "07/01/2013";
            FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.StartDate, expectedResult, "");
            actualResult = FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.StartDate);
            Assert.True(expectedResult == actualResult, $"Expected Result = {expectedResult}, Actual Result = {actualResult}");
            expectedResult = "06/30/2014";
            FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.EndDate, expectedResult, "");
            actualResult = FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.EndDate);
            Assert.True(expectedResult == actualResult, $"Expected Result = {expectedResult}, Actual Result = {actualResult}");
            expectedResult = "Monthly";
            FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.Period, expectedResult);
            actualResult = FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Period);
            Assert.True(expectedResult.ToLower() == actualResult.ToLower(), $"Expected Result = {expectedResult}, Actual Result = {actualResult}");
        }

        [Priority(4)]
        [TestCase(18126, FiscalPeriodFrequency.Yearly)]
        [TestCase(18127, FiscalPeriodFrequency.Quarterly)]
        [TestCase(18128, FiscalPeriodFrequency.Monthly)]
        public void FiscalPeriodAddNew(int TC, FiscalPeriodFrequency period)
        {
            var start = new DateTime(2001, 1, 1);
            var end = new DateTime(2001, 1, 2);
            var fiscalPeriod = AccountingFactory.CreateFiscalPeriod(CompanyId, start, end, period);

            var page = FiscalPeriodSetup.Reload();
            page.AddNew(fiscalPeriod);

            TestTemporaryEntities.QueueDisposal(c => c.DeleteFiscalPeriod(fiscalPeriod.FiscalPeriodCode));

            page.FilterByCode(fiscalPeriod.FiscalPeriodCode);
            Assert.That(page.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(4)]
        public void FiscalPeriodDeleteFromListPage_TC18129()
        {
            var code = StaticRandom.GetString().Substring(0, 8);
            var start = new DateTime(2001, 1, 1);
            var end = new DateTime(2001, 1, 2);
            var period = FiscalPeriodFrequency.Yearly;

            var fiscalPeriod = AccountingFactory.CreateFiscalPeriod(CompanyId, start, end, period, code);
            fiscalPeriod.Id = ApiClient.CreateFiscalPeriod(fiscalPeriod).CheckSuccess().CreatedIds.Single();

            FiscalPeriodSetup.Reload();
            FiscalPeriodSetup.Grid.FilterReset(FiscalPeriodSetup.Column.Code, code);
            Assert.That(FiscalPeriodSetup.Grid, Has.Count.EqualTo(1));
            var selected = FiscalPeriodSetup.Grid.SelectAllWhereEquals(FiscalPeriodSetup.Column.Code, code);
            Assert.That(selected, Is.EqualTo(1));
            FiscalPeriodSetup.DeleteSelectedAndConfirm();

            FiscalPeriodSetup.Reload();
            FiscalPeriodSetup.Grid.FilterReset(FiscalPeriodSetup.Column.Code, code);
            Assert.That(FiscalPeriodSetup.Grid, Has.Count.Zero);
        }
    }
}
