using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class RSUTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateRSUTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#rsudummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSU();
            var award = (RSU)gen.CreateDummyRestrictedAward(equityHolderId, companyId,uid, baseAward);
            award.PurchasePrice = 10;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);

                var reload = (RSU)AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(award.GrantStatus, reload.GrantStatus);
                Assert.Equal(award.SharesGranted, reload.SharesGranted);
                Assert.Equal(award.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(award.AwardNumber, reload.AwardNumber);
                Assert.Equal(award.AwardType, reload.AwardType);
                Assert.Equal(award.CancelledShares, reload.CancelledShares);
                Assert.Equal(award.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(award.GrantDate, reload.GrantDate);
                Assert.Equal(award.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(award.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(award.PlanId, reload.PlanId);
                Assert.Equal(award.SharesGranted, reload.ShareBalance); // not identical fields on purpose
                Assert.NotEqual(0, reload.VestingScheduleId);
                Assert.Equal(award.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(award.VestingStopDate, reload.VestingStopDate);
                Assert.Equal(award.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(award.PurchasePrice, reload.PurchasePrice);
                Assert.Equal(award.DividendEquivalentType, reload.DividendEquivalentType);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RSUValidationTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#valdummy#";
            int equityHolderId = 1397756; // james cahill
            int companyId = 106371; // abcc
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSU();
            var award = (RSU)gen.CreateDummyRestrictedAward(equityHolderId, companyId,uid, baseAward);
            var validator = new RSUValidator(AwardValidationRepository);

            try
            {
                // validate pre-save
                var result = validator.Validate(award);
                Assert.Equal(true, result.IsValid);

                // validate post-save
                var save = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, save.Successful);
                var id = save.CreatedIds.First();

                var reload = (RSU)AwardRepository.GetRestrictedAward(companyId, id);
                result = validator.Validate(reload);
                Assert.Equal(true, result.IsValid);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

    }
}
