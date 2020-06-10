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
            var dto = new PackageDetailDTO()
            {
                Description = "Package to test mapping",
                Name = "Mapping Test Package",
                PackageType = nameof(PackageType.GrantAcceptance),
                Documents = new List<DocumentDTO>()
                {
                    new DocumentDTO()
                    {
                        ContentType = "text/html",
                        Description = "Dummy document to test mapping",
                        FileName = "doc.html",
                        Name = "Dummy Doc",
                        DocumentIndex = 1,
                        UseMergeTags = true
                    }
                },
                Recipients = new List<RecipientDTO>()
                {
                    new RecipientDTO()
                    {
                        Authentication = nameof(RecipientAuth.Portal),
                        DynamicType = nameof(RecipientDynamicType.LinkedPlans),
                        SignOrder = 1,
                        Role = nameof(RecipientRole.Signer),
                        Type = nameof(RecipientType.Dynamic),
                        Links = new List<LinkDTO>()
                        {
                            new LinkDTO()
                            {
                                EntityId = 1234567,
                                Type = nameof(RecipientLinkType.StockOption)
                            }
                        }
                    },
                    new RecipientDTO()
                    {
                        Authentication = nameof(RecipientAuth.SmsTwoFactor),
                        Email = "f.ox@certent.com",
                        EntityId = 8901234,
                        FirstName = "Flint",
                        LastName = "Fox",
                        SignOrder = 2,
                        Phone = "925-555-1212",
                        Role = nameof(RecipientRole.Signer),
                        Type = nameof(RecipientType.CompanyContact),
                    }
                }
            };
            var package = Mapper.Map<IPackage>(dto);
            Assert.NotNull(package);
            Assert.IsType<GrantAcceptancePackage>(package);
            Assert.NotNull(package.Documents);
            Assert.NotEmpty(package.Documents);
            Assert.NotNull(package.Recipients);
            Assert.Contains(package.Recipients, x => x is DynamicRecipient);
            Assert.Contains(package.Recipients, x => x is CompanyContactRecipient);
            Assert.Contains(package.Recipients.Where(x => x is DynamicRecipient).SelectMany(x => (x as DynamicRecipient).Links), x => x is StockOptionLink);
        }
    }
}
