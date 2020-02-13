using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using Xunit;
using EM.Tests.BusinessObjectTests.Awards;

namespace EM.Tests.DataGeneration
{
    public class DataGenerationTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SelfCleanupTests()
        {
            int companyId;
            using (var fab = new Fabricator(this))
            {
                Assert.NotNull(fab.Company);
                Assert.NotNull(fab.Plan);
                Assert.NotNull(fab.Security);
                fab.GeneratePerformanceRestrictedAward();
                fab.GenerateExercise();         
                companyId = fab.Company.Id;
            }

            // did it cleanup?
            var companycount = Database.Database.SqlQuery<int>("SELECT COUNT(*) FROM BS__EMS_COMPANY WHERE COMPANYID = :farts",companyId).First();
            Assert.True(companycount == 0);
        }


        public EquityHolder FindParticipantById(int participantID, int companyID)
        {

            //Sample participant 3852063
            //Sample company ID 106371
            var participant = this.EquityHolderRepository.FindById(participantID, companyID, DateTime.Today);

            return participant;
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public string GenerateNqsoWithDefaultValues()
        {
            IStockOption award;
            using (var fabricator = new Fabricator(this))
            {
                award = fabricator.GenerateOption();
            }
            return award.Id.ToString();
        }
        
        public string GenerateNewNqso()
        {
            var gen = new AwardDataGenerator();
            var uid = "#nqsodummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR"); //userId = 139135

            var baseAward = new NQSO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);

            return award.AwardNumber;
        }
    }
}
