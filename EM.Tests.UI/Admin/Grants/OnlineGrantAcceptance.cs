using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class OnlineGrantAcceptance : BaseDiabloTest
    {
        StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [Priority(1)]
        [Category(TestCategory.NonTdaPortal)]
        [TestCase(16040, AwardType.RSP, GrantActionSetup.AcceptanceRequested, GrantActionStatus.Pending, true)]
        [TestCase(24154, AwardType.RSA, GrantActionSetup.AcceptanceRequested, GrantActionStatus.Pending, true)]
        [TestCase(24171, AwardType.RSP, GrantActionSetup.AcceptanceRequested, GrantActionStatus.Pending, true)]
        [TestCase(24188, AwardType.RSU, GrantActionSetup.AcceptanceRequired, GrantActionStatus.Pending, true)]
        [TestCase(24205, AwardType.CRSU, GrantActionSetup.AcceptanceEnforced, GrantActionStatus.Accepted, true)]
        [TestCase(24222, AwardType.PSSM, GrantActionSetup.AcceptanceRequested, GrantActionStatus.Pending, false)]
        [TestCase(24241, AwardType.PSUM, GrantActionSetup.Acknowledgement, GrantActionStatus.Pending, false)]
        [TestCase(24260, AwardType.CPSUM, GrantActionSetup.AcceptanceEnforced, GrantActionStatus.Accepted, false)]
        public void AcceptGrant(int TC, AwardType awardType, GrantActionSetup grantActionSetup, GrantActionStatus grantActionStatus, bool acceptFromAdmin)
        {
            var grantPackageCode = TestData.GrantPackageCode.Officers;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionSetup = grantActionSetup;
            award.GrantActionStatus = grantActionStatus;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetails = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            if (acceptFromAdmin)
            {
                grantDetails.Load();
                var modal = GrantDetailsActions.ViewGrantPackage();
                if (grantActionStatus != GrantActionStatus.Accepted)
                {
                    Assert.That(modal.TakeGrantActionForParticiapntDisplayed, Is.True);
                    modal = modal.AcceptForParticipant();
                }
                else
                {
                    Assert.That(modal.TakeGrantActionForParticiapntDisplayed, Is.False);
                }
                modal.Exit();
            }
            else
            {
                var portal = new PortalTest(Driver2, account);
                var portfolio = portal.Portfolio.Load();
                var grant = portfolio.GetGrant(award.AwardNumber);

                if (grantActionStatus != GrantActionStatus.Accepted)
                {
                    Assert.That(grant.AcceptDisplayed, Is.True);
                    portfolio.Accept(award.AwardNumber, equityHolder.LastName);
                }
                else
                {
                    Assert.That(grant.AcceptDisplayed, Is.False);
                }
            }
            Assert.That(grantDetails.Load().GrantActionStatusAsEnum, Is.EqualTo(GrantActionStatus.Accepted));
        }
    }
}
