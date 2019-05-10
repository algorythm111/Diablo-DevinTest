using EM.BusinessLogic.Awards.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Accounting
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EstimatedForfeituresTests : BaseDiabloTest
    {
        [TestCase(AwardType.ALL, null)]
        [TestCase(AwardType.ISO, null)]
        [TestCase(AwardType.NQSO, null)]
        [TestCase(AwardType.CSAR, null)]
        [TestCase(AwardType.SSAR, null)]
        [TestCase(AwardType.RSA, null)]
        [TestCase(AwardType.RSP, null)]
        [TestCase(AwardType.RSU, "")]
        [TestCase(AwardType.PSU, "")]
        [TestCase(AwardType.PSS, "")]
        [TestCase(AwardType.PNQ, "")]
        [TestCase(AwardType.CRSU, "")]
        [TestCase(AwardType.CPSU, "")]
        [Priority(4)]
        public void EstimatedForfeitureAddNew_TC18133(AwardType awardType, string experienceGroup)
        {
            DateTime effectiveDate = DateTime.Today.AddDays(-StaticRandom.GetInt(1, 10 * 365));
            decimal forfeitureRate = StaticRandom.GetDecimal(0.01m, 10m);

            if (experienceGroup == "")
            {
                var lookup = LookupFactory.CreateLookup(LookupCategory.ExperienceGroup, GetNextName(), GetNextName());
                lookup.Id = TestTemporaryEntities.CreateLookup(lookup);
                experienceGroup = lookup.Value;
            }

            DashboardPage.Load();
            EstimatedForfeitures.Load();
            EstimatedForfeitures.AddNew(experienceGroup, effectiveDate, null, awardType, forfeitureRate);
            TestTemporaryEntities.QueueDisposal(c => c.DeleteForfeiturePercentage(experienceGroup, forfeitureRate, awardType));

            var filter = new Dictionary<string, string[]>()
            {
                { EstimatedForfeitures.Column.ExperienceGroup, new [] { experienceGroup ?? "--ALL--" } },
                { EstimatedForfeitures.Column.ForfeitureRate, new [] { forfeitureRate.ToString() } },
            };

            EstimatedForfeitures.Grid.FilterReset(filter);

            if (experienceGroup == null)
            {
                Assume.That(EstimatedForfeitures.Grid.Count, Is.EqualTo(1),
                    "Bug 30061:UX - Estimated Forfeitures records cannot be filtered by Experience Group = ALL");
            }

            Assert.That(EstimatedForfeitures.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(4)]
        public void EstimatedForfeitureDelete_TC18134()
        {
            var all = "--ALL--";
            var date = new DateTime(2017, 10, 1);
            var rate = StaticRandom.GetDecimal(1m, 100m);

            var experienceGroup = GetNextName();
            TestTemporaryEntities.CreateLookup(LookupCategory.ExperienceGroup, experienceGroup, GetNextName());

            EstimatedForfeitures.Reload();
            EstimatedForfeitures.AddNew(experienceGroup, date, all, all, rate);
            EstimatedForfeitures.FilterByForfeitureRate(rate);
            EstimatedForfeitures.Grid.SelectAllWhere(EstimatedForfeitures.Column.ForfeitureRate, rate.ToString());
            EstimatedForfeitures.DeleteSelectedAndConfirm();
            EstimatedForfeitures.FilterByForfeitureRate(rate);
            Assert.That(EstimatedForfeitures.Grid.Count, Is.Zero);
        }

        // Bug 30061:UX - Estimated Forfeitures records cannot be filtered by Experience Group = ALL
        [Test]
        [Priority(1)]
        public void EstimatedForfeitureVestPeriodShouldShowAllWhenAddingNew_TC28762()
        {
            var all = "--ALL--";
            var date = new DateTime(2017, 10, 1);
            var rate = StaticRandom.GetDecimal(1m, 100m);

            EstimatedForfeitures.Load();

            if (EstimatedForfeitures.Grid.SelectAllWhere(EstimatedForfeitures.Column.ExperienceGroup, all) > 0)
            {
                EstimatedForfeitures.DeleteSelectedAndConfirm();
            }

            EstimatedForfeitures.AddNew(all, date, all, all, rate);
            EstimatedForfeitures.FilterByForfeitureRate(rate);
            Assert.That(EstimatedForfeitures.Grid.Count, Is.GreaterThan(0));
            Assert.That(EstimatedForfeitures.Grid.GetRow(0)[EstimatedForfeitures.Column.VestingPeriod], Is.EqualTo(all));
        }

        [Test]
        [Priority(1)]
        public void EstimatedForfeitureRatesFieldsEditable_TC29094()
        {
            EstimatedForfeitures.Load();
            EstimatedForfeitures.Grid.FilterReset();
            var index = 0;

            Assert.True(EstimatedForfeitures.Grid.IsEditable(EstimatedForfeitures.Column.ExperienceGroup, index));
            Assert.True(EstimatedForfeitures.Grid.IsEditable(EstimatedForfeitures.Column.EffectiveDate, index));
            Assert.True(EstimatedForfeitures.Grid.IsEditable(EstimatedForfeitures.Column.VestingPeriod, index));
            Assert.True(EstimatedForfeitures.Grid.IsEditable(EstimatedForfeitures.Column.AwardType, index));
            Assert.True(EstimatedForfeitures.Grid.IsEditable(EstimatedForfeitures.Column.ForfeitureRate, index));

            Assert.That(EstimatedForfeitures.Grid.GetOptions(EstimatedForfeitures.Column.ExperienceGroup, index), Does.Contain("--ALL--"));
            Assert.That(EstimatedForfeitures.Grid.GetOptions(EstimatedForfeitures.Column.VestingPeriod, index), Does.Contain("--ALL--"));
            Assert.That(EstimatedForfeitures.Grid.GetOptions(EstimatedForfeitures.Column.AwardType, index), Does.Contain("--ALL--"));

            EstimatedForfeitures.Grid.SelectRow(index);
            Assert.True(EstimatedForfeitures.DeleteSelectedEnabled, "DeleteSelectedEnabled");
        }
    }
}
