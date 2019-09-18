using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;
using EM.Entities.Enums;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppForfeiturePercentage : BaseDiabloTest
    {
        public EsppForfeiturePercentage() :
            base(LoginRole.ESPPPlanAdmin, true)
        { }

        [SetUp]
        public void SetUp()
        {
            // Need to remove the filter before re-loading the page and executing tests because of the active bug:
            // Bug 37123:UX - The date range filter not working after applying the filter and refreshing the page
            // The following two lines of code can be removed when the bug is resolved
            EsppForfeiturePercentageList.Load();
            EsppForfeiturePercentageList.Grid.FilterReset();
        }

        [Priority(2)]
        [Test]
        public void EsppMaxForfeiturePercentage_TC30678()
        {
            EsppForfeiturePercentageList.Reload();
            EsppForfeiturePercentageList.SelectExperienceGroup("ALL");
            EsppForfeiturePercentageList.EnterEffectiveDate(DateTime.Today);
            EsppForfeiturePercentageList.SelectPurchasePeriodMonths("ALL");
            EsppForfeiturePercentageList.EnterForfeitureExperiencePercentage(200);
            var alert = EsppForfeiturePercentageList.AddNewExpectingError();
            Assert.That(EsppForfeiturePercentageList.PercentageFlagged);
            Assert.That(alert.MessageText, Is.EqualTo("There are missing fields required for save or erroneous entry. See fields indicated below."));
        }

        [Priority(2)]
        [Test]
        public void EsppForfeiturePercentageCreate()
        {
            const int percentage = 20;
            const string purchasePeriodMonths = "ALL";

            var experienceGroup = LookupFactory.CreateLookup(LookupCategory.ExperienceGroup, GetNextName(), GetNextName());
            experienceGroup.Id = TestTemporaryEntities.CreateLookup(experienceGroup);

            EsppForfeiturePercentageList.Reload();
            EsppForfeiturePercentageList.SelectExperienceGroup(experienceGroup.Value);
            EsppForfeiturePercentageList.EnterEffectiveDate(DateTime.Today);
            EsppForfeiturePercentageList.SelectPurchasePeriodMonths(purchasePeriodMonths);
            EsppForfeiturePercentageList.EnterForfeitureExperiencePercentage(percentage);
            var alert = EsppForfeiturePercentageList.AddNew();

            EsppForfeiturePercentageList.Grid.FilterReset(EsppForfeiturePercentageList.Column.ExperienceGroup, experienceGroup.Value);
            Assert.That(EsppForfeiturePercentageList.Grid.Count, Is.EqualTo(1));
            Assert.That(EsppForfeiturePercentageList.Grid.GetColumn(EsppForfeiturePercentageList.Column.ExperienceGroup).Single(), Is.EqualTo(experienceGroup.Value));
            Assert.That(EsppForfeiturePercentageList.Grid.GetColumnOfDates(EsppForfeiturePercentageList.Column.EffectiveDate).Single(), Is.EqualTo(DateTime.Today));
            Assert.That(EsppForfeiturePercentageList.Grid.GetColumn(EsppForfeiturePercentageList.Column.PurchasePeriodMonths).Single(), Is.EqualTo(purchasePeriodMonths));
            Assert.That(EsppForfeiturePercentageList.Grid.GetColumnOfDecimals(EsppForfeiturePercentageList.Column.ForfeitureExperiencePercentage).Single(), Is.EqualTo(percentage));

            var forfeiturePercentageId = EsppApiClient.GetEsppForfeiturePercentageList().Single(f => f.ExperienceGroupId == experienceGroup.Id).Id;
            EsppTestTemporaryEntities.QueueDisposal(() => EsppApiClient.DeleteEsppforfeiturePercentage(forfeiturePercentageId));
        }

        [Test]
        [Priority(2)]
        public void EsppForfeiturePercentageFilter_TC33684()
        {
            var date = DateTime.Today.AddDays(-StaticRandom.GetInt(10, 10000));
            var percentage = StaticRandom.GetInt(0, 100);

            var forfeiturePercentage = EsppFactory.CreateESPPForfeitureExpPercent(date, percentage);
            forfeiturePercentage.Id = EsppTestTemporaryEntities.CreateEsppForfeiturePercentage(forfeiturePercentage);

            var filter = new Dictionary<string, string[]>()
            {
                //{EsppForfeiturePercentageList.Column.ExperienceGroup, new [] { "ALL"}  },
                {EsppForfeiturePercentageList.Column.EffectiveDate, new [] { DiabloHelper.Date(date.AddDays(-1)), DiabloHelper.Date(date.AddDays(1)) }  },
                //{EsppForfeiturePercentageList.Column.PurchasePeriodMonths, new [] { "ALL"}  },
                {EsppForfeiturePercentageList.Column.ForfeitureExperiencePercentage, new [] { percentage.ToString() }  },
            };

            EsppForfeiturePercentageList.Reload();
            EsppForfeiturePercentageList.Grid.FilterReset(filter);
            Assert.That(EsppForfeiturePercentageList.Grid.Count, Is.AtLeast(1));

            var substr = percentage.ToString().Substring(0, 1);
            EsppForfeiturePercentageList.Grid.FilterReset(EsppForfeiturePercentageList.Column.ForfeitureExperiencePercentage, substr);
            Assert.That(EsppForfeiturePercentageList.Grid.Count, Is.AtLeast(1));
            Assert.That(EsppForfeiturePercentageList.Grid.GetColumn(EsppForfeiturePercentageList.Column.ForfeitureExperiencePercentage), Is.All.StartsWith(substr));

            // TODO test 'Statistical Forfeiture Experience Percentage'
            // QUESTION how to get non zero value?
        }

        [Test]
        [Priority(2)]
        public void EsppForfeiturePercentageFilter2_TC33684()
        {
            var forfeiturePercentages = Enumerable.Range(0, 5).Select(i =>
            {
                var date = DateTime.Today.AddDays(-StaticRandom.GetInt(100, 100000));
                var forfeiturePct = StaticRandom.GetInt(0, 100);
                var statisticalForfeiturePct = StaticRandom.GetInt(0, 100);
                var forfeiturePercentage = EsppFactory.CreateESPPForfeitureExpPercent(date, forfeiturePct);
                forfeiturePercentage.Id = EsppTestTemporaryEntities.CreateEsppForfeiturePercentage(forfeiturePercentage);
                Db.Database.ESPP_FORFEITURE_EXP_PERCENTAGES.Single(a => a.FORFEITUREEXPPCTID == forfeiturePercentage.Id)
                    .STATISTICALFORFEITUREPCT = statisticalForfeiturePct;
                Db.Database.SaveChanges();
                forfeiturePercentage.StatisticalForfeiturePct = statisticalForfeiturePct;
                return forfeiturePercentage;
            }).ToList();

            EsppForfeiturePercentageList.Reload();
            foreach (var forfeiturePercentage in forfeiturePercentages)
            {
                EsppForfeiturePercentageList.Grid.FilterReset(EsppForfeiturePercentageList.Column.StatisticalForfeitureExperiencePercentage, forfeiturePercentage.StatisticalForfeiturePct.ToString());
                Assert.That(EsppForfeiturePercentageList.Grid.Count, Is.AtLeast(1));

                var substr = forfeiturePercentage.StatisticalForfeiturePct.ToString().Substring(0, 1);
                EsppForfeiturePercentageList.Grid.FilterReset(EsppForfeiturePercentageList.Column.StatisticalForfeitureExperiencePercentage, substr);
                Assert.That(EsppForfeiturePercentageList.Grid.Count, Is.AtLeast(1));
                Assert.That(EsppForfeiturePercentageList.Grid.GetColumn(EsppForfeiturePercentageList.Column.StatisticalForfeitureExperiencePercentage), Is.All.StartsWith(substr));
            }
        }

        [Test]
        [Priority(100)]
        public void EsppForfeiturePercentageDelete()
        {
            var value = StaticRandom.GetInt(0, 100);
            var date = DateTime.Today.AddDays(-StaticRandom.GetInt(100, 100000));
            var model = EsppFactory.CreateESPPForfeitureExpPercent(date, value);
            model.Id = EsppApiClient.CreateEsppForfeiturePercentage(model).CreatedId();

            var filter = new Dictionary<string, string[]>()
            {
                //{ EsppForfeiturePercentageList.Column.ExperienceGroup, new [] { "ALL" } },
                { EsppForfeiturePercentageList.Column.EffectiveDate, new [] { DiabloHelper.Date(model.Asofdate.AddDays(-2)), DiabloHelper.Date(model.Asofdate.AddDays(2)) } },
                { EsppForfeiturePercentageList.Column.PurchasePeriodMonths, new [] { "ALL" } },
                { EsppForfeiturePercentageList.Column.ForfeitureExperiencePercentage, new [] { value.ToString() } },
            };

            EsppForfeiturePercentageList.Reload();
            EsppForfeiturePercentageList.Grid.FilterReset(filter);
            Assert.That(EsppForfeiturePercentageList.Grid, Has.Count.EqualTo(1));
            EsppForfeiturePercentageList.Grid.SelectAll();
            EsppForfeiturePercentageList.DeleteSelectedAndConfirm();
            EsppForfeiturePercentageList.Grid.FilterReset(filter);
            Assert.That(EsppForfeiturePercentageList.Grid, Has.Count.EqualTo(0));
        }
    }
}
