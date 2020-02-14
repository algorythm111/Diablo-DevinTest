using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class PerformanceRestrictedAwardTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeletePerformanceRSTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#perfrsdelete#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            var baseAward = new CPSUB();
            var award = (CPSUB)gen.CreateDummyPerformanceRestrictedAward(equityHolderId, companyId,uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = (CPSUB)AwardRepository.GetPerformanceRestrictedAward(companyId, id);

                result = reload.Delete(AwardRepository, companyId, userId);
                Assert.Equal(true, result.Successful);

                var records = Database.EMS_RS_AWARDS.Count(x => x.RSAWARDID == id);
                Assert.Equal(0, records);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }
    }
}
