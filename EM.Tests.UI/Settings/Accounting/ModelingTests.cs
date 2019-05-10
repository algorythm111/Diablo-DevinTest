using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Accounting
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class ModelingTests : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        [Category(TestCategory.IE)]
        public void ModelingProcessCalculation_TC31082()
        {
            var shares = 1000;

            DashboardPage.Load();
            AccountingModeling.Load();
            AccountingModeling.SelectDateRange("Yearly");
            AccountingModeling.EnterExercisePrice("10");
            AccountingModeling.EnterMarketPrice("10");
            AccountingModeling.EnterPricingTerm("7");
            AccountingModeling.EnterVolatilityRate("4.0");
            AccountingModeling.EnterDividendRate("0");
            AccountingModeling.EnterRiskFreeRate(".025");
            AccountingModeling.EnterGrantDate("12/15/2017");
            AccountingModeling.EnterSharesGranted(shares);
            AccountingModeling.AddTranche(shares, new DateTime(2018, 12, 18));

            try
            {

                var r = AccountingModeling.ProcessCalculation();
                Assert.That(r.Contains("Fair Value and Expense Modeling"));
                Assert.That(r.Contains("ACCT_MODEL_EXPENSE"));
                Assert.That(r.Contains("10.000000"));
                Assert.That(r.Contains("7.000000"));
                Assert.That(r.Contains("4.0000%"));
                Assert.That(r.Contains("0.0000%"));
                Assert.That(r.Contains("0.0250%"));
                Assert.That(r.Contains("0.430436"));
                Assert.That(r.Contains("15-DEC-17"));
                Assert.That(r.Contains("1,000"));
                Assert.That(r.Contains("Compounded"));
                r.Dispose();
            }
            catch (UnexpectedErrorException)
            {
                Assume.That(false, "Bug 34374:UX - UE when running Modeling report in Edge and IE11");
            }
        }

        [Test]
        public void ModelingWithFractionalShares()
        {
            var shares = StaticRandom.GetDecimal(100, 1000);

            DashboardPage.Load();
            AccountingModeling.Load();
            AccountingModeling.SelectDateRange("Yearly");
            AccountingModeling.EnterExercisePrice("10");
            AccountingModeling.EnterMarketPrice("10");
            AccountingModeling.EnterPricingTerm("7");
            AccountingModeling.EnterVolatilityRate("4.0");
            AccountingModeling.EnterDividendRate("0");
            AccountingModeling.EnterRiskFreeRate(".025");
            AccountingModeling.EnterGrantDate("12/15/2017");

            AccountingModeling.EnterSharesGranted(shares);
            AccountingModeling.AddTranche(shares, new DateTime(2018, 12, 18));

            try
            {
                var r = AccountingModeling.ProcessCalculation();
                var cells = r.GetReportCells();
                var sharesGrantedCell = cells[cells.FindIndex(c => c.Text == "Shares Granted") + 1];
                var actualSharesGranted = decimal.Parse(sharesGrantedCell.Text);
                Assert.That(actualSharesGranted, Is.EqualTo(shares).Within(1));
                Assume.That(actualSharesGranted, Is.EqualTo(shares).Within(0.001),
                    "The Fair Value and Expense Modeling report shows a rounded number of shares");
                r.Dispose();
            }
            catch (UnexpectedErrorException)
            {
                Assume.That(false, "Bug 34374:UX - UE when running Modeling report in Edge and IE11");
            }
        }
    }
}
