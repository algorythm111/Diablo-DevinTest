using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppSalaries : BaseDiabloTest
    {
        private EquityHolder equityHolder;

        public EsppSalaries()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.FirstName = GetNextName();
            equityHolder.LastName = GetNextName();
            equityHolder.OwnerName = GetNextName();
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }


        [Test]
        [Priority(2)]
        public void EsppNewSalary_TC33683()
        {
            var salary = 250000;
            var frequency = ESPPEquityholderPayPeriod.Weekly;

            EsppSalaries.Load();
            var newSalary = EsppSalaries.Actions.NewSalary();
            newSalary.EnterEquityHolderId(equityHolder.EquityHolderCode);
            newSalary.EnterSalaryDate(equityHolder.AsOfDate);
            newSalary.EnterAnnualSalary(salary);
            newSalary.SelectPayFrequency(frequency);
            var list = newSalary.Actions.SaveAndExit();

            EsppTestTemporaryEntities.QueueDisposal(c =>
            {
                var f = new Dictionary<string, List<string>>() { { "equityholderCode", new List<string>() { equityHolder.EquityHolderCode } }, };
                foreach (var payrollData in c.GetEsppPayrollDataList(f))
                {
                    c.DeleteEsppPayrollData(payrollData.Id).CheckSuccess();
                }
            });

            var filter = new Dictionary<string, string[]>()
                {
                    //{ EsppSalaries.Column.ParticipantId, new [] { equityHolder.EquityHolderCode } },
                    { Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, new [] { equityHolder.DisplayName } },
                    { Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, new [] { salary.ToString() } },
                    { Model.Diablo.Settings.EsppSalaries.Column.PayFrequency, new [] { frequency.GetDescription() } },
                };
            list.Grid.FilterReset(filter);
            Assert.That(list.Grid, Has.Count.EqualTo(1));
        }

        [Test]
        [Priority(2)]
        public void EsppSalaryDelete_TC36237()
        {
            var model = EsppFactory.CreateESPPEquityholderPayrollData(equityHolder);
            model.Id = EsppApiClient.CreateEspPayrollData(model).CreatedId();

            var filter = new Dictionary<string, string[]>()
                {
                    //{ EsppSalaries.Column.ParticipantId, new [] { equityHolder.EquityHolderCode } },
                    { Model.Diablo.Settings.EsppSalaries.Column.NameLastFirst, new [] { equityHolder.DisplayName } },
                    { Model.Diablo.Settings.EsppSalaries.Column.AnnualSalary, new [] { model.AnnualSalary.ToString() } },
                    { Model.Diablo.Settings.EsppSalaries.Column.PayFrequency, new [] { model.PayPeriodFrequency.GetDescription() } },
                };

            EsppSalaries.Reload();
            EsppSalaries.Grid.FilterReset(filter);
            Assert.That(EsppSalaries.Grid, Has.Count.EqualTo(1));
            EsppSalaries.Grid.SelectAll();
            EsppSalaries.Actions.DeleteSelectedAndConfirm();
            EsppSalaries.Grid.FilterReset(filter);
            Assert.That(EsppSalaries.Grid, Has.Count.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void EsppNewSalaryFilterByFirstName_TC33683()
        {
            NewSalary.Reload();
            var matches = NewSalary.EquityHolderId.EnterText(equityHolder.FirstName);
            var results = matches.Select(x => x.Text);
            Assert.That(results, Is.Not.Empty);
            Assert.That(results, Is.All.Contains(equityHolder.FirstName).IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void EsppNewSalaryFilterByLastName_TC33683()
        {
            NewSalary.Reload();
            var matches = NewSalary.EquityHolderId.EnterText(equityHolder.LastName);
            Assert.That(matches, Has.Count.EqualTo(1));
            var text = matches.Single().Text;
            Assert.That(text, Contains.Substring(equityHolder.LastName));
            Assert.That(text, Contains.Substring(equityHolder.FirstName));
            //Assert.That(text, Contains.Substring(equityHolder.EquityHolderCode));
        }

        [Test]
        [Priority(2)]
        public void EsppNewSalaryFilterByCode_TC33683()
        {
            NewSalary.Reload();
            var matches = NewSalary.EquityHolderId.EnterText(equityHolder.EquityHolderCode);
            Assert.That(matches, Has.Count.EqualTo(1));
            var text = matches.Single().Text;
            Assert.That(text, Contains.Substring(equityHolder.LastName));
            Assert.That(text, Contains.Substring(equityHolder.FirstName));
            //Assert.That(text, Contains.Substring(equityHolder.EquityHolderCode));
        }

        [Test]
        [Priority(2)]
        public void EsppNewSalaryFilterByOwnerName_TC33683()
        {
            NewSalary.Reload();
            var matches = NewSalary.EquityHolderId.EnterText(equityHolder.OwnerName);
            Assert.That(matches, Has.Count.EqualTo(1));
            var text = matches.Single().Text;
            Assert.That(text, Contains.Substring(equityHolder.OwnerName));
            //Assert.That(text, Contains.Substring(equityHolder.LastName));
            //Assert.That(text, Contains.Substring(equityHolder.FirstName));
            //Assert.That(text, Contains.Substring(equityHolder.EquityHolderCode));
        }
    }
}
