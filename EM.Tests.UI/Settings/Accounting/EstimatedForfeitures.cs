using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using static EM.Tests.UI.Model.Diablo.Settings.Accounting.EstimatedForfeitures;

namespace EM.Tests.UI.Settings.Accounting
{
    public class EstimatedForfeitures : BaseDiabloTest
    {
        [Test]
        [Priority(4)]
        public void EstimatedForfeitureDelete_TC18134()
        {
            var all = "--ALL--";
            var page = EstimatedForfeitures.Load();
            var date = new DateTime(2017, 10, 1);
            var rate = StaticRandom.GetDecimal(1m, 100m);

            if (page.Grid.SelectAllWhere(Column.ExperienceGroup, all) > 0)
            {
                page.DeleteSelectedAndConfirm();
            }

            page.AddNew(all, date, all, all, rate);
            page.FilterByForfeitureRate(rate);
            page.Grid.SelectAllWhere(Column.ForfeitureRate, rate.ToString());
            page.DeleteSelectedAndConfirm();
            page.FilterByForfeitureRate(rate);
            Assert.AreEqual(0, page.Grid.Count);
        }



        // Bug 30061*:UX - Estimated Forfeitures records cannot be filtered by Experience Group = ALL
        [Test]
        [Priority(1)]
        public void VestPeriodShouldShowAllWhenAddingNewRate_TC28762()
        {
            var all = "--ALL--";
            var date = new DateTime(2017, 10, 1);
            var rate = StaticRandom.GetDecimal(1m, 100m);

            var page = EstimatedForfeitures.Load();

            if (page.Grid.SelectAllWhere(Column.ExperienceGroup, all) > 0)
            {
                page.DeleteSelectedAndConfirm();
            }

            page.AddNew(all, date, all, all, rate);
            page.FilterByForfeitureRate(rate);
            Assert.That(page.Grid.Count, Is.GreaterThan(0));
            Assert.That(page.Grid.GetRow(0)[Column.VestingPeriod], Is.EqualTo(all));
        }

        [Test]
        [Priority(1)]
        public void ForfeitureRatesFieldsEditable_TC29094()
        {
            var page = EstimatedForfeitures.Load();
            EstimatedForfeitures.Grid.FilterReset();
            var index = 0;

            Assert.True(page.Grid.IsEditable(Column.ExperienceGroup, index));
            Assert.True(page.Grid.IsEditable(Column.EffectiveDate, index));
            Assert.True(page.Grid.IsEditable(Column.VestingPeriod, index));
            Assert.True(page.Grid.IsEditable(Column.AwardType, index));
            Assert.True(page.Grid.IsEditable(Column.ForfeitureRate, index));

            Assert.That(page.Grid.GetOptions(Column.ExperienceGroup, index), Does.Contain("--ALL--"));
            Assert.That(page.Grid.GetOptions(Column.VestingPeriod, index), Does.Contain("--ALL--"));
            Assert.That(page.Grid.GetOptions(Column.AwardType, index), Does.Contain("--ALL--"));

            page.Grid.SelectRow(index);
            Assert.True(page.DeleteSelectedEnabled, "DeleteSelectedEnabled");
        }
    }
}
