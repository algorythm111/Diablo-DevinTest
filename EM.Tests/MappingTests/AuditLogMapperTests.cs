using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;
using EM.Services.Mappings;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class AuditLogMapperTests
    {
        public AuditLogMapperTests()
        {
            AutoMapperConfiguration.Configure();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        private void AuditTabCountMappingTest()
        {
            var bo = new AuditTabCount {NodeId = 2, Count = 50};
            var dto = Mapper.Map<AuditTabCountDTO>(bo);
            Assert.NotNull(dto);
            Assert.Equal(bo.NodeId, dto.NodeId);
            Assert.Equal(bo.Count, dto.Count);
        }


    }
}