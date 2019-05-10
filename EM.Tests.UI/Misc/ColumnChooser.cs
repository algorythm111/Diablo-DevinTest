using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Components;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    public class ColumnChooser : BaseDiabloTest
    {
        private VestingTemplate vestingTemplate;
        private PerformanceCycleParameter performanceCycle;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            vestingTemplate = VestingTemplateFactory.CreateOneMonth(GetNextName());
            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            performanceCycle = PerformanceCycleFactory.CreatePerformanceCycleOneMonth(FixtureEntityBin.Plan.BusinessObject, GetNextName());
            performanceCycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);
        }

        [Test]
        [Priority(1)]
        public void ParticipantListColumnChooserAddColumns_TC15756()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.NickName = StaticRandom.GetString();
            equityHolder.EquityHolderInfo.AnnualSalary = 250000;
            equityHolder.EquityHolderInfo.AnnualSalaryAsOf = equityHolder.AsOfDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grid = ParticipantsList.Load().Grid;
            grid.CustomizeColumns().Reset();
            var modal = grid.CustomizeColumns();
            modal.Remove(modal.VisibleSelectedColumns);
            modal.Add(ParticipantsList.Column.AnnualSalary, ParticipantsList.Column.NickName, ParticipantsList.Column.ParticipantId);
            modal.Ok();

            grid = ParticipantsList.Load().Grid;
            grid.FilterReset(ParticipantsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            var row = grid.GetRow(0);
            Assert.That(row[ParticipantsList.Column.ParticipantId], Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(decimal.Parse(row[ParticipantsList.Column.AnnualSalary]), Is.EqualTo(equityHolder.EquityHolderInfo.AnnualSalary));
            Assert.That(row[ParticipantsList.Column.NickName], Is.EqualTo(equityHolder.NickName));
        }

        [Test]
        [Priority(1)]
        public void ParticipantListFilterByAnnualSalary_TC15757()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.NickName = StaticRandom.GetString();
            equityHolder.EquityHolderInfo.AnnualSalary = 100000;
            equityHolder.EquityHolderInfo.AnnualSalaryAsOf = equityHolder.AsOfDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grid = ParticipantsList.Load().Grid;
            grid.CustomizeColumns().Reset();
            var modal = grid.CustomizeColumns();
            modal.Remove(modal.VisibleSelectedColumns);
            modal.Add(ParticipantsList.Column.AnnualSalary, ParticipantsList.Column.NickName, ParticipantsList.Column.ParticipantId);
            modal.Ok();

            grid = ParticipantsList.Load().Grid;
            grid.FilterReset(ParticipantsList.Column.AnnualSalary, equityHolder.EquityHolderInfo.AnnualSalary.ToString());
            var column = grid.GetColumn(ParticipantsList.Column.AnnualSalary);
            Assert.That(column.Select(x => decimal.Parse(x)), Is.All.EqualTo(equityHolder.EquityHolderInfo.AnnualSalary));
        }

        [Test]
        [Priority(2)]
        public void EquityTransactionListColumnChooserAddRemove_TC16258()
        {
            var columns = new[] { EquityTransactionsList.Column.Name, EquityTransactionsList.Column.SequenceNumber };

            EquityTransactionsList.Load();
            var modal = EquityTransactionsList.Grid.CustomizeColumns();

            modal.Remove(modal.VisibleSelectedColumns);
            modal.Add(columns);
            modal.Ok();

            EquityTransactionsList.Load();
            Assert.That(EquityTransactionsList.Grid.Headers, Is.EquivalentTo(columns));
        }

        [Test]
        [Priority(4)]
        public void SecurityListColumnChooserRemoveAll_TC18067()
        {
            SecuritiesList.Load();
            var count = SecuritiesList.Grid.Count;
            var modal = SecuritiesList.Grid.CustomizeColumns();
            modal.Remove(modal.VisibleSelectedColumns);
            modal.Ok();
            SecuritiesList.Load();
            Assert.That(SecuritiesList.Grid.Headers, Is.Empty);
            Assert.That(SecuritiesList.Grid.CountCheckboxes, Is.GreaterThan(0));
        }

        [Test]
        [Priority(2)]
        public void ParticipantListColumnChooserAddRemove_TC18147()
        {
            var columns = new[] { ParticipantsList.Column.Name, ParticipantsList.Column.ParticipantId };

            ParticipantsList.Load();
            var modal = ParticipantsList.Grid.CustomizeColumns();

            modal.Remove(modal.VisibleSelectedColumns);
            modal.Add(columns);
            modal.Ok();

            ParticipantsList.Load();
            Assert.That(ParticipantsList.Grid.Headers, Is.EquivalentTo(columns));
        }

        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PNQ)]
        [Priority(1)]
        public void GrantListToShowPerformanceScheduleName_TC31856_TC32856(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.BusinessObject.Id, FixtureEntityBin.Plan.BusinessObject.Id, vestingTemplate.Id, performanceCycle.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, false);

            GrantsList.Load();
            var index = GrantsList.Grid.Headers.IndexOf(GrantsList.Column.PerformanceSchedule);
            if (index < 0 || index > 4)
            {
                GrantsList.Grid.CustomizeColumns().Reset();
                var modal = GrantsList.Grid.CustomizeColumns();
                modal.Remove(modal.VisibleSelectedColumns);
                modal.Add(GrantsList.Column.GrantNumber, GrantsList.Column.GrantType, GrantsList.Column.PerformanceSchedule);
                modal.Ok();
                GrantsList.Load();
            }

            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, award.AwardNumber);
            var row = GrantsList.Grid.GetRow(0);
            var grantNumber = row[GrantsList.Column.GrantNumber];
            var grantType = row[GrantsList.Column.GrantType];
            var actualPerformanceSchedule = row[GrantsList.Column.PerformanceSchedule];
            var expectedPerformanceSchedule = awardType == AwardType.PNQ ?
                ((PerformanceStockOption)award).PerformanceSchedule :
                ((PerformanceRestrictedAward)award).PerformanceSchedule;

            Assert.That(grantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(grantType, Is.EqualTo(award.AwardType.GetDescription()));
            Assert.That(actualPerformanceSchedule, Is.Not.Empty);
            Assert.That(actualPerformanceSchedule, Is.EqualTo(expectedPerformanceSchedule));
        }

        [Test]
        [Priority(2)]
        public void ColumnChooserSelectedItemColor_TC33645()
        {
            GrantsList.Reload();
            using (var modal = GrantsList.Grid.CustomizeColumns())
            {
                var availableColumnItem = modal.VisibleAvailableColumns.First();
                var selectedColumnItem = modal.VisibleSelectedColumns.First();

                modal.SelectAvailableColumns(availableColumnItem);
                modal.SelectSelectedColumns(selectedColumnItem);

                if (EnvironmentManager.Instance.IsBaml)
                {
                    Assert.That(modal.GetItemBackgroundColor(availableColumnItem),
                        Is.EqualTo("rgba(0, 82, 194, 1)").Or.EqualTo("rgb(0, 82, 194)"));
                    Assert.That(modal.GetItemBackgroundColor(selectedColumnItem),
                        Is.EqualTo("rgba(0, 82, 194, 1)").Or.EqualTo("rgb(0, 82, 194)"));
                }
                else
                {
                    Assert.Multiple(() =>
                    {
                        Assert.That(modal.GetItemBackgroundColor(availableColumnItem),
                            Is.EqualTo("rgba(255, 113, 48, 1)").Or.EqualTo("rgb(255, 113, 48)"));
                        Assert.That(modal.GetItemBackgroundColor(selectedColumnItem),
                            Is.EqualTo("rgba(255, 113, 48, 1)").Or.EqualTo("rgb(255, 113, 48)"));
                    });
                }
            }
        }
    }
}
