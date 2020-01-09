using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using Xunit;
using Xunit.Sdk;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class OverrideTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        public void SaveOptionOverridesTest()
        {
            var gen = new AwardDataGenerator();
            string uid = "#dummyoverride#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            award.FairValueOverrides.Add(new OptionFairValueOverride
            {
                AsOfDate = new DateTime(2016,1,1),
                DividendRate = 5,
                FairValue = null,
                MarketPriceAtGrant = 90
            });
            award.ExpenseOverrides.Add(new ExpenseOverride
            {
                AsOfDate = new DateTime(2016,1,1),
                CommonEquivalentExpenseToDate = 5
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride
            {
                AsOfDate = new DateTime(2016,1,1),
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = new DateTime(2015,1,1),
                ServicePeriodEndDate = new DateTime(2017,1,1)
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride
            {
                AllVestingYears = true,
                StatisticalForfeiturePercentage = 5
            });

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                var reloadedAward = AwardRepository.GetStockOption(companyId, result.CreatedIds.First());

                Assert.Equal(award.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reloadedAward.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(award.FairValueOverrides.First().DividendRate, reloadedAward.FairValueOverrides.First().DividendRate);
                Assert.Equal(award.FairValueOverrides.First().FairValue, reloadedAward.FairValueOverrides.First().FairValue);
                Assert.Equal(award.FairValueOverrides.First().MarketPriceAtGrant, reloadedAward.FairValueOverrides.First().MarketPriceAtGrant);
                Assert.Equal(award.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reloadedAward.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(award.ServicePeriodOverrides.First().ServicePeriodBeginDate, reloadedAward.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(award.ServicePeriodOverrides.First().ServicePeriodEndDate, reloadedAward.ServicePeriodOverrides.First().ServicePeriodEndDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllVestingYears, reloadedAward.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(award.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reloadedAward.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId,equityHolderId, uid, Database);
            }

        }

        [Fact]
        public void UpdateOptionOverrideTest()
        {
            
        }

        [Fact]
        public void SaveRSOverridesTest()
        {

        }

        [Fact]
        public void UpdateRSOverrideTest()
        {

        }

 

        private IRestrictedAward CreateAward(int equityHolderId)
        {
            var award = new RSA();
            award.AwardNumber = "#overridersdummy#";
            award.AccountingCreateDate = new DateTime(2016, 1, 1);
            award.GrantDate = new DateTime(2016, 1, 1);
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.PurchasePrice = 1;
            award.VestingTemplateId = 105117; // 4 year 1 yr cliff
            award.EquityHolder = new EquityHolder { Id = equityHolderId };
            award.VestingStartDate = new DateTime(2016, 1, 1);
            award.VestingStopDate = new DateTime(2020, 1, 1);
            return award;
        }


    }
}
