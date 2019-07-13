using EM.BusinessLogic.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Settings.Accounting.FiscalPeriodSetup;

namespace EM.Tests.UI.Settings.Accounting
{
    public class FiscalPeriod : BaseDiabloTest
    {
        string code;

        [SetUp]
        public void SetUp()
        {
            code = StaticRandom.GetString().Substring(0, 8);
        }

        [TearDown]
        public void TearDown()
        {
            var fiscalPeriods = ApiClient.GetFiscalPeriods().Where(x => x.FiscalPeriodCode == code);
            if (fiscalPeriods.Any())
            {
                ApiClient.DeleteFiscalPeriod(fiscalPeriods.Single().Id).CheckSuccess();
            }
        }

        [Priority(4)]
        [TestCase(18126, FiscalPeriodFrequency.Yearly)]
        [TestCase(18127, FiscalPeriodFrequency.Quarterly)]
        [TestCase(18128, FiscalPeriodFrequency.Monthly)]
        public void AddNewFiscalPeriod(int TC, FiscalPeriodFrequency period)
        {
            var start = new DateTime(2001, 1, 1);
            var end = new DateTime(2001, 1, 2);

            var page = FiscalPeriodSetup.Load();
            page.AddNew(code, start, end, period);

            page.FilterByCode(code);
            Assert.AreEqual(1, page.Grid.Count);
        }

        [Test]
        [Priority(4)]
        public void DeleteFiscalPeriod_TC18129()
        {
            var start = new DateTime(2001, 1, 1);
            var end = new DateTime(2001, 1, 2);
            var period = FiscalPeriodFrequency.Yearly;

            var page = FiscalPeriodSetup.Load();
            page.AddNew(code, start, end, period);
            page.Grid.FilterBy(Column.Code, new[] { code }, true);
            Assert.AreEqual(1, page.Grid.Count);
            var selected = page.Grid.SelectAllWhereEquals(Column.Code, code);
            Assert.AreEqual(1, selected);
            page.DeleteSelectedAndConfirm();

            page.Grid.FilterBy(Column.Code, new[] { code }, true);
            Assert.AreEqual(0, page.Grid.Count);
        }
    }
}
