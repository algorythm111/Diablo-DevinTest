using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.Tests.Fixtures;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class DocumentManagementMapperTests
    {
        public DocumentManagementMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PackageMapperTest()
        {
            var dto = new PackageDTO()
            {
                Description = "Package to test mapping",
                Name = "Mapping Test Package",
                Type = nameof(PackageType.GrantAcceptance),
            };
            var package = Mapper.Map<IPackage>(dto);
            Assert.NotNull(package);
            Assert.IsType<GrantAcceptance>(package);
            Assert.NotNull(package.Documents);
            Assert.NotEmpty(package.Documents);
            Assert.NotNull(package.Recipients);
            Assert.Contains(package.Recipients, x => x is Dynamic);
            Assert.Contains(package.Recipients, x => x is CompanyContact);
            Assert.Contains(package.Recipients.Where(x => x is Dynamic).SelectMany(x => (x as Dynamic).Links), x => x is StockOption);
        }
    }
}
