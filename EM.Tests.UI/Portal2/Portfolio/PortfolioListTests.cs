using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Portal2.Portfolio
{
    public class PortfolioListTests : BasePortal2Test
    {
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.CSAR)]
        public void StockOptions(AwardType awardType)
        {
            var award = (IStockOption)AwardFactory.CreateAward(awardType, EquityHolder.Id, null, null, null, DateTime.Today.AddYears(-1));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            Page.Portfolio.Reload();
            var stockOptionRecord = Page.Portfolio.StockOptions.Records.Single(x => x.GrantNumber == award.AwardNumber);

            Assert.That(stockOptionRecord.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(stockOptionRecord.GrantDate, Is.EqualTo(award.GrantDate));
            Assert.That(stockOptionRecord.AwardType, Is.EqualTo(award.AwardType));
            Assert.That(stockOptionRecord.GrantPrice, Is.EqualTo(award.GrantPrice));
            Assert.That(stockOptionRecord.Plan, Is.EqualTo(award.PlanName));
            Assert.That(stockOptionRecord.Granted, Is.EqualTo(award.SharesGranted));
            Assert.That(stockOptionRecord.Vested, Is.EqualTo(award.SharesVested));
            Assert.That(stockOptionRecord.Exercised, Is.EqualTo(award.ExercisedShares));
            //Assert.That(stockOptionRecord.ExercisePending, Is.EqualTo(???));
            Assert.That(stockOptionRecord.Cancelled, Is.EqualTo(award.CancelledShares));
            Assert.That(stockOptionRecord.Exercisable, Is.EqualTo(award.ExercisableShares));
            Assert.That(stockOptionRecord.Unvested, Is.EqualTo(award.UnvestedShares));
            //Assert.That(stockOptionRecord.CurrentMarketValue, Is.EqualTo(???));
            //Assert.That(stockOptionRecord.VestedValue, Is.EqualTo(???));
            //Assert.That(stockOptionRecord.UnvestedValue, Is.EqualTo(???));
            //Assert.That(stockOptionRecord.ExercisableValue, Is.EqualTo(???));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.CSAR)]
        public void AcceptStockOption(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, EquityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = TestData.GrantPackageCode.Officers;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            Page.Portfolio.Reload();
            var stockOptionRecord = Page.Portfolio.StockOptions.Records.Single(x => x.GrantNumber == award.AwardNumber);
            stockOptionRecord.Accept();

            //TODO complete test
        }
    }
}
