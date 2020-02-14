using EM.BusinessLogic.Plans.Enums;
using EM.DTO.Plans;
using EM.Services.Mappings.FromDTO.Plans;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class RoundingRuleMappingTests
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void MapRoundingRuleFromDTOTest()
        {
            var dto = new RoundingRuleDefinitionDTO();
            dto.RoundingCategory = "Share Payment";
            dto.RoundingRule = "Down";
            dto.RoundingResidualTreatment = "Pay Out";

            var rule = ReversePlanEnumMapping.MapRoundingRule(dto.RoundingRule, dto.DisplayName);

            Assert.Equal(RoundingRule.Down,rule);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void MapRoundingRuleFromDTONoDisplayNameTest()
        {
            var dto = new RoundingRuleDefinitionDTO();
            dto.RoundingCategory = "Share Payment";
            dto.RoundingRule = "Down";
            dto.RoundingResidualTreatment = "Pay Out";

            var rule = ReversePlanEnumMapping.MapRoundingRule(dto.RoundingRule);

            Assert.Equal(RoundingRule.Down, rule);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void MapRoundingResidualFromDTOTest()
        {
            var dto = new RoundingRuleDefinitionDTO();
            dto.RoundingCategory = "Share Payment";
            dto.RoundingRule = "Down";
            dto.RoundingResidualTreatment = "Pay Out";

            var residual = ReversePlanEnumMapping.MapRoundingResidualTreatment(dto.RoundingResidualTreatment, dto.DisplayName);

            Assert.Equal(RoundingResidualTreatment.PayOut, residual);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void MapRoundingResidualFromDTONoDisplayNameTest()
        {
            var dto = new RoundingRuleDefinitionDTO();
            dto.RoundingCategory = "Share Payment";
            dto.RoundingRule = "Down";
            dto.RoundingResidualTreatment = "Pay Out";

            var residual = ReversePlanEnumMapping.MapRoundingResidualTreatment(dto.RoundingResidualTreatment);

            Assert.Equal(RoundingResidualTreatment.PayOut, residual);
        }
    }
}
