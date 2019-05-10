using EM.BusinessLogic.Awards;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using EM.BusinessLogic.Equityholders;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    /// <summary>
    /// Editing pending grant
    /// </summary>
    [Priority(2)]
    public class EditGrantPending : BaseDiabloTest
    {
        private GrantDetailsProfile page;

        private string shares;
        private string price;

        EquityHolder equityHolder;
        private IAward award;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateISO(equityHolder.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, false);
        }

        [SetUp]
        public void SetUp()
        {
            // test params
            shares = StaticRandom.GetIntAsString(100, 1000);
            price = StaticRandom.GetIntAsString(100, 1000);

            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
        }

        /// <summary>
        /// Existing grant: Can change shares granted while pending
        /// 
        /// Can change shares granted while pending	
        /// Saved
        /// </summary>
        [Test]
        public void CanChangeSharesGrantedWhilePending_TC15787()
        {
            page.EnterSharesGranted(shares);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.SharesGranted, Is.EqualTo(shares));
        }

        /// <summary>
        /// Existing grant: Can edit grant price
        /// 
        /// Can edit grant price	
        /// Saved
        /// 
        /// ??? Is this test cases for pending grant? 
        /// Active grants are already covered by TC16460, TC16461 and others
        /// </summary>
        [Test]
        public void CanEditGrantPrice_TC15788()
        {
            page.EnterGrantPrice(price);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantPrice, Is.EqualTo(price));
        }

        /// <summary>
        /// Edit existing grant: grant comment
        /// 
        /// Confirm ability to save, confirm 250 character limit
        /// saved
        /// </summary>
        [Test]
        public void CannotSaveGrantWhenCommentExceedsLimmit_TC15805()
        {
            page.EnterGrantComment(new string('*', 251));
            var alert = GrantDetailsActions.SaveExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Comment"));
        }

        [Test]
        public void CanSaveGrantComment_TC15805()
        {
            var value = new string('*', 250);
            page.EnterGrantComment(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantComment, Is.EqualTo(value));
        }
    }
}

