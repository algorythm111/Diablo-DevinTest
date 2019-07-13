using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantListColumns : BaseDiabloTest
    {
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PNQ)]
        [Priority(1)]
        public void GrantListToShowPerformanceScheduleName_TC31856_TC32856(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, false);

            GrantsList.Load();
            var index = GrantsList.Grid.Headers.IndexOf(GrantsList.Column.PerformanceSchedule);
            if (index < 0 || index > 4)
            {
                GrantsList.Grid.CusomizeColumns().Reset();
                var modal = GrantsList.Grid.CusomizeColumns();
                modal.Remove(modal.VisibleSelectedColumns);
                modal.Add(GrantsList.Column.GrantNumber, GrantsList.Column.GrantType, GrantsList.Column.PerformanceSchedule);
                modal.Ok();
                GrantsList.Load();
            }

            GrantsList.Grid.FilterBy(GrantsList.Column.GrantNumber, new[] { award.AwardNumber }, true);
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
    }
}
