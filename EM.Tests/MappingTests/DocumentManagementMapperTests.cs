using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.Tests.Fixtures;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class DocumentManagementMapperTests
    {
        public static IEnumerable<object[]> GetAllPackageTypes()
        {
            yield return new object[] { PackageType.Distribution, RecipientDynamicType.LinkedCompanyContacts, RecipientLinkType.CompanyContact, RecipientType.CompanyContact,
                typeof(DistributionPackage), typeof(CompanyContactRecipient), typeof(CompanyContactLink) };
            yield return new object[] { PackageType.GrantAcceptance, RecipientDynamicType.LinkedGrantPackageCodes, RecipientLinkType.GrantPackageCode, RecipientType.CompanyContact,
                typeof(GrantAcceptancePackage), typeof(CompanyContactRecipient), typeof(GrantPackageCodeLink) };
            yield return new object[] { PackageType.CertificateRepresentation, RecipientDynamicType.LinkedSecurities, RecipientLinkType.Security, RecipientType.CompanyContact,
                typeof(CertificateRepresentationPackage), typeof(CompanyContactRecipient), typeof(SecurityLink) };
            yield return new object[] { PackageType.SeedCapitalAcceptance, RecipientDynamicType.LinkedGrants, RecipientLinkType.GrantPackageCode, RecipientType.CompanyContact,
                typeof(SeedCapitalAcceptancePackage), typeof(CompanyContactRecipient), typeof(GrantPackageCodeLink) };
            yield return new object[] { PackageType.Signature, RecipientDynamicType.LinkedPlans, RecipientLinkType.Plan, RecipientType.CompanyContact,
                typeof(SignaturePackage), typeof(CompanyContactRecipient), typeof(PlanLink) };
            yield return new object[] { PackageType.Distribution, RecipientDynamicType.LinkedSecurities, RecipientLinkType.RsAward, RecipientType.CompanyContact,
                typeof(DistributionPackage), typeof(CompanyContactRecipient), typeof(RsAwardLink) };
            yield return new object[] { PackageType.Distribution, RecipientDynamicType.LinkedSecurityIssues, RecipientLinkType.Security, RecipientType.CompanyContact,
                typeof(DistributionPackage), typeof(CompanyContactRecipient), typeof(SecurityLink) };
            yield return new object[] { PackageType.Distribution, RecipientDynamicType.LinkedSeedCapitalIssues, RecipientLinkType.SecurityIssue, RecipientType.CompanyContact,
                typeof(DistributionPackage), typeof(CompanyContactRecipient), typeof(SecurityIssueLink) };
            yield return new object[] { PackageType.Distribution, RecipientDynamicType.LinkedSecurities, RecipientLinkType.SeedCapitalIssue, RecipientType.CompanyContact,
                typeof(DistributionPackage), typeof(CompanyContactRecipient), typeof(SeedCapitalIssueLink) };
            yield return new object[] { PackageType.Distribution, RecipientDynamicType.LinkedSecurityIssues, RecipientLinkType.StockOption, RecipientType.CompanyContact,
                typeof(DistributionPackage), typeof(CompanyContactRecipient), typeof(StockOptionLink) };
            yield return new object[] { PackageType.ExerciseAgreement, RecipientDynamicType.LinkedGrantPackageCodes, RecipientLinkType.GrantPackageCode, RecipientType.CompanyContact,
                typeof(ExerciseAgreementPackage), typeof(CompanyContactRecipient), typeof(GrantPackageCodeLink) };
            yield return new object[] { PackageType.ExerciseAgreement, RecipientDynamicType.LinkedPlans, RecipientLinkType.Plan, RecipientType.CompanyContact,
                typeof(ExerciseAgreementPackage), typeof(CompanyContactRecipient), typeof(PlanLink) };
        }

        public DocumentManagementMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Theory]
        [MemberData(nameof(GetAllPackageTypes))]
        [Trait("TestCategory", "UnitTest")]
        public void PackageMapperTest(PackageType packageType, RecipientDynamicType recipientDynamicType, RecipientLinkType recipientLinkType, RecipientType recipientType,
            Type expectedPackageType, Type expectedStaticRecipientType, Type expectedDynamicRecipientLinkType)
        {
            string packageTypeName = new Utilities.LazyEnumNameLookup<PackageType>().Value[packageType];
            string recipientDynamicTypeName = new Utilities.LazyEnumNameLookup<RecipientDynamicType>().Value[recipientDynamicType];
            string recipientLinkTypeName = new Utilities.LazyEnumNameLookup<RecipientLinkType>().Value[recipientLinkType];
            string recipientTypeName = new Utilities.LazyEnumNameLookup<RecipientType>().Value[recipientType];
            var dto = new PackageDetailDTO()
            {
                Description = "Package to test mapping",
                Name = "Mapping Test Package",
                PackageType = packageTypeName,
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
                        DynamicType = recipientDynamicTypeName,
                        SignOrder = 1,
                        Role = nameof(RecipientRole.Signer),
                        Type = nameof(RecipientType.Dynamic),
                        Links = new List<LinkDTO>()
                        {
                            new LinkDTO()
                            {
                                EntityId = 1234567,
                                Type = recipientLinkTypeName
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
                        Type = recipientTypeName,
                    }
                }
            };
            IPackage package = Mapper.Map<IPackage>(dto);
            Assert.NotNull(package);
            Assert.IsType(expectedPackageType, package);
            Assert.NotNull(package.Documents);
            Assert.NotEmpty(package.Documents);
            Assert.NotNull(package.Recipients);
            Assert.Contains(package.Recipients, x => x is DynamicRecipient);
            Assert.Contains(package.Recipients, x => x.GetType() == expectedStaticRecipientType);
            Assert.Contains(package.Recipients.Where(x => x is DynamicRecipient).SelectMany(x => (x as DynamicRecipient).Links), x => x.GetType() == expectedDynamicRecipientLinkType);
        }
    }
}
