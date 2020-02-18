using System.Collections.Generic;
using Xunit;

namespace EM.Tests.RepositoryTests.FilterTests
{
    public class AwardFilterTests : BaseTest
    {

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestId()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("id", new List<string> { "7461720", "7461722", "7461413" });
            var items = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
            Assert.True(items.Count == 3);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestEquityHolderCode()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolder.equityHolderCode", new List<string> { "a" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestAwardNumber()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("awardNumber", new List<string> { "1001" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestAwardType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("awardType", new List<string> { "ISO" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestGrantDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantDate", new List<string> { "1/21/2010" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestGrantPrice()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantPrice", new List<string> { "10" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestGrantStatus()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantStatus", new List<string> { "Active" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestMarketPriceAtAward()
        {
            int companyId = 116772; // INTUIT INC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("marketPriceAtAward", new List<string> { "60.44" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSharesGranted()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesGranted", new List<string> { "1000" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestPlanName()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("planName", new List<string> { "RSA Reg" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSharesScheduledToVest()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesScheduledToVest", new List<string> { "1000" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestExercisedShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("exercisedShares", new List<string> { "100" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSharesReleased()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesReleased", new List<string> { "100" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestCancelledShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("cancelledShares", new List<string> { "1000" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestUnvestedShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("unvestedShares", new List<string> { "1000" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestShareBalance()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("shareBalance", new List<string> { "1000" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestExercisableShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("exercisableShares", new List<string> { "1000" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestEmployeeAwardAccountingMethod()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("employeeAwardAccountingMethod", new List<string> { "Fixed" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestAccountingCreateDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("accountingCreateDate", new List<string> { "1/1/2016" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestRetirementEligibilityDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("retirementEligibilityDate", new List<string> { "12/15/2036" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSystemEntryDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("systemEntryDate", new List<string> { "1/26/2015 11:49:00 AM" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestGrantActionSetup()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantActionSetup", new List<string> { "None" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestGrantActionStatus()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantActionStatus", new List<string> { "Pending" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestGrantPackageCode()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantPackageCode", new List<string> { "RDOM" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSpecialInstructions()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("specialInstructions", new List<string> { "Special Process" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestExpenseStartType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("expenseStartType", new List<string> { "Grant Date" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestVestingStartDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("vestingStartDate", new List<string> { "1/1/2013" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestAwardSuspensionType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("awardSuspensionType", new List<string> { "Other" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSuspenseEffectiveDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("suspenseEffectiveDate", new List<string> { "1/21/2016" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSuspenseReleaseDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("suspenseReleaseDate", new List<string> { "1/21/2016" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestOptionExpirationDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("optionExpirationDate", new List<string> { "1/21/2015" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestFmvAtGrant()
        {
            int companyId = 116772; // INTUIT INC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("fmvAtGrant", new List<string> { "60.44" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestMarketPrice()
        {
            int companyId = 116772; // INTUIT INC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("marketPrice", new List<string> { "60.44" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSupportsEarlyExercise()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("supportsEarlyExercise", new List<string> { "Y" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestExerciseRequiresApproval()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("exerciseRequiresApproval", new List<string> { "Y" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestReleaseDateAfterDeferral()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("releaseDateAfterDeferral", new List<string> { "1/21/2016" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestReleaseAtTermination()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("releaseAtTermination", new List<string> { "Y" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestOpted83bElection()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("opted83bElection", new List<string> { "Y" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestFilingDate83b()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("filingDate83b", new List<string> { "1/21/2016" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestPerformanceType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("performanceType", new List<string> { "Performance" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestMinimumPerformanceFactor()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("minimumPerformanceFactor", new List<string> { "0" });
            var equityholders = AwardRepository.GetPerformanceStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestMaximumPerformanceFactor()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("maximumPerformanceFactor", new List<string> { "150" });
            var equityholders = AwardRepository.GetPerformanceStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestPerformanceSchedule()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("performanceSchedule", new List<string> { "one year cliff" });
            var equityholders = AwardRepository.GetPerformanceStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestTargetSharesGranted()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("targetSharesGranted", new List<string> { "1000" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestIncrementalShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("incrementalShares", new List<string> { "500" });
            var equityholders = AwardRepository.GetPerformanceStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestActualSharesEarned()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("actualSharesEarned", new List<string> { "1000" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestSharesWithheldForTaxes()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesWithheldForTaxes", new List<string> { "0" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void OptionFilterTestFinalPerformanceFactor()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("finalPerformanceFactor", new List<string> { "125" });
            var equityholders = AwardRepository.GetStockOptions(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        // --------------------------------------------------------------------------------------------- RS

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestId()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("id", new List<string> { "5029956", "4212620", "4676613" });
            var items = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
            Assert.True(items.Count == 3);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestEquityHolderCode()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolder.equityHolderCode", new List<string> { "a" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestAwardNumber()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("awardNumber", new List<string> { "2895" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestAwardType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("awardType", new List<string> { "RSA" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestGrantDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantDate", new List<string> { "12/23/2010" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestGrantPrice()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantPrice", new List<string> { "10" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestGrantStatus()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantStatus", new List<string> { "Active" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestMarketPriceAtAward()
        {
            int companyId = 116772; // INTUIT INC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("marketPriceAtAward", new List<string> { "60.44" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSharesGranted()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesGranted", new List<string> { "1000" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestPlanName()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("planName", new List<string> { "RSA Reg" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSharesScheduledToVest()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesScheduledToVest", new List<string> { "1000" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestExercisedShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("exercisedShares", new List<string> { "100" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSharesReleased()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesReleased", new List<string> { "100" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestCancelledShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("cancelledShares", new List<string> { "5000" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestUnvestedShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("unvestedShares", new List<string> { "1000" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Ignore")]
        public void AwardFilterTestShareBalance()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("shareBalance", new List<string> { "1000" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestExercisableShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("exercisableShares", new List<string> { "1000" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestEmployeeAwardAccountingMethod()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("employeeAwardAccountingMethod", new List<string> { "Fixed" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestAccountingCreateDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("accountingCreateDate", new List<string> { "1/1/2016" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestRetirementEligibilityDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("retirementEligibilityDate", new List<string> { "12/25/2052" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSystemEntryDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("systemEntryDate", new List<string> { "6/27/2016 7:23:21 AM" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestGrantActionSetup()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantActionSetup", new List<string> { "None" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestGrantActionStatus()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantActionStatus", new List<string> { "Pending" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestGrantPackageCode()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantPackageCode", new List<string> { "RDOM" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSpecialInstructions()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("specialInstructions", new List<string> { "Special Process" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestExpenseStartType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("expenseStartType", new List<string> { "Grant Date" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestVestingStartDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("vestingStartDate", new List<string> { "1/1/2013" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestAwardSuspensionType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("awardSuspensionType", new List<string> { "Other" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSuspenseEffectiveDate()
        {
            int companyId = 115372; // Intuit
            var filters = new Dictionary<string, List<string>>();
            filters.Add("suspenseEffectiveDate", new List<string> { "4/15/2016" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSuspenseReleaseDate()
        {
            int companyId = 115372; // Intuit
            var filters = new Dictionary<string, List<string>>();
            filters.Add("suspenseReleaseDate", new List<string> { "1/2/2015" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestOptionExpirationDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("optionExpirationDate", new List<string> { "1/21/2015" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestFmvAtGrant()
        {
            int companyId = 116772; // INTUIT INC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("fmvAtGrant", new List<string> { "60.44" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestMarketPrice()
        {
            int companyId = 116772; // INTUIT INC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("marketPrice", new List<string> { "60.44" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSupportsEarlyExercise()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("supportsEarlyExercise", new List<string> { "Y" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestExerciseRequiresApproval()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("exerciseRequiresApproval", new List<string> { "Y" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestReleaseDateAfterDeferral()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("releaseDateAfterDeferral", new List<string> { "6/1/2014" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestReleaseAtTermination()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("releaseAtTermination", new List<string> { "Y" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestOpted83bElection()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("opted83bElection", new List<string> { "N" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestPerformanceType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("performanceType", new List<string> { "Performance" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestMinimumPerformanceFactor()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("minimumPerformanceFactor", new List<string> { "0" });
            var equityholders = AwardRepository.GetPerformanceRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestMaximumPerformanceFactor()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("maximumPerformanceFactor", new List<string> { "150" });
            var equityholders = AwardRepository.GetPerformanceRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestPerformanceSchedule()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("performanceSchedule", new List<string> { "4 year cliff" });
            var equityholders = AwardRepository.GetPerformanceRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestTargetSharesGranted()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("targetSharesGranted", new List<string> { "1000" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestIncrementalShares()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("incrementalShares", new List<string> { "500" });
            var equityholders = AwardRepository.GetPerformanceRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestActualSharesEarned()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("actualSharesEarned", new List<string> { "1000" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestSharesWithheldForTaxes()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesWithheldForTaxes", new List<string> { "0" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AwardFilterTestFinalPerformanceFactor()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("finalPerformanceFactor", new List<string> { "125" });
            var equityholders = AwardRepository.GetRestrictedAwards(companyId, 100, 1, filters);
            Assert.NotEmpty(equityholders);
        }



    }
}
