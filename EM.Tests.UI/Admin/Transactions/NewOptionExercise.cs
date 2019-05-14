using EM.BusinessLogic.Awards.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class NewOptionExercise : BaseDiabloTest
    {
        [Priority(100)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        public void NewOptionExercisePageShouldLoadWithBlankParticipant(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.BusinessObject.Id);
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var grantDetailsProfile = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage);
            grantDetailsProfile.Load();
            var newOptionExercise = GrantDetailsActions.NewOptionExercise();

            Assert.That(newOptionExercise.ParticipantSelected, Is.True, "ParticipantSelected");
            Assert.That(newOptionExercise.SelectedParticipant, Does.Contain(award.EquityHolder.EquityHolderCode));
            Assert.That(newOptionExercise.GrantFromStorage.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(newOptionExercise.GrantFromStorage.AwardType, Is.EqualTo(award.AwardType));

            newOptionExercise.SaveExerciseExpectingError();

            GrantsList.Load();
            var reopenedNewOptionExercisePage = NewOptionExercisePage.Load();
            Assume.That(reopenedNewOptionExercisePage.ParticipantSelected, Is.False, "ParticipantSelected");
        }

        [Test]
        [Priority(2)]
        public void ColumnsInGridOnNewOptionExercisePage_TC22947()
        {
            var award = AwardFactory.CreateAward(AwardType.NQSO, FixtureEntityBin.EquityHolder.BusinessObject.Id);
            award = TestTemporaryEntities.CreateAndGetAward(award);

            GrantsList.Load();
            var newOptionExercise = GrantsListActions.NewOptionExercise();
            newOptionExercise.SetParticipant(award.EquityHolder.EquityHolderCode);

            var itemHeaders = newOptionExercise.ItemHeaders;
            Assert.That(itemHeaders, Does.Contain("Grant Number"));
            Assert.That(itemHeaders, Does.Contain("Grant Type"));
            Assert.That(itemHeaders, Does.Contain("Grant Date"));
            Assert.That(itemHeaders, Does.Contain("Shares Granted"));
            Assert.That(itemHeaders, Does.Contain("Grant Price"));
            Assert.That(itemHeaders, Does.Contain("Shares Vested"));
            Assert.That(itemHeaders, Does.Contain("Shares Cancelled"));
            Assert.That(itemHeaders, Does.Contain("Shares Exercisable"));
        }
    }
}
