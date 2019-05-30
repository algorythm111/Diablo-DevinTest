using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    /// <summary>
    /// Tests assumes that
    ///  * There is a participant with system id = 3737035, Calresien, J236300
    ///  https://beta.easiadmin.com/em/Administration/Participants/Detail/3737035#/Profile
    ///  * This participants has at least one grant
    ///  * This participants has at least one transaction
    /// </summary>
    public class ParticipantActionsLinks : BaseDiabloTest
    {
        private ParticipantDetailsProfile profile;

        [SetUp]
        public void SetUp()
        {
            profile = new ParticipantDetailsProfile(Driver, TestData.EquityHolderId.Lcalresien, SecuredPage);
        }


        /// <summary>
        /// Participants Pages Links Validation Test
        /// 
        /// Access existing ppt	
        /// Validate links on page by going to Actions View Grants  
        /// * End up on the Grants Screen Filtered for that participant
        /// validate all links in page by going to Actions View Transactions 
        /// * links move to transactions page filtered for that participant.
        /// 
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantDetailsGrantsLinkTest_TC15769()
        {
            var page = profile.Load();
            var expected = page.ParticipantId;

            var grants = ParticipantDetailsActions.ViewGrants();
            Assert.That(grants.Grid.Count, Is.GreaterThan(0));
            foreach (var actual in grants.Grid.GetColumn(GrantsList.Column.ParticipantId))
            {
                Assert.That(actual, Is.EqualTo(expected));
            }
        }

        [Test]
        [Priority(2)]
        public void ParticipantDetailsTransactionsLinkTest_TC15769()
        {
            var page = profile.Load();
            var expected = page.ParticipantId;

            var transactions = ParticipantDetailsActions.ViewTransactions();
            Assert.That(transactions.Grid.Count, Is.GreaterThan(0));
            foreach (var actual in transactions.Grid.GetColumn(EquityTransactionsList.Column.ParticipantId))
            {
                Assert.That(actual, Is.EqualTo(expected));
            }
        }
    }
}