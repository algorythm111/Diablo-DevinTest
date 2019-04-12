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
            FixtureEntityBin.EquityHolder.ParticipantDetailsProfile.Load();
            FixtureEntityBin.EquityHolder.ParticipantDetailsEmpl.Load();
            FixtureEntityBin.EquityHolder.ParticipantDetailsContact.Load();
            FixtureEntityBin.EquityHolder.ParticipantDetailsTax.Load();
            FixtureEntityBin.EquityHolder.ParticipantDetailsCompensation.Load();
        }

        [Test]
        public void SecurityTest()
        {
            FixtureEntityBin.Security.SecurityDetailGeneral.Load();
            FixtureEntityBin.Security.SecurityDetailPrices.Load();
            // EntityBin.Security.SecurityDetailSplits.Load(); // TODO fix load
            FixtureEntityBin.Security.SecurityDetailBlackoutPeriods.Load();
            FixtureEntityBin.Security.SecurityDetailAuthorizedShares.Load();
        }

        [Test]
        public void IsoTest()
        {
            FixtureEntityBin.Iso.GrantDetailsProfile.Load();
            FixtureEntityBin.Iso.GrantDetailsVestingSchedule.Load();
            FixtureEntityBin.Iso.GrantDetailsTransactions.Load();
            FixtureEntityBin.Iso.GrantDetailsOverrides.Load();
            FixtureEntityBin.Iso.GrantDetailsCancellations.Load();
        }

        [Test]
        public void IsoExerciseTest()
        {
            FixtureEntityBin.IsoExercise.TransactionDetails.Load();
            FixtureEntityBin.IsoExercise.ExerciseOrderDetails.Load();
        }

        [Test]
        public void RsaTest()
        {
            FixtureEntityBin.Rsa.GrantDetailsProfile.Load();
            FixtureEntityBin.Rsa.GrantDetailsVestingSchedule.Load();
            FixtureEntityBin.Rsa.GrantDetailsTransactions.Load();
            FixtureEntityBin.Rsa.GrantDetailsOverrides.Load();
            FixtureEntityBin.Rsa.GrantDetailsCancellations.Load();
        }

        [Test]
        public void RsaRsEventTest()
        {
            FixtureEntityBin.RsaRsEvent.TransactionDetails.Load();
        }
    }
}
