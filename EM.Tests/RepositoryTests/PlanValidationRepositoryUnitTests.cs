using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using EM.BusinessLogic.Plans;
using EM.Entities.Repositories.Validation;
using EM.Entities.Repositories;
using Microsoft.Extensions.Logging;

namespace EM.Tests.RepositoryTests
{
    public class PlanValidationRepositoryUnitTests : BaseTest
    {

        [Trait("TestCategory", "UnitTest")]
        [Theory]
        [InlineData(true, PiuDistributionMethod.Cash)]
        [InlineData(false, PiuDistributionMethod.Unspecified)]
        public void ValidatePlanEnablePiuPassTest(bool enablePiu, PiuDistributionMethod piuDistributionMethod)
        {
            // setup
            var plan = new StockIncentivePlan();
            plan.EnablePiu = enablePiu;
            //If EnablePiu is false than there is no validation for PiuDistributionMethod
            plan.PiuDistributionMethod = piuDistributionMethod;

            var featureRepository = Substitute.For<IFeatureRepository>();
            featureRepository.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, plan.CompanyId)
                .Returns(new IsFeatureEnabledResult(default, true, default, default));

            var uut = Substitute.ForPartsOf<PlanValidationRepository>(null, featureRepository);

            // test
            var result = uut.ValidatePiuDistributionMethod(plan);

            // assert
            Assert.True(result);
        }
    }
}
