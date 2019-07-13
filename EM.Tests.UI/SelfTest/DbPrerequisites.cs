using EM.Tests.UI.Factory;
using EM.Tests.UI.TestBase;
using System;
using System.Linq;

namespace EM.Tests.UI.SelfTest
{
    //TODO don't use this class. Create data dynamically instead.
    public class DbPrerequisites : BaseSetup
    {
        public int OptionSharesId;
        public int AwardSharesId;
        public int ShareTestingId;
        public int OptionPlanId;
        public int AwardPlanId;
        public int PlanUpdateId;
        public int TransactionsPlanId;
        public int TransactPerformanceId;
        public int AutomationGoal2Id;
        string itemType;

        public DbPrerequisites()
        {
            // Securities
            itemType = "Security";
            var optionShares = Db.SecuritiesRepository.GetSecurityList(CompanyId).ToList().Where(x => x.SecurityName == TestData.SecurityName.OptionShares).ToList();
            if (optionShares.Count == 0)
            {
                var security = SecurityFactory.CreateSecurity(CompanyId);
                security.SecurityName = TestData.SecurityName.OptionShares;
                security.TickerSymbol = "STWD";
                var result = Db.SecuritiesRepository.SaveSecurity(security, 0, 0, 0);
                OptionSharesId = result.CreatedIds.First();
            }
            else
            {
                OptionSharesId = optionShares.First().Id;
                if (optionShares.Count > 1) ConsoleAlert(TestData.SecurityName.OptionShares);
            }
            var awardShares = Db.SecuritiesRepository.GetSecurityList(CompanyId).ToList().Where(x => x.SecurityName == TestData.SecurityName.AwardShares).ToList();
            if (awardShares.Count == 0)
            {
                var security = SecurityFactory.CreateSecurity(CompanyId);
                security.SecurityName = TestData.SecurityName.AwardShares;
                var result = Db.SecuritiesRepository.SaveSecurity(security, 0, 0, 0);
                AwardSharesId = result.CreatedIds.First();
            }
            else
            {
                AwardSharesId = awardShares.First().Id;
                if (awardShares.Count > 1) ConsoleAlert(TestData.SecurityName.AwardShares);
            }
            var shareTesting = Db.SecuritiesRepository.GetSecurityList(CompanyId).ToList().Where(x => x.SecurityName == TestData.SecurityName.ShareTesting).ToList();
            if (shareTesting.Count == 0)
            {
                var security = SecurityFactory.CreateSecurity(CompanyId);
                security.SecurityName = TestData.SecurityName.ShareTesting;
                security.TickerSymbol = "ABCD";
                var result = Db.SecuritiesRepository.SaveSecurity(security, 0, 0, 0);
                ShareTestingId = result.CreatedIds.First();
            }
            else
            {
                ShareTestingId = shareTesting.First().Id;
                if (shareTesting.Count > 1) ConsoleAlert(TestData.SecurityName.ShareTesting);
            }

            // Plans
            itemType = "Plans";
            var optionPlan = Db.PlanRepository.GetPlans(CompanyId).ToList().Where(x => x.PlanName == TestData.PlanName.OptionPlan).ToList();
            if (optionPlan.Count == 0)
            {
                var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, OptionSharesId);
                plan.PlanName = TestData.PlanName.OptionPlan;
                var result = Db.PlanRepository.CreatePlan(plan, CompanyId);
                OptionPlanId = result.CreatedPlanId;
            }
            else
            {
                OptionPlanId = optionPlan.First().Id;
                if (optionPlan.Count > 1) ConsoleAlert(TestData.PlanName.OptionPlan);
            }
            var awardPlan = Db.PlanRepository.GetPlans(CompanyId).ToList().Where(x => x.PlanName == TestData.PlanName.AwardPlan).ToList();
            if (awardPlan.Count == 0)
            {
                var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, AwardSharesId);
                plan.PlanName = TestData.PlanName.AwardPlan;
                var result = Db.PlanRepository.CreatePlan(plan, CompanyId);
                AwardPlanId = result.CreatedPlanId;
            }
            else
            {
                AwardPlanId = awardPlan.First().Id;
                if (awardPlan.Count > 1) ConsoleAlert(TestData.PlanName.AwardPlan);
            }
        }

        void ConsoleAlert(string message)
        {
            Console.WriteLine($"[TestDataAlert] Number of '{message}' from {itemType} list is more than 1");
        }
    }
}
