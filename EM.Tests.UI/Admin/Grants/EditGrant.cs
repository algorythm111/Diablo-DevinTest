using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    /// <summary>
    /// Existing grant readonly tests
    /// </summary>
    public class EditGrant : BaseDiabloTest
    {
        private GrantDetailsProfile grantDetailsProfile;
        private GrantDetailsOverrides grantDetailsOverrides;
        private GrantDetailsTransactions GrantDetailsTransactions;
        private EquityHolder equityHolder;
        private IAward award;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            award = AwardFactory.CreateISO(equityHolder.Id);
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            grantDetailsOverrides = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage);
            GrantDetailsTransactions = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage);
        }

        /// <summary>
        /// Existing grant: Cannot change name
        /// 
        /// Cannot change name	
        /// unable or blocked
        /// </summary>
        [Test]
        [Priority(2)]
        public void CannotChangeName_TC15782()
        {
            grantDetailsProfile.Load();
            Assert.True(grantDetailsProfile.NameReadonly);
        }

        /// <summary>
        /// Existing grant: Cannot change Participant ID
        /// 
        /// Cannot change Participant ID	
        /// unable or blocked
        /// </summary>
        [Test]
        [Priority(2)]
        public void CannotChangeParticipantId_TC15783()
        {
            grantDetailsProfile.Load();
            Assert.True(grantDetailsProfile.ParticipantIdReadonly);
        }

        /// <summary>
        /// Existing grant: Cannot change Grant Status
        /// 
        /// Cannot change Grant Status	
        /// unable or blocked
        /// </summary>
        [Test]
        [Priority(2)]
        public void CannotChangeGrantStatus_TC15784()
        {
            grantDetailsProfile.Load();
            Assert.True(grantDetailsProfile.GrantStatusReadonly);
        }

        /// <summary>
        /// Existing grant: Cannot change Sys Entry Date
        /// 
        /// Cannot change Sys Entry Date
        /// unable or blocked
        /// </summary>
        [Test]
        [Priority(2)]
        public void CannotChangeSysEntryDate_TC15785()
        {
            grantDetailsProfile.Load();
            Assume.That(grantDetailsProfile.SysEntryDateReadonly, Is.True, "Bug 32341:UX - Sys Entry Date should be readonly");
        }

        /// <summary>
        /// Existing grant: Cannot change Grant Type
        /// 
        /// Cannot change Grant Type	
        /// unable or blocked
        /// </summary>
        [Test]
        [Priority(2)]
        public void CannotChangeGrantType_TC15786()
        {
            grantDetailsProfile.Load();
            Assert.True(grantDetailsProfile.GrantTypeReadonly);
        }

        [Test]
        [Priority(2)]
        public void CannotEditMarketPrice_TC15789()
        {
            grantDetailsProfile.Load();
            Assert.True(grantDetailsProfile.MarketPriceAtGrantReadonly);
        }

        [Test]
        [Priority(2)]
        public void GrantDateCannotBeBeforeHireDate_TC15793()
        {
            grantDetailsProfile.Load();
            grantDetailsProfile.EnterGrantDate(equityHolder.AsOfDate.AddDays(-1));
            var alert = GrantDetailsActions.SaveExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Grant date cannot be before hire date"));
        }

        [Test]
        [Priority(2)]
        public void VestingStartDateMayBeBeforeGrantDate_TC15797()
        {
            var award = AwardFactory.CreateISO(equityHolder.Id);
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            var profile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var vestingStartDate = profile.GrantDateAsDateTime.AddDays(-7);
            profile.EnterVestingStartDate(vestingStartDate);
            GrantDetailsActions.SaveAndExit();
            profile.Load();
            Assert.That(profile.VestingStartDateAsDateTime, Is.EqualTo(vestingStartDate));
        }

        [Test]
        [Priority(2)]
        public void ViewGrantPackageFromGrantProfile_TC23716()
        {
            var award = AwardFactory.CreateISO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = TestData.GrantPackageCode.Officers;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            var grantPackageId = ApiClient.GetGrantPackageCodes().GrantPackageCodes.Single(kv => kv.Value == TestData.GrantPackageCode.Officers).Key;
            var documentName = ApiClient.GetGrantPackageDetails(grantPackageId).Documents.First().DocumentName;

            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var viewGrantPackageModal = GrantDetailsActions.ViewGrantPackage();
            Assert.That(viewGrantPackageModal.DocumentName, Is.EqualTo(documentName));
            Assert.That(viewGrantPackageModal.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(viewGrantPackageModal.GrantNumber, Is.EqualTo(award.AwardNumber));
        }

        [Test]
        [Priority(2)]
        public void GrantOverridesFairValueOverrideTrancheDateFit_TC36907()
        {
            var expectedVisibleHeaders = new[]
            {
                "As of Date",
                "Fair Value",
                "Volatility Rate",
                "Expected Term",
                "Market Price",
                "Risk Free Rate",
                "Dividend Rate",
                "Tranche Date",
            };
            grantDetailsOverrides.Load();
            grantDetailsOverrides.FairValuesGrid.ScrollToCenter();
            Assert.That(grantDetailsOverrides.FairValuesGrid.HeaderVisibleInViewport, Is.EquivalentTo(expectedVisibleHeaders));
        }
    }
}

