using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class PerformanceOptionTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeletePerformanceOptionTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#perfoptdeletedummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            var baseAward = new PNQ();
            var award = (PNQ)gen.CreateDummyPerfOption(equityHolderId, companyId,uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = (PNQ)AwardRepository.GetPerformanceStockOption(companyId, id);

                result = reload.Delete(AwardRepository, companyId, userId);
                Assert.Equal(true, result.Successful);

                var records = Database.BS__EMS_OPTION_GRANTS.Count(x => x.GRANTID == id);
                Assert.Equal(0, records);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationPerfScheduleTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new PNQ();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake 
            award.PerformanceScheduleId = 5; // this should kill it
            award.VestingStartDate = award.GrantDate;
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.GrantPrice = 1;
            award.EquityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderCompanyInfo =
                    new EquityHolderCompanyInfo
                    {
                        Relationship = EquityHolderRelationship.Employee,
                        HireDate = new DateTime(2005, 1, 1),
                        TerminationDate = new DateTime(2015, 1, 1)
                    }
            };
            award.PerformanceCycleSegments.Clear();
            award.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                BankedSharesForCycle = 0,
                CycleBeginDate = award.GrantDate.AddDays(1),
                CycleEndDate = award.GrantDate.AddYears(4),
                CycleIncrementalShares = 0,
                CycleNumber = 1,
                CycleSharesCancelled = 0,
                CycleTargetShares = award.SharesGranted,
                PercentSharesGranted = 100,
                Time = 5,
                Unit = "D",
                PerformanceMetricSegments = new List<PerformanceMetricSegment>()
                {
                    new PerformanceMetricSegment()
                    {
                        ActualPerformanceFactor= 0,
                        MaximumPerformanceFactor = 125,
                        MinimumPerformanceFactor = 5,
                        MetricName = "foofoo",
                        MetricIncrementalShares = 0,
                        MetricCancelledShares = 0,
                        MetricTargetShares = award.SharesGranted,
                        MetricNumber = 1,
                        PercentOfCycleSegmentShares = 100
                    }
                }
            });

            var validator = new PerformanceStockOptionValidator<PNQ>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Performance schedule not within the vesting schedule", result.Errors[0].ErrorMessage);
        }

    }
}
