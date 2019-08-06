using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.SelfTest
{
    [Category(TestCategory.SelfTest)]
    public class EntityBinTests : BaseDiabloTest
    {
        [Test]
        public void EquityHolderTest()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            new ParticipantDetailsEmpl(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            new ParticipantDetailsContact(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            new ParticipantDetailsTax(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            new ParticipantDetailsCompensation(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
        }

        [Test]
        public void SecurityTest()
        {
            new SecurityDetailGeneral(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
            new SecurityDetailPrices(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
            new SecurityDetailSplits(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
            new SecurityDetailBlackoutPeriods(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
            new SecurityDetailAuthorizedShares(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
        }

        [Test]
        public void IsoTest()
        {
            new GrantDetailsProfile(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
            new GrantDetailsVestingSchedule(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
            new GrantDetailsTransactions(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
            new GrantDetailsOverrides(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
            new GrantDetailsCancellations(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
        }

        [Test]
        public void IsoExerciseTest()
        {
            new TransactionDetails(Driver, FixtureEntityBin.IsoExercise.Id, TransactionDetails.TransactionDetailsType.Detail, SecuredPage).Load();
            new ExerciseOrderDetails(Driver, FixtureEntityBin.IsoExercise.Id, SecuredPage).Load();
        }

        [Test]
        public void RsaTest()
        {
            new GrantDetailsProfile(Driver, AwardType.RSA, FixtureEntityBin.Rsa.Id, SecuredPage).Load();
            new GrantDetailsVestingSchedule(Driver, AwardType.RSA, FixtureEntityBin.Rsa.Id, SecuredPage).Load();
            new GrantDetailsTransactions(Driver, AwardType.RSA, FixtureEntityBin.Rsa.Id, SecuredPage).Load();
            new GrantDetailsOverrides(Driver, AwardType.RSA, FixtureEntityBin.Rsa.Id, SecuredPage).Load();
            new GrantDetailsCancellations(Driver, AwardType.RSA, FixtureEntityBin.Rsa.Id, SecuredPage).Load();
        }

        [Test]
        public void RsaRsEventTest()
        {
            new TransactionDetails(Driver, FixtureEntityBin.RsaRsEvent.Id, TransactionDetails.TransactionDetailsType.RSEvent, SecuredPage).Load();
        }
    }
}
