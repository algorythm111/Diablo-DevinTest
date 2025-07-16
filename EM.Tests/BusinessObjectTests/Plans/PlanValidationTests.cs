using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Validation;
using EM.BusinessLogic.Securities;
using EM.Entities;
using EM.Entities.Repositories.Validation;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Plans
{
    public class PlanValidationTests : BaseTest
    {
        private readonly IPlanValidationRepository _planValidationRepository = Substitute.For<IPlanValidationRepository>();
        private readonly IFeatureRepository _featureRepository = Substitute.For<IFeatureRepository>();
        private readonly IOracleContext _oracelContext = Substitute.For<IOracleContext>();

        public PlanValidationTests()
        {
            _planValidationRepository.ValidateEnablePiuFlag(Arg.Any<int>(), Arg.Any<bool>()).Returns(true);
            _planValidationRepository.ValidatePiuDistributionMethod(Arg.Any<StockIncentivePlan>()).Returns(true);
            _planValidationRepository.IsDuplicateGrantNumber(Arg.Any<string>(), Arg.Any<int>()).Returns(false);
            _planValidationRepository.IsCompanyLevelGrantNumber(Arg.Any<int>()).Returns(false);
            _planValidationRepository.ValidateMergingAndAcquisation(Arg.Any<StockIncentivePlan>()).Returns(true);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidatePlanPassTest()
        {
            // setup
            var plan = MakeGoodPlan();

            // test
            var validation = plan.Validate(_planValidationRepository);

            // assert
            Assert.True(validation.IsValid);
            Assert.Empty(validation.Errors);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidatePlanFailTest()
        {
            // setup
            var plan = new StockIncentivePlan();
            plan.GrantNumberLevel = GrantNumberLevel.Plan;
            plan.Security = null;
            plan.PlanName = "";
            plan.PlanExpirationYears = -5;
            plan.PlanLevelNextGrantNumber = -5;
            plan.PlanLevelGrantPrefix = "";
            plan.PlanlevelGrantSuffix = "";
            plan.CompanyPlanId = "";

            // test
            var validation = plan.Validate(_planValidationRepository);

            // assert
            Assert.False(validation.IsValid);
            Assert.Equal(5, validation.Errors.Count);
            Assert.Contains(validation.Errors, x => x.ErrorMessage == "'Plan Name' must not be empty.");
            Assert.Contains(validation.Errors, x => x.ErrorMessage == "'Security' must not be empty.");
            Assert.Contains(validation.Errors, x => x.ErrorMessage == "'Plan Expiration Years' must be greater than '0'.");
            Assert.Contains(validation.Errors, x => x.ErrorMessage == "'Plan Level Next Grant Number' must be greater than or equal to '0'.");
            Assert.Contains(validation.Errors, x => x.ErrorMessage == "Grant number -5 is less than the highest exiting grant number. Please enter a grant number that is greater than 0."
);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidatePlanProfitInterestFailTest()
        {
            // setup
            var plan = MakeGoodPlan();
            plan.EnablePiu = true;
            plan.PiuDistributionMethod = PiuDistributionMethod.Unspecified;

            IPlanValidationRepository planValidationRepository = Substitute.For<IPlanValidationRepository>();
            planValidationRepository.ValidateEnablePiuFlag(Arg.Any<int>(), plan.EnablePiu).Returns(true);
            planValidationRepository.ValidateMergingAndAcquisation(Arg.Any<StockIncentivePlan>()).Returns(true);

            // test
            var validation = plan.Validate(planValidationRepository);

            // assert
            Assert.False(validation.IsValid);
            Assert.Single(validation.Errors);
            Assert.Contains(validation.Errors, x => x.ErrorMessage == "Distribution method under the Profit Interest tab can not be blank");
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateEnablePiuFailTest()
        {
            // setup
            var plan = MakeGoodPlan();
            plan.EnablePiu = false;

            IPlanValidationRepository planValidationRepository = Substitute.For<IPlanValidationRepository>();
            planValidationRepository.ValidatePiuDistributionMethod(plan).Returns(true);
            planValidationRepository.ValidateMergingAndAcquisation(Arg.Any<StockIncentivePlan>()).Returns(true);

            // test
            var validation = plan.Validate(planValidationRepository);

            // assert
            Assert.False(validation.IsValid);
            Assert.Single(validation.Errors);
            Assert.Contains(validation.Errors, x => x.ErrorMessage == "Please delete PIU’s associated with this plan before unchecking the Enable PIU flag.");
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateMergingAndAcquisation_ShouldReturnTrue_WhenMergingDisabled()
        {
            // Arrange
            var plan = new StockIncentivePlan { EnableMergingAndAcquisation = false };
            var _repository = new PlanValidationRepository(_oracelContext, _featureRepository);

            // Act
            var result = _repository.ValidateMergingAndAcquisation(plan);

            // Assert
            Assert.True(result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateMergingAndAcquisation_ShouldReturnFalse_WhenFeatureDisabled()
        {
            // Arrange
            var plan = new StockIncentivePlan { EnableMergingAndAcquisation = true, Id = 1 };
            _featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), Arg.Any<decimal>()).Returns(new IsFeatureEnabledResult
            (
                 new Feature(), false, false, new List<int>()
            ));
            var _repository = new PlanValidationRepository(_oracelContext, _featureRepository);

            // Act
            var result = _repository.ValidateMergingAndAcquisation(plan);

            // Assert
            Assert.False(result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateMergingAndAcquisation_ShouldReturnFalse_WhenPlanIdIsNotZero()
        {
            // Arrange
            var plan = new StockIncentivePlan { EnableMergingAndAcquisation = true, Id = 1 };
            _featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), Arg.Any<decimal>()).Returns(new IsFeatureEnabledResult
            (
                new Feature(), true, false, new List<int>()
            ));
            var _repository = new PlanValidationRepository(_oracelContext, _featureRepository);

            // Act
            var result = _repository.ValidateMergingAndAcquisation(plan);

            // Assert
            Assert.False(result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateMergingAndAcquisation_ShouldReturnTrue_WhenFeatureEnabledAndPlanIdIsZero()
        {
            // Arrange
            var plan = new StockIncentivePlan { EnableMergingAndAcquisation = true, Id = 0 };
            _featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), Arg.Any<decimal>()).Returns(new IsFeatureEnabledResult
            (
                new Feature(), true, false, new List<int>()
            ));
            var _repository = new PlanValidationRepository(_oracelContext, _featureRepository);

            // Act
            var result = _repository.ValidateMergingAndAcquisation(plan);

            // Assert
            Assert.True(result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DuplicateReserveShareTest()
        {
            var plan = MakeGoodPlan();
            var rs1 = new ReserveShares
            {
                AsOfDate = new DateTime(2016, 1, 1),
                Comment = "test",
                Shares = 5
            };
            var rs2 = new ReserveShares
            {
                AsOfDate = new DateTime(2016, 1, 1),
                Comment = "test",
                Shares = 5
            };
            plan.ReserveShares.Add(rs1);
            plan.ReserveShares.Add(rs2);

            var validator = new StockIncentivePlanValidator(_planValidationRepository);
            var result = validator.Validate(plan);

            Assert.False(result.IsValid);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DuplicateReserveShareParameterTest()
        {
            var plan = MakeGoodPlan();
            var rsp1 = new ReserveSharesParameter
            {
                AsOfDate = new DateTime(2016, 1, 1),
                AwardType = AwardType.RSA,
                ApplyMaximumPerformanceFactor = false,
                ReturnPerformanceCancellations = false,
                RoundingRule = RoundingRule.Down,
                ReserveFactor = 5
            };
            var rsp2 = new ReserveSharesParameter
            {
                AsOfDate = new DateTime(2016, 1, 1),
                AwardType = AwardType.RSA,
                ApplyMaximumPerformanceFactor = true,
                ReturnPerformanceCancellations = true,
                RoundingRule = RoundingRule.Up,
                ReserveFactor = 99
            };

            plan.ReserveSharesParameters.Add(rsp1);
            plan.ReserveSharesParameters.Add(rsp2);

            var validator = new StockIncentivePlanValidator(_planValidationRepository);
            var result = validator.Validate(plan);

            Assert.False(result.IsValid);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ReserveShareValidatorTest()
        {
            var rs = new ReserveShares
            {
                AsOfDate = new DateTime(2016, 1, 1),
                Comment = "test",
                Shares = 0 // this should blow up
            };

            var validator = new ReserveSharesValidator();
            var result = validator.Validate(rs);
            Assert.False(result.IsValid);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ReserveShareItemValidatorTest()
        {
            var plan = MakeGoodPlan();
            plan.ReserveShares = new List<ReserveShares>{
                new ReserveShares
                {
                    AsOfDate = new DateTime(2016, 1, 1),
                    Comment = "test",
                    Shares = -1
                }
            };

            var validator = new StockIncentivePlanValidator(_planValidationRepository);
            var result = validator.Validate(plan);
            Assert.False(result.IsValid);
            Assert.Contains("'Shares' must be greater than or equal to '0'.", result.Errors.Select(e => e.ErrorMessage));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ReserveShareParameterValidationTest()
        {
            var rsp = new ReserveSharesParameter
            {
                AsOfDate = new DateTime(2016, 1, 1),
                AwardType = AwardType.RSA,
                ApplyMaximumPerformanceFactor = false,
                ReturnPerformanceCancellations = false,
                RoundingRule = RoundingRule.Down,
                ReserveFactor = 0 // this should blow up
            };

            var validator = new ReserveSharesParameterValidator();
            var result = validator.Validate(rsp);
            Assert.False(result.IsValid);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GrantNamingRuleValidationTest()
        {

            var namingRule = new GrantNamingRule
            {
                AwardType = AwardType.CPSUB,
                Prefix = "123456789",
                Suffix = "123456789"
            };

            var validator = new GrantNamingRuleValidator();
            var result = validator.Validate(namingRule);

            Assert.False(result.IsValid);
            Assert.Equal(2, result.Errors.Count);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Prefix' must be between 0 and 5 characters. You entered 9 characters.");
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Suffix' must be between 0 and 5 characters. You entered 9 characters.");
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void PlanProvisionValidator()
        {
            var provision = new PlanProvision
            {
                ExpirationDays = -1,
                ExpirationMonths = -1,
                ExpirationYears = -1,
                AllowEarlyExercise = false,
                AwardType = AwardType.CRSU,
                RequireExerciseApproval = false
            };

            var validator = new PlanProvisionValidator();
            var result = validator.Validate(provision);
            Assert.False(result.IsValid);
            Assert.Equal(3, result.Errors.Count);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Expiration Days' must be greater than or equal to '0'.");
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Expiration Months' must be greater than or equal to '0'.");
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Expiration Years' must be greater than or equal to '0'.");
        }

        private StockIncentivePlan MakeGoodPlan()
        {
            var plan = new StockIncentivePlan();
            plan.Id = 5;
            plan.PlanName = "test";
            plan.PlanExpirationYears = 5;
            plan.GrantNumberLevel = GrantNumberLevel.Plan;
            plan.PlanLevelGrantPrefix = "";
            plan.PlanlevelGrantSuffix = "";
            plan.CompanyPlanId = "";
            plan.GrantNumberPrefixLevel = GrantNumberLevel.OptionType;
            plan.GrantNumberSuffixLevel = GrantNumberLevel.OptionType;
            plan.PlanLevelNextGrantNumber = 1;
            plan.Security = new Security { Id = 2, OriginalPrice = 5, TickerSymbol = "FOO" };
            plan.ReleaseTerm = new ReleaseTerm { ReleaseDate = new DateTime(2012, 1, 1) };
            plan.PiuDistributionMethod = PiuDistributionMethod.Stock;

            return plan;
        }



    }
}
