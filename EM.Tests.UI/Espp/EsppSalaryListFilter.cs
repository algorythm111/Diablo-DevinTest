using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppSalaryListFilter : BaseDiabloTest
    {
        const int annualSalary = 123456789;

        EquityHolder equityHolder;
        ESPPEquityholderPayrollData payrollData;

        public EsppSalaryListFilter()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            payrollData = EsppFactory.CreateESPPEquityholderPayrollData(equityHolder, annualSalary);
            payrollData.Id = EsppFixtureTemporaryEntities.CreateEsppPayrollData(payrollData);
        }

        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, "bot")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, "b")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, "ot")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, ",")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, ", bot")]
        [TestCase(0, Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, ",bot")]
        [TestCase(0, Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, "abcdefghijklmnopqrstuvwxyz")]

        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.Date, "1/1/2001", "1/1/2001")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.Date, "1/1/2000", "1/1/2002")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.Date, "1/1/2000", "1/1/2001")]
        [TestCase(0, Model.Diablo.Settings.EsppSalaries.Column.Date, "1/1/2000", "1/1/2000")]
        [TestCase(0, Model.Diablo.Settings.EsppSalaries.Column.Date, "1/1/2100", "1/1/2100")]

        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, "1")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, "12345678")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, "123456789")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, "123,")]
        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, "123,456,789.00")]
        [TestCase(0, Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, "123,456,789.01")]
        [TestCase(0, Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, "1123456789")]
        [TestCase(0, Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, "1234567890")]

        [TestCase(1, Model.Diablo.Settings.EsppSalaries.Column.PayFrequency, "Weekly")]
        [Priority(2)]
        public void EsppSalaryListFilter_TC33335_TC33682(int expectedResult, string column, string input, string input2 = null)
        {
            EsppSalaries.Load();
            EsppSalaries.Grid.FilterReset(Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, equityHolder.LastName);
            Assert.That(EsppSalaries.Grid, Has.Count.EqualTo(1));

            if (input2 == null) EsppSalaries.Grid.FilterBy(column, input);
            else EsppSalaries.Grid.FilterBy(column, input, input2);

            if (expectedResult == 0) Assert.That(EsppSalaries.Grid.Count, Is.Zero);
            else Assert.That(EsppSalaries.Grid.Count, Is.AtLeast(expectedResult));
        }
    }
}
