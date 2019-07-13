using EM.BusinessLogic.Accounting.Enums;
using EM.BusinessLogic.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Settings
{
    public class Accountings : BaseDiabloTest
    {
        [Test]
        [Priority(4)]
        public void AccountingSetupTabTest_TC18040()
        {
            try
            {
                AccountingSetup.Reload();
                AccountingSetup.EnterEffectiveDate("10/12/2016");
                AccountingSetup.SelectPre123Rmethod(Pre123RForfeitureMethod.Estimated);
                AccountingSetup.SelectTransitionMethod(TransitionMethod.ModifiedRetrospectiveApplication);
                AccountingSetup.SelectAPICPoolCalculationMethod(APICPoolCalculationMethod.Alternative);
                AccountingSetup.SelectDTAReversalCalculation(DTAReversalCalculation.TaxRateAsOfTransactionDate);
                AccountingSetup.UseSalePriceOnProxyExerciseReporting.Select();
                AccountingSetup.SaveChanges();
            }
            finally
            {
                AccountingSetup.Reload();
                AccountingSetup.EnterEffectiveDate("11/11/2015");
                AccountingSetup.SelectPre123Rmethod(Pre123RForfeitureMethod.Actual);
                AccountingSetup.SelectTransitionMethod(TransitionMethod.ModifiedProspectiveApplication);
                AccountingSetup.SelectAPICPoolCalculationMethod(APICPoolCalculationMethod.Regular);
                AccountingSetup.SelectDTAReversalCalculation(DTAReversalCalculation.TaxRateAsOfPeriodEndDate);
                AccountingSetup.UseSalePriceOnProxyExerciseReporting.Deselect();
                AccountingSetup.SaveChanges();
            }
        }

        [Test]
        [Priority(4)]
        public void CreateAndVerifyFiscalPeriodTest_TC18041()
        {
            var code = StaticRandom.GetString().Substring(0, 8);
            var startDate = new DateTime(2011, 1, 1);
            var endDate = new DateTime(2011, 11, 11);
            var period = FiscalPeriodFrequency.Monthly;

            try
            {
                FiscalPeriodSetup.Reload();
                FiscalPeriodSetup.AddNew(code, startDate, endDate, period);

                FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.Code, code);
                Assert.AreEqual(code, FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Code));
                Assert.AreEqual(startDate, DiabloHelper.ParseDate(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.StartDate)));
                Assert.AreEqual(endDate, DiabloHelper.ParseDate(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.EndDate)));
                Assert.AreEqual(period.GetDescription(), FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Period));
            }
            finally
            {
                var fiscalPeriods = ApiClient.GetFiscalPeriods().Where(x => x.FiscalPeriodCode == code);
                if (fiscalPeriods.Any())
                {
                    ApiClient.DeleteFiscalPeriod(fiscalPeriods.Single().Id).CheckSuccess();
                }
            }
        }

        [Test] // very unstable
        [Priority(4)]
        public void UpdateFiscalPeriodTest_TC18042()
        {
            var code = StaticRandom.GetString().Substring(0, 8);

            var StartDate = "01/01/2011";
            var EndDate = "11/11/2011";
            var Period = "Monthly";

            var startDate = "02/02/2017";
            var endDate = "12/12/2017";
            var period = "Quarterly";

            try
            {
                FiscalPeriodSetup.Reload();
                FiscalPeriodSetup.EnterFiscalPeriodCode(code);
                FiscalPeriodSetup.EnterStartDate(StartDate);
                FiscalPeriodSetup.EnterEndDate(EndDate);
                FiscalPeriodSetup.SelectPeriod(Period);
                FiscalPeriodSetup.AddNew();

                FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.Code, code);
                FiscalPeriodSetup.Grid.Set(0, 0, code);
                FiscalPeriodSetup.Grid.FilterBy(FiscalPeriodSetup.Column.Code, code);
                FiscalPeriodSetup.Grid.Set(2, 0, endDate);
                Driver.WaitForDiabloSpinner();
                FiscalPeriodSetup.Grid.Set(1, 0, startDate);
                Driver.WaitForDiabloSpinner();
                FiscalPeriodSetup.Grid.Set(3, 0, period);

                Assert.That(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Code), Is.EqualTo(code));
                Assert.That(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.StartDate), Is.EqualTo(startDate));
                Assert.That(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.EndDate), Is.EqualTo(endDate));
                Assert.That(FiscalPeriodSetup.Grid.GetEditableGridCellValue(0, FiscalPeriodSetup.Column.Period), Is.EqualTo(period));
            }
            finally
            {
                var fiscalPeriods = ApiClient.GetFiscalPeriods().Where(x => x.FiscalPeriodCode == code);
                if (fiscalPeriods.Any())
                {
                    ApiClient.DeleteFiscalPeriod(fiscalPeriods.Single().Id).CheckSuccess();
                }
            }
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

        [Test]
        [Priority(4)]
        public void CorporateTaxEntitiesSearchTests()
        {
            var code = "NE";
            var desc = "NorthEast";

            var page = CorporateTaxEntities.Reload();

            // Data preparation
            page.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityCode, new[] { code }, true);
            if (page.Grid.Count > 0)
            {
                page.Grid.SelectWhere(code, CorporateTaxEntities.Column.TaxEntityCode);
                page.DeleteSelectedAndConfirm();
            }
            page.AddNew(code, desc, true);

            // Test execution
            CorporateTaxEntities.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityCode, new[] { code }, true);
            var actualCode = CorporateTaxEntities.Grid.GetEditableGridCellValue(0, CorporateTaxEntities.Column.TaxEntityCode);
            Assert.AreEqual(code, actualCode);

            page.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityDescription, new[] { desc }, true);
            var actualDesc = CorporateTaxEntities.Grid.GetEditableGridCellValue(0, CorporateTaxEntities.Column.TaxEntityDescription);
            Assert.AreEqual(desc, actualDesc);

            page.Grid.FilterBy(CorporateTaxEntities.Column.CorporateDefault, new[] { "Yes" }, true);
            Assert.True(CorporateTaxEntities.Grid.IsSelected(2, 0));
        }

        [Test]
        [Priority(4)]
        public void CreateNewCorporateTaxEntity()
        {
            var code = GetNextName();
            var description = GetNextName();

            try
            {
                CorporateTaxEntities.Reload();
                CorporateTaxEntities.AddNew(code, description, true);
                var alert = new Alert(Driver, output).Load();
                Assert.That(alert.MessageText, Does.Contain("Saved"));
            }
            finally
            {
                CorporateTaxEntities.Reload();
                CorporateTaxEntities.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityCode, code);
                if (CorporateTaxEntities.Grid.SelectAllWhereEquals(CorporateTaxEntities.Column.TaxEntityCode, code) > 0)
                {
                    CorporateTaxEntities.DeleteSelectedAndConfirm();
                }
            }
        }

        [Test]
        [Priority(4)]
        public void CreateNewCorporateTaxEntityRate()
        {
            CorporateTaxEntities.Reload();

            var taxRates = CorporateTaxEntities.OpenTaxRatesForRow(0);
            if (taxRates.Grid.Count > 0)
            {
                taxRates.Grid.SelectAll();
                taxRates.DeleteSelectedClick().Close();
            }

            taxRates.SetAsOFDate("01/01/2015");
            taxRates.SetStatutoryTaxRate("11");
            taxRates.SetTaxDeductionAllowed("Yes");
            taxRates.SetNolPosition("Yes");
            var alert = taxRates.AddNewClick();
            Assert.That(alert.MessageText, Does.Contain("Saved"));
            alert.Close();
            taxRates.CloseDialog();
        }
    }
}


