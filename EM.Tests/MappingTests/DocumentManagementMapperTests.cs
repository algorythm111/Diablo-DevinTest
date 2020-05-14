using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.Services.Mappings;
using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class DocumentManagementMapperTests
    {
        public DocumentManagementMapperTests()
        {
            AutoMapperConfiguration.Configure();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PackageMapperTest()
        {
            var dto = new PackageDTO()
            {
                Description = "Package to test mapping",
                Name = "Mapping Test Package",
                Type = PackageType.GrantAcceptance.GetDescription(),
                Documents = new List<DocumentDTO>()
                {
                    new DocumentDTO()
                    {
                        ContentType = "text/html",
                        Description = "Dummy document to test mapping",
                        FileName = "doc.html",
                        Name = "Dummy Doc",
                        Ordinal = 1,
                        UseMergeTags = true
                    }
                },
                Recipients = new List<RecipientDTO>()
                {
                    new RecipientDTO()
                    {
                        Authentication = RecipientAuth.Portal.GetDescription(),
                        DynamicType = RecipientDynamicType.LinkedGrants.GetDescription(),
                        Ordinal = 1,
                        Role = RecipientRole.Signer.GetDescription(),
                        Type = RecipientType.Dynamic.GetDescription(),
                        Links = new List<LinkDTO>()
                        {
                            new LinkDTO()
                            {
                                EntityId = 1234567,
                                Type = RecipientLinkType.StockOption.GetDescription()
                            }
                        }
                    },
                    new RecipientDTO()
                    {
                        Authentication = RecipientAuth.SmsTwoFactor.GetDescription(),
                        Email = "f.ox@certent.com",
                        EntityId = 8901234,
                        FirstName = "Flint",
                        LastName = "Fox",
                        Ordinal = 2,
                        Phone = "925-555-1212",
                        Role = RecipientRole.Signer.GetDescription(),
                        Type = RecipientType.CompanyContact.GetDescription(),
                    }
                }
            };
            var package = Mapper.Map<IPackage>(dto);
            Assert.NotNull(package);
            Assert.NotNull(package.Documents);
            Assert.NotEmpty(package.Documents);
            Assert.NotNull(package.Recipients);
            Assert.Contains(package.Recipients, x => x is Dynamic);
            Assert.Contains(package.Recipients, x => x is CompanyContact);
            Assert.Contains(package.Recipients.Where(x => x is Dynamic).SelectMany(x => (x as Dynamic).Links), x => x is StockOption);
        }
    }
}
