using AutoMapper.Mappers;
using Certent.EM.DocumentManagement.Abstractions;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Envelopes.Validation.Interfaces;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Queries;
using EM.BusinessLogic.Users;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Envelopes;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Tests.Helpers;
using EM.Utilities;
using EM.Utilities.Extensions;
using EM.Utilities.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Documents
{
    public class DocumentManagementServiceTests
    {
        [Trait("TestCategory", "UnitTest")]
        public class GetPackages
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetPackages.DistributionSelectorData), MemberType = typeof(DocumentManagementServiceTestData.GetPackages))]
            internal void Should_SelectDistributionPackages(DistributionPackageQuery packageQuery, PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DistributionPackageQuery, PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<PackageDtoQuery>>(q => selector = q.DistSelector),
                    Arg.Any<List<Expression<Func<PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>>>())
                .Returns((0, new List<PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetPackages.ExerciseAgreementSelectorData), MemberType = typeof(DocumentManagementServiceTestData.GetPackages))]
            internal void Should_SelectExerciseAgreementPackages(DocumentPackageQuery packageQuery, PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<PackageDtoQuery>>(q => selector = q.ExerciseSelector),
                    Arg.Any<List<Expression<Func<PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>>>())
                .Returns((0, new List<PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetPackages.GrantAcceptanceSelectorData), MemberType = typeof(DocumentManagementServiceTestData.GetPackages))]
            internal void Should_SelectGrantAcceptancePackages(DocumentPackageQuery packageQuery, PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<PackageDtoQuery>>(q => selector = q.GrantSelector),
                    Arg.Any<List<Expression<Func<PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>>>())
                .Returns((0, new List<PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetPackages.SecurityIssueSelectorData), MemberType = typeof(DocumentManagementServiceTestData.GetPackages))]
            internal void Should_SelectCertificateRepresentationPackages(CertificateRepresentationPackageQuery packageQuery, PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<CertificateRepresentationPackageQuery, PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<PackageDtoQuery>>(q => selector = q.CertificateRepresentationSelector),
                    Arg.Any<List<Expression<Func<PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>>>())
                .Returns((0, new List<PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetPackages.SeedCapitalSelectorData), MemberType = typeof(DocumentManagementServiceTestData.GetPackages))]
            internal void Should_SelectSeedCapitalAcceptancePackages(DocumentPackageQuery packageQuery, PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<PackageDtoQuery>>(q => selector = q.SeedCapitalSelector),
                    Arg.Any<List<Expression<Func<PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>>>())
                .Returns((0, new List<PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetPackages.SignatureSelectorData), MemberType = typeof(DocumentManagementServiceTestData.GetPackages))]
            internal void Should_SelectSignaturePackages(DocumentPackageQuery packageQuery, PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<PackageDtoQuery>>(q => selector = q.SignatureSelector),
                    Arg.Any<List<Expression<Func<PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>>>())
                .Returns((0, new List<PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetPackageTemplate.PackageDetailSelector), MemberType = typeof(DocumentManagementServiceTestData.GetPackageTemplate))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_ClonePackage(PackageDtoQuery packageQuery, List<BusinessLogic.Documents.Document> documents, List<DocumentManagementService.RecipientQuery> recipients, PackageDetailDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                                .Returns(packageQuery);
                documentManagementRepository.GetDocuments(companyId, packageId)
                                .Returns(documents);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                      Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                      Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                      Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                      Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                      Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                   .ReturnsForAnyArgs(recipients);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                PackageDetailDTO package = uut.ClonePackage(packageId, companyId);

                // Assert
                package.Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetPackages.FilterData), MemberType = typeof(DocumentManagementServiceTestData.GetPackages))]
            internal void Should_Filter(FilterData<PackageDtoQuery> filterData)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                SortDTO sortDTO = null;

                List<Expression<Func<PackageDtoQuery, bool>>> filters = null;
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>(),
                    Arg.Do<List<Expression<Func<PackageDtoQuery, bool>>>>(f => filters = f),
                    Arg.Any<Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>>>())
                .Returns((0, new List<PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filterData.Filter, sortDTO);

                // Assert
                IEnumerable<PackageDtoQuery> filteredData = filterData.Data;
                foreach (Expression<Func<PackageDtoQuery, bool>> filterExp in filters)
                {
                    filteredData = filteredData.Where(filterExp.Compile());
                }

                filteredData.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [InlineData(nameof(PackageDTO.LinkedType), false)]
            [InlineData(nameof(PackageDTO.LinkedType), true)]
            [InlineData(nameof(PackageDTO.Name), false)]
            [InlineData(nameof(PackageDTO.Name), true)]
            [InlineData(nameof(PackageDTO.PackageType), false)]
            [InlineData(nameof(PackageDTO.PackageType), true)]
            [InlineData(nameof(PackageDTO.Status), false)]
            [InlineData(nameof(PackageDTO.Status), true)]
            [InlineData(nameof(PackageDTO.TotalCompleted), false)]
            [InlineData(nameof(PackageDTO.TotalCompleted), true)]
            [InlineData(nameof(PackageDTO.TotalErrors), false)]
            [InlineData(nameof(PackageDTO.TotalErrors), true)]
            [InlineData(nameof(PackageDTO.TotalReleased), false)]
            [InlineData(nameof(PackageDTO.TotalReleased), true)]
            internal void Should_Sort(string propertyName, bool desc)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                var sortDTO = new SortDTO()
                {
                    SortColumn = propertyName.FormatCamelCase(),
                    SortDescending = desc
                };

                var data = new List<PackageDtoQuery>()
                {
                    new PackageDtoQuery(){Id = 1, EffectiveDate = DateTime.Now},
                    new PackageDtoQuery(){Id = 2, EffectiveDate = DateTime.Now.AddDays(1)},
                    new PackageDtoQuery(){Id = 3, EffectiveDate = DateTime.Now.AddDays(-1)},

                    new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedEquityHolders},
                    new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                    new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedGrants},
                    new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedPlans},
                    new PackageDtoQuery(){Id = 8, LinkType = RecipientDynamicType.LinkedSecurities},
                    new PackageDtoQuery(){Id = 9, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                    new PackageDtoQuery(){Id = 10, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues},
                    new PackageDtoQuery(){Id = 11, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues},
                    new PackageDtoQuery(){Id = 12, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                    new PackageDtoQuery(){Id = 13, LinkType = RecipientDynamicType.LinkedSecurities},
                    new PackageDtoQuery(){Id = 14, LinkType = RecipientDynamicType.LinkedPlans},
                    new PackageDtoQuery(){Id = 15, LinkType = RecipientDynamicType.LinkedGrants},
                    new PackageDtoQuery(){Id = 16, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                    new PackageDtoQuery(){Id = 17, LinkType = RecipientDynamicType.LinkedEquityHolders},

                    new PackageDtoQuery(){Id = 18, Name = "A12"},
                    new PackageDtoQuery(){Id = 19, Name = "A13"},
                    new PackageDtoQuery(){Id = 20, Name = "A11"},

                    new PackageDtoQuery(){Id = 21, PackageType = PackageType.Distribution },
                    new PackageDtoQuery(){Id = 22, PackageType = PackageType.ExerciseAgreement },
                    new PackageDtoQuery(){Id = 23, PackageType = PackageType.GrantAcceptance },
                    new PackageDtoQuery(){Id = 24, PackageType = PackageType.CertificateRepresentation },
                    new PackageDtoQuery(){Id = 25, PackageType = PackageType.SeedCapitalAcceptance },
                    new PackageDtoQuery(){Id = 26, PackageType = PackageType.Signature },
                    new PackageDtoQuery(){Id = 27, PackageType = PackageType.Signature },
                    new PackageDtoQuery(){Id = 28, PackageType = PackageType.SeedCapitalAcceptance },
                    new PackageDtoQuery(){Id = 29, PackageType = PackageType.CertificateRepresentation },
                    new PackageDtoQuery(){Id = 30, PackageType = PackageType.GrantAcceptance },
                    new PackageDtoQuery(){Id = 31, PackageType = PackageType.ExerciseAgreement },
                    new PackageDtoQuery(){Id = 32, PackageType = PackageType.Distribution },

                    new PackageDtoQuery(){Id = 33, Status = PackageStatus.PendingRelease },
                    new PackageDtoQuery(){Id = 34, Status = PackageStatus.Released },
                    new PackageDtoQuery(){Id = 35, Status = PackageStatus.Released },
                    new PackageDtoQuery(){Id = 36, Status = PackageStatus.PendingRelease },

                    new PackageDtoQuery(){Id = 40, TotalCompleted = 1},
                    new PackageDtoQuery(){Id = 41, TotalCompleted = 3},
                    new PackageDtoQuery(){Id = 42, TotalCompleted = 0},

                    new PackageDtoQuery(){Id = 43, TotalErrors = 1},
                    new PackageDtoQuery(){Id = 44, TotalErrors = 3},
                    new PackageDtoQuery(){Id = 45, TotalErrors = 0},

                    new PackageDtoQuery(){Id = 46, TotalReleased = 1},
                    new PackageDtoQuery(){Id = 47, TotalReleased = 3},
                    new PackageDtoQuery(){Id = 48, TotalReleased = 0},
                }.AsQueryable();

                Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>> sorter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>(),
                    Arg.Any<List<Expression<Func<PackageDtoQuery, bool>>>>(),
                    Arg.Do<Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>>>(s => sorter = s))
                .Returns((0, new List<PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                IQueryable<PackageDtoQuery> sorted = sorter(data);
                if (sortDTO.SortColumn == nameof(PackageDTO.EffectiveDate).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EffectiveDate);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EffectiveDate);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.LinkedType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.LinkType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.LinkType);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.Name).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Name);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Name);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.PackageType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.PackageType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.PackageType);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.Status).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Status);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Status);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalCompleted).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalCompleted);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalCompleted);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalErrors).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalErrors);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalErrors);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalReleased).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalReleased);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalReleased);
                }
                else
                    throw new Exception("Column not tested");
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedEquityHoldersEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectLinkedEquityHolderData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTIme)
            {
                DateTime now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };

                Should_Select_LinkedData<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery, LinkedEquityHolderEnvelopeDTO>
                    (packageType, effectiveDate, invalidStaticRecipients,
                    phoneValid, emailValid, linkedAuth,
                    envelopeStatus, defaultAuth, recipientRole,
                    envelopeStatusDateTime, expectedStatus, expectedStatusDateTIme,
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    (companyId, packageId, page, pageSize, repo, linkSelector) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(x => linkSelector(x)),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                (o => configureData(o, eqhData), (o1, o2) => configureExpected(o1, o2, eqhData))
                );

                void configureData(LinkedEquityHolderRecipientEnvelopeQuery data,
                    EquityHolderQuery equityHolderQuery
                    )
                {
                    data.PackageRecipientLink.LinkType = RecipientLinkType.EquityHolder;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = RecipientLinkType.EquityHolder;
                    }
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = RecipientLinkType.EquityHolder;
                    }
                    data.CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null;
                    data.EquityHolder = equityHolderQuery;
                }

                void configureExpected(LinkedEquityHolderRecipientEnvelopeQuery data,
                    DocumentManagementService.LinkedEquityHolderDtoQuery expected,
                    EquityHolderQuery equityHolderQuery)
                {
                    expected.EquityHolderCode = equityHolderQuery?.EquityHolderCode;
                    expected.FirstName = equityHolderQuery.FirstName;
                    expected.MiddleName = equityHolderQuery.MiddleName;
                    expected.LastName = equityHolderQuery.LastName;
                    expected.Department = data.EquityHolder.Department;
                    expected.Email = data.EquityHolder.Email;
                    expected.EquityHolderStatus = data.EquityHolder.EquityHolderStatus;
                    expected.ExperienceGroup = data.EquityHolder.ExperienceGroup;
                    expected.HireDate = data.EquityHolder.HireDate;
                    expected.HomeCellPhone = data.EquityHolder.HomeCellPhone;
                    expected.EquityHolderId = data.EquityHolder.Id;
                    expected.JobTitle = data.EquityHolder.JobTitle;
                    expected.RelationshipToCompany = data.EquityHolder.RelationshipToCompany;
                    expected.Subsidiary = data.EquityHolder.Subsidiary;
                    expected.TerminationDate = data.EquityHolder.TerminationDate;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes.FilterLinkedEquityHolderData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes))]
            internal void Should_FilterLinkedEquityHolder(FilterData<LinkedEquityHolderRecipientEnvelopeQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes.SortLinkedEquityHolderData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes))]
            internal void Should_SortLinkedEquityHolder(
                SortDTO sortDTO,
                List<LinkedEquityHolderRecipientEnvelopeQuery> data,
                List<LinkedEquityHolderRecipientEnvelopeQuery> expected)
            {
                Should_Sort_LinkedEntities(sortDTO, data, expected,
                    p =>
                    {
                        p.PackageType = PackageType.Signature;
                        p.LinkType = RecipientDynamicType.LinkedEquityHolders;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                        repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedEquityHolderDtoQuery> data,
                List<LinkedEquityHolderEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected,
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sort));
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedAwardEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient((companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    recipientQuery, expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients((companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    recipientQuery,
                    expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients((companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    recipientQuery,
                    expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectLinkedGrantData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                string grantStatus,
                decimal shareBalance,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTime,
                GrantStatus expectedGrantStatus)
            {
                DateTime now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var gData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.StockOption.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = "plan name",
                    GrantStatus = grantStatus,
                    GrantPackageCodeId = 7410963,
                    PlanId = 123
                };
                var rsData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.RsAward.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = "plan name",
                    GrantStatus = grantStatus,
                    GrantPackageCodeId = 7410963,
                    PlanId = 123
                };

                Should_Select_LinkedData<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery, LinkedGrantEnvelopeDTO>
                    (packageType, effectiveDate, invalidStaticRecipients,
                    phoneValid, emailValid, linkedAuth,
                    envelopeStatus, defaultAuth, recipientRole,
                    envelopeStatusDateTime, expectedStatus, expectedStatusDateTime,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, page, pageSize, repo, linkSelector) =>
                    {
                        repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(e => linkSelector(e)),
                            Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((aq, rl) => shareBalance);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    (o => configureData(o, RecipientLinkType.StockOption, RecipientLinkType.StockOption, RecipientLinkType.StockOption, eqhData, gData),
                        (o1, o2) => configureExpected(o1, o2, RecipientLinkType.StockOption, eqhData, gData)),
                    (o => configureData(o, RecipientLinkType.RsAward, RecipientLinkType.RsAward, RecipientLinkType.RsAward, eqhData, rsData),
                        (o1, o2) => configureExpected(o1, o2, RecipientLinkType.RsAward, eqhData, rsData))
                    );

                void configureData(LinkedAwardRecipientEnvelopeQuery data,
                    RecipientLinkType packageRecipientLinkType,
                    RecipientLinkType envelopeRecipientLinkType,
                    RecipientLinkType envelopeLinkrecipientLinkType,
                    EquityHolderQuery equityHolderQuery,
                    GrantQuery grantQuery
                    )
                {
                    data.PackageRecipientLink.LinkType = packageRecipientLinkType;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = envelopeRecipientLinkType;
                    }
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = envelopeLinkrecipientLinkType;
                    }
                    data.EquityHolder = eqhData;
                    data.CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null;
                    data.GrantQuery = grantQuery;
                }

                void configureExpected(LinkedAwardRecipientEnvelopeQuery data,
                    DocumentManagementService.LinkedAwardDtoQuery expected,
                    RecipientLinkType recipientLinkType,
                    EquityHolderQuery equityHolderQuery,
                    GrantQuery grantQuery)
                {
                    expected.EquityHolderCode = equityHolderQuery.EquityHolderCode;
                    expected.FirstName = equityHolderQuery.FirstName;
                    expected.LastName = equityHolderQuery.LastName;
                    expected.MiddleName = equityHolderQuery.MiddleName;
                    expected.GrantDate = grantQuery.GrantDate;
                    expected.GrantId = grantQuery.Id;
                    expected.GrantNumber = grantQuery.GrantNumber;
                    expected.GrantType = grantQuery.GrantType;
                    expected.GrantPackageCode = grantQuery.GrantPackageCode;
                    expected.PlanName = grantQuery.PlanName;
                    expected.GrantStatus = expectedGrantStatus;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes))]
            internal void Should_FilterLinkedData(FilterData<LinkedAwardRecipientEnvelopeQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes))]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<LinkedAwardRecipientEnvelopeQuery> data,
                List<LinkedAwardRecipientEnvelopeQuery> expected)
            {
                Should_Sort_LinkedEntities(sortDTO, data, expected,
                    p =>
                    {
                        p.PackageType = PackageType.Signature;
                        p.LinkType = RecipientDynamicType.LinkedGrants;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedAwardDtoQuery> data,
                List<LinkedGrantEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                        (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sort));
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetEnvelopeEvents
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetEnvelopeEvents.FilterData), MemberType = typeof(DocumentManagementServiceTestData.GetEnvelopeEvents))]
            internal void Should_Filter(FilterData<EnvelopeEvent> filterData)
            {
                // Arrange
                decimal companyId = 0;
                decimal envelopeId = 0;
                int page = 1;
                int pageSize = 0;
                SortDTO sortDTO = null;

                Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> filters = null;
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetEnvelopeEvents(
                    companyId,
                    envelopeId,
                    Arg.Do<Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>>>(f => filters = f),
                    page,
                    pageSize)
                .Returns((0, new List<EnvelopeEvent>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<EnvelopeEvent> pageData, int filterCount) = uut.GetEnvelopeEvents(companyId, envelopeId, pageSize, page, filterData.Filter, sortDTO);

                // Assert
                var filteredData = filters(filterData.Data.AsQueryable()).ToList();
                filteredData.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [InlineData(nameof(EnvelopeEvent.EventType), false)]
            [InlineData(nameof(EnvelopeEvent.EventType), true)]
            [InlineData(nameof(EnvelopeEvent.Message), false)]
            [InlineData(nameof(EnvelopeEvent.Message), true)]
            [InlineData(nameof(EnvelopeEvent.NotificationQueueId), false)]
            [InlineData(nameof(EnvelopeEvent.NotificationQueueId), true)]
            [InlineData(nameof(EnvelopeEvent.PerformedBy), false)]
            [InlineData(nameof(EnvelopeEvent.PerformedBy), true)]
            [InlineData(nameof(EnvelopeEvent.EnvelopeRecipientId), false)]
            [InlineData(nameof(EnvelopeEvent.EnvelopeRecipientId), true)]
            [InlineData(nameof(EnvelopeEvent.TimeStamp), false)]
            [InlineData(nameof(EnvelopeEvent.TimeStamp), true)]
            internal void Should_Sort(string propertyName, bool desc)
            {
                // Arrange
                decimal companyId = 0;
                decimal envelopeId = 0;
                int page = 1;
                int pageSize = 0;
                Dictionary<string, List<string>> filter = null;
                var sortDTO = new SortDTO()
                {
                    SortColumn = propertyName.FormatCamelCase(),
                    SortDescending = desc
                };

                var now = DateTime.Now;
                var data = new List<EnvelopeEvent>()
                {
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Created, PerformedBy = "Space Ghost", TimeStamp = now},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Queued, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(1)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Released, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(2)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(3), NotificationQueueId = 5},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(3), NotificationQueueId = 3},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(3), NotificationQueueId = 7},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "Chief Bigwig", TimeStamp = now.AddDays(4), EnvelopeRecipientId = 6},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "John Doe", TimeStamp = now.AddDays(5), EnvelopeRecipientId = 4},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "Meatloaf", TimeStamp = now.AddDays(6), EnvelopeRecipientId = 10},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientSigned, PerformedBy = "John Doe", TimeStamp = now.AddDays(7), EnvelopeRecipientId = 4},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientApproved, PerformedBy = "Chief Bigwig", TimeStamp = now.AddDays(8), EnvelopeRecipientId = 6},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientDeclined, PerformedBy = "Meatloaf", TimeStamp = now.AddDays(9), EnvelopeRecipientId = 10},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(10)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.DeletedAtVendor, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(11)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Voided, PerformedBy = "Space Ghost", TimeStamp = now.AddDays(12)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientValidationError, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(13), EnvelopeRecipientId = 4, MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." },
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Error, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(14), MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." },
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientError, PerformedBy = ConstantProvider.SystemUserName, TimeStamp = now.AddDays(15), EnvelopeRecipientId = 10, MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." }
                }.AsQueryable();

                Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> sorter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetEnvelopeEvents(companyId, envelopeId,
                    Arg.Do<Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>>>(s => sorter = s),
                    page,
                    pageSize)
                .Returns((0, new List<EnvelopeEvent>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<EnvelopeEvent> pageData, int filterCount) = uut.GetEnvelopeEvents(companyId, envelopeId, pageSize, page, filter, sortDTO);

                // Assert
                IQueryable<EnvelopeEvent> sorted = sorter(data);
                if (sortDTO.SortColumn == nameof(EnvelopeEvent.EventType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EventType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EventType);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.Message).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Message);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Message);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.NotificationQueueId).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.NotificationQueueId);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.NotificationQueueId);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.PerformedBy).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.PerformedBy);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.PerformedBy);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.EnvelopeRecipientId).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EnvelopeRecipientId);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EnvelopeRecipientId);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.TimeStamp).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TimeStamp);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TimeStamp);
                }
                else
                    throw new Exception("Column not tested");
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleaseEquityHolderEnvelopes
        {
            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                await ShouldNot_Release_If_Invalid_Recipients(recipientAuth, recipientRole, recipientType,
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, null));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                await Should_Validate_EquityHolderRecipient(equityHolderRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactEquityHolderRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactInfoRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectReleaseLinkedEquityHolderRecipientData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {
                var now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };

                await Should_Select_LinkedData<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>(packageType, effectiveDate, phoneValid,
                    emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedValid,
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(e => x(e)),
                        Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() {
                        new LinkedEquityHolderEnvelopeDTO(){EntityId = 1} }),
                    (x => configureQuery(x, eqhData), (q, e) => configureExpectation(q, e, eqhData)),
                    (x => configureQuery(x, eqhData), (q, e) => configureExpectation(q, e, eqhData)));

                void configureQuery(LinkedEquityHolderRecipientEnvelopeQuery data, EquityHolderQuery equityHolderQuery)
                {
                    data.CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null;
                    data.EquityHolder = equityHolderQuery;
                }
                void configureExpectation(LinkedEquityHolderRecipientEnvelopeQuery data, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery expectation, EquityHolderQuery equityHolderQuery)
                {
                    expectation.EquityHolderId = data.EquityHolder.Id;
                    expectation.CellPhone = data.EquityHolder.HomeCellPhone;
                    expectation.Email = data.EquityHolder.Email;
                    expectation.LastName = data.EquityHolder.LastName;
                    expectation.FirstName = data.EquityHolder.FirstName;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseEquityHolderEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseEquityHolderEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedEquityHolderEnvelopeDTO> dtos,
                List<LinkedEquityHolderRecipientEnvelopeQuery> data,
                List<LinkedEquityHolderRecipientEnvelopeQuery> expected)
            {
                await Should_Filter_LinkedData(dtos, data, expected,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(f => x(f)),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, dtos));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {
                await Should_Not_Release_If_No_Match(p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    (companyId, packageId, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() }));
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Created)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {
                await Should_Not_Release_If_Already_Released<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>(envelopeStatus,
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    r =>
                    {
                        r.EquityHolderId = 1;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() }));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfInvalid()
            {
                await Should_Not_Release_If_Invalid<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>(
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    r =>
                    {
                        r.EquityHolderId = 1;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() }));
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                await Should_Merge_Documents<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>(
                    RecipientLinkType.EquityHolder,
                    p => p.LinkType = RecipientDynamicType.LinkedEquityHolders,
                    (id, r) =>
                    {
                        r.EquityHolderId = id;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, id, uut) => uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() { EntityId = id } }));
            }

            [Fact]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int equityHolder1Id = 5;
                int equityHolder2Id = 15;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email1",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    EquityHolderId = equityHolder1Id
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email2",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    EquityHolderId = equityHolder2Id
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();

                environmentService.GetEnvironmentUrl().Returns("www.certent.com");

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId,
                        LinkType = RecipientDynamicType.LinkedEquityHolders
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { linkedRecipient2 }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope2);

                documentManagementRepository.GetUserName(userId, companyId).Returns(("first", "the last", null));

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.EquityHolderId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.EquityHolderId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedEquityHolderEnvelopeDTO>() {
                        new LinkedEquityHolderEnvelopeDTO(){EntityId = linkedRecipient1.EquityHolderId },
                        new LinkedEquityHolderEnvelopeDTO(){EntityId = linkedRecipient2.EquityHolderId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(2).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(2).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.EquityHolderId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.EquityHolderId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(6).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(2).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(2).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(6).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }

            [Theory]
            [InlineData(true)]
            [InlineData(false)]
            internal async Task Should_ReleaseFirstSetOfRecipients(bool notificationsSuccessful)
            {
                // Arrange
                int companyId = 100;
                int userId = 200;
                int roleId = 300;
                int packageId = 400;
                PackageDtoQuery package = new PackageDtoQuery() { Id = packageId, LinkType = RecipientDynamicType.LinkedEquityHolders };
                Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> dynSelector = null;
                Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> eqhSelector = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> companyContactEquityHolder = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> ciSelector = null;
                Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>> filterAndSort = null;
                DyanamicPackageRecipientQuery dynamicPackageRecipientQuery = new DyanamicPackageRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    LinkedType = RecipientDynamicType.LinkedEquityHolders,
                    PackageRecipientId = 500,
                    RecipientIndex = 1,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 4,
                };
                EquityHolderRecipientQuery equityHolderRecipientQuery = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 600,
                    RecipientIndex = 2,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 3,
                    EquityHolder = new EquityHolderQuery() { Email = "eqh email", FirstName = "eqh fname", HomeCellPhone = "eqh phone", Id = 1, LastName = "eqh lname" },
                };
                CompanyContactRecipientQuery companyContactEquityHolderRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    PackageRecipientId = 700,
                    RecipientIndex = 3,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.Portal,
                        Id = 2,
                        EquityHolderQuery = new EquityHolderQuery()
                        { Email = "cc eqh email", FirstName = "cc eqh fname", HomeCellPhone = "cc eqh phone", Id = 1, LastName = "eqh lname" }
                    }
                };
                CompanyContactRecipientQuery companyContactConctactInfoRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 800,
                    RecipientIndex = 4,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.SmsTwoFactor,
                        Id = 3,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        { EmailAddress = "ci email", CellPhone = "ci phone", FirstName = "ci fname", LastName = "ci lname" }
                    }
                };
                DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery releaseLinkedEquityHolderRecipientQuery = new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                {
                    AuthType = dynamicPackageRecipientQuery.AuthType,
                    CellPhone = "Phone",
                    Email = "email",
                    EnvelopeStatus = null,
                    EquityHolderId = 78,
                    FirstName = "fname",
                    IsValid = true,
                    LastName = "lname",
                    PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                    RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                    RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                    RecipientType = dynamicPackageRecipientQuery.RecipientType,
                    SignOrder = dynamicPackageRecipientQuery.SignOrder
                };
                Func<Task<List<decimal>>> saveTransaction = null;
                Envelope envelope = new Envelope() { Id = 1000 };
                List<EnvelopeRecipient> envelopeRecipients = new List<EnvelopeRecipient>()
                {
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = equityHolderRecipientQuery.AuthType,
                        Email = equityHolderRecipientQuery.EquityHolder.Email,
                        EntityId = equityHolderRecipientQuery.EquityHolder.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "eqh ext",
                        FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                        Id = 10001,
                        LastName =  equityHolderRecipientQuery.EquityHolder.LastName,
                        PackageRecipientId = equityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = equityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = equityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = equityHolderRecipientQuery.RecipientType,
                        SignOrder = equityHolderRecipientQuery.SignOrder,
                        SmsPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                        VendorUrl = "eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactEquityHolderRecipientQuery.AuthType,
                        Email = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.Email,
                        EntityId = companyContactEquityHolderRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc eqh ext",
                        FirstName = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName,
                        Id = 10002,
                        LastName =  companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName,
                        PackageRecipientId = companyContactEquityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactEquityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = companyContactEquityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactEquityHolderRecipientQuery.RecipientType,
                        SignOrder = companyContactEquityHolderRecipientQuery.SignOrder,
                        SmsPhone = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                        VendorUrl = "cc eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactConctactInfoRecipientQuery.AuthType,
                        Email = null,
                        EntityId = companyContactConctactInfoRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc ci ext",
                        FirstName = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                        Id = 10003,
                        LastName =  companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                        PackageRecipientId = companyContactConctactInfoRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactConctactInfoRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = companyContactConctactInfoRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactConctactInfoRecipientQuery.RecipientType,
                        SignOrder = companyContactConctactInfoRecipientQuery.SignOrder,
                        SmsPhone = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                        VendorUrl = "cc ci vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = dynamicPackageRecipientQuery.AuthType,
                        Email = releaseLinkedEquityHolderRecipientQuery.Email,
                        EntityId = releaseLinkedEquityHolderRecipientQuery.EquityHolderId,
                        EnvelopeId = envelope.Id,
                        ExternalId = "dyn ext",
                        FirstName = releaseLinkedEquityHolderRecipientQuery.FirstName,
                        Id = 10004,
                        LastName =  releaseLinkedEquityHolderRecipientQuery.LastName,
                        PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                        RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = dynamicPackageRecipientQuery.RecipientType,
                        SignOrder = dynamicPackageRecipientQuery.SignOrder,
                        SmsPhone = releaseLinkedEquityHolderRecipientQuery.CellPhone,
                        VendorUrl = "dyn vendor"
                    },
                };
                var releaseRecipients = envelopeRecipients.Where(r => r.SignOrder == envelopeRecipients.Min(r1 => r1.SignOrder)).ToList();
                User user = new User()
                {
                    Id = userId,
                    FirstName = "user fname",
                    LastName = "user lname"
                };
                string performedName = $"{user.FirstName} {user.LastName}";

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(package);
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(s => true);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Do<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(dyn => dynSelector = dyn.Compile()),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(eqh => eqhSelector = eqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccEqh => companyContactEquityHolder = ccEqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccCi => ciSelector = ccCi.Compile()),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>(fs => filterAndSort = fs))
                    .Returns(ci => filterAndSort(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        dynSelector(dynamicPackageRecipientQuery),
                        eqhSelector(equityHolderRecipientQuery),
                        companyContactEquityHolder(companyContactEquityHolderRecipientQuery),
                        ciSelector(companyContactConctactInfoRecipientQuery)
                    }.AsQueryable()).ToList());

                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>());
                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci => new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                    {
                        RecipientIndex = ci[0].As<ITagSpec>().RecipientIndex,
                        TagDateSigned = "TagDateSigned",
                        TagSignature = "TagSignature",
                        TagSignerInitials = "TagSignerInitials",
                        TagSignerName = "TagSignerName",
                    }.As<ITag>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    1, 1)
                    .Returns((1, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { releaseLinkedEquityHolderRecipientQuery }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 10, Id = 4 });

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(trans => saveTransaction = trans))
                    .Returns(ci => Task.FromResult(new SaveResult() { CreatedIds = saveTransaction().Result.Select(i => (int)i).ToList() } as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<Envelope>(), userId)
                    .Returns(envelope);

                documentManagementRepository.GetUserName(userId, companyId).Returns((user.FirstName, user.LastName, null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Any<EnvelopeEvent>(), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => envelopeRecipients.Single(er => er.PackageRecipientId == ci[1].As<EnvelopeRecipient>().PackageRecipientId));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<Certent.EM.DocumentManagement.Abstractions.IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Documents = new List<Certent.EM.DocumentManagement.Abstractions.ISendDocumentResult>(),
                        ExternalId = envelope.ExternalId,
                        Recipients = new List<Certent.EM.DocumentManagement.Abstractions.ISendRecipientResult>()
                        {
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "dyn ext 1",
                                Index = dynamicPackageRecipientQuery.RecipientIndex,
                                VendorUrl = "dyn vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "eqh ext 1",
                                Index = equityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc eqh ext 1",
                                Index = companyContactEquityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "cc eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc ci ext 1",
                                Index = companyContactConctactInfoRecipientQuery.RecipientIndex,
                                VendorUrl = "cc ci vendor url"
                            },
                        }
                    } as ISendEnvelopeResult));

                documentManagementRepository.When(r => r.UpdateEnvelope(envelope.Id, Arg.Any<Envelope>()))
                    .Do(ci => documentManagementRepository.GetEnvelope(ci[1].As<Envelope>().ExternalId).Returns((ci[1].As<Envelope>(), companyId)));

                documentManagementRepository.GetEnvelopeRecipients(envelope.Id)
                    .Returns(envelopeRecipients);

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                notificationRepository.QueueNotification(
                        companyId,
                        Arg.Any<IEnumerable<(BusinessLogic.Notifications.Enums.NotificationTypeCode,
                        BusinessLogic.Notifications.Enums.NotificationQueueType, decimal)>>(), Arg.Any<bool>())
                    .Returns(releaseRecipients.Select(x => ((decimal)x.Id, (decimal?)873M, notificationsSuccessful)));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { null });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    // Envelope Event
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == null &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == performedName), userId, roleId);
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == ConstantProvider.SystemUserName), null, null));
                    }
                    else
                    {
                        releaseRecipients.ForEach(r =>
                        {
                            documentManagementRepository.Received(1)
                                .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                    ee.EventType == EnvelopeEventType.RecipientError &&
                                    ee.MessageType.HasValue &&
                                    ee.MessageType.Value == EnvelopeMessageType.NotificationQueueError &&
                                    ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                        });
                    }
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EventType == EnvelopeEventType.Completed && ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                });
                envelope.Status.Should().Be(EnvelopeStatus.Completed);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleaseAwardEnvelopes
        {
            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                await ShouldNot_Release_If_Invalid_Recipients(recipientAuth, recipientRole, recipientType,
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                await Should_Validate_EquityHolderRecipient(equityHolderRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        page, pageSize).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactEquityHolderRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        page, pageSize).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactInfoRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        page, pageSize).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectReleaseLinkedEquityHolderRecipientData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {
                var now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var soData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.StockOption.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = "plan name",
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested
                };
                var rsData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.RsAward.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = "plan name",
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested
                };

                await Should_Select_LinkedData<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(packageType, effectiveDate, phoneValid,
                    emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedValid,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(e => x(e)),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>() {
                        new LinkedGrantEnvelopeDTO(){EntityId = 1, GrantType = AwardType.ISO.ToString()} }),
                    (x => configureQuery(x, eqhData, soData, RecipientLinkType.StockOption), (q, e) => configureExpectation(q, e, eqhData, soData)),
                    (x => configureQuery(x, eqhData, rsData, RecipientLinkType.RsAward), (q, e) => configureExpectation(q, e, eqhData, rsData)));

                void configureQuery(LinkedAwardRecipientEnvelopeQuery data, EquityHolderQuery equityHolderQuery, GrantQuery grantQuery, RecipientLinkType recipientLinkType)
                {
                    data.CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null;
                    data.EquityHolder = equityHolderQuery;
                    data.GrantQuery = grantQuery;
                    if (data.PackageRecipientLink != null)
                    {
                        data.PackageRecipientLink.LinkType = recipientLinkType;
                    }
                    if (data.PackageEnvelopeRecipientLink != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = recipientLinkType;
                    }
                }
                void configureExpectation(LinkedAwardRecipientEnvelopeQuery data, DocumentManagementService.ReleaseLinkedAwardRecipientQuery expectation, EquityHolderQuery equityHolderQuery, GrantQuery grantQuery)
                {
                    expectation.AwardId = data.GrantQuery.Id;
                    expectation.AwardType = data.GrantQuery.GrantType;
                    expectation.CellPhone = data.EquityHolder.HomeCellPhone;
                    expectation.Email = data.EquityHolder.Email;
                    expectation.LastName = data.EquityHolder.LastName;
                    expectation.FirstName = data.EquityHolder.FirstName;
                    expectation.LinkType = data.PackageRecipientLink?.LinkType ?? data.PackageEnvelopeRecipientLink?.LinkType ?? default;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseAwardEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseAwardEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedGrantEnvelopeDTO> dtos,
                List<LinkedAwardRecipientEnvelopeQuery> data,
                List<LinkedAwardRecipientEnvelopeQuery> expected)
            {
                await Should_Filter_LinkedData(dtos, data, expected,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(f => x(f)),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, dtos));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {
                await Should_Not_Release_If_No_Match(p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (companyId, packageId, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Created)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {
                await Should_Not_Release_If_Already_Released<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(envelopeStatus,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    r =>
                    {
                        r.AwardType = AwardType.ISO.ToString();
                        r.AwardId = 1;
                        r.LinkType = new Random().Next(0, 100) % 2 == 0 ? RecipientLinkType.StockOption : RecipientLinkType.RsAward;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [InlineData(RecipientLinkType.StockOption)]
            [InlineData(RecipientLinkType.RsAward)]
            internal async Task ShouldNot_ReleaseIfInvalid(RecipientLinkType recipientLinkType)
            {
                await Should_Not_Release_If_Invalid<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    r =>
                    {
                        r.AwardType = AwardType.ISO.ToString();
                        r.AwardId = 1;
                        r.LinkType = recipientLinkType;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                await Should_Merge_Documents<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(
                    RecipientLinkType.RsAward,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    (id, r) =>
                    {
                        r.AwardType = AwardType.RS.ToString();
                        r.AwardId = id;
                        r.LinkType = RecipientLinkType.RsAward;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, id, uut) => uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO() { EntityId = id, GrantType = AwardType.ISO.ToString() } }));
            }

            [Fact]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int awardId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.StockOption,
                    AwardId = awardId,
                    Email = "email1",
                    RecipientIndex = 1,
                    AwardType = AwardType.ISO.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.RsAward,
                    AwardId = awardId,
                    Email = "email2",
                    RecipientIndex = 1,
                    AwardType = AwardType.RSA.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();

                environmentService.GetEnvironmentUrl().Returns("www.certent.com");

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId,
                        LinkType = RecipientDynamicType.LinkedGrants
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient2 }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope2);

                documentManagementRepository.GetUserName(userId, companyId).Returns(("first", "the last", null));

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedGrantEnvelopeDTO>() {
                        new LinkedGrantEnvelopeDTO(){GrantType = linkedRecipient1.AwardType, EntityId = linkedRecipient1.AwardId },
                        new LinkedGrantEnvelopeDTO(){GrantType = linkedRecipient2.AwardType, EntityId = linkedRecipient2.AwardId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(2).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(2).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(6).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(2).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(2).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(6).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }

            [Theory]
            [InlineData(true)]
            [InlineData(false)]
            internal async Task Should_ReleaseFirstSetOfRecipients(bool notificationsSuccessful)
            {
                // Arrange
                int companyId = 100;
                int userId = 200;
                int roleId = 300;
                int packageId = 400;
                PackageDtoQuery package = new PackageDtoQuery() { Id = packageId, LinkType = RecipientDynamicType.LinkedGrants };
                Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> dynSelector = null;
                Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> eqhSelector = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> companyContactEquityHolder = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> ciSelector = null;
                Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>> filterAndSort = null;
                DyanamicPackageRecipientQuery dynamicPackageRecipientQuery = new DyanamicPackageRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    LinkedType = RecipientDynamicType.LinkedGrants,
                    PackageRecipientId = 500,
                    RecipientIndex = 1,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 4,
                };
                EquityHolderRecipientQuery equityHolderRecipientQuery = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 600,
                    RecipientIndex = 2,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 3,
                    EquityHolder = new EquityHolderQuery() { Email = "eqh email", FirstName = "eqh fname", HomeCellPhone = "eqh phone", Id = 1, LastName = "eqh lname" },
                };
                CompanyContactRecipientQuery companyContactEquityHolderRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    PackageRecipientId = 700,
                    RecipientIndex = 3,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.Portal,
                        Id = 2,
                        EquityHolderQuery = new EquityHolderQuery()
                        { Email = "cc eqh email", FirstName = "cc eqh fname", HomeCellPhone = "cc eqh phone", Id = 1, LastName = "eqh lname" }
                    }
                };
                CompanyContactRecipientQuery companyContactConctactInfoRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 800,
                    RecipientIndex = 4,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.SmsTwoFactor,
                        Id = 3,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        { EmailAddress = "ci email", CellPhone = "ci phone", FirstName = "ci fname", LastName = "ci lname" }
                    }
                };
                DocumentManagementService.ReleaseLinkedAwardRecipientQuery releaseLinkedGrantRecipientQuery = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = dynamicPackageRecipientQuery.AuthType,
                    CellPhone = "Phone",
                    Email = "email",
                    EnvelopeStatus = null,
                    FirstName = "fname",
                    IsValid = true,
                    LastName = "lname",
                    PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                    RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                    RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                    RecipientType = dynamicPackageRecipientQuery.RecipientType,
                    SignOrder = dynamicPackageRecipientQuery.SignOrder,
                    AwardId = 876,
                    AwardType = AwardType.ISO.ToString(),
                    LinkType = RecipientLinkType.StockOption
                };
                Func<Task<List<decimal>>> saveTransaction = null;
                Envelope envelope = new Envelope() { Id = 1000 };
                List<EnvelopeRecipient> envelopeRecipients = new List<EnvelopeRecipient>()
                {
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = equityHolderRecipientQuery.AuthType,
                        Email = equityHolderRecipientQuery.EquityHolder.Email,
                        EntityId = equityHolderRecipientQuery.EquityHolder.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "eqh ext",
                        FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                        Id = 10001,
                        LastName =  equityHolderRecipientQuery.EquityHolder.LastName,
                        PackageRecipientId = equityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = equityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = equityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = equityHolderRecipientQuery.RecipientType,
                        SignOrder = equityHolderRecipientQuery.SignOrder,
                        SmsPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                        VendorUrl = "eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactEquityHolderRecipientQuery.AuthType,
                        Email = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.Email,
                        EntityId = companyContactEquityHolderRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc eqh ext",
                        FirstName = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName,
                        Id = 10002,
                        LastName =  companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName,
                        PackageRecipientId = companyContactEquityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactEquityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = companyContactEquityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactEquityHolderRecipientQuery.RecipientType,
                        SignOrder = companyContactEquityHolderRecipientQuery.SignOrder,
                        SmsPhone = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                        VendorUrl = "cc eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactConctactInfoRecipientQuery.AuthType,
                        Email = null,
                        EntityId = companyContactConctactInfoRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc ci ext",
                        FirstName = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                        Id = 10003,
                        LastName =  companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                        PackageRecipientId = companyContactConctactInfoRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactConctactInfoRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = companyContactConctactInfoRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactConctactInfoRecipientQuery.RecipientType,
                        SignOrder = companyContactConctactInfoRecipientQuery.SignOrder,
                        SmsPhone = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                        VendorUrl = "cc ci vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = dynamicPackageRecipientQuery.AuthType,
                        Email = releaseLinkedGrantRecipientQuery.Email,
                        EntityId = releaseLinkedGrantRecipientQuery.AwardId,
                        EnvelopeId = envelope.Id,
                        ExternalId = "dyn ext",
                        FirstName = releaseLinkedGrantRecipientQuery.FirstName,
                        Id = 10004,
                        LastName =  releaseLinkedGrantRecipientQuery.LastName,
                        PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                        RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.StockOption,
                        RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = dynamicPackageRecipientQuery.RecipientType,
                        SignOrder = dynamicPackageRecipientQuery.SignOrder,
                        SmsPhone = releaseLinkedGrantRecipientQuery.CellPhone,
                        VendorUrl = "dyn vendor"
                    },
                };
                var releaseRecipients = envelopeRecipients.Where(r => r.SignOrder == envelopeRecipients.Min(r1 => r1.SignOrder)).ToList();
                User user = new User()
                {
                    Id = userId,
                    FirstName = "user fname",
                    LastName = "user lname"
                };
                string performedName = $"{user.FirstName} {user.LastName}";

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(package);
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(s => true);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Do<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(dyn => dynSelector = dyn.Compile()),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(eqh => eqhSelector = eqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccEqh => companyContactEquityHolder = ccEqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccCi => ciSelector = ccCi.Compile()),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>(fs => filterAndSort = fs))
                    .Returns(ci => filterAndSort(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        dynSelector(dynamicPackageRecipientQuery),
                        eqhSelector(equityHolderRecipientQuery),
                        companyContactEquityHolder(companyContactEquityHolderRecipientQuery),
                        ciSelector(companyContactConctactInfoRecipientQuery)
                    }.AsQueryable()).ToList());

                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>());
                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci => new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                    {
                        RecipientIndex = ci[0].As<ITagSpec>().RecipientIndex,
                        TagDateSigned = "TagDateSigned",
                        TagSignature = "TagSignature",
                        TagSignerInitials = "TagSignerInitials",
                        TagSignerName = "TagSignerName",
                    }.As<ITag>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1, 1)
                    .Returns((1, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { releaseLinkedGrantRecipientQuery }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 10, Id = 4 });

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(trans => saveTransaction = trans))
                    .Returns(ci => Task.FromResult(new SaveResult() { CreatedIds = saveTransaction().Result.Select(i => (int)i).ToList() } as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<Envelope>(), userId)
                    .Returns(envelope);

                documentManagementRepository.GetUserName(userId, companyId).Returns((user.FirstName, user.LastName, null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Any<EnvelopeEvent>(), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => envelopeRecipients.Single(er => er.PackageRecipientId == ci[1].As<EnvelopeRecipient>().PackageRecipientId));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<Certent.EM.DocumentManagement.Abstractions.IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Documents = new List<Certent.EM.DocumentManagement.Abstractions.ISendDocumentResult>(),
                        ExternalId = envelope.ExternalId,
                        Recipients = new List<Certent.EM.DocumentManagement.Abstractions.ISendRecipientResult>()
                        {
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "dyn ext 1",
                                Index = dynamicPackageRecipientQuery.RecipientIndex,
                                VendorUrl = "dyn vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "eqh ext 1",
                                Index = equityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc eqh ext 1",
                                Index = companyContactEquityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "cc eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc ci ext 1",
                                Index = companyContactConctactInfoRecipientQuery.RecipientIndex,
                                VendorUrl = "cc ci vendor url"
                            },
                        }
                    } as ISendEnvelopeResult));

                documentManagementRepository.When(r => r.UpdateEnvelope(envelope.Id, Arg.Any<Envelope>()))
                    .Do(ci => documentManagementRepository.GetEnvelope(ci[1].As<Envelope>().ExternalId).Returns((ci[1].As<Envelope>(), companyId)));

                documentManagementRepository.GetEnvelopeRecipients(envelope.Id)
                    .Returns(envelopeRecipients);

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                notificationRepository.QueueNotification(
                        companyId,
                        Arg.Any<IEnumerable<(BusinessLogic.Notifications.Enums.NotificationTypeCode,
                        BusinessLogic.Notifications.Enums.NotificationQueueType, decimal)>>(), Arg.Any<bool>())
                    .Returns(releaseRecipients.Select(x => ((decimal)x.Id, (decimal?)873M, notificationsSuccessful)));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    awardEnumTranslator: awardEnumTranslator,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>() {
                        new LinkedGrantEnvelopeDTO() { GrantType = releaseLinkedGrantRecipientQuery.AwardType } });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    // Envelope Event
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == null &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == performedName), userId, roleId);
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == ConstantProvider.SystemUserName), null, null));
                    }
                    else
                    {
                        releaseRecipients.ForEach(r =>
                        {
                            documentManagementRepository.Received(1)
                                .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                    ee.EventType == EnvelopeEventType.RecipientError &&
                                    ee.MessageType.HasValue &&
                                    ee.MessageType.Value == EnvelopeMessageType.NotificationQueueError &&
                                    ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                        });
                    }
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EventType == EnvelopeEventType.Completed && ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                });
                envelope.Status.Should().Be(EnvelopeStatus.Completed);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedPlanEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                      p =>
                      {
                          p.LinkType = RecipientDynamicType.LinkedPlans;
                      },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipientsForExerciseAgreement(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.PackageType = PackageType.ExerciseAgreement;
                        p.LinkType = RecipientDynamicType.LinkedPlans;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                      p =>
                      {
                          p.LinkType = RecipientDynamicType.LinkedPlans;
                      },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipientsForExerciseAgreement(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.PackageType = PackageType.ExerciseAgreement;
                        p.LinkType = RecipientDynamicType.LinkedPlans;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                      p =>
                      {
                          p.LinkType = RecipientDynamicType.LinkedPlans;
                      },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipientsForExerciseAgreement(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.PackageType = PackageType.ExerciseAgreement;
                        p.LinkType = RecipientDynamicType.LinkedPlans;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectLinkedGrantData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                string grantStatus,
                decimal shareBalance,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTime,
                GrantStatus expectedGrantStatus)
            {
                DateTime now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var planData = new PlanQuery()
                {
                    EffectiveDate = now.AddYears(-10),
                    Id = 46,
                    PlanName = "the plan name",
                    SecurityName = "the security name",
                    SequenceNumber = 908,
                };
                var gData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.StockOption.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = planData.PlanName,
                    GrantStatus = grantStatus,
                    GrantPackageCodeId = 7410963,
                    PlanId = planData.Id
                };
                var rsData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.RsAward.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = planData.PlanName,
                    GrantStatus = grantStatus,
                    GrantPackageCodeId = 6678,
                    PlanId = planData.Id
                };

                Should_Select_LinkedData<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery, LinkedGrantEnvelopeDTO>
                    (packageType, effectiveDate, invalidStaticRecipients,
                    phoneValid, emailValid, linkedAuth,
                    envelopeStatus, defaultAuth, recipientRole,
                    envelopeStatusDateTime, expectedStatus, expectedStatusDateTime,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (companyId, packageId, page, pageSize, repo, linkSelector) =>
                    {
                        repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(e => linkSelector(e)),
                            Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((aq, rl) => shareBalance);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    (o => configureData(o, RecipientLinkType.StockOption, RecipientLinkType.StockOption, RecipientLinkType.StockOption, eqhData, planData, gData),
                        (o1, o2) => configureExpected(o1, o2, RecipientLinkType.StockOption, eqhData, planData, gData)),
                    (o => configureData(o, RecipientLinkType.RsAward, RecipientLinkType.RsAward, RecipientLinkType.RsAward, eqhData, planData, rsData),
                        (o1, o2) => configureExpected(o1, o2, RecipientLinkType.RsAward, eqhData, planData, rsData))
                    );

                void configureData(LinkedPlanRecipientEnvelopeQuery data,
                    RecipientLinkType packageRecipientLinkType,
                    RecipientLinkType envelopeRecipientLinkType,
                    RecipientLinkType envelopeLinkrecipientLinkType,
                    EquityHolderQuery equityHolderQuery,
                    PlanQuery planQuery,
                    GrantQuery grantQuery
                    )
                {
                    data.PackageRecipientLink.LinkType = packageRecipientLinkType;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = envelopeRecipientLinkType;
                    }
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = envelopeLinkrecipientLinkType;
                    }
                    data.EquityHolder = eqhData;
                    data.CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null;
                    data.GrantQuery = grantQuery;
                    data.PlanQuery = planQuery;
                }

                void configureExpected(LinkedPlanRecipientEnvelopeQuery data,
                    DocumentManagementService.LinkedPlanDtoQuery expected,
                    RecipientLinkType recipientLinkType,
                    EquityHolderQuery equityHolderQuery,
                    PlanQuery planQuery,
                    GrantQuery grantQuery)
                {
                    expected.EquityHolderCode = equityHolderQuery.EquityHolderCode;
                    expected.FirstName = equityHolderQuery.FirstName;
                    expected.LastName = equityHolderQuery.LastName;
                    expected.MiddleName = equityHolderQuery.MiddleName;
                    expected.GrantDate = grantQuery.GrantDate;
                    expected.GrantId = grantQuery.Id;
                    expected.GrantNumber = grantQuery.GrantNumber;
                    expected.GrantType = grantQuery.GrantType;
                    expected.GrantPackageCode = grantQuery.GrantPackageCode;
                    expected.PlanName = grantQuery.PlanName;
                    expected.GrantStatus = expectedGrantStatus;
                    expected.PlanId = planQuery.Id;
                    expected.PlanName = planQuery.PlanName;
                    expected.PlanSequenceNumber = planQuery.SequenceNumber;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_FilterLinkedData(FilterData<LinkedPlanRecipientEnvelopeQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.FilterLinkedDataForExerciseAgreement), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_FilterLinkedDataForExerciseAgreement(FilterData<LinkedTransactionRecipientEnvelopeQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p =>
                    {
                        p.LinkType = RecipientDynamicType.LinkedPlans;
                        p.PackageType = PackageType.ExerciseAgreement;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                            Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize,
                            packageId)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<LinkedPlanRecipientEnvelopeQuery> data,
                List<LinkedPlanRecipientEnvelopeQuery> expected)
            {
                Should_Sort_LinkedEntities(sortDTO, data, expected,
                    p =>
                    {
                        p.PackageType = PackageType.Signature;
                        p.LinkType = RecipientDynamicType.LinkedPlans;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedPlanDtoQuery> data,
                List<LinkedPlanEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected.OfType<LinkedGrantEnvelopeDTO>().ToList(),
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                        (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sort));
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleasePlanEnvelopes
        {
            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                await ShouldNot_Release_If_Invalid_Recipients(recipientAuth, recipientRole, recipientType,
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, null));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                await Should_Validate_EquityHolderRecipient(equityHolderRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactEquityHolderRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactInfoRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectReleaseLinkedEquityHolderRecipientData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {
                var now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var soData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.StockOption.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = "plan name",
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested
                };
                var rsData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.RsAward.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = "plan name",
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested
                };

                await Should_Select_LinkedData<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(packageType, effectiveDate, phoneValid,
                    emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedValid,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(e => x(e)),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>() {
                        new LinkedPlanEnvelopeDTO(){EntityId = 1, GrantType = AwardType.ISO.ToString()} }),
                    (x => configureQuery(x, eqhData, soData), (q, e) => configureExpectation(q, e, eqhData, soData)),
                    (x => configureQuery(x, eqhData, rsData), (q, e) => configureExpectation(q, e, eqhData, rsData)));

                void configureQuery(LinkedPlanRecipientEnvelopeQuery data, EquityHolderQuery equityHolderQuery, GrantQuery grantQuery)
                {
                    data.CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null;
                    data.EquityHolder = equityHolderQuery;
                    data.GrantQuery = grantQuery;
                }
                void configureExpectation(LinkedPlanRecipientEnvelopeQuery data, DocumentManagementService.ReleaseLinkedAwardRecipientQuery expectation, EquityHolderQuery equityHolderQuery, GrantQuery grantQuery)
                {
                    expectation.AwardId = data.GrantQuery.Id;
                    expectation.AwardType = data.GrantQuery.GrantType;
                    expectation.CellPhone = data.EquityHolder.HomeCellPhone;
                    expectation.Email = data.EquityHolder.Email;
                    expectation.LastName = data.EquityHolder.LastName;
                    expectation.FirstName = data.EquityHolder.FirstName;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleasePlanEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleasePlanEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedPlanEnvelopeDTO> dtos,
                List<LinkedPlanRecipientEnvelopeQuery> data,
                List<LinkedPlanRecipientEnvelopeQuery> expected)
            {
                await Should_Filter_LinkedData(dtos, data, expected,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(f => x(f)),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, dtos));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {
                await Should_Not_Release_If_No_Match(p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (companyId, packageId, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Created)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {
                await Should_Not_Release_If_Already_Released<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(envelopeStatus,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    r =>
                    {
                        r.AwardType = AwardType.ISO.ToString();
                        r.AwardId = 1;
                        r.LinkType = new Random().Next(0, 100) % 2 == 0 ? RecipientLinkType.StockOption : RecipientLinkType.RsAward;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [InlineData(RecipientLinkType.StockOption)]
            [InlineData(RecipientLinkType.RsAward)]
            internal async Task ShouldNot_ReleaseIfInvalid(RecipientLinkType recipientLinkType)
            {
                await Should_Not_Release_If_Invalid<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    r =>
                    {
                        r.AwardType = AwardType.ISO.ToString();
                        r.AwardId = 1;
                        r.LinkType = recipientLinkType;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                await Should_Merge_Documents<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(
                    RecipientLinkType.RsAward,
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                    (id, r) =>
                    {
                        r.AwardType = AwardType.RS.ToString();
                        r.AwardId = id;
                        r.LinkType = RecipientLinkType.RsAward;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, id, uut) => uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { EntityId = id, GrantType = AwardType.ISO.ToString() } }));
            }

            [Fact]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int awardId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.StockOption,
                    AwardId = awardId,
                    Email = "email1",
                    RecipientIndex = 1,
                    AwardType = AwardType.ISO.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.RsAward,
                    AwardId = awardId,
                    Email = "email2",
                    RecipientIndex = 1,
                    AwardType = AwardType.RSA.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();

                environmentService.GetEnvironmentUrl().Returns("www.certent.com");

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId,
                        LinkType = RecipientDynamicType.LinkedPlans
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient2 }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope2);

                documentManagementRepository.GetUserName(userId, companyId).Returns(("first", "the last", null));

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedPlanEnvelopeDTO>() {
                        new LinkedPlanEnvelopeDTO(){GrantType = linkedRecipient1.AwardType, EntityId = linkedRecipient1.AwardId },
                        new LinkedPlanEnvelopeDTO(){GrantType = linkedRecipient2.AwardType, EntityId = linkedRecipient2.AwardId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(2).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(2).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(6).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(2).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(2).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(6).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }

            [Theory]
            [InlineData(true)]
            [InlineData(false)]
            internal async Task Should_ReleaseFirstSetOfRecipients(bool notificationsSuccessful)
            {
                // Arrange
                int companyId = 100;
                int userId = 200;
                int roleId = 300;
                int packageId = 400;
                PackageDtoQuery package = new PackageDtoQuery() { Id = packageId, LinkType = RecipientDynamicType.LinkedPlans };
                Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> dynSelector = null;
                Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> eqhSelector = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> companyContactEquityHolder = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> ciSelector = null;
                Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>> filterAndSort = null;
                DyanamicPackageRecipientQuery dynamicPackageRecipientQuery = new DyanamicPackageRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    LinkedType = RecipientDynamicType.LinkedPlans,
                    PackageRecipientId = 500,
                    RecipientIndex = 1,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 4,
                };
                EquityHolderRecipientQuery equityHolderRecipientQuery = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 600,
                    RecipientIndex = 2,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 3,
                    EquityHolder = new EquityHolderQuery() { Email = "eqh email", FirstName = "eqh fname", HomeCellPhone = "eqh phone", Id = 1, LastName = "eqh lname" },
                };
                CompanyContactRecipientQuery companyContactEquityHolderRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    PackageRecipientId = 700,
                    RecipientIndex = 3,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.Portal,
                        Id = 2,
                        EquityHolderQuery = new EquityHolderQuery()
                        { Email = "cc eqh email", FirstName = "cc eqh fname", HomeCellPhone = "cc eqh phone", Id = 1, LastName = "eqh lname" }
                    }
                };
                CompanyContactRecipientQuery companyContactConctactInfoRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 800,
                    RecipientIndex = 4,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.SmsTwoFactor,
                        Id = 3,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        { EmailAddress = "ci email", CellPhone = "ci phone", FirstName = "ci fname", LastName = "ci lname" }
                    }
                };
                DocumentManagementService.ReleaseLinkedAwardRecipientQuery releaseLinkedPlanRecipientQuery = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = dynamicPackageRecipientQuery.AuthType,
                    CellPhone = "Phone",
                    Email = "email",
                    EnvelopeStatus = null,
                    FirstName = "fname",
                    IsValid = true,
                    LastName = "lname",
                    PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                    RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                    RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                    RecipientType = dynamicPackageRecipientQuery.RecipientType,
                    SignOrder = dynamicPackageRecipientQuery.SignOrder,
                    AwardId = 876,
                    AwardType = AwardType.ISO.ToString(),
                    LinkType = RecipientLinkType.StockOption
                };
                Func<Task<List<decimal>>> saveTransaction = null;
                Envelope envelope = new Envelope() { Id = 1000 };
                List<EnvelopeRecipient> envelopeRecipients = new List<EnvelopeRecipient>()
                {
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = equityHolderRecipientQuery.AuthType,
                        Email = equityHolderRecipientQuery.EquityHolder.Email,
                        EntityId = equityHolderRecipientQuery.EquityHolder.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "eqh ext",
                        FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                        Id = 10001,
                        LastName =  equityHolderRecipientQuery.EquityHolder.LastName,
                        PackageRecipientId = equityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = equityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = equityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = equityHolderRecipientQuery.RecipientType,
                        SignOrder = equityHolderRecipientQuery.SignOrder,
                        SmsPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                        VendorUrl = "eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactEquityHolderRecipientQuery.AuthType,
                        Email = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.Email,
                        EntityId = companyContactEquityHolderRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc eqh ext",
                        FirstName = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName,
                        Id = 10002,
                        LastName =  companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName,
                        PackageRecipientId = companyContactEquityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactEquityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = companyContactEquityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactEquityHolderRecipientQuery.RecipientType,
                        SignOrder = companyContactEquityHolderRecipientQuery.SignOrder,
                        SmsPhone = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                        VendorUrl = "cc eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactConctactInfoRecipientQuery.AuthType,
                        Email = null,
                        EntityId = companyContactConctactInfoRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc ci ext",
                        FirstName = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                        Id = 10003,
                        LastName =  companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                        PackageRecipientId = companyContactConctactInfoRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactConctactInfoRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = companyContactConctactInfoRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactConctactInfoRecipientQuery.RecipientType,
                        SignOrder = companyContactConctactInfoRecipientQuery.SignOrder,
                        SmsPhone = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                        VendorUrl = "cc ci vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = dynamicPackageRecipientQuery.AuthType,
                        Email = releaseLinkedPlanRecipientQuery.Email,
                        EntityId = releaseLinkedPlanRecipientQuery.AwardId,
                        EnvelopeId = envelope.Id,
                        ExternalId = "dyn ext",
                        FirstName = releaseLinkedPlanRecipientQuery.FirstName,
                        Id = 10004,
                        LastName =  releaseLinkedPlanRecipientQuery.LastName,
                        PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                        RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = dynamicPackageRecipientQuery.RecipientType,
                        SignOrder = dynamicPackageRecipientQuery.SignOrder,
                        SmsPhone = releaseLinkedPlanRecipientQuery.CellPhone,
                        VendorUrl = "dyn vendor"
                    },
                };
                var releaseRecipients = envelopeRecipients.Where(r => r.SignOrder == envelopeRecipients.Min(r1 => r1.SignOrder)).ToList();
                User user = new User()
                {
                    Id = userId,
                    FirstName = "user fname",
                    LastName = "user lname"
                };
                string performedName = $"{user.FirstName} {user.LastName}";

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(package);
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(s => true);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Do<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(dyn => dynSelector = dyn.Compile()),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(eqh => eqhSelector = eqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccEqh => companyContactEquityHolder = ccEqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccCi => ciSelector = ccCi.Compile()),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>(fs => filterAndSort = fs))
                    .Returns(ci => filterAndSort(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        dynSelector(dynamicPackageRecipientQuery),
                        eqhSelector(equityHolderRecipientQuery),
                        companyContactEquityHolder(companyContactEquityHolderRecipientQuery),
                        ciSelector(companyContactConctactInfoRecipientQuery)
                    }.AsQueryable()).ToList());

                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>());
                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci => new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                    {
                        RecipientIndex = ci[0].As<ITagSpec>().RecipientIndex,
                        TagDateSigned = "TagDateSigned",
                        TagSignature = "TagSignature",
                        TagSignerInitials = "TagSignerInitials",
                        TagSignerName = "TagSignerName",
                    }.As<ITag>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1, 1)
                    .Returns((1, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { releaseLinkedPlanRecipientQuery }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 10, Id = 4 });

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(trans => saveTransaction = trans))
                    .Returns(ci => Task.FromResult(new SaveResult() { CreatedIds = saveTransaction().Result.Select(i => (int)i).ToList() } as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<Envelope>(), userId)
                    .Returns(envelope);

                documentManagementRepository.GetUserName(userId, companyId).Returns((user.FirstName, user.LastName, null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Any<EnvelopeEvent>(), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => envelopeRecipients.Single(er => er.PackageRecipientId == ci[1].As<EnvelopeRecipient>().PackageRecipientId));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<Certent.EM.DocumentManagement.Abstractions.IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Documents = new List<Certent.EM.DocumentManagement.Abstractions.ISendDocumentResult>(),
                        ExternalId = envelope.ExternalId,
                        Recipients = new List<Certent.EM.DocumentManagement.Abstractions.ISendRecipientResult>()
                        {
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "dyn ext 1",
                                Index = dynamicPackageRecipientQuery.RecipientIndex,
                                VendorUrl = "dyn vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "eqh ext 1",
                                Index = equityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc eqh ext 1",
                                Index = companyContactEquityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "cc eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc ci ext 1",
                                Index = companyContactConctactInfoRecipientQuery.RecipientIndex,
                                VendorUrl = "cc ci vendor url"
                            },
                        }
                    } as ISendEnvelopeResult));

                documentManagementRepository.When(r => r.UpdateEnvelope(envelope.Id, Arg.Any<Envelope>()))
                    .Do(ci => documentManagementRepository.GetEnvelope(ci[1].As<Envelope>().ExternalId).Returns((ci[1].As<Envelope>(), companyId)));

                documentManagementRepository.GetEnvelopeRecipients(envelope.Id)
                    .Returns(envelopeRecipients);

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                notificationRepository.QueueNotification(
                        companyId,
                        Arg.Any<IEnumerable<(BusinessLogic.Notifications.Enums.NotificationTypeCode,
                        BusinessLogic.Notifications.Enums.NotificationQueueType, decimal)>>(), Arg.Any<bool>())
                    .Returns(releaseRecipients.Select(x => ((decimal)x.Id, (decimal?)873M, notificationsSuccessful)));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    awardEnumTranslator: awardEnumTranslator,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { GrantType = releaseLinkedPlanRecipientQuery.AwardType } });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    // Envelope Event
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == null &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == performedName), userId, roleId);
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == ConstantProvider.SystemUserName), null, null));
                    }
                    else
                    {
                        releaseRecipients.ForEach(r =>
                        {
                            documentManagementRepository.Received(1)
                                .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                    ee.EventType == EnvelopeEventType.RecipientError &&
                                    ee.MessageType.HasValue &&
                                    ee.MessageType.Value == EnvelopeMessageType.NotificationQueueError &&
                                    ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                        });
                    }
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EventType == EnvelopeEventType.Completed && ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                });
                envelope.Status.Should().Be(EnvelopeStatus.Completed);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedGrantPackageCodeEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipientsForExerciseAgreement(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.PackageType = PackageType.ExerciseAgreement;
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipientsForExerciseAgreement(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.PackageType = PackageType.ExerciseAgreement;
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipientsForExerciseAgreement(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p =>
                    {
                        p.PackageType = PackageType.ExerciseAgreement;
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                    },
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectLinkedGrantData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                string grantStatus,
                decimal shareBalance,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTime,
                GrantStatus expectedGrantStatus)
            {
                DateTime now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var planData = new PlanQuery()
                {
                    EffectiveDate = now.AddYears(-10),
                    Id = 46,
                    PlanName = "the plan name",
                    SecurityName = "the security name",
                    SequenceNumber = 908,
                };
                var gData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.StockOption.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = planData.PlanName,
                    GrantStatus = grantStatus,
                    GrantPackageCodeId = 7410963,
                    PlanId = planData.Id
                };
                var rsData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.RsAward.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = planData.PlanName,
                    GrantStatus = grantStatus,
                    GrantPackageCodeId = 6678,
                    PlanId = planData.Id
                };

                Should_Select_LinkedData<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery, LinkedGrantEnvelopeDTO>
                    (packageType, effectiveDate, invalidStaticRecipients,
                    phoneValid, emailValid, linkedAuth,
                    envelopeStatus, defaultAuth, recipientRole,
                    envelopeStatusDateTime, expectedStatus, expectedStatusDateTime,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo, linkSelector) =>
                    {
                        repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(e => linkSelector(e)),
                            Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((aq, rl) => shareBalance);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    (o => configureData(o, RecipientLinkType.StockOption, RecipientLinkType.StockOption, RecipientLinkType.StockOption, eqhData, gData),
                        (o1, o2) => configureExpected(o1, o2, RecipientLinkType.StockOption, eqhData, gData)),
                    (o => configureData(o, RecipientLinkType.RsAward, RecipientLinkType.RsAward, RecipientLinkType.RsAward, eqhData, rsData),
                        (o1, o2) => configureExpected(o1, o2, RecipientLinkType.RsAward, eqhData, rsData))
                    );

                void configureData(LinkedGrantPackageCodeRecipientEnvelopeQuery data,
                    RecipientLinkType packageRecipientLinkType,
                    RecipientLinkType envelopeRecipientLinkType,
                    RecipientLinkType envelopeLinkrecipientLinkType,
                    EquityHolderQuery equityHolderQuery,
                    GrantQuery grantQuery
                    )
                {
                    data.PackageRecipientLink.LinkType = packageRecipientLinkType;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = envelopeRecipientLinkType;
                    }
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = envelopeLinkrecipientLinkType;
                    }
                    data.EquityHolder = eqhData;
                    data.CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null;
                    data.GrantQuery = grantQuery;
                }

                void configureExpected(LinkedGrantPackageCodeRecipientEnvelopeQuery data,
                    DocumentManagementService.LinkedGrantPackageCodeDtoQuery expected,
                    RecipientLinkType recipientLinkType,
                    EquityHolderQuery equityHolderQuery,
                    GrantQuery grantQuery)
                {
                    expected.EquityHolderCode = equityHolderQuery.EquityHolderCode;
                    expected.FirstName = equityHolderQuery.FirstName;
                    expected.LastName = equityHolderQuery.LastName;
                    expected.MiddleName = equityHolderQuery.MiddleName;
                    expected.GrantDate = grantQuery.GrantDate;
                    expected.GrantId = grantQuery.Id;
                    expected.GrantNumber = grantQuery.GrantNumber;
                    expected.GrantType = grantQuery.GrantType;
                    expected.GrantPackageCode = grantQuery.GrantPackageCode;
                    expected.PlanName = grantQuery.PlanName;
                    expected.GrantStatus = expectedGrantStatus;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_FilterLinkedData(FilterData<LinkedGrantPackageCodeRecipientEnvelopeQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.FilterLinkedDataForExerciseAgreement), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_FilterLinkedDataForExerciseAgreement(FilterData<LinkedTransactionRecipientEnvelopeQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p =>
                    {
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                        p.PackageType = PackageType.ExerciseAgreement;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                            Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize,
                            packageId)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<LinkedGrantPackageCodeRecipientEnvelopeQuery> data,
                List<LinkedGrantPackageCodeRecipientEnvelopeQuery> expected)
            {
                Should_Sort_LinkedEntities(sortDTO, data, expected,
                    p =>
                    {
                        p.PackageType = PackageType.Signature;
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery> data,
                List<LinkedGrantPackageCodeEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected.OfType<LinkedGrantEnvelopeDTO>().ToList(),
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                        (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sort));
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleaseGrantPackageCodeEnvelopes
        {
            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                await ShouldNot_Release_If_Invalid_Recipients(recipientAuth, recipientRole, recipientType,
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, null));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                await Should_Validate_EquityHolderRecipient(equityHolderRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactEquityHolderRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactInfoRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { new DocumentManagementService.ReleaseLinkedAwardRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectReleaseLinkedEquityHolderRecipientData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {
                var now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var soData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.StockOption.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = "plan name",
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested
                };
                var rsData = new GrantQuery()
                {
                    GrantDate = now.AddMonths(-5),
                    GrantNumber = "award number",
                    GrantType = RecipientLinkType.RsAward.ToString(),
                    GrantPackageCode = "grant pkg code",
                    Id = 54,
                    PlanName = "plan name",
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested
                };

                await Should_Select_LinkedData<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(packageType, effectiveDate, phoneValid,
                    emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedValid,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(e => x(e)),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>() {
                        new LinkedGrantPackageCodeEnvelopeDTO(){EntityId = 1, GrantType = AwardType.ISO.ToString()} }),
                    (x => configureQuery(x, eqhData, soData), (q, e) => configureExpectation(q, e, eqhData, soData)),
                    (x => configureQuery(x, eqhData, rsData), (q, e) => configureExpectation(q, e, eqhData, rsData)));

                void configureQuery(LinkedGrantPackageCodeRecipientEnvelopeQuery data, EquityHolderQuery equityHolderQuery, GrantQuery grantQuery)
                {
                    data.CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null;
                    data.EquityHolder = equityHolderQuery;
                    data.GrantQuery = grantQuery;
                }
                void configureExpectation(LinkedGrantPackageCodeRecipientEnvelopeQuery data, DocumentManagementService.ReleaseLinkedAwardRecipientQuery expectation, EquityHolderQuery equityHolderQuery, GrantQuery grantQuery)
                {
                    expectation.AwardId = data.GrantQuery.Id;
                    expectation.AwardType = data.GrantQuery.GrantType;
                    expectation.CellPhone = data.EquityHolder.HomeCellPhone;
                    expectation.Email = data.EquityHolder.Email;
                    expectation.LastName = data.EquityHolder.LastName;
                    expectation.FirstName = data.EquityHolder.FirstName;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseGrantPackageCodeEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseGrantPackageCodeEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedGrantPackageCodeEnvelopeDTO> dtos,
                List<LinkedGrantPackageCodeRecipientEnvelopeQuery> data,
                List<LinkedGrantPackageCodeRecipientEnvelopeQuery> expected)
            {
                await Should_Filter_LinkedData(dtos, data, expected,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(f => x(f)),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, dtos));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {
                await Should_Not_Release_If_No_Match(p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Created)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {
                await Should_Not_Release_If_Already_Released<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(envelopeStatus,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    r =>
                    {
                        r.AwardType = AwardType.ISO.ToString();
                        r.AwardId = 1;
                        r.LinkType = new Random().Next(0, 100) % 2 == 0 ? RecipientLinkType.StockOption : RecipientLinkType.RsAward;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Theory]
            [InlineData(RecipientLinkType.StockOption)]
            [InlineData(RecipientLinkType.RsAward)]
            internal async Task Should_Not_Release_If_Invalid(RecipientLinkType recipientLinkType)
            {
                await Should_Not_Release_If_Invalid<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    r =>
                    {
                        r.AwardType = AwardType.ISO.ToString();
                        r.AwardId = 1;
                        r.LinkType = recipientLinkType;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO() { GrantType = AwardType.ISO.ToString() } }));
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                await Should_Merge_Documents<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>(
                    RecipientLinkType.StockOption,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (id, r) =>
                    {
                        r.AwardType = AwardType.ISO.ToString();
                        r.AwardId = id;
                        r.LinkType = RecipientLinkType.StockOption;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, id, uut) => uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO() { EntityId = id, GrantType = AwardType.ISO.ToString() } }));
            }

            [Fact]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int awardId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.StockOption,
                    AwardId = awardId,
                    Email = "email1",
                    RecipientIndex = 1,
                    AwardType = AwardType.ISO.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.RsAward,
                    AwardId = awardId,
                    Email = "email2",
                    RecipientIndex = 1,
                    AwardType = AwardType.RSA.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();

                environmentService.GetEnvironmentUrl().Returns("www.certent.com");

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId,
                        LinkType = RecipientDynamicType.LinkedGrantPackageCodes
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient2 }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope2);

                documentManagementRepository.GetUserName(userId, companyId).Returns(("first", "the last", null));

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService);
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedGrantPackageCodeEnvelopeDTO>() {
                        new LinkedGrantPackageCodeEnvelopeDTO(){GrantType = linkedRecipient1.AwardType, EntityId = linkedRecipient1.AwardId },
                        new LinkedGrantPackageCodeEnvelopeDTO(){GrantType = linkedRecipient2.AwardType, EntityId = linkedRecipient2.AwardId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(2).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(2).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(6).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(2).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(2).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(6).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }

            [Theory]
            [InlineData(true)]
            [InlineData(false)]
            internal async Task Should_ReleaseFirstSetOfRecipients(bool notificationsSuccessful)
            {
                // Arrange
                int companyId = 100;
                int userId = 200;
                int roleId = 300;
                int packageId = 400;
                PackageDtoQuery package = new PackageDtoQuery() { Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes };
                Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> dynSelector = null;
                Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> eqhSelector = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> companyContactEquityHolder = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> ciSelector = null;
                Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>> filterAndSort = null;
                DyanamicPackageRecipientQuery dynamicPackageRecipientQuery = new DyanamicPackageRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                    PackageRecipientId = 500,
                    RecipientIndex = 1,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 4,
                };
                EquityHolderRecipientQuery equityHolderRecipientQuery = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 600,
                    RecipientIndex = 2,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 3,
                    EquityHolder = new EquityHolderQuery() { Email = "eqh email", FirstName = "eqh fname", HomeCellPhone = "eqh phone", Id = 1, LastName = "eqh lname" },
                };
                CompanyContactRecipientQuery companyContactEquityHolderRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    PackageRecipientId = 700,
                    RecipientIndex = 3,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.Portal,
                        Id = 2,
                        EquityHolderQuery = new EquityHolderQuery()
                        { Email = "cc eqh email", FirstName = "cc eqh fname", HomeCellPhone = "cc eqh phone", Id = 1, LastName = "eqh lname" }
                    }
                };
                CompanyContactRecipientQuery companyContactConctactInfoRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 800,
                    RecipientIndex = 4,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.SmsTwoFactor,
                        Id = 3,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        { EmailAddress = "ci email", CellPhone = "ci phone", FirstName = "ci fname", LastName = "ci lname" }
                    }
                };
                DocumentManagementService.ReleaseLinkedAwardRecipientQuery releaseLinkedGrantPackageCodeRecipientQuery = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = dynamicPackageRecipientQuery.AuthType,
                    CellPhone = "Phone",
                    Email = "email",
                    EnvelopeStatus = null,
                    FirstName = "fname",
                    IsValid = true,
                    LastName = "lname",
                    PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                    RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                    RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                    RecipientType = dynamicPackageRecipientQuery.RecipientType,
                    SignOrder = dynamicPackageRecipientQuery.SignOrder,
                    AwardId = 87,
                    AwardType = AwardType.RS.ToString(),
                    LinkType = RecipientLinkType.RsAward
                };
                Func<Task<List<decimal>>> saveTransaction = null;
                Envelope envelope = new Envelope() { Id = 1000 };
                List<EnvelopeRecipient> envelopeRecipients = new List<EnvelopeRecipient>()
                {
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = equityHolderRecipientQuery.AuthType,
                        Email = equityHolderRecipientQuery.EquityHolder.Email,
                        EntityId = equityHolderRecipientQuery.EquityHolder.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "eqh ext",
                        FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                        Id = 10001,
                        LastName =  equityHolderRecipientQuery.EquityHolder.LastName,
                        PackageRecipientId = equityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = equityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = equityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = equityHolderRecipientQuery.RecipientType,
                        SignOrder = equityHolderRecipientQuery.SignOrder,
                        SmsPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                        VendorUrl = "eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactEquityHolderRecipientQuery.AuthType,
                        Email = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.Email,
                        EntityId = companyContactEquityHolderRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc eqh ext",
                        FirstName = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName,
                        Id = 10002,
                        LastName =  companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName,
                        PackageRecipientId = companyContactEquityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactEquityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = companyContactEquityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactEquityHolderRecipientQuery.RecipientType,
                        SignOrder = companyContactEquityHolderRecipientQuery.SignOrder,
                        SmsPhone = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                        VendorUrl = "cc eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactConctactInfoRecipientQuery.AuthType,
                        Email = null,
                        EntityId = companyContactConctactInfoRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc ci ext",
                        FirstName = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                        Id = 10003,
                        LastName =  companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                        PackageRecipientId = companyContactConctactInfoRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactConctactInfoRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = companyContactConctactInfoRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactConctactInfoRecipientQuery.RecipientType,
                        SignOrder = companyContactConctactInfoRecipientQuery.SignOrder,
                        SmsPhone = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                        VendorUrl = "cc ci vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = dynamicPackageRecipientQuery.AuthType,
                        Email = releaseLinkedGrantPackageCodeRecipientQuery.Email,
                        EntityId = releaseLinkedGrantPackageCodeRecipientQuery.AwardId,
                        EnvelopeId = envelope.Id,
                        ExternalId = "dyn ext",
                        FirstName = releaseLinkedGrantPackageCodeRecipientQuery.FirstName,
                        Id = 10004,
                        LastName =  releaseLinkedGrantPackageCodeRecipientQuery.LastName,
                        PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                        RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.RsAward,
                        RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = dynamicPackageRecipientQuery.RecipientType,
                        SignOrder = dynamicPackageRecipientQuery.SignOrder,
                        SmsPhone = releaseLinkedGrantPackageCodeRecipientQuery.CellPhone,
                        VendorUrl = "dyn vendor"
                    },
                };
                var releaseRecipients = envelopeRecipients.Where(r => r.SignOrder == envelopeRecipients.Min(r1 => r1.SignOrder)).ToList();
                User user = new User()
                {
                    Id = userId,
                    FirstName = "user fname",
                    LastName = "user lname"
                };
                string performedName = $"{user.FirstName} {user.LastName}";

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(package);
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(s => true);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Do<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(dyn => dynSelector = dyn.Compile()),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(eqh => eqhSelector = eqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccEqh => companyContactEquityHolder = ccEqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccCi => ciSelector = ccCi.Compile()),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>(fs => filterAndSort = fs))
                    .Returns(ci => filterAndSort(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        dynSelector(dynamicPackageRecipientQuery),
                        eqhSelector(equityHolderRecipientQuery),
                        companyContactEquityHolder(companyContactEquityHolderRecipientQuery),
                        ciSelector(companyContactConctactInfoRecipientQuery)
                    }.AsQueryable()).ToList());

                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>());
                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci => new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                    {
                        RecipientIndex = ci[0].As<ITagSpec>().RecipientIndex,
                        TagDateSigned = "TagDateSigned",
                        TagSignature = "TagSignature",
                        TagSignerInitials = "TagSignerInitials",
                        TagSignerName = "TagSignerName",
                    }.As<ITag>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1, 1)
                    .Returns((1, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { releaseLinkedGrantPackageCodeRecipientQuery }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 10, Id = 4 });

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(trans => saveTransaction = trans))
                    .Returns(ci => Task.FromResult(new SaveResult() { CreatedIds = saveTransaction().Result.Select(i => (int)i).ToList() } as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<Envelope>(), userId)
                    .Returns(envelope);

                documentManagementRepository.GetUserName(userId, companyId).Returns((user.FirstName, user.LastName, null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Any<EnvelopeEvent>(), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => envelopeRecipients.Single(er => er.PackageRecipientId == ci[1].As<EnvelopeRecipient>().PackageRecipientId));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<Certent.EM.DocumentManagement.Abstractions.IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Documents = new List<Certent.EM.DocumentManagement.Abstractions.ISendDocumentResult>(),
                        ExternalId = envelope.ExternalId,
                        Recipients = new List<Certent.EM.DocumentManagement.Abstractions.ISendRecipientResult>()
                        {
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "dyn ext 1",
                                Index = dynamicPackageRecipientQuery.RecipientIndex,
                                VendorUrl = "dyn vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "eqh ext 1",
                                Index = equityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc eqh ext 1",
                                Index = companyContactEquityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "cc eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc ci ext 1",
                                Index = companyContactConctactInfoRecipientQuery.RecipientIndex,
                                VendorUrl = "cc ci vendor url"
                            },
                        }
                    } as ISendEnvelopeResult));

                documentManagementRepository.When(r => r.UpdateEnvelope(envelope.Id, Arg.Any<Envelope>()))
                    .Do(ci => documentManagementRepository.GetEnvelope(ci[1].As<Envelope>().ExternalId).Returns((ci[1].As<Envelope>(), companyId)));

                documentManagementRepository.GetEnvelopeRecipients(envelope.Id)
                    .Returns(envelopeRecipients);

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                notificationRepository.QueueNotification(
                        companyId,
                        Arg.Any<IEnumerable<(BusinessLogic.Notifications.Enums.NotificationTypeCode,
                        BusinessLogic.Notifications.Enums.NotificationQueueType, decimal)>>(), Arg.Any<bool>())
                    .Returns(releaseRecipients.Select(x => ((decimal)x.Id, (decimal?)873M, notificationsSuccessful)));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    awardEnumTranslator: awardEnumTranslator,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>() {
                    new LinkedGrantPackageCodeEnvelopeDTO() { GrantType = releaseLinkedGrantPackageCodeRecipientQuery.AwardType }});

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    // Envelope Event
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == null &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == performedName), userId, roleId);
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == ConstantProvider.SystemUserName), null, null));
                    }
                    else
                    {
                        releaseRecipients.ForEach(r =>
                        {
                            documentManagementRepository.Received(1)
                                .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                    ee.EventType == EnvelopeEventType.RecipientError &&
                                    ee.MessageType.HasValue &&
                                    ee.MessageType.Value == EnvelopeMessageType.NotificationQueueError &&
                                    ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                        });
                    }
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EventType == EnvelopeEventType.Completed && ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                });
                envelope.Status.Should().Be(EnvelopeStatus.Completed);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedDistributionGroupEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectLinkedCompanyContactData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTIme)
            {
                DateTime now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var ciData = new CompanyContactInfoQuery()
                {
                    EmailAddress = "ci email",
                    CellPhone = "ci phone",
                    CompanyName = "ci company name",
                    FirstName = "ci fname",
                    LastName = "ci lname",
                    Title = "ci title",
                };

                Should_Select_LinkedData<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery, LinkedDistributionGroupEnvelopeDTO>
                    (packageType, effectiveDate, invalidStaticRecipients,
                    phoneValid, emailValid, linkedAuth,
                    envelopeStatus, defaultAuth, recipientRole,
                    envelopeStatusDateTime, expectedStatus, expectedStatusDateTIme,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, page, pageSize, repo, linkSelector) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(x => linkSelector(x)),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                (o => configureData(o, RecipientLinkType.CompanyContact, RecipientLinkType.CompanyContact, RecipientLinkType.CompanyContact, null, ciData),
                    (o1, o2) => configureExpected(o1, o2, RecipientLinkType.CompanyContact, null, ciData)),
                (o => configureData(o, RecipientLinkType.CompanyContact, RecipientLinkType.CompanyContact, RecipientLinkType.EquityHolder, eqhData, null),
                    (o1, o2) => configureExpected(o1, o2, RecipientLinkType.CompanyContact, eqhData, null))
                );

                void configureData(LinkedDistributionGroupEnvelopeRecipientQuery data,
                    RecipientLinkType packageRecipientLinkType,
                    RecipientLinkType envelopeRecipientLinkType,
                    RecipientLinkType envelopeLinkrecipientLinkType,
                    EquityHolderQuery equityHolderQuery,
                    CompanyContactInfoQuery companyContactInfoQuery
                    )
                {
                    data.PackageRecipientLink.LinkType = packageRecipientLinkType;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = envelopeRecipientLinkType;
                    }
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = envelopeLinkrecipientLinkType;
                    }
                    data.EquityHolder = eqhData;
                    data.CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = defaultAuth.HasValue ? defaultAuth.Value : default,
                        CompanyContactInfoQuery = companyContactInfoQuery,
                        EquityHolderQuery = equityHolderQuery,
                        Id = 3456
                    };
                }

                void configureExpected(LinkedDistributionGroupEnvelopeRecipientQuery data,
                    DocumentManagementService.LinkedDistributionGroupDtoQuery expected,
                    RecipientLinkType recipientLinkType,
                    EquityHolderQuery equityHolderQuery,
                    CompanyContactInfoQuery companyContactInfoQuery)
                {
                    expected.EquityHolderCode = equityHolderQuery?.EquityHolderCode;
                    expected.FirstName = equityHolderQuery != null ? equityHolderQuery.FirstName :
                        companyContactInfoQuery != null ? companyContactInfoQuery.FirstName :
                        null;
                    expected.MiddleName = equityHolderQuery != null ? equityHolderQuery.MiddleName :
                        null;
                    expected.LastName = equityHolderQuery != null ? equityHolderQuery.LastName :
                        companyContactInfoQuery != null ? companyContactInfoQuery.LastName :
                        null;
                    expected.LinkType = data.PackageRecipientLink.LinkType;
                    expected.CompanyContactId = data.CompanyContactQuery.Id;
                    expected.CompanyName = equityHolderQuery != null ? equityHolderQuery.CompanyName :
                        companyContactInfoQuery != null ? companyContactInfoQuery.CompanyName :
                        null;
                    expected.Title = equityHolderQuery != null ? equityHolderQuery.JobTitle :
                        companyContactInfoQuery != null ? companyContactInfoQuery.Title :
                        null;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes))]
            internal void Should_FilterLinkedEntities(FilterData<LinkedDistributionGroupEnvelopeRecipientQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, page, pageSize, repo, filter) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(f => filter(f)),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes))]
            internal void Should_SortLinkedEntities(
                SortDTO sortDTO,
                List<LinkedDistributionGroupEnvelopeRecipientQuery> data,
                List<LinkedDistributionGroupEnvelopeRecipientQuery> expected)
            {
                Should_Sort_LinkedEntities(sortDTO, data, expected,
                    p =>
                    {
                        p.PackageType = PackageType.Signature;
                        p.LinkType = RecipientDynamicType.LinkedDistributionGroups;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(f => filter(f)),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedDistributionGroupDtoQuery> data,
                List<LinkedDistributionGroupEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                        (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sort));
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleaseDistributionGroupEnvelopes
        {
            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                await ShouldNot_Release_If_Invalid_Recipients(recipientAuth, recipientRole, recipientType,
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, null));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                await Should_Validate_EquityHolderRecipient(equityHolderRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { new DocumentManagementService.ReleaseCompanyContactRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactEquityHolderRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { new DocumentManagementService.ReleaseCompanyContactRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactInfoRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { new DocumentManagementService.ReleaseCompanyContactRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectReleaseLinkedCompanyContactRecipientData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {
                var now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var ciData = new CompanyContactQuery()
                {
                    RecipientAuth = defaultAuth.HasValue ? defaultAuth.Value : RecipientAuth.None,
                    CompanyContactInfoQuery = new CompanyContactInfoQuery()
                    {
                        CellPhone = "ci phone",
                        EmailAddress = "ci email",
                        CompanyName = "ci company",
                        FirstName = "ci fname",
                        LastName = "ci lname",
                        Title = "ci title"
                    },
                    EquityHolderQuery = null,
                    Id = 980
                };
                var ceqhData = new CompanyContactQuery()
                {
                    RecipientAuth = defaultAuth.HasValue ? defaultAuth.Value : RecipientAuth.None,
                    CompanyContactInfoQuery = null,
                    EquityHolderQuery = eqhData,
                    Id = 980
                };

                await Should_Select_LinkedData<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>(packageType, effectiveDate, phoneValid,
                    emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedValid,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(e => x(e)),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() {
                        new LinkedDistributionGroupEnvelopeDTO(){EntityId = 1}
                    }),
                    (x => configureQuery(x, ceqhData, eqhData), (q, e) => configureExpectation(q, e, ceqhData, eqhData)),
                    (x => configureQuery(x, ciData, null), (q, e) => configureExpectation(q, e, ciData, null))
                    );

                void configureQuery(LinkedDistributionGroupEnvelopeRecipientQuery data, CompanyContactQuery companyContactQuery, EquityHolderQuery equityHolderQuery)
                {
                    data.CompanyContactQuery = companyContactQuery;
                    data.EquityHolder = equityHolderQuery;
                    data.PackageRecipientLink.LinkType = RecipientLinkType.DistributionGroup;
                }
                void configureExpectation(LinkedDistributionGroupEnvelopeRecipientQuery data, DocumentManagementService.ReleaseCompanyContactRecipientQuery expectation, CompanyContactQuery companyContactQuery, EquityHolderQuery equityHolderQuery)
                {
                    expectation.CompanyContactId = companyContactQuery.Id;
                    expectation.CellPhone = companyContactQuery.CompanyContactInfoQuery != null ? companyContactQuery.CompanyContactInfoQuery.CellPhone :
                            companyContactQuery.EquityHolderQuery != null ? companyContactQuery.EquityHolderQuery.HomeCellPhone :
                            null;
                    expectation.Email = companyContactQuery.CompanyContactInfoQuery != null ? companyContactQuery.CompanyContactInfoQuery.EmailAddress :
                            companyContactQuery.EquityHolderQuery != null ? companyContactQuery.EquityHolderQuery.Email :
                            null;
                    expectation.FirstName = companyContactQuery.CompanyContactInfoQuery != null ? companyContactQuery.CompanyContactInfoQuery.FirstName :
                            companyContactQuery.EquityHolderQuery != null ? companyContactQuery.EquityHolderQuery.FirstName :
                            null;
                    expectation.LastName = companyContactQuery.CompanyContactInfoQuery != null ? companyContactQuery.CompanyContactInfoQuery.LastName :
                            companyContactQuery.EquityHolderQuery != null ? companyContactQuery.EquityHolderQuery.LastName :
                            null;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseDistributionGroupEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseDistributionGroupEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedDistributionGroupEnvelopeDTO> dtos,
                List<LinkedDistributionGroupEnvelopeRecipientQuery> data,
                List<LinkedDistributionGroupEnvelopeRecipientQuery> expected)
            {
                await Should_Filter_LinkedData(dtos, data, expected,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(f => x(f)),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, dtos));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {
                await Should_Not_Release_If_No_Match(p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() }));
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Created)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {
                await Should_Not_Release_If_Already_Released<DocumentManagementService.ReleaseCompanyContactRecipientQuery>(envelopeStatus,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    r => r.CompanyContactId = 101,
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() }));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfInvalid()
            {
                await Should_Not_Release_If_Invalid<DocumentManagementService.ReleaseCompanyContactRecipientQuery>(
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    r =>
                    {
                        r.CompanyContactId = 101;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() }));
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                await Should_Merge_Documents<DocumentManagementService.ReleaseCompanyContactRecipientQuery>(
                    RecipientLinkType.CompanyContact,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (id, r) =>
                    {
                        r.CompanyContactId = id;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, id, uut) => uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() { EntityId = id } }));
            }

            [Fact]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int equityHolder1Id = 5;
                int equityHolder2Id = 15;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                //var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseCompanyContactRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email1",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    CompanyContactId = equityHolder1Id
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseCompanyContactRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email2",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    CompanyContactId = equityHolder2Id
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();

                environmentService.GetEnvironmentUrl().Returns("www.certent.com");

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId,
                        LinkType = RecipientDynamicType.LinkedDistributionGroups
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { linkedRecipient2 }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope2);

                documentManagementRepository.GetUserName(userId, companyId).Returns(("first", "the last", null));

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.CompanyContactId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.CompanyContactId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService);
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedDistributionGroupEnvelopeDTO>() {
                        new LinkedDistributionGroupEnvelopeDTO(){EntityId = linkedRecipient1.CompanyContactId },
                        new LinkedDistributionGroupEnvelopeDTO(){EntityId = linkedRecipient2.CompanyContactId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(2).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(2).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.CompanyContactId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.CompanyContactId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(6).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(2).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(2).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(6).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }

            [Theory]
            [InlineData(true)]
            [InlineData(false)]
            internal async Task Should_ReleaseFirstSetOfRecipients(bool notificationsSuccessful)
            {
                // Arrange
                int companyId = 100;
                int userId = 200;
                int roleId = 300;
                int packageId = 400;
                PackageDtoQuery package = new PackageDtoQuery() { Id = packageId, LinkType = RecipientDynamicType.LinkedDistributionGroups };
                Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> dynSelector = null;
                Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> eqhSelector = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> companyContactEquityHolder = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> ciSelector = null;
                Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>> filterAndSort = null;
                DyanamicPackageRecipientQuery dynamicPackageRecipientQuery = new DyanamicPackageRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    LinkedType = RecipientDynamicType.LinkedDistributionGroups,
                    PackageRecipientId = 500,
                    RecipientIndex = 1,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 4,
                };
                EquityHolderRecipientQuery equityHolderRecipientQuery = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 600,
                    RecipientIndex = 2,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 3,
                    EquityHolder = new EquityHolderQuery() { Email = "eqh email", FirstName = "eqh fname", HomeCellPhone = "eqh phone", Id = 1, LastName = "eqh lname" },
                };
                CompanyContactRecipientQuery companyContactEquityHolderRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    PackageRecipientId = 700,
                    RecipientIndex = 3,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.Portal,
                        Id = 2,
                        EquityHolderQuery = new EquityHolderQuery()
                        { Email = "cc eqh email", FirstName = "cc eqh fname", HomeCellPhone = "cc eqh phone", Id = 1, LastName = "eqh lname" }
                    }
                };
                CompanyContactRecipientQuery companyContactConctactInfoRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 800,
                    RecipientIndex = 4,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.SmsTwoFactor,
                        Id = 3,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        { EmailAddress = "ci email", CellPhone = "ci phone", FirstName = "ci fname", LastName = "ci lname" }
                    }
                };
                DocumentManagementService.ReleaseCompanyContactRecipientQuery releaseLinkedCompanyContactRecipientQuery = new DocumentManagementService.ReleaseCompanyContactRecipientQuery()
                {
                    AuthType = dynamicPackageRecipientQuery.AuthType,
                    CellPhone = "Phone",
                    Email = "email",
                    EnvelopeStatus = null,
                    FirstName = "fname",
                    IsValid = true,
                    LastName = "lname",
                    PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                    RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                    RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                    RecipientType = dynamicPackageRecipientQuery.RecipientType,
                    SignOrder = dynamicPackageRecipientQuery.SignOrder,
                    CompanyContactId = 876
                };
                Func<Task<List<decimal>>> saveTransaction = null;
                Envelope envelope = new Envelope() { Id = 1000 };
                List<EnvelopeRecipient> envelopeRecipients = new List<EnvelopeRecipient>()
                {
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = equityHolderRecipientQuery.AuthType,
                        Email = equityHolderRecipientQuery.EquityHolder.Email,
                        EntityId = equityHolderRecipientQuery.EquityHolder.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "eqh ext",
                        FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                        Id = 10001,
                        LastName =  equityHolderRecipientQuery.EquityHolder.LastName,
                        PackageRecipientId = equityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = equityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = equityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = equityHolderRecipientQuery.RecipientType,
                        SignOrder = equityHolderRecipientQuery.SignOrder,
                        SmsPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                        VendorUrl = "eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactEquityHolderRecipientQuery.AuthType,
                        Email = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.Email,
                        EntityId = companyContactEquityHolderRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc eqh ext",
                        FirstName = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName,
                        Id = 10002,
                        LastName =  companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName,
                        PackageRecipientId = companyContactEquityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactEquityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = companyContactEquityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactEquityHolderRecipientQuery.RecipientType,
                        SignOrder = companyContactEquityHolderRecipientQuery.SignOrder,
                        SmsPhone = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                        VendorUrl = "cc eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactConctactInfoRecipientQuery.AuthType,
                        Email = null,
                        EntityId = companyContactConctactInfoRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc ci ext",
                        FirstName = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                        Id = 10003,
                        LastName =  companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                        PackageRecipientId = companyContactConctactInfoRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactConctactInfoRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = companyContactConctactInfoRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactConctactInfoRecipientQuery.RecipientType,
                        SignOrder = companyContactConctactInfoRecipientQuery.SignOrder,
                        SmsPhone = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                        VendorUrl = "cc ci vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = dynamicPackageRecipientQuery.AuthType,
                        Email = releaseLinkedCompanyContactRecipientQuery.Email,
                        EntityId = releaseLinkedCompanyContactRecipientQuery.CompanyContactId,
                        EnvelopeId = envelope.Id,
                        ExternalId = "dyn ext",
                        FirstName = releaseLinkedCompanyContactRecipientQuery.FirstName,
                        Id = 10004,
                        LastName =  releaseLinkedCompanyContactRecipientQuery.LastName,
                        PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                        RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.CompanyContact,
                        RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = dynamicPackageRecipientQuery.RecipientType,
                        SignOrder = dynamicPackageRecipientQuery.SignOrder,
                        SmsPhone = releaseLinkedCompanyContactRecipientQuery.CellPhone,
                        VendorUrl = "dyn vendor"
                    },
                };
                var releaseRecipients = envelopeRecipients.Where(r => r.SignOrder == envelopeRecipients.Min(r1 => r1.SignOrder)).ToList();
                User user = new User()
                {
                    Id = userId,
                    FirstName = "user fname",
                    LastName = "user lname"
                };
                string performedName = $"{user.FirstName} {user.LastName}";

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(package);
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(s => true);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Do<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(dyn => dynSelector = dyn.Compile()),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(eqh => eqhSelector = eqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccEqh => companyContactEquityHolder = ccEqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccCi => ciSelector = ccCi.Compile()),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>(fs => filterAndSort = fs))
                    .Returns(ci => filterAndSort(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        dynSelector(dynamicPackageRecipientQuery),
                        eqhSelector(equityHolderRecipientQuery),
                        companyContactEquityHolder(companyContactEquityHolderRecipientQuery),
                        ciSelector(companyContactConctactInfoRecipientQuery)
                    }.AsQueryable()).ToList());

                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>());
                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci => new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                    {
                        RecipientIndex = ci[0].As<ITagSpec>().RecipientIndex,
                        TagDateSigned = "TagDateSigned",
                        TagSignature = "TagSignature",
                        TagSignerInitials = "TagSignerInitials",
                        TagSignerName = "TagSignerName",
                    }.As<ITag>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1, 1)
                    .Returns((1, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>() { releaseLinkedCompanyContactRecipientQuery }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 10, Id = 4 });

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(trans => saveTransaction = trans))
                    .Returns(ci => Task.FromResult(new SaveResult() { CreatedIds = saveTransaction().Result.Select(i => (int)i).ToList() } as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<Envelope>(), userId)
                    .Returns(envelope);

                documentManagementRepository.GetUserName(userId, companyId).Returns((user.FirstName, user.LastName, null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Any<EnvelopeEvent>(), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => envelopeRecipients.Single(er => er.PackageRecipientId == ci[1].As<EnvelopeRecipient>().PackageRecipientId));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<Certent.EM.DocumentManagement.Abstractions.IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Documents = new List<Certent.EM.DocumentManagement.Abstractions.ISendDocumentResult>(),
                        ExternalId = envelope.ExternalId,
                        Recipients = new List<Certent.EM.DocumentManagement.Abstractions.ISendRecipientResult>()
                        {
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "dyn ext 1",
                                Index = dynamicPackageRecipientQuery.RecipientIndex,
                                VendorUrl = "dyn vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "eqh ext 1",
                                Index = equityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc eqh ext 1",
                                Index = companyContactEquityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "cc eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc ci ext 1",
                                Index = companyContactConctactInfoRecipientQuery.RecipientIndex,
                                VendorUrl = "cc ci vendor url"
                            },
                        }
                    } as ISendEnvelopeResult));

                documentManagementRepository.When(r => r.UpdateEnvelope(envelope.Id, Arg.Any<Envelope>()))
                    .Do(ci => documentManagementRepository.GetEnvelope(ci[1].As<Envelope>().ExternalId).Returns((ci[1].As<Envelope>(), companyId)));

                documentManagementRepository.GetEnvelopeRecipients(envelope.Id)
                    .Returns(envelopeRecipients);

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                notificationRepository.QueueNotification(
                        companyId,
                        Arg.Any<IEnumerable<(BusinessLogic.Notifications.Enums.NotificationTypeCode,
                        BusinessLogic.Notifications.Enums.NotificationQueueType, decimal)>>(), Arg.Any<bool>())
                    .Returns(releaseRecipients.Select(x => ((decimal)x.Id, (decimal?)873M, notificationsSuccessful)));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { null });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    // Envelope Event
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == null &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == performedName), userId, roleId);
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == ConstantProvider.SystemUserName), null, null));
                    }
                    else
                    {
                        releaseRecipients.ForEach(r =>
                        {
                            documentManagementRepository.Received(1)
                                .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                    ee.EventType == EnvelopeEventType.RecipientError &&
                                    ee.MessageType.HasValue &&
                                    ee.MessageType.Value == EnvelopeMessageType.NotificationQueueError &&
                                    ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                        });
                    }
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EventType == EnvelopeEventType.Completed && ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                });
                envelope.Status.Should().Be(EnvelopeStatus.Completed);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleaseEnvelopeForExercise
        {
            [Fact]
            public async Task Should_RequireAtMostOnePackage_Plan()
            {
                // Arrange
                int companyId = 765890;
                int userId = 098988;
                int roleId = 6789887;
                int exerciseId = 2345432;
                string exerciseAgreementType = "Plan";
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                companyRepository.GetExerciseAgreementType(companyId).Returns(exerciseAgreementType);
                documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = 5 },
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = 6 },
                }));

                ILogger<DocumentManagementService> _logger = Substitute.For<ILogger<DocumentManagementService>>();

                // Act
                IDocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository, logger: _logger);
                ISaveResult result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Assert
                result.Successful.Should().BeFalse();
                result.Errors.Should().ContainSingle().Which.Should().Be("Multiple packages reference this exercise. Cannot release envelope");
            }

            [Fact]
            public async Task Should_RequireAtMostOnePackage_GrantPackageCode()
            {
                // Arrange
                int companyId = 765890;
                int userId = 098988;
                int roleId = 6789887;
                int exerciseId = 2345432;
                string exerciseAgreementType = "Grant Package Code";
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                companyRepository.GetExerciseAgreementType(companyId).Returns(exerciseAgreementType);
                documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = 5 },
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = 6 },
                }));

                ILogger<DocumentManagementService> _logger = Substitute.For<ILogger<DocumentManagementService>>();

                // Act
                IDocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository, logger: _logger);
                ISaveResult result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Assert
                result.Successful.Should().BeFalse();
                result.Errors.Should().ContainSingle().Which.Should().Be("Multiple packages reference this exercise. Cannot release envelope");
            }

            [Fact]
            public async Task Should_RequireAllNonFirstResultToBeVoid_Plan()
            {
                // Arrange
                int companyId = 765890;
                int userId = 098988;
                int roleId = 6789887;
                int exerciseId = 2345432;
                string exerciseAgreementType = "Plan";
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                companyRepository.GetExerciseAgreementType(companyId).Returns(exerciseAgreementType);
                documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = 5, EnvelopeStatus = EnvelopeStatus.Pending },
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = 5, EnvelopeStatus = EnvelopeStatus.Released },
                }));

                ILogger<DocumentManagementService> _logger = Substitute.For<ILogger<DocumentManagementService>>();

                // Act
                IDocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository, logger: _logger);
                ISaveResult result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Assert
                result.Successful.Should().BeFalse();
                result.Errors.Should().ContainSingle().Which.Should().Be("Exercise contains existing envelope and cannot be re-released");
            }

            [Fact]
            public async Task Should_RequireAllNonFirstResultToBeVoid_GrantPackageCode()
            {
                // Arrange
                int companyId = 765890;
                int userId = 098988;
                int roleId = 6789887;
                int exerciseId = 2345432;
                string exerciseAgreementType = "Grant Package Code";
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                companyRepository.GetExerciseAgreementType(companyId).Returns(exerciseAgreementType);
                documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = 5, EnvelopeStatus = EnvelopeStatus.Pending },
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = 5, EnvelopeStatus = EnvelopeStatus.Released },
                }));

                ILogger<DocumentManagementService> _logger = Substitute.For<ILogger<DocumentManagementService>>();

                // Act
                IDocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository, logger: _logger);
                ISaveResult result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Assert
                result.Successful.Should().BeFalse();
                result.Errors.Should().ContainSingle().Which.Should().Be("Exercise contains existing envelope and cannot be re-released");
            }

            [Fact]
            public async Task Should_ReleaseFirstLink_Plan()
            {
                // Arrange
                int companyId = 765890;
                int userId = 098988;
                int roleId = 6789887;
                int exerciseId = 2345432;
                string exerciseAgreementType = "Plan";
                int packageId = 65434;
                Func<Task<List<decimal>>> transFunc = null;
                int envelopeId = 436589;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                companyRepository.GetExerciseAgreementType(companyId).Returns(exerciseAgreementType);
                documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery() { PackageId = packageId, EnvelopeStatus = null, TransactionId = exerciseId },
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = packageId, EnvelopeStatus = EnvelopeStatus.Voided },
                }));

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { Id = packageId, PackageType = PackageType.ExerciseAgreement });
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        new DocumentManagementService.ReleasePackageRecipientQuery(){RecipientType = RecipientType.Dynamic, RecipientLinkType = RecipientLinkType.Plan, RecipientIndex = 1}
                    });

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>()
                    {
                        new BusinessLogic.Documents.Document(){ UseMergeTags = false, DocId = 10 }
                    });

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>()).Returns(new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                {
                    TagSignature = "TagSignature" + 1,
                    TagDateSigned = "TagDateSigned" + 1,
                    TagSignerInitials = "TagSignerInitials" + 1,
                    TagSignerName = "TagSignerName" + 1
                });

                documentManagementRepository.CreateRelease(companyId).Returns(new PackageRelease());
                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(f => transFunc = f))
                    .Returns(Task.FromResult(new SaveResult() as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<BusinessLogic.Documents.Envelopes.Envelope>(), userId)
                    .Returns(new BusinessLogic.Documents.Envelopes.Envelope() { Id = envelopeId });

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                documentManagementRepository.GetUserName(userId, companyId).Returns(("fname", "lname", null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.PerformedBy == "fname, lname"), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelopeId, Arg.Is<EnvelopeRecipient>(er => er.EntityId == exerciseId && er.RecipientLinkType == RecipientLinkType.Exercise))
                    .Returns(new EnvelopeRecipient() { EnvelopeId = envelopeId });

                documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelopeId, Arg.Any<EnvelopeDocument>(), Arg.Any<BusinessLogic.Documents.Document>())
                    .Returns(new EnvelopeDocument());

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Recipients = new List<ISendRecipientResult>(),
                        Documents = new List<ISendDocumentResult>(),
                        ExternalId = "ext id"
                    }
                    as ISendEnvelopeResult));

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                IDocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    companyRepository: companyRepository,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Calling this so that it's functionality is exercised as well
                await transFunc();

                // Assert
                result.Successful.Should().BeTrue();
                result.Messages.Should().ContainSingle().Which.Should().Be("1 envelope(s) released, 0 envelopes unable to be released, 0 envelopes were already released");
            }

            [Fact]
            public async Task Should_ReleaseFirstLink_GrantPackageCode()
            {
                // Arrange
                int companyId = 765890;
                int userId = 098988;
                int roleId = 6789887;
                int exerciseId = 2345432;
                string exerciseAgreementType = "Grant Package Code";
                int packageId = 65434;
                Func<Task<List<decimal>>> transFunc = null;
                int envelopeId = 436589;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();

                companyRepository.GetExerciseAgreementType(companyId).Returns(exerciseAgreementType);
                documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery() { PackageId = packageId, EnvelopeStatus = null, TransactionId = exerciseId },
                    new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery(){PackageId = packageId, EnvelopeStatus = EnvelopeStatus.Voided },
                }));

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { Id = packageId, PackageType = PackageType.ExerciseAgreement });
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        new DocumentManagementService.ReleasePackageRecipientQuery(){RecipientType = RecipientType.Dynamic, RecipientLinkType = RecipientLinkType.Plan, RecipientIndex = 1}
                    });

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>()
                    {
                        new BusinessLogic.Documents.Document(){ UseMergeTags = false, DocId = 10 }
                    });

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>()).Returns(new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                {
                    TagSignature = "TagSignature" + 1,
                    TagDateSigned = "TagDateSigned" + 1,
                    TagSignerInitials = "TagSignerInitials" + 1,
                    TagSignerName = "TagSignerName" + 1
                });

                documentManagementRepository.CreateRelease(companyId).Returns(new PackageRelease());
                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(f => transFunc = f))
                    .Returns(Task.FromResult(new SaveResult() as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<BusinessLogic.Documents.Envelopes.Envelope>(), userId)
                    .Returns(new BusinessLogic.Documents.Envelopes.Envelope() { Id = envelopeId });

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                documentManagementRepository.GetUserName(userId, companyId).Returns(("fname", "lname", null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.PerformedBy == "fname, lname"), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelopeId, Arg.Is<EnvelopeRecipient>(er => er.EntityId == exerciseId && er.RecipientLinkType == RecipientLinkType.Exercise))
                    .Returns(new EnvelopeRecipient() { EnvelopeId = envelopeId });

                documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelopeId, Arg.Any<EnvelopeDocument>(), Arg.Any<BusinessLogic.Documents.Document>())
                    .Returns(new EnvelopeDocument());

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Recipients = new List<ISendRecipientResult>(),
                        Documents = new List<ISendDocumentResult>(),
                        ExternalId = "ext id"
                    } as ISendEnvelopeResult));

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                IDocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    companyRepository: companyRepository,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Calling this so that it's functionality is exercised as well
                await transFunc();

                // Assert
                result.Successful.Should().BeTrue();
                result.Messages.Should().ContainSingle().Which.Should().Be("1 envelope(s) released, 0 envelopes unable to be released, 0 envelopes were already released");
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetEnvelopeDetails
        {
            [Fact]
            internal void Should_SelectData()
            {
                // Arrange
                int companyId = 203;
                int envelopeId = 76;
                var createdDate = DateTimeOffset.Now.AddDays(-2);
                var releasedDate = DateTimeOffset.Now.AddDays(-1);
                var statusDate = DateTimeOffset.Now.AddDays(1);
                int entityId = 234567;
                RecipientLinkType recipientLinkType = RecipientLinkType.RsAward;
                var packageData = new DocumentPackageQuery()
                {
                    Id = 8790,
                };
                var envelopeData = new PackageEnvelopeQuery()
                {
                    EnvelopeStatus = EnvelopeStatus.WaitingForOthers,
                    SequenceNumber = 951
                };
                var events = new List<PackageEnvelopeEventQuery>()
                {
                    new PackageEnvelopeEventQuery()
                    {
                        EnvelopeEventType = EnvelopeEventType.Created,
                        Message = "bleh",
                        PerformedBy = "you know who",
                        TimeStamp = createdDate,
                    },
                    new PackageEnvelopeEventQuery()
                    {
                        EnvelopeEventType = EnvelopeEventType.Released,
                        Message = null,
                        PerformedBy = null,
                        TimeStamp = releasedDate
                    },
                    new PackageEnvelopeEventQuery()
                    {
                        EnvelopeEventType = EnvelopeEventType.RecipientSigned,
                        Message = null,
                        PerformedBy = null,
                         TimeStamp = statusDate
                    }
                }.AsQueryable();
                var recipients = new List<PackageEnvelopeRecipientQuery>()
                {
                    new PackageEnvelopeRecipientQuery()
                    {
                        RecipientType = RecipientType.CompanyContact,
                        EntityId = 987
                    },
                    new PackageEnvelopeRecipientQuery()
                    {
                        RecipientType = RecipientType.Dynamic,
                        EntityId = entityId,
                        RecipientLinkType  = recipientLinkType,
                    }
                }.AsQueryable();
                string code = "some code";

                Expression<Func<DocumentPackageQuery, PackageEnvelopeQuery, IQueryable<PackageEnvelopeEventQuery>, IQueryable<PackageEnvelopeRecipientQuery>, string, int, DocumentManagementService.EnvelopeDetailDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetEnvelopeDetails(companyId, envelopeId,
                    Arg.Do<Expression<Func<DocumentPackageQuery, PackageEnvelopeQuery, IQueryable<PackageEnvelopeEventQuery>, IQueryable<PackageEnvelopeRecipientQuery>, string, int, DocumentManagementService.EnvelopeDetailDtoQuery>>>(e => selector = e))
                    .Returns(ci => selector.Compile()(packageData, envelopeData, events, recipients, code, -1));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                EnvelopeDetailDTO result = uut.GetEnvelopeDetail(companyId, envelopeId);

                // Assert
                result.Should()
                    .BeEquivalentTo(new EnvelopeDetailDTO()
                    {
                        CreatedDate = createdDate,
                        EntityId = entityId,
                        EnvelopeCode = $"ENV-{envelopeData.SequenceNumber}",
                        EnvelopeStatus = envelopeData.EnvelopeStatus.ToString(),
                        LinkToCode = code,
                        LinkType = recipientLinkType.ToString(),
                        PackageId = packageData.Id,
                        ReleaseDate = releasedDate,
                        StatusDate = statusDate
                    });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedEquityHolderEnvelopeValidations
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedEquityHolderEnvelopeValidations.ValidateLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedEquityHolderEnvelopeValidations))]
            public void Should_ValidateLinkedRecipient(LinkedEquityHolderRecipientEnvelopeQuery linkedEquityHolderRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>> filter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(q => filter = q),
                    1, 1)
                .Returns(ci => (1, filter(new List<LinkedEquityHolderRecipientEnvelopeQuery>() { linkedEquityHolderRecipientEnvelopeQuery }.AsQueryable()).ToList()));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedEquityHolderEnvelopeValidations(companyId, packageId, linkedEquityHolderRecipientEnvelopeQuery.EquityHolder.Id);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.LinkedEnvelopePackageRecipientValidationData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_ValidateLinkedEnvelopePackageRecipient(DocumentManagementService.RecipientQuery recipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns((0, new List<LinkedEquityHolderRecipientEnvelopeQuery>()
                {
                    new LinkedEquityHolderRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid.eqh@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            PackageRecipientId = 20,
                            RecipientIndex = 30,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 40
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.EquityHolder,
                            PackageRecipientLinkId = 50
                        }
                    }
                }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedEquityHolderEnvelopeValidations(companyId, packageId, 0);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Fact]
            public void Should_ValidationUniqueEmails()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedEquityHolderRecipientEnvelopeQuery linkedEquityHolderRecipientEnvelopeQuery = new LinkedEquityHolderRecipientEnvelopeQuery()
                {
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.EquityHolder,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedEquityHolderRecipientEnvelopeQuery>() { linkedEquityHolderRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedEquityHolderEnvelopeValidations(companyId, packageId, linkedEquityHolderRecipientEnvelopeQuery.EquityHolder.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{linkedEquityHolderRecipientEnvelopeQuery.EquityHolder.LastName}, {linkedEquityHolderRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = linkedEquityHolderRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = linkedEquityHolderRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = linkedEquityHolderRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedAwardEnvelopeValidations
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopeValidations.ValidateLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopeValidations))]
            public void Should_ValidateLinkedRecipient(LinkedAwardRecipientEnvelopeQuery LinkedAwardRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>> filter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, LinkedAwardRecipientEnvelopeQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(q => filter = q),
                    1, 1)
                .Returns(ci => (1, filter(new List<LinkedAwardRecipientEnvelopeQuery>() { LinkedAwardRecipientEnvelopeQuery }.AsQueryable()).ToList()));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidations(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.LinkedEnvelopePackageRecipientValidationData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_ValidateLinkedEnvelopePackageRecipient(DocumentManagementService.RecipientQuery recipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, LinkedAwardRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns((0, new List<LinkedAwardRecipientEnvelopeQuery>()
                {
                    new LinkedAwardRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid.eqh@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            PackageRecipientId = 20,
                            RecipientIndex = 30,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 40
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.RsAward,
                            PackageRecipientLinkId = 50
                        }
                    }
                }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidations(companyId, packageId, 0, RecipientLinkType.RsAward);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Fact]
            public void Should_Validate_GrantAcceptancePackage_RS()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedAwardRecipientEnvelopeQuery LinkedAwardRecipientEnvelopeQuery = new LinkedAwardRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5,
                        GrantActionSetup = GrantActionSetup.None
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 50
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, LinkedAwardRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedAwardRecipientEnvelopeQuery>() { LinkedAwardRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.GrantAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId).Returns(new CompanyExtendedShallow()
                {
                    ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                    {
                        OtherSettings = new OtherSettings()
                        {
                            EnableGrantAcceptance = false
                        }
                    }
                });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidations(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    },
                });
            }

            [Fact]
            public void Should_Validate_GrantAcceptancePackage_SO()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedAwardRecipientEnvelopeQuery LinkedAwardRecipientEnvelopeQuery = new LinkedAwardRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5,
                        GrantActionSetup = GrantActionSetup.None
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 50
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, LinkedAwardRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedAwardRecipientEnvelopeQuery>() { LinkedAwardRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.GrantAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId).Returns(new CompanyExtendedShallow()
                {
                    ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                    {
                        OtherSettings = new OtherSettings()
                        {
                            EnableGrantAcceptance = false
                        }
                    }
                });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidations(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails_RsAward()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedAwardRecipientEnvelopeQuery LinkedAwardRecipientEnvelopeQuery = new LinkedAwardRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, LinkedAwardRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedAwardRecipientEnvelopeQuery>() { LinkedAwardRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidations(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails_StockOption()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedAwardRecipientEnvelopeQuery LinkedAwardRecipientEnvelopeQuery = new LinkedAwardRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, LinkedAwardRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedAwardRecipientEnvelopeQuery>() { LinkedAwardRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidations(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedPlanEnvelopeValidations
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopeValidations.ValidateLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopeValidations))]
            public void Should_ValidateLinkedRecipient(LinkedPlanRecipientEnvelopeQuery LinkedPlanRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>> filter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, LinkedPlanRecipientEnvelopeQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(q => filter = q),
                    1, 1)
                .Returns(ci => (1, filter(new List<LinkedPlanRecipientEnvelopeQuery>() { LinkedPlanRecipientEnvelopeQuery }.AsQueryable()).ToList()));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidations(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.LinkedEnvelopePackageRecipientValidationData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_ValidateLinkedEnvelopePackageRecipient(DocumentManagementService.RecipientQuery recipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, LinkedPlanRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns((0, new List<LinkedPlanRecipientEnvelopeQuery>()
                {
                    new LinkedPlanRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid.eqh@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            PackageRecipientId = 20,
                            RecipientIndex = 30,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 40
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    }
                }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidations(companyId, packageId, 0, RecipientLinkType.StockOption);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Fact]
            public void Should_Validate_GrantAcceptancePackage_RS()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedPlanRecipientEnvelopeQuery LinkedPlanRecipientEnvelopeQuery = new LinkedPlanRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5,
                        GrantActionSetup = GrantActionSetup.None
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 50
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, LinkedPlanRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedPlanRecipientEnvelopeQuery>() { LinkedPlanRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.GrantAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow()
                    {
                        ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                        {
                            OtherSettings = new OtherSettings()
                            {
                                EnableGrantAcceptance = false
                            }
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidations(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                });
            }

            [Fact]
            public void Should_Validate_GrantAcceptancePackage_SO()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedPlanRecipientEnvelopeQuery LinkedPlanRecipientEnvelopeQuery = new LinkedPlanRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5,
                        GrantActionSetup = GrantActionSetup.None
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 50
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, LinkedPlanRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedPlanRecipientEnvelopeQuery>() { LinkedPlanRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.GrantAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId).Returns(new CompanyExtendedShallow()
                {
                    ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                    {
                        OtherSettings = new OtherSettings()
                        {
                            EnableGrantAcceptance = false
                        }
                    }
                });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidations(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails_RsAward()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedPlanRecipientEnvelopeQuery LinkedPlanRecipientEnvelopeQuery = new LinkedPlanRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, LinkedPlanRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedPlanRecipientEnvelopeQuery>() { LinkedPlanRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidations(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails_StockOption()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedPlanRecipientEnvelopeQuery LinkedPlanRecipientEnvelopeQuery = new LinkedPlanRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, LinkedPlanRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedPlanRecipientEnvelopeQuery>() { LinkedPlanRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidations(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedGrantPackageCodeEnvelopeValidations
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopeValidations.ValidateLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopeValidations))]
            public void Should_ValidateLinkedRecipient(LinkedGrantPackageCodeRecipientEnvelopeQuery LinkedGrantPackageCodeRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>> filter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(q => filter = q),
                    1, 1)
                .Returns(ci => (1, filter(new List<LinkedGrantPackageCodeRecipientEnvelopeQuery>() { LinkedGrantPackageCodeRecipientEnvelopeQuery }.AsQueryable()).ToList()));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidations(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.LinkedEnvelopePackageRecipientValidationData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_ValidateLinkedEnvelopePackageRecipient(DocumentManagementService.RecipientQuery recipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns((0, new List<LinkedGrantPackageCodeRecipientEnvelopeQuery>()
                {
                    new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid.eqh@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            PackageRecipientId = 20,
                            RecipientIndex = 30,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 40
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    }
                }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidations(companyId, packageId, 0, RecipientLinkType.StockOption);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Fact]
            public void Should_Validate_GrantAcceptancePackage_RS()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedGrantPackageCodeRecipientEnvelopeQuery LinkedGrantPackageCodeRecipientEnvelopeQuery = new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5,
                        GrantActionSetup = GrantActionSetup.None
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 50
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedGrantPackageCodeRecipientEnvelopeQuery>() { LinkedGrantPackageCodeRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.GrantAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow()
                    {
                        ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                        {
                            OtherSettings = new OtherSettings()
                            {
                                EnableGrantAcceptance = false
                            }
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidations(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                });
            }

            [Fact]
            public void Should_Validate_GrantAcceptancePackage_SO()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedGrantPackageCodeRecipientEnvelopeQuery LinkedGrantPackageCodeRecipientEnvelopeQuery = new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5,
                        GrantActionSetup = GrantActionSetup.None
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 50
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedGrantPackageCodeRecipientEnvelopeQuery>() { LinkedGrantPackageCodeRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.GrantAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow()
                    {
                        ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                        {
                            OtherSettings = new OtherSettings()
                            {
                                EnableGrantAcceptance = false
                            }
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidations(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails_RsAward()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedGrantPackageCodeRecipientEnvelopeQuery LinkedGrantPackageCodeRecipientEnvelopeQuery = new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedGrantPackageCodeRecipientEnvelopeQuery>() { LinkedGrantPackageCodeRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidations(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails_StockOption()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedGrantPackageCodeRecipientEnvelopeQuery LinkedGrantPackageCodeRecipientEnvelopeQuery = new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedGrantPackageCodeRecipientEnvelopeQuery>() { LinkedGrantPackageCodeRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidations(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedDistributionGroupEnvelopeValidations
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopeValidations.ValidateLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopeValidations))]
            public void Should_ValidateLinkedRecipient(LinkedDistributionGroupEnvelopeRecipientQuery LinkedDistributionGroupEnvelopeRecipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>> filter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(q => filter = q),
                    1, 1)
                .Returns(ci => (1, filter(new List<LinkedDistributionGroupEnvelopeRecipientQuery>() { LinkedDistributionGroupEnvelopeRecipientQuery }.AsQueryable()).ToList()));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedDistributionGroupEnvelopeValidations(companyId, packageId, LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.LinkedEnvelopePackageRecipientValidationData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_ValidateLinkedEnvelopePackageRecipient(DocumentManagementService.RecipientQuery recipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1, 1)
                .Returns((0, new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                {
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 10,
                            RecipientAuth = RecipientAuth.None,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "valid.cc@email.com",
                                FirstName = "cc firstName",
                                LastName = "cc lastName"
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            PackageRecipientId = 20,
                            RecipientIndex = 30,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 40
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    }
                }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedDistributionGroupEnvelopeValidations(companyId, packageId, 0);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Fact]
            public void Should_ValidationUniqueEmails__CompanyContact_EquityHolder()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                var equityHolder = new EquityHolderQuery()
                {
                    Email = "valid@email.com",
                    Id = 10,
                    FirstName = "eqh firstName",
                    LastName = "eqh lastname",
                };
                LinkedDistributionGroupEnvelopeRecipientQuery LinkedDistributionGroupEnvelopeRecipientQuery = new LinkedDistributionGroupEnvelopeRecipientQuery()
                {
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        EquityHolderQuery = equityHolder,
                        Id = 15
                    },
                    EquityHolder = equityHolder,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.CompanyContact,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedDistributionGroupEnvelopeRecipientQuery>() { LinkedDistributionGroupEnvelopeRecipientQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedDistributionGroupEnvelopeValidations(companyId, packageId, LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName}, {LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName}",
                        RecipientIndex = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails__CompanyContact_ContactInfo()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedDistributionGroupEnvelopeRecipientQuery LinkedDistributionGroupEnvelopeRecipientQuery = new LinkedDistributionGroupEnvelopeRecipientQuery()
                {
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        Id = 10,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        {
                            EmailAddress = "valid@email.com",
                            FirstName = "ci first name",
                            LastName = "ci last name",
                        }
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.CompanyContact,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedDistributionGroupEnvelopeRecipientQuery>() { LinkedDistributionGroupEnvelopeRecipientQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedDistributionGroupEnvelopeValidations(companyId, packageId, LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName}, {LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName}",
                        RecipientIndex = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetDocumentLibraryList
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentLibraryList.Should_Filter_Data), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentLibraryList))]
            internal void Should_Filter(FilterData<DocumentLibraryDocumentQuery> filterData)
            {
                // Arrange
                int companyId = 123;
                int page = 100;
                int pageSize = 45;
                Func<IQueryable<DocumentLibraryDocumentQuery>, IQueryable<DocumentLibraryDocumentQuery>> filter = null;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                persistenceHelper.CreateNumberFormatter().Returns((i, f) => i.ToString(f));
                persistenceHelper.CreateStringConcatenator().Returns((s1, s2) => s1 + s2);

                documentManagementRepository.GetEnvelopeDocumentLibraryList(companyId,
                    Arg.Any<Expression<Func<DocumentLibraryDocumentQuery, DocumentManagementService.EnvelopeDocumentLibraryDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentLibraryDocumentQuery>, IQueryable<DocumentLibraryDocumentQuery>>>(f => filter = f),
                    page,
                    pageSize)
                .Returns((0, new List<DocumentManagementService.EnvelopeDocumentLibraryDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(persistenceHelper: persistenceHelper, documentManagementRepository: documentManagementRepository);
                var result = uut.GetDocumentLibraryList(companyId, filterData.Filter, null, page, pageSize);

                // Assert
                filter(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentLibraryList.Should_Sort_Data), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentLibraryList))]
            public void Should_Sort(SortData<DocumentLibraryDocumentQuery> sortData)
            {
                // Arrange
                int companyId = 123;
                int page = 100;
                int pageSize = 45;
                Func<IQueryable<DocumentLibraryDocumentQuery>, IQueryable<DocumentLibraryDocumentQuery>> sorter = null;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                persistenceHelper.CreateNumberFormatter().Returns((i, f) => i.ToString(f));
                persistenceHelper.CreateStringConcatenator().Returns((s1, s2) => s1 + s2);

                documentManagementRepository.GetEnvelopeDocumentLibraryList(companyId,
                    Arg.Any<Expression<Func<DocumentLibraryDocumentQuery, DocumentManagementService.EnvelopeDocumentLibraryDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentLibraryDocumentQuery>, IQueryable<DocumentLibraryDocumentQuery>>>(f => sorter = f),
                    page,
                    pageSize)
                .Returns((0, new List<DocumentManagementService.EnvelopeDocumentLibraryDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(persistenceHelper: persistenceHelper, documentManagementRepository: documentManagementRepository);
                var result = uut.GetDocumentLibraryList(companyId, null, sortData.SortDTO, page, pageSize);

                // Assert
                sorter(sortData.Data.AsQueryable())
                    .Should()
                    .BeEquivalentTo(sortData.Expecation.Where(x => x.DocumentLibraryEnvelopeDocumentQuery != null ||
                        x.PackageQuery.PackageType == PackageType.StandAlone), c => c.WithStrictOrdering());
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentLibraryList.Should_SelectData_Data), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentLibraryList))]
            internal void Should_SelectData(DocumentLibraryDocumentQuery data, DocumentManagementService.EnvelopeDocumentLibraryDtoQuery expected)
            {
                // Arrange
                int companyId = 123;
                int page = 100;
                int pageSize = 45;
                Func<DocumentLibraryDocumentQuery, DocumentManagementService.EnvelopeDocumentLibraryDtoQuery> selector = null;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                persistenceHelper.CreateNumberFormatter().Returns((i, f) => i.ToString(f));
                persistenceHelper.CreateStringConcatenator().Returns((s1, s2) => s1 + s2);

                documentManagementRepository.GetEnvelopeDocumentLibraryList(companyId,
                    Arg.Do<Expression<Func<DocumentLibraryDocumentQuery, DocumentManagementService.EnvelopeDocumentLibraryDtoQuery>>>(f => selector = f.Compile()),
                    Arg.Any<Func<IQueryable<DocumentLibraryDocumentQuery>, IQueryable<DocumentLibraryDocumentQuery>>>(),
                    page,
                    pageSize)
                .Returns((0, new List<DocumentManagementService.EnvelopeDocumentLibraryDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(persistenceHelper: persistenceHelper, documentManagementRepository: documentManagementRepository);
                (int count, List<EnvelopeDocumentLibraryDTO> data) result = uut.GetDocumentLibraryList(companyId, null, null, page, pageSize);

                // Assert
                selector(data).Should().BeEquivalentTo(expected);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedTransactionEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectLinkedCompanyContactData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTIme)
            {
                DateTime now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var planQuery = new PlanQuery()
                {
                    EffectiveDate = now.AddYears(-10),
                    PlanName = "the planner",
                    Id = 175,
                    SecurityName = "the security",
                    SequenceNumber = 90
                };
                var grantQuery = new GrantQuery()
                {
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested,
                    GrantDate = now.AddDays(-20),
                    GrantNumber = "snooze 5",
                    GrantPackageCode = "gpc",
                    GrantPackageCodeId = 16,
                    GrantStatus = GrantStatus.Active.ToString(),
                    GrantType = AwardType.ISO.ToString(),
                    Id = 176,
                    PlanId = planQuery.Id,
                    PlanName = planQuery.PlanName,
                };
                var transactionQuery = new TransactionQuery()
                {
                    AwardTypeString = AwardType.ISO.ToString(),
                    EventDate = now,
                    GrantDate = grantQuery.GrantDate,
                    GrantNumber = grantQuery.GrantNumber,
                    GrantPrice = 50,
                    Id = 654,
                    SequenceNumber = 980,
                    SharesGranted = 658,
                    TransactionShares = 345,
                    TransactionStatusString = ExerciseStatus.Transacted.ToString(),
                    TransactionTypeString = TransactionType.FullRSTax.ToString()
                };

                Should_Select_LinkedData<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery, LinkedTransactionEnvelopeDTO>
                    (packageType, effectiveDate, invalidStaticRecipients,
                    phoneValid, emailValid, linkedAuth,
                    envelopeStatus, defaultAuth, recipientRole,
                    envelopeStatusDateTime, expectedStatus, expectedStatusDateTIme,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (companyId, packageId, page, pageSize, repo, linkSelector) =>
                    {
                        repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(x => linkSelector(x)),
                            Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                (o => configureData(o, RecipientLinkType.Exercise), (o1, o2) => configureExpected(o1, o2, RecipientLinkType.Exercise)),
                (o => configureData(o, RecipientLinkType.RsEvent), (o1, o2) => configureExpected(o1, o2, RecipientLinkType.RsEvent)),
                (o => configureData(o, RecipientLinkType.PIURepurchase), (o1, o2) => configureExpected(o1, o2, RecipientLinkType.PIURepurchase))
                );

                void configureData(LinkedTransactionRecipientEnvelopeQuery data, RecipientLinkType recipientLinkType)
                {
                    data.PackageRecipientLink.LinkType = recipientLinkType;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = recipientLinkType;
                    }
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = recipientLinkType;
                    }
                    data.EquityHolder = eqhData;
                    data.PlanQuery = planQuery;
                    data.GrantQuery = grantQuery;
                    data.TransactionQuery = transactionQuery;
                }

                void configureExpected(LinkedTransactionRecipientEnvelopeQuery data,
                    DocumentManagementService.LinkedTransactionDtoQuery expected,
                    RecipientLinkType recipientLinkType)
                {
                    expected.EquityHolderCode = eqhData.EquityHolderCode;
                    expected.FirstName = eqhData.FirstName;
                    expected.LastName = eqhData.LastName;
                    expected.MiddleName = eqhData.MiddleName;
                    expected.PlanId = planQuery.Id;
                    expected.PlanName = planQuery.PlanName;
                    expected.PlanSequenceNumber = planQuery.SequenceNumber;
                    expected.TransactionDate = transactionQuery.EventDate;
                    expected.TransactionId = transactionQuery.Id;
                    expected.TransactionSequenceNumber = transactionQuery.SequenceNumber;
                    expected.TransactionShares = transactionQuery.TransactionShares;
                    expected.TransactionStatus = transactionQuery.TransactionStatusString;
                    expected.TransactionType = transactionQuery.TransactionTypeString;
                    expected.GrantDate = grantQuery.GrantDate;
                    expected.GrantId = grantQuery.Id;
                    expected.GrantNumber = grantQuery.GrantNumber;
                    expected.GrantPackageCode = grantQuery.GrantPackageCode;
                    expected.GrantStatus = (GrantStatus)Enum.Parse(typeof(GrantStatus), grantQuery.GrantStatus);
                    expected.GrantType = grantQuery.GrantType;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedTransactionEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedTransactionEnvelopes))]
            internal void Should_FilterLinkedEntities(FilterData<LinkedTransactionRecipientEnvelopeQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedTransactionEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedTransactionEnvelopes))]
            internal void Should_SortLinkedEntities(
                SortDTO sortDTO,
                List<LinkedTransactionRecipientEnvelopeQuery> data,
                List<LinkedTransactionRecipientEnvelopeQuery> expected)
            {
                Should_Sort_LinkedEntities(sortDTO, data, expected,
                    p =>
                    {
                        p.PackageType = PackageType.Signature;
                        p.LinkType = RecipientDynamicType.LinkedTransactions;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedTransactionEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedTransactionEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedTransactionDtoQuery> data,
                List<LinkedTransactionEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                        (companyId, packageId, page, pageSize, repo) =>
                        {
                            repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                                Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                                Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                                page,
                                pageSize)
                                .Returns((data.Count, data));
                            repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                        },
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedTransactionEnvelopes(companyId, packageId, pageSize, page, filter, sort));
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleaseTransactionEnvelopes
        {
            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                await ShouldNot_Release_If_Invalid_Recipients(recipientAuth, recipientRole, recipientType,
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId, null));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                await Should_Validate_EquityHolderRecipient(equityHolderRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedTransactionEnvelopeDTO>() { new LinkedTransactionEnvelopeDTO() { LinkType = RecipientLinkType.Exercise.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactEquityHolderRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedTransactionEnvelopeDTO>() { new LinkedTransactionEnvelopeDTO() { LinkType = RecipientLinkType.Exercise.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactInfoRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedTransactionEnvelopeDTO>() { new LinkedTransactionEnvelopeDTO() { LinkType = RecipientLinkType.Exercise.ToString() } }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectReleaseLinkedEquityHolderRecipientData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {
                var now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var planQuery = new PlanQuery()
                {
                    EffectiveDate = now.AddYears(-10),
                    PlanName = "the planner",
                    Id = 175,
                    SecurityName = "the security",
                    SequenceNumber = 90
                };
                var grantQuery = new GrantQuery()
                {
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested,
                    GrantDate = now.AddDays(-20),
                    GrantNumber = "snooze 5",
                    GrantPackageCode = "gpc",
                    GrantPackageCodeId = 16,
                    GrantStatus = GrantStatus.Active.ToString(),
                    GrantType = AwardType.ISO.ToString(),
                    Id = 176,
                    PlanId = planQuery.Id,
                    PlanName = planQuery.PlanName,
                };
                var transactionQuery = new TransactionQuery()
                {
                    AwardTypeString = AwardType.ISO.ToString(),
                    EventDate = now,
                    GrantDate = grantQuery.GrantDate,
                    GrantNumber = grantQuery.GrantNumber,
                    GrantPrice = 50,
                    Id = 654,
                    SequenceNumber = 980,
                    SharesGranted = 658,
                    TransactionShares = 345,
                    TransactionStatusString = ExerciseStatus.Transacted.ToString(),
                    TransactionTypeString = TransactionType.FullRSTax.ToString()
                };

                await Should_Select_LinkedData<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>(packageType, effectiveDate, phoneValid,
                    emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedValid,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(e => x(e)),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId, new List<LinkedTransactionEnvelopeDTO>() {
                        new LinkedTransactionEnvelopeDTO(){EntityId = 1,  LinkType = RecipientLinkType.Exercise.ToString() } }),
                     (o => configureData(o, RecipientLinkType.Exercise), (o1, o2) => configureExpected(o1, o2, RecipientLinkType.Exercise)),
                (o => configureData(o, RecipientLinkType.RsEvent), (o1, o2) => configureExpected(o1, o2, RecipientLinkType.RsEvent)),
                (o => configureData(o, RecipientLinkType.PIURepurchase), (o1, o2) => configureExpected(o1, o2, RecipientLinkType.PIURepurchase))
                );

                void configureData(LinkedTransactionRecipientEnvelopeQuery data, RecipientLinkType recipientLinkType)
                {
                    data.PackageRecipientLink.LinkType = recipientLinkType;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = recipientLinkType;
                    }
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = recipientLinkType;
                    }
                    data.EquityHolder = eqhData;
                    data.PlanQuery = planQuery;
                    data.GrantQuery = grantQuery;
                    data.TransactionQuery = transactionQuery;
                }

                void configureExpected(LinkedTransactionRecipientEnvelopeQuery data,
                    DocumentManagementService.ReleaseLinkedTransactionRecipientQuery expected,
                    RecipientLinkType recipientLinkType)
                {
                    expected.FirstName = eqhData.FirstName;
                    expected.LastName = eqhData.LastName;
                    expected.TransactionId = transactionQuery.Id;
                    expected.TransactionId = transactionQuery.Id;
                    expected.LinkType = recipientLinkType;
                    expected.PackageId = data.PackageRecipient.PackageId;
                    expected.AwardType = data.GrantQuery.GrantType;
                    expected.Email = eqhData.Email;
                    expected.AwardId = grantQuery.Id;
                    expected.CellPhone = eqhData.HomeCellPhone;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseTransactionEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseTransactionEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedTransactionEnvelopeDTO> dtos,
                List<LinkedTransactionRecipientEnvelopeQuery> data,
                List<LinkedTransactionRecipientEnvelopeQuery> expected)
            {
                await Should_Filter_LinkedData(dtos, data, expected,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (companyId, packageId, x, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => x(f)),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId, dtos));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {
                await Should_Not_Release_If_No_Match(p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (companyId, packageId, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedTransactionEnvelopeDTO>() { new LinkedTransactionEnvelopeDTO() { LinkType = RecipientLinkType.Exercise.ToString() } }));
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Created)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {
                await Should_Not_Release_If_Already_Released<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>(envelopeStatus,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    r =>
                    {
                        r.LinkType = RecipientLinkType.Exercise;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedTransactionEnvelopeDTO>() { new LinkedTransactionEnvelopeDTO() { LinkType = RecipientLinkType.Exercise.ToString() } }));
            }

            [Theory]
            [InlineData(RecipientLinkType.Exercise)]
            [InlineData(RecipientLinkType.RsEvent)]
            [InlineData(RecipientLinkType.PIURepurchase)]
            internal async Task Should_Not_Release_If_Invalid(RecipientLinkType recipientLinkType)
            {
                await Should_Not_Release_If_Invalid<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>(
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    r =>
                    {
                        r.LinkType = recipientLinkType;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedTransactionEnvelopeDTO>() { new LinkedTransactionEnvelopeDTO() { LinkType = recipientLinkType.ToString() } }));
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                await Should_Merge_Documents<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>(
                    RecipientLinkType.Exercise,
                    p => p.LinkType = RecipientDynamicType.LinkedTransactions,
                    (id, r) =>
                    {
                        r.TransactionId = id;
                        r.LinkType = RecipientLinkType.Exercise;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, id, uut) => uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedTransactionEnvelopeDTO>() { new LinkedTransactionEnvelopeDTO() { EntityId = id, LinkType = RecipientLinkType.Exercise.ToString() } }));
            }

            [Fact]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int transactionId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var release3 = new PackageRelease() { Id = 22 };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope3 = new Envelope() { Id = 202, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.Exercise,
                    Email = "email1",
                    RecipientIndex = 1,
                    AwardType = null,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    TransactionId = transactionId
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.RsEvent,
                    Email = "email2",
                    RecipientIndex = 1,
                    AwardType = null,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    TransactionId = transactionId
                };
                var linkedRecipient3 = new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.PIURepurchase,
                    Email = "email3",
                    RecipientIndex = 1,
                    AwardType = null,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    TransactionId = transactionId
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                var envelopeRecipient7 = new EnvelopeRecipient() { Id = 306, Email = linkedRecipient3.Email, RecipientIndex = linkedRecipient3.RecipientIndex };
                var envelopeRecipient8 = new EnvelopeRecipient() { Id = 307, RecipientIndex = 2 };
                var envelopeRecipient9 = new EnvelopeRecipient() { Id = 308, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult3 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient3.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                environmentService.GetEnvironmentUrl().Returns("www.certent.com");

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId,
                        LinkType = RecipientDynamicType.LinkedTransactions
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { linkedRecipient2 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { linkedRecipient3 }));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, l) => 1);

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2, release3);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope2);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release3.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope3);

                documentManagementRepository.GetUserName(userId, companyId).Returns(("first", "the last", null));

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.TransactionId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.TransactionId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient3.TransactionId && er.RecipientLinkType == linkedRecipient3.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient7);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient8);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient9);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc3 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope3.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    envelopeDocuments.Add((document, envDoc3));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope3.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc3);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient3.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult3));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService);
                ISaveResult result = await uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedTransactionEnvelopeDTO>() {
                        new LinkedTransactionEnvelopeDTO(){LinkType = linkedRecipient1.LinkType.ToString(), EntityId = linkedRecipient1.TransactionId },
                        new LinkedTransactionEnvelopeDTO(){LinkType = linkedRecipient2.LinkType.ToString(), EntityId = linkedRecipient2.TransactionId },
                        new LinkedTransactionEnvelopeDTO(){LinkType = linkedRecipient3.LinkType.ToString(), EntityId = linkedRecipient3.TransactionId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release3.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(3).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope3.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope3.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(3).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.TransactionId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.TransactionId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient3.TransactionId && er.RecipientLinkType == linkedRecipient3.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(9).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(3).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(3).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient7.Id, envelopeRecipient7);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient8.Id, envelopeRecipient8);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient9.Id, envelopeRecipient9);
                documentManagementRepository.Received(9).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);
                envelopeRecipient7.ExternalId.Should().Be("ext" + envelopeRecipient7.RecipientIndex);
                envelopeRecipient8.ExternalId.Should().Be("ext" + envelopeRecipient8.RecipientIndex);
                envelopeRecipient9.ExternalId.Should().Be("ext" + envelopeRecipient9.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);
                envelopeRecipient7.VendorUrl.Should().Be("vend" + envelopeRecipient7.RecipientIndex);
                envelopeRecipient8.VendorUrl.Should().Be("vend" + envelopeRecipient8.RecipientIndex);
                envelopeRecipient9.VendorUrl.Should().Be("vend" + envelopeRecipient9.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope3.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }

            [Theory]
            [InlineData(true)]
            [InlineData(false)]
            internal async Task Should_ReleaseFirstSetOfRecipients(bool notificationsSuccessful)
            {
                // Arrange
                int companyId = 100;
                int userId = 200;
                int roleId = 300;
                int packageId = 400;
                PackageDtoQuery package = new PackageDtoQuery() { Id = packageId, LinkType = RecipientDynamicType.LinkedTransactions };
                Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> dynSelector = null;
                Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> eqhSelector = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> companyContactEquityHolder = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> ciSelector = null;
                Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>> filterAndSort = null;
                DyanamicPackageRecipientQuery dynamicPackageRecipientQuery = new DyanamicPackageRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    LinkedType = RecipientDynamicType.LinkedTransactions,
                    PackageRecipientId = 500,
                    RecipientIndex = 1,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 4,
                };
                EquityHolderRecipientQuery equityHolderRecipientQuery = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 600,
                    RecipientIndex = 2,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 3,
                    EquityHolder = new EquityHolderQuery() { Email = "eqh email", FirstName = "eqh fname", HomeCellPhone = "eqh phone", Id = 1, LastName = "eqh lname" },
                };
                CompanyContactRecipientQuery companyContactEquityHolderRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    PackageRecipientId = 700,
                    RecipientIndex = 3,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.Portal,
                        Id = 2,
                        EquityHolderQuery = new EquityHolderQuery()
                        { Email = "cc eqh email", FirstName = "cc eqh fname", HomeCellPhone = "cc eqh phone", Id = 1, LastName = "eqh lname" }
                    }
                };
                CompanyContactRecipientQuery companyContactConctactInfoRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 800,
                    RecipientIndex = 4,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.SmsTwoFactor,
                        Id = 3,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        { EmailAddress = "ci email", CellPhone = "ci phone", FirstName = "ci fname", LastName = "ci lname" }
                    }
                };
                DocumentManagementService.ReleaseLinkedTransactionRecipientQuery releaseLinkedGrantPackageCodeRecipientQuery = new DocumentManagementService.ReleaseLinkedTransactionRecipientQuery()
                {
                    AuthType = dynamicPackageRecipientQuery.AuthType,
                    CellPhone = "Phone",
                    Email = "email",
                    EnvelopeStatus = null,
                    FirstName = "fname",
                    IsValid = true,
                    LastName = "lname",
                    PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                    RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                    RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                    RecipientType = dynamicPackageRecipientQuery.RecipientType,
                    SignOrder = dynamicPackageRecipientQuery.SignOrder,
                    TransactionId = 87,
                    AwardType = AwardType.RS.ToString(),
                    LinkType = RecipientLinkType.RsEvent
                };
                Func<Task<List<decimal>>> saveTransaction = null;
                Envelope envelope = new Envelope() { Id = 1000 };
                List<EnvelopeRecipient> envelopeRecipients = new List<EnvelopeRecipient>()
                {
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = equityHolderRecipientQuery.AuthType,
                        Email = equityHolderRecipientQuery.EquityHolder.Email,
                        EntityId = equityHolderRecipientQuery.EquityHolder.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "eqh ext",
                        FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                        Id = 10001,
                        LastName =  equityHolderRecipientQuery.EquityHolder.LastName,
                        PackageRecipientId = equityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = equityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = equityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = equityHolderRecipientQuery.RecipientType,
                        SignOrder = equityHolderRecipientQuery.SignOrder,
                        SmsPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                        VendorUrl = "eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactEquityHolderRecipientQuery.AuthType,
                        Email = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.Email,
                        EntityId = companyContactEquityHolderRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc eqh ext",
                        FirstName = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName,
                        Id = 10002,
                        LastName =  companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName,
                        PackageRecipientId = companyContactEquityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactEquityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = companyContactEquityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactEquityHolderRecipientQuery.RecipientType,
                        SignOrder = companyContactEquityHolderRecipientQuery.SignOrder,
                        SmsPhone = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                        VendorUrl = "cc eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactConctactInfoRecipientQuery.AuthType,
                        Email = null,
                        EntityId = companyContactConctactInfoRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc ci ext",
                        FirstName = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                        Id = 10003,
                        LastName =  companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                        PackageRecipientId = companyContactConctactInfoRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactConctactInfoRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = companyContactConctactInfoRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactConctactInfoRecipientQuery.RecipientType,
                        SignOrder = companyContactConctactInfoRecipientQuery.SignOrder,
                        SmsPhone = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                        VendorUrl = "cc ci vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = dynamicPackageRecipientQuery.AuthType,
                        Email = releaseLinkedGrantPackageCodeRecipientQuery.Email,
                        EntityId = releaseLinkedGrantPackageCodeRecipientQuery.AwardId,
                        EnvelopeId = envelope.Id,
                        ExternalId = "dyn ext",
                        FirstName = releaseLinkedGrantPackageCodeRecipientQuery.FirstName,
                        Id = 10004,
                        LastName =  releaseLinkedGrantPackageCodeRecipientQuery.LastName,
                        PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                        RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.RsAward,
                        RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = dynamicPackageRecipientQuery.RecipientType,
                        SignOrder = dynamicPackageRecipientQuery.SignOrder,
                        SmsPhone = releaseLinkedGrantPackageCodeRecipientQuery.CellPhone,
                        VendorUrl = "dyn vendor"
                    },
                };
                var releaseRecipients = envelopeRecipients.Where(r => r.SignOrder == envelopeRecipients.Min(r1 => r1.SignOrder)).ToList();
                User user = new User()
                {
                    Id = userId,
                    FirstName = "user fname",
                    LastName = "user lname"
                };
                string performedName = $"{user.FirstName} {user.LastName}";

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(package);
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(s => true);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Do<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(dyn => dynSelector = dyn.Compile()),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(eqh => eqhSelector = eqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccEqh => companyContactEquityHolder = ccEqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccCi => ciSelector = ccCi.Compile()),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>(fs => filterAndSort = fs))
                    .Returns(ci => filterAndSort(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        dynSelector(dynamicPackageRecipientQuery),
                        eqhSelector(equityHolderRecipientQuery),
                        companyContactEquityHolder(companyContactEquityHolderRecipientQuery),
                        ciSelector(companyContactConctactInfoRecipientQuery)
                    }.AsQueryable()).ToList());

                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>());
                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci => new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                    {
                        RecipientIndex = ci[0].As<ITagSpec>().RecipientIndex,
                        TagDateSigned = "TagDateSigned",
                        TagSignature = "TagSignature",
                        TagSignerInitials = "TagSignerInitials",
                        TagSignerName = "TagSignerName",
                    }.As<ITag>());

                documentManagementRepository.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    1, 1)
                    .Returns((1, new List<DocumentManagementService.ReleaseLinkedTransactionRecipientQuery>() { releaseLinkedGrantPackageCodeRecipientQuery }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 10, Id = 4 });

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(trans => saveTransaction = trans))
                    .Returns(ci => Task.FromResult(new SaveResult() { CreatedIds = saveTransaction().Result.Select(i => (int)i).ToList() } as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<Envelope>(), userId)
                    .Returns(envelope);

                documentManagementRepository.GetUserName(userId, companyId).Returns((user.FirstName, user.LastName, null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Any<EnvelopeEvent>(), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => envelopeRecipients.Single(er => er.PackageRecipientId == ci[1].As<EnvelopeRecipient>().PackageRecipientId));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<Certent.EM.DocumentManagement.Abstractions.IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Documents = new List<Certent.EM.DocumentManagement.Abstractions.ISendDocumentResult>(),
                        ExternalId = envelope.ExternalId,
                        Recipients = new List<Certent.EM.DocumentManagement.Abstractions.ISendRecipientResult>()
                        {
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "dyn ext 1",
                                Index = dynamicPackageRecipientQuery.RecipientIndex,
                                VendorUrl = "dyn vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "eqh ext 1",
                                Index = equityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc eqh ext 1",
                                Index = companyContactEquityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "cc eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc ci ext 1",
                                Index = companyContactConctactInfoRecipientQuery.RecipientIndex,
                                VendorUrl = "cc ci vendor url"
                            },
                        }
                    } as ISendEnvelopeResult));

                documentManagementRepository.When(r => r.UpdateEnvelope(envelope.Id, Arg.Any<Envelope>()))
                    .Do(ci => documentManagementRepository.GetEnvelope(ci[1].As<Envelope>().ExternalId).Returns((ci[1].As<Envelope>(), companyId)));

                documentManagementRepository.GetEnvelopeRecipients(envelope.Id)
                    .Returns(envelopeRecipients);

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                notificationRepository.QueueNotification(
                        companyId,
                        Arg.Any<IEnumerable<(BusinessLogic.Notifications.Enums.NotificationTypeCode,
                        BusinessLogic.Notifications.Enums.NotificationQueueType, decimal)>>(), Arg.Any<bool>())
                    .Returns(releaseRecipients.Select(x => ((decimal)x.Id, (decimal?)873M, notificationsSuccessful)));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    awardEnumTranslator: awardEnumTranslator,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId, new List<LinkedTransactionEnvelopeDTO>() {
                    new LinkedTransactionEnvelopeDTO() { EntityId = releaseLinkedGrantPackageCodeRecipientQuery.TransactionId,
                        TransactionId = releaseLinkedGrantPackageCodeRecipientQuery.TransactionId,
                        LinkType = releaseLinkedGrantPackageCodeRecipientQuery.LinkType.ToString()
                    } });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    // Envelope Event
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == null &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == performedName), userId, roleId);
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == ConstantProvider.SystemUserName), null, null));
                    }
                    else
                    {
                        releaseRecipients.ForEach(r =>
                        {
                            documentManagementRepository.Received(1)
                                .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                    ee.EventType == EnvelopeEventType.RecipientError &&
                                    ee.MessageType.HasValue &&
                                    ee.MessageType.Value == EnvelopeMessageType.NotificationQueueError &&
                                    ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                        });
                    }
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EventType == EnvelopeEventType.Completed && ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                });
                envelope.Status.Should().Be(EnvelopeStatus.Completed);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedTransactionEnvelopeValidations
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedTransactionEnvelopeValidations.ValidateLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedTransactionEnvelopeValidations))]
            public void Should_ValidateLinkedRecipient(LinkedTransactionRecipientEnvelopeQuery LinkedTransactionRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> filter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, LinkedTransactionRecipientEnvelopeQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(q => filter = q),
                    1, 1)
                .Returns(ci => (1, filter(new List<LinkedTransactionRecipientEnvelopeQuery>() { LinkedTransactionRecipientEnvelopeQuery }.AsQueryable()).ToList()));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidations(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.TransactionQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.LinkedEnvelopePackageRecipientValidationData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_ValidateLinkedEnvelopePackageRecipient(DocumentManagementService.RecipientQuery recipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, LinkedTransactionRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns((0, new List<LinkedTransactionRecipientEnvelopeQuery>()
                {
                    new LinkedTransactionRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid.eqh@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            PackageRecipientId = 20,
                            RecipientIndex = 30,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 40
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    }
                }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidations(companyId, packageId, 0, RecipientLinkType.StockOption);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Fact]
            public void Should_Validate_GrantAcceptancePackage_RS()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedTransactionRecipientEnvelopeQuery LinkedTransactionRecipientEnvelopeQuery = new LinkedTransactionRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5,
                        GrantActionSetup = GrantActionSetup.None
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 50
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, LinkedTransactionRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedTransactionRecipientEnvelopeQuery>() { LinkedTransactionRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.GrantAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow()
                    {
                        ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                        {
                            OtherSettings = new OtherSettings()
                            {
                                EnableGrantAcceptance = false
                            }
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidations(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.GrantQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                });
            }

            [Fact]
            public void Should_Validate_GrantAcceptancePackage_SO()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedTransactionRecipientEnvelopeQuery LinkedTransactionRecipientEnvelopeQuery = new LinkedTransactionRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5,
                        GrantActionSetup = GrantActionSetup.None
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 50
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, LinkedTransactionRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedTransactionRecipientEnvelopeQuery>() { LinkedTransactionRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.GrantAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow()
                    {
                        ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                        {
                            OtherSettings = new OtherSettings()
                            {
                                EnableGrantAcceptance = false
                            }
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidations(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.GrantQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails_RsAward()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedTransactionRecipientEnvelopeQuery LinkedTransactionRecipientEnvelopeQuery = new LinkedTransactionRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, LinkedTransactionRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedTransactionRecipientEnvelopeQuery>() { LinkedTransactionRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidations(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.GrantQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails_StockOption()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedTransactionRecipientEnvelopeQuery LinkedTransactionRecipientEnvelopeQuery = new LinkedTransactionRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery()
                    {
                        Id = 5
                    },
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 50
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackageLinkedTransactionEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, LinkedTransactionRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedTransactionRecipientEnvelopeQuery>() { LinkedTransactionRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidations(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.GrantQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients(
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    recipientQuery,
                    expected
                    );
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectLinkedCompanyContactData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTIme)
            {
                DateTime now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };

                Should_Select_LinkedData<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery, LinkedSeedCapitalIssuanceEnvelopeDTO>
                    (packageType, effectiveDate, invalidStaticRecipients,
                    phoneValid, emailValid, linkedAuth,
                    envelopeStatus, defaultAuth, recipientRole,
                    envelopeStatusDateTime, expectedStatus, expectedStatusDateTIme,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo, linkSelector) =>
                    {
                        repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(x => linkSelector(x)),
                            Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto),
                (o => configureData(o), (o1, o2) => configureExpected(o1, o2)),
                (o => configureData(o), (o1, o2) => configureExpected(o1, o2)),
                (o => configureData(o), (o1, o2) => configureExpected(o1, o2))
                );

                void configureData(LinkedSeedCapitalIssueRecipientEnvelopeQuery data)
                {
                    data.PackageRecipientLink.LinkType = RecipientLinkType.SeedCapitalIssue;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = RecipientLinkType.SeedCapitalIssue;
                    }
                    if (data.PackageEnvelopeRecipientLink != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = RecipientLinkType.SeedCapitalIssue;
                    }
                    data.EquityHolder = eqhData;
                    data.SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                    {
                        ConversionSecurityName = "the conversion",
                        DebtIdNumber = "123",
                        Id = 234,
                        SecurityName = "seed cap",
                        DebtIssued = 876,
                        GrantActionSetup = GrantActionSetup.Acknowledgement,
                        GrantPackageCode = "gpc",
                        IssueDate = DateTime.Now.AddDays(-89)
                    };
                }

                void configureExpected(LinkedSeedCapitalIssueRecipientEnvelopeQuery data,
                    DocumentManagementService.LinkedSeedCapitalIssueDtoQuery expected)
                {
                    expected.EquityHolderCode = eqhData.EquityHolderCode;
                    expected.FirstName = eqhData.FirstName;
                    expected.LastName = eqhData.LastName;
                    expected.MiddleName = eqhData.MiddleName;
                    expected.ConversionSecurityName = data.SeedCapitalIssuanceQuery.ConversionSecurityName;
                    expected.DebtIdNumber = data.SeedCapitalIssuanceQuery.DebtIdNumber;
                    expected.DebtIssued = data.SeedCapitalIssuanceQuery.DebtIssued;
                    expected.GrantActionSetup = data.SeedCapitalIssuanceQuery.GrantActionSetup;
                    expected.GrantPackageCode = data.SeedCapitalIssuanceQuery.GrantPackageCode;
                    expected.IssueDate = data.SeedCapitalIssuanceQuery.IssueDate;
                    expected.SecurityName = data.SeedCapitalIssuanceQuery.SecurityName;
                    expected.SeedCapitalIssuanceId = data.SeedCapitalIssuanceQuery.Id;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes))]
            internal void Should_FilterLinkedEntities(FilterData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> filterData)
            {
                Should_Filter_LinkedEntities(filterData,
                    p =>
                    {
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                        p.PackageType = PackageType.SeedCapitalAcceptance;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>()));
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes))]
            internal void Should_SortLinkedEntities(
                SortDTO sortDTO,
                List<LinkedSeedCapitalIssueRecipientEnvelopeQuery> data,
                List<LinkedSeedCapitalIssueRecipientEnvelopeQuery> expected)
            {
                Should_Sort_LinkedEntities(sortDTO, data, expected,
                    p =>
                    {
                        p.PackageType = PackageType.Signature;
                        p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes;
                    },
                    (companyId, packageId, page, pageSize, repo, filter) =>
                    {
                        repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery> data,
                List<LinkedSeedCapitalIssuanceEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                    (companyId, packageId, page, pageSize, repo) =>
                    {
                        repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                            Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((data.Count, data));
                    },
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sort));
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes
        {
            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                await ShouldNot_Release_If_Invalid_Recipients(recipientAuth, recipientRole, recipientType,
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, null));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                await Should_Validate_EquityHolderRecipient(equityHolderRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { new DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() { new LinkedSeedCapitalIssuanceEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactEquityHolderRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { new DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() { new LinkedSeedCapitalIssuanceEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                await Should_Validate_CompanyContactInfoRecipient(companyContactRecipientQuery, expectation,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { new DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery() })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() { new LinkedSeedCapitalIssuanceEnvelopeDTO() }));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectReleaseLinkedEquityHolderRecipientData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {
                var now = DateTime.Now;
                var eqhData = new EquityHolderQuery()
                {
                    Department = "the dep",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "the status",
                    ExperienceGroup = "the group",
                    FirstName = "the firstName",
                    HireDate = now.AddYears(-1),
                    HomeCellPhone = "the phone",
                    Id = 5,
                    JobTitle = "the job",
                    LastName = "the lastName",
                    MiddleName = "the middleName",
                    RelationshipToCompany = "the relationship",
                    Subsidiary = "the sub",
                    TerminationDate = now.AddYears(1)
                };
                var seedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                {
                    Id = 654,
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested
                };

                await Should_Select_LinkedData<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>(packageType, effectiveDate, phoneValid,
                    emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedValid,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, x, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(e => x(e)),
                        Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() {
                        new LinkedSeedCapitalIssuanceEnvelopeDTO(){EntityId = 1 } }),
                     (o => configureData(o), (o1, o2) => configureExpected(o1, o2))
                );

                void configureData(LinkedSeedCapitalIssueRecipientEnvelopeQuery data)
                {
                    data.PackageRecipientLink.LinkType = RecipientLinkType.SeedCapitalIssue;
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipient.RecipientLinkType = RecipientLinkType.SeedCapitalIssue;
                    }
                    if (data.PackageEnvelopeRecipient != null)
                    {
                        data.PackageEnvelopeRecipientLink.LinkType = RecipientLinkType.SeedCapitalIssue;
                    }
                    data.EquityHolder = eqhData;
                    data.SeedCapitalIssuanceQuery = seedCapitalIssuanceQuery;
                }

                void configureExpected(LinkedSeedCapitalIssueRecipientEnvelopeQuery data,
                    DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery expected)
                {
                    expected.FirstName = eqhData.FirstName;
                    expected.LastName = eqhData.LastName;
                    expected.Email = eqhData.Email;
                    expected.CellPhone = eqhData.HomeCellPhone;
                    expected.SeedCapitalIssuanceId = seedCapitalIssuanceQuery.Id;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedSeedCapitalIssuanceEnvelopeDTO> dtos,
                List<LinkedSeedCapitalIssueRecipientEnvelopeQuery> data,
                List<LinkedSeedCapitalIssueRecipientEnvelopeQuery> expected)
            {
                await Should_Filter_LinkedData(dtos, data, expected,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, x, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(f => x(f)),
                        1, 1).Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, dtos));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {
                await Should_Not_Release_If_No_Match(p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (companyId, packageId, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>())),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() { new LinkedSeedCapitalIssuanceEnvelopeDTO() }));
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Created)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {
                await Should_Not_Release_If_Already_Released<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>(envelopeStatus,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    r =>
                    {
                    },
                    (companyId, packageId, recipient, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() { new LinkedSeedCapitalIssuanceEnvelopeDTO() }));
            }

            [Fact]
            internal async Task Should_Not_Release_If_Invalid()
            {
                await Should_Not_Release_If_Invalid<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>(
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    r =>
                    {
                    },
                    (companyId, packageId, recipient, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() { new LinkedSeedCapitalIssuanceEnvelopeDTO() }));
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                await Should_Merge_Documents<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>(
                    RecipientLinkType.SeedCapitalIssue,
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                    (id, r) =>
                    {
                        r.SeedCapitalIssuanceId = id;
                    },
                    (companyId, packageId, recipient, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                        1,
                        1)
                        .Returns((0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { recipient })),
                    (companyId, userId, roleId, packageId, id, uut) => uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                        new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() { new LinkedSeedCapitalIssuanceEnvelopeDTO() { EntityId = id } }));
            }

            [Fact]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int SeedCapitalAcceptanceGrantPackageCodeId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var release3 = new PackageRelease() { Id = 22 };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var envelope3 = new Envelope() { Id = 202, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Created, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email1",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email2",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                };
                var linkedRecipient3 = new DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email3",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                var envelopeRecipient7 = new EnvelopeRecipient() { Id = 306, Email = linkedRecipient3.Email, RecipientIndex = linkedRecipient3.RecipientIndex };
                var envelopeRecipient8 = new EnvelopeRecipient() { Id = 307, RecipientIndex = 2 };
                var envelopeRecipient9 = new EnvelopeRecipient() { Id = 308, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult3 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient3.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> SeedCapitalAcceptanceGrantPackageCodes = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                environmentService.GetEnvironmentUrl().Returns("www.certent.com");

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId,
                        LinkType = RecipientDynamicType.LinkedGrantPackageCodes
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { linkedRecipient2 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { linkedRecipient3 }));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, l) => 1);

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2, release3);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => SeedCapitalAcceptanceGrantPackageCodes.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope2);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release3.Id && e.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope3);

                documentManagementRepository.GetUserName(userId, companyId).Returns(("first", "the last", null));

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.SeedCapitalIssuanceId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.SeedCapitalIssuanceId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient3.SeedCapitalIssuanceId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient7);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient8);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient9);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc3 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope3.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    envelopeDocuments.Add((document, envDoc3));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope3.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc3);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient3.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult3));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    environmentService: environmentService);
                ISaveResult result = await uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() {
                        new LinkedSeedCapitalIssuanceEnvelopeDTO(){ EntityId = linkedRecipient1.SeedCapitalIssuanceId },
                        new LinkedSeedCapitalIssuanceEnvelopeDTO(){ EntityId = linkedRecipient2.SeedCapitalIssuanceId },
                        new LinkedSeedCapitalIssuanceEnvelopeDTO(){ EntityId = linkedRecipient3.SeedCapitalIssuanceId },
                    });
                SeedCapitalAcceptanceGrantPackageCodes.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release3.Id && e.Status == EnvelopeStatus.Created),
                    userId);
                documentManagementRepository.Received(3).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope3.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope3.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(3).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.SeedCapitalIssuanceId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.SeedCapitalIssuanceId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient3.SeedCapitalIssuanceId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope3.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(9).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(3).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(3).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient7.Id, envelopeRecipient7);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient8.Id, envelopeRecipient8);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient9.Id, envelopeRecipient9);
                documentManagementRepository.Received(9).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);
                envelopeRecipient7.ExternalId.Should().Be("ext" + envelopeRecipient7.RecipientIndex);
                envelopeRecipient8.ExternalId.Should().Be("ext" + envelopeRecipient8.RecipientIndex);
                envelopeRecipient9.ExternalId.Should().Be("ext" + envelopeRecipient9.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);
                envelopeRecipient7.VendorUrl.Should().Be("vend" + envelopeRecipient7.RecipientIndex);
                envelopeRecipient8.VendorUrl.Should().Be("vend" + envelopeRecipient8.RecipientIndex);
                envelopeRecipient9.VendorUrl.Should().Be("vend" + envelopeRecipient9.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope3.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }

            [Theory]
            [InlineData(true)]
            [InlineData(false)]
            internal async Task Should_ReleaseFirstSetOfRecipients(bool notificationsSuccessful)
            {
                // Arrange
                int companyId = 100;
                int userId = 200;
                int roleId = 300;
                int packageId = 400;
                PackageDtoQuery package = new PackageDtoQuery() { Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes, PackageType = PackageType.SeedCapitalAcceptance };
                Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> dynSelector = null;
                Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> eqhSelector = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> companyContactEquityHolder = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> ciSelector = null;
                Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>> filterAndSort = null;
                DyanamicPackageRecipientQuery dynamicPackageRecipientQuery = new DyanamicPackageRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                    PackageRecipientId = 500,
                    RecipientIndex = 1,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 4,
                };
                EquityHolderRecipientQuery equityHolderRecipientQuery = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 600,
                    RecipientIndex = 2,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 3,
                    EquityHolder = new EquityHolderQuery() { Email = "eqh email", FirstName = "eqh fname", HomeCellPhone = "eqh phone", Id = 1, LastName = "eqh lname" },
                };
                CompanyContactRecipientQuery companyContactEquityHolderRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    PackageRecipientId = 700,
                    RecipientIndex = 3,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.Portal,
                        Id = 2,
                        EquityHolderQuery = new EquityHolderQuery()
                        { Email = "cc eqh email", FirstName = "cc eqh fname", HomeCellPhone = "cc eqh phone", Id = 1, LastName = "eqh lname" }
                    }
                };
                CompanyContactRecipientQuery companyContactConctactInfoRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 800,
                    RecipientIndex = 4,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.SmsTwoFactor,
                        Id = 3,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        { EmailAddress = "ci email", CellPhone = "ci phone", FirstName = "ci fname", LastName = "ci lname" }
                    }
                };
                DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery releaseLinkedGrantPackageCodeRecipientQuery = new DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery()
                {
                    AuthType = dynamicPackageRecipientQuery.AuthType,
                    CellPhone = "Phone",
                    Email = "email",
                    EnvelopeStatus = null,
                    FirstName = "fname",
                    IsValid = true,
                    LastName = "lname",
                    PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                    RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                    RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                    RecipientType = dynamicPackageRecipientQuery.RecipientType,
                    SignOrder = dynamicPackageRecipientQuery.SignOrder,
                    SeedCapitalIssuanceId = 984
                };
                Func<Task<List<decimal>>> saveSeedCapitalAcceptanceGrantPackageCode = null;
                Envelope envelope = new Envelope() { Id = 1000 };
                List<EnvelopeRecipient> envelopeRecipients = new List<EnvelopeRecipient>()
                {
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = equityHolderRecipientQuery.AuthType,
                        Email = equityHolderRecipientQuery.EquityHolder.Email,
                        EntityId = equityHolderRecipientQuery.EquityHolder.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "eqh ext",
                        FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                        Id = 10001,
                        LastName =  equityHolderRecipientQuery.EquityHolder.LastName,
                        PackageRecipientId = equityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = equityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = equityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = equityHolderRecipientQuery.RecipientType,
                        SignOrder = equityHolderRecipientQuery.SignOrder,
                        SmsPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                        VendorUrl = "eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactEquityHolderRecipientQuery.AuthType,
                        Email = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.Email,
                        EntityId = companyContactEquityHolderRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc eqh ext",
                        FirstName = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName,
                        Id = 10002,
                        LastName =  companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName,
                        PackageRecipientId = companyContactEquityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactEquityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = companyContactEquityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactEquityHolderRecipientQuery.RecipientType,
                        SignOrder = companyContactEquityHolderRecipientQuery.SignOrder,
                        SmsPhone = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                        VendorUrl = "cc eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactConctactInfoRecipientQuery.AuthType,
                        Email = null,
                        EntityId = companyContactConctactInfoRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc ci ext",
                        FirstName = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                        Id = 10003,
                        LastName =  companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                        PackageRecipientId = companyContactConctactInfoRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactConctactInfoRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = companyContactConctactInfoRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactConctactInfoRecipientQuery.RecipientType,
                        SignOrder = companyContactConctactInfoRecipientQuery.SignOrder,
                        SmsPhone = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                        VendorUrl = "cc ci vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = dynamicPackageRecipientQuery.AuthType,
                        Email = releaseLinkedGrantPackageCodeRecipientQuery.Email,
                        EntityId = releaseLinkedGrantPackageCodeRecipientQuery.SeedCapitalIssuanceId,
                        EnvelopeId = envelope.Id,
                        ExternalId = "dyn ext",
                        FirstName = releaseLinkedGrantPackageCodeRecipientQuery.FirstName,
                        Id = 10004,
                        LastName =  releaseLinkedGrantPackageCodeRecipientQuery.LastName,
                        PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                        RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.RsAward,
                        RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = dynamicPackageRecipientQuery.RecipientType,
                        SignOrder = dynamicPackageRecipientQuery.SignOrder,
                        SmsPhone = releaseLinkedGrantPackageCodeRecipientQuery.CellPhone,
                        VendorUrl = "dyn vendor",
                    },
                };
                var releaseRecipients = envelopeRecipients.Where(r => r.SignOrder == envelopeRecipients.Min(r1 => r1.SignOrder)).ToList();
                User user = new User()
                {
                    Id = userId,
                    FirstName = "user fname",
                    LastName = "user lname"
                };
                string performedName = $"{user.FirstName} {user.LastName}";

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(package);
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(s => true);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Do<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(dyn => dynSelector = dyn.Compile()),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(eqh => eqhSelector = eqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccEqh => companyContactEquityHolder = ccEqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccCi => ciSelector = ccCi.Compile()),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>(fs => filterAndSort = fs))
                    .Returns(ci => filterAndSort(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        dynSelector(dynamicPackageRecipientQuery),
                        eqhSelector(equityHolderRecipientQuery),
                        companyContactEquityHolder(companyContactEquityHolderRecipientQuery),
                        ciSelector(companyContactConctactInfoRecipientQuery)
                    }.AsQueryable()).ToList());

                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>());
                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci => new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                    {
                        RecipientIndex = ci[0].As<ITagSpec>().RecipientIndex,
                        TagDateSigned = "TagDateSigned",
                        TagSignature = "TagSignature",
                        TagSignerInitials = "TagSignerInitials",
                        TagSignerName = "TagSignerName",
                    }.As<ITag>());

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    1, 1)
                    .Returns((1, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { releaseLinkedGrantPackageCodeRecipientQuery }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 10, Id = 4 });

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(x => saveSeedCapitalAcceptanceGrantPackageCode = x))
                    .Returns(ci => Task.FromResult(new SaveResult() { CreatedIds = saveSeedCapitalAcceptanceGrantPackageCode().Result.Select(i => (int)i).ToList() } as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<Envelope>(), userId)
                    .Returns(envelope);

                documentManagementRepository.GetUserName(userId, companyId).Returns((user.FirstName, user.LastName, null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Any<EnvelopeEvent>(), Arg.Any<decimal?>(), Arg.Any<decimal?>())
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => envelopeRecipients.Single(er => er.PackageRecipientId == ci[1].As<EnvelopeRecipient>().PackageRecipientId));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<Certent.EM.DocumentManagement.Abstractions.IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Documents = new List<Certent.EM.DocumentManagement.Abstractions.ISendDocumentResult>(),
                        ExternalId = envelope.ExternalId,
                        Recipients = new List<Certent.EM.DocumentManagement.Abstractions.ISendRecipientResult>()
                        {
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "dyn ext 1",
                                Index = dynamicPackageRecipientQuery.RecipientIndex,
                                VendorUrl = "dyn vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "eqh ext 1",
                                Index = equityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc eqh ext 1",
                                Index = companyContactEquityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "cc eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc ci ext 1",
                                Index = companyContactConctactInfoRecipientQuery.RecipientIndex,
                                VendorUrl = "cc ci vendor url"
                            },
                        }
                    } as ISendEnvelopeResult));

                documentManagementRepository.When(r => r.UpdateEnvelope(envelope.Id, Arg.Any<Envelope>()))
                    .Do(ci => documentManagementRepository.GetEnvelope(ci[1].As<Envelope>().ExternalId).Returns((ci[1].As<Envelope>(), companyId)));

                documentManagementRepository.GetEnvelopeRecipients(envelope.Id)
                    .Returns(envelopeRecipients);

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                notificationRepository.QueueNotification(
                        companyId,
                        Arg.Any<IEnumerable<(BusinessLogic.Notifications.Enums.NotificationTypeCode,
                        BusinessLogic.Notifications.Enums.NotificationQueueType, decimal)>>(), Arg.Any<bool>())
                    .Returns(releaseRecipients.Select(x => ((decimal)x.Id, (decimal?)873M, notificationsSuccessful)));

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow()
                    {
                        ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                        {
                            OtherSettings = new OtherSettings()
                            {
                                EnableGrantAcceptance = true
                            }
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    awardEnumTranslator: awardEnumTranslator,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository,
                    companyRepository: companyRepository);
                ISaveResult result = await uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() {
                    new LinkedSeedCapitalIssuanceEnvelopeDTO() { EntityId = releaseLinkedGrantPackageCodeRecipientQuery.SeedCapitalIssuanceId } });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    // Envelope Event
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == null &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == performedName), userId, roleId);
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == ConstantProvider.SystemUserName), null, null));
                    }
                    else
                    {
                        releaseRecipients.ForEach(r =>
                        {
                            documentManagementRepository.Received(1)
                                .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                    ee.EventType == EnvelopeEventType.RecipientError &&
                                    ee.MessageType.HasValue &&
                                    ee.MessageType.Value == EnvelopeMessageType.NotificationQueueError &&
                                    ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                        });
                    }
                    documentManagementRepository.Received(1).UpdateEnvelope(envelope.Id, Arg.Any<Envelope>());
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EventType == EnvelopeEventType.Completed && ee.PerformedBy == ConstantProvider.SystemUserName), null, null);
                });
                envelope.Status.Should().Be(EnvelopeStatus.Completed);
            }

            [Theory]
            [InlineData(true)]
            [InlineData(false)]
            internal async Task Should_UpdateSeedCapitalRecipients(bool notificationsSuccessful)
            {
                // Arrange
                int companyId = 100;
                int userId = 200;
                int roleId = 300;
                int packageId = 400;
                PackageDtoQuery package = new PackageDtoQuery() { Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes, PackageType = PackageType.SeedCapitalAcceptance };
                Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> dynSelector = null;
                Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> eqhSelector = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> companyContactEquityHolder = null;
                Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery> ciSelector = null;
                Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>> filterAndSort = null;
                DyanamicPackageRecipientQuery dynamicPackageRecipientQuery = new DyanamicPackageRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                    PackageRecipientId = 500,
                    RecipientIndex = 1,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                };
                EquityHolderRecipientQuery equityHolderRecipientQuery = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 600,
                    RecipientIndex = 2,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 3,
                    EquityHolder = new EquityHolderQuery() { Email = "eqh email", FirstName = "eqh fname", HomeCellPhone = "eqh phone", Id = 1, LastName = "eqh lname" },
                };
                CompanyContactRecipientQuery companyContactEquityHolderRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    PackageRecipientId = 700,
                    RecipientIndex = 3,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.Portal,
                        Id = 2,
                        EquityHolderQuery = new EquityHolderQuery()
                        { Email = "cc eqh email", FirstName = "cc eqh fname", HomeCellPhone = "cc eqh phone", Id = 1, LastName = "eqh lname" }
                    }
                };
                CompanyContactRecipientQuery companyContactConctactInfoRecipientQuery = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    PackageRecipientId = 800,
                    RecipientIndex = 4,
                    RecipientRole = RecipientRole.CarbonCopy,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 2,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = RecipientAuth.SmsTwoFactor,
                        Id = 3,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        { EmailAddress = "ci email", CellPhone = "ci phone", FirstName = "ci fname", LastName = "ci lname" }
                    }
                };
                DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery releaseLinkedGrantPackageCodeRecipientQuery = new DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery()
                {
                    AuthType = dynamicPackageRecipientQuery.AuthType,
                    CellPhone = "Phone",
                    Email = "email",
                    EnvelopeStatus = null,
                    FirstName = "fname",
                    IsValid = true,
                    LastName = "lname",
                    PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                    RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                    RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                    RecipientType = dynamicPackageRecipientQuery.RecipientType,
                    SignOrder = dynamicPackageRecipientQuery.SignOrder,
                    SeedCapitalIssuanceId = 984
                };
                Func<Task<List<decimal>>> saveSeedCapitalAcceptanceGrantPackageCode = null;
                Envelope envelope = new Envelope() { Id = 1000 };
                List<EnvelopeRecipient> envelopeRecipients = new List<EnvelopeRecipient>()
                {
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = equityHolderRecipientQuery.AuthType,
                        Email = equityHolderRecipientQuery.EquityHolder.Email,
                        EntityId = equityHolderRecipientQuery.EquityHolder.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "eqh ext",
                        FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                        Id = 10001,
                        LastName =  equityHolderRecipientQuery.EquityHolder.LastName,
                        PackageRecipientId = equityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = equityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = equityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = equityHolderRecipientQuery.RecipientType,
                        SignOrder = equityHolderRecipientQuery.SignOrder,
                        SmsPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                        VendorUrl = "eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactEquityHolderRecipientQuery.AuthType,
                        Email = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.Email,
                        EntityId = companyContactEquityHolderRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc eqh ext",
                        FirstName = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName,
                        Id = 10002,
                        LastName =  companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName,
                        PackageRecipientId = companyContactEquityHolderRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactEquityHolderRecipientQuery.RecipientIndex,
                        RecipientLinkType = null,
                        RecipientRole = companyContactEquityHolderRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactEquityHolderRecipientQuery.RecipientType,
                        SignOrder = companyContactEquityHolderRecipientQuery.SignOrder,
                        SmsPhone = companyContactEquityHolderRecipientQuery.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                        VendorUrl = "cc eqh vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = companyContactConctactInfoRecipientQuery.AuthType,
                        Email = null,
                        EntityId = companyContactConctactInfoRecipientQuery.CompanyContactQuery.Id,
                        EnvelopeId = envelope.Id,
                        ExternalId = "cc ci ext",
                        FirstName = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                        Id = 10003,
                        LastName =  companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                        PackageRecipientId = companyContactConctactInfoRecipientQuery.PackageRecipientId,
                        RecipientIndex = companyContactConctactInfoRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        RecipientRole = companyContactConctactInfoRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = companyContactConctactInfoRecipientQuery.RecipientType,
                        SignOrder = companyContactConctactInfoRecipientQuery.SignOrder,
                        SmsPhone = companyContactConctactInfoRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                        VendorUrl = "cc ci vendor"
                    },
                    new EnvelopeRecipient()
                    {
                        RecipientAuth = dynamicPackageRecipientQuery.AuthType,
                        Email = releaseLinkedGrantPackageCodeRecipientQuery.Email,
                        EntityId = releaseLinkedGrantPackageCodeRecipientQuery.SeedCapitalIssuanceId,
                        EnvelopeId = envelope.Id,
                        ExternalId = "dyn ext",
                        FirstName = releaseLinkedGrantPackageCodeRecipientQuery.FirstName,
                        Id = 10004,
                        LastName =  releaseLinkedGrantPackageCodeRecipientQuery.LastName,
                        PackageRecipientId = dynamicPackageRecipientQuery.PackageRecipientId,
                        RecipientIndex = dynamicPackageRecipientQuery.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.RsAward,
                        RecipientRole = dynamicPackageRecipientQuery.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = dynamicPackageRecipientQuery.RecipientType,
                        SignOrder = dynamicPackageRecipientQuery.SignOrder,
                        SmsPhone = releaseLinkedGrantPackageCodeRecipientQuery.CellPhone,
                        VendorUrl = "dyn vendor",
                    },
                };
                var releaseRecipients = envelopeRecipients.Where(r => r.SignOrder == envelopeRecipients.Min(r1 => r1.SignOrder)).ToList();
                User user = new User()
                {
                    Id = userId,
                    FirstName = "user fname",
                    LastName = "user lname"
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IEnvelopeEventValidator envelopeEventValidator = Substitute.For<IEnvelopeEventValidator>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(package);
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(s => true);
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Do<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(dyn => dynSelector = dyn.Compile()),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(eqh => eqhSelector = eqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccEqh => companyContactEquityHolder = ccEqh.Compile()),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(ccCi => ciSelector = ccCi.Compile()),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>(fs => filterAndSort = fs))
                    .Returns(ci => filterAndSort(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        dynSelector(dynamicPackageRecipientQuery),
                        eqhSelector(equityHolderRecipientQuery),
                        companyContactEquityHolder(companyContactEquityHolderRecipientQuery),
                        ciSelector(companyContactConctactInfoRecipientQuery)
                    }.AsQueryable()).ToList());

                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>());
                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci => new Certent.EM.DocumentManagement.Abstractions.Models.Tag()
                    {
                        RecipientIndex = ci[0].As<ITagSpec>().RecipientIndex,
                        TagDateSigned = "TagDateSigned",
                        TagSignature = "TagSignature",
                        TagSignerInitials = "TagSignerInitials",
                        TagSignerName = "TagSignerName",
                    }.As<ITag>());

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    1, 1)
                    .Returns((1, new List<DocumentManagementService.ReleaseLinkedSeedCapitalIssuanceRecipientQuery>() { releaseLinkedGrantPackageCodeRecipientQuery }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 10, Id = 4 });

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(x => saveSeedCapitalAcceptanceGrantPackageCode = x))
                    .Returns(ci => Task.FromResult(new SaveResult() { CreatedIds = saveSeedCapitalAcceptanceGrantPackageCode().Result.Select(i => (int)i).ToList() } as ISaveResult));

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<Envelope>(), userId)
                    .Returns(envelope);

                documentManagementRepository.GetUserName(userId, companyId).Returns((user.FirstName, user.LastName, null));

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Any<EnvelopeEvent>(), userId, roleId)
                    .Returns(new SaveResult());

                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => envelopeRecipients.Single(er => er.PackageRecipientId == ci[1].As<EnvelopeRecipient>().PackageRecipientId));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<Certent.EM.DocumentManagement.Abstractions.IEnvelope>())
                    .Returns(Task.FromResult(new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                    {
                        Documents = new List<Certent.EM.DocumentManagement.Abstractions.ISendDocumentResult>(),
                        ExternalId = envelope.ExternalId,
                        Recipients = new List<Certent.EM.DocumentManagement.Abstractions.ISendRecipientResult>()
                        {
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "dyn ext 1",
                                Index = dynamicPackageRecipientQuery.RecipientIndex,
                                VendorUrl = "dyn vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "eqh ext 1",
                                Index = equityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc eqh ext 1",
                                Index = companyContactEquityHolderRecipientQuery.RecipientIndex,
                                VendorUrl = "cc eqh vendor url"
                            },
                            new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                            {
                                ExternalId = "cc ci ext 1",
                                Index = companyContactConctactInfoRecipientQuery.RecipientIndex,
                                VendorUrl = "cc ci vendor url"
                            },
                        }
                    } as ISendEnvelopeResult));

                documentManagementRepository.When(r => r.UpdateEnvelope(envelope.Id, Arg.Any<Envelope>()))
                    .Do(ci => documentManagementRepository.GetEnvelope(ci[1].As<Envelope>().ExternalId).Returns((ci[1].As<Envelope>(), companyId)));

                documentManagementRepository.GetEnvelopeRecipients(envelope.Id)
                    .Returns(envelopeRecipients);

                envelopeEventValidator.Validate(Arg.Any<EnvelopeEvent>())
                    .Returns(new FluentValidation.Results.ValidationResult());

                notificationRepository.QueueNotification(
                        companyId,
                        Arg.Any<IEnumerable<(BusinessLogic.Notifications.Enums.NotificationTypeCode,
                        BusinessLogic.Notifications.Enums.NotificationQueueType, decimal)>>(), Arg.Any<bool>())
                    .Returns(releaseRecipients.Select(x => ((decimal)x.Id, (decimal?)873M, notificationsSuccessful)));

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow()
                    {
                        ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                        {
                            OtherSettings = new OtherSettings()
                            {
                                EnableGrantAcceptance = true
                            }
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    awardEnumTranslator: awardEnumTranslator,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository,
                    companyRepository: companyRepository);
                ISaveResult result = await uut.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedSeedCapitalIssuanceEnvelopeDTO>() {
                    new LinkedSeedCapitalIssuanceEnvelopeDTO() { EntityId = releaseLinkedGrantPackageCodeRecipientQuery.SeedCapitalIssuanceId } });

                // Assert
                documentManagementRepository.Received(1).UpdateSeedCapitalIssuance(companyId, releaseLinkedGrantPackageCodeRecipientQuery.SeedCapitalIssuanceId, userId);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations.ValidateLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations))]
            public void Should_ValidateLinkedRecipient(LinkedSeedCapitalIssueRecipientEnvelopeQuery LinkedSeedCapitalIssueRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> filter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(q => filter = q),
                    1, 1)
                .Returns(ci => (1, filter(new List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>() { LinkedSeedCapitalIssueRecipientEnvelopeQuery }.AsQueryable()).ToList()));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(companyId, packageId, LinkedSeedCapitalIssueRecipientEnvelopeQuery.SeedCapitalIssuanceQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.LinkedEnvelopePackageRecipientValidationData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_ValidateLinkedEnvelopePackageRecipient(DocumentManagementService.RecipientQuery recipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns((0, new List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>()
                {
                    new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid.eqh@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            PackageRecipientId = 20,
                            RecipientIndex = 30,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 40
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.SeedCapitalIssue,
                            PackageRecipientLinkId = 50
                        }
                    }
                }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(companyId, packageId, 0);

                // Assert
                res.Should().BeEquivalentTo(validationDTOs);
            }

            [Fact]
            public void Should_Validate_SeedCapitalAcceptance()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedSeedCapitalIssueRecipientEnvelopeQuery LinkedSeedCapitalIssueRecipientEnvelopeQuery = new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                {
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.SeedCapitalIssue,
                        PackageRecipientLinkId = 50
                    },
                    SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                    {
                        Id = 60
                    }
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>() { LinkedSeedCapitalIssueRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.SeedCapitalAcceptance
                    });

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow()
                    {
                        ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                        {
                            OtherSettings = new OtherSettings()
                            {
                                EnableGrantAcceptance = false
                            }
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, companyRepository: companyRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(companyId, packageId, LinkedSeedCapitalIssueRecipientEnvelopeQuery.SeedCapitalIssuanceQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                });
            }

            [Fact]
            public void Should_ValidationUniqueEmails()
            {
                // Arrange
                int companyId = 20;
                int packageId = 30;
                LinkedSeedCapitalIssueRecipientEnvelopeQuery LinkedSeedCapitalIssueRecipientEnvelopeQuery = new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                {
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "valid@email.com",
                        Id = 10,
                        FirstName = "eqh firstName",
                        LastName = "eqh lastname",
                    },
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        PackageRecipientId = 20,
                        RecipientIndex = 30,
                        RecipientRole = RecipientRole.Signer,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 40
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.SeedCapitalIssue,
                        PackageRecipientLinkId = 50
                    },
                    SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                    {
                        Id = 60
                    }
                };
                DocumentManagementService.RecipientQuery recipientQuery1 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = 21,
                    FistName = "r1 firstName",
                    LastName = "r1 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 11,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = 41
                };
                DocumentManagementService.RecipientQuery recipientQuery2 = new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    RecipientIndex = 22,
                    FistName = "r2 firstName",
                    LastName = "r2 lastName",
                    RecipientRole = RecipientRole.Reviewer,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 12,
                    LinkedType = null,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = 42
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    1, 1)
                .Returns(ci => (1, new List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>() { LinkedSeedCapitalIssueRecipientEnvelopeQuery }));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                .Returns(new List<DocumentManagementService.RecipientQuery>() { recipientQuery1, recipientQuery2 });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(companyId, packageId, LinkedSeedCapitalIssueRecipientEnvelopeQuery.SeedCapitalIssuanceQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientRole.ToString(),
                        SignOrder = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole.ToString(),
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole.ToString(),
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
            }
        }

        private static void Should_Validate_EquityHolderRecipient<TOut>(
            Action<int, int, int, int, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, Dictionary<string, List<string>>, SortDTO, DocumentManagementService, (List<TOut> pageData, int totalCount)> execute,
            Action<PackageDtoQuery> configurePackage,
            EquityHolderRecipientQuery recipientQuery,
            bool expected)
        {
            // Arrange
            int companyId = 2;
            int packageId = 3;
            int pageSize = 4;
            int page = 5;
            Dictionary<string, List<string>> filter = null;
            SortDTO sortDto = null;
            var packageDtoQuery = new PackageDtoQuery() { CompanyId = companyId, Id = packageId };
            configurePackage(packageDtoQuery);


            Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> eqhSelector = null;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => eqhSelector = e),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, page, pageSize, documentManagementRepository);

            // Close approximation of PLSQL's regex matching
            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>()).Returns(ci => ci[0].ToString());

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper, awardEnumTranslator: awardEnumTranslator);
            (List<TOut> pageData, int totalCount) = execute(companyId, packageId, page, pageSize, filter, sortDto, uut);

            // Assert
            eqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
        }

        private static void Should_Validate_CompanyContactEquityHolderRecipients<TOut>(Action<int, int, int, int, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, Dictionary<string, List<string>>, SortDTO, DocumentManagementService, (List<TOut> pageData, int totalCount)> execute,
            Action<PackageDtoQuery> configurePackage,
            CompanyContactRecipientQuery recipientQuery,
            bool expected)
        {
            // Arrange
            int companyId = 2;
            int packageId = 3;
            int pageSize = 4;
            int page = 5;
            Dictionary<string, List<string>> filter = null;
            SortDTO sortDto = null;
            var packageDtoQuery = new PackageDtoQuery() { CompanyId = companyId, Id = packageId };
            configurePackage(packageDtoQuery);

            Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ccEqhSelector = null;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ccEqhSelector = e),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, page, pageSize, documentManagementRepository);

            // Close approximation of PLSQL's regex matching
            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
            (List<TOut> pageData, int totalCount) = execute(companyId, packageId, page, pageSize, filter, sortDto, uut);

            // Assert
            ccEqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
        }

        private static void Should_Validate_CompanyContactInfoRecipients<TOut>(Action<int, int, int, int, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, Dictionary<string, List<string>>, SortDTO, DocumentManagementService, (List<TOut> pageData, int totalCount)> execute,
            Action<PackageDtoQuery> configurePackage,
            CompanyContactRecipientQuery recipientQuery,
            bool expected)
        {
            // Arrange
            int companyId = 2;
            int packageId = 3;
            int pageSize = 4;
            int page = 5;
            Dictionary<string, List<string>> filter = null;
            SortDTO sortDto = null;
            var packageDtoQuery = new PackageDtoQuery() { CompanyId = companyId, Id = packageId };
            configurePackage(packageDtoQuery);

            Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ciSelector = null;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ciSelector = e),
                Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, page, pageSize, documentManagementRepository);

            // Close approximation of PLSQL's regex matching
            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
            (List<TOut> pageData, int totalCount) = execute(companyId, packageId, page, pageSize, filter, sortDto, uut);

            // Assert
            ciSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
        }

        private static void Should_Select_LinkedData<TQuery, TSelector, TOut>(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTIme,
                Action<PackageDtoQuery> configurePackage,
                Action<int, int, int, int, IDocumentManagementRepository, Action<Expression<Func<TQuery, TSelector>>>> docManagementRepoConfig,
                Func<int, int, int, int, Dictionary<string, List<string>>, SortDTO, DocumentManagementService, (List<TOut> pageData, int totalCount)> execute,
                params (Action<TQuery> dataConfig, Action<TQuery, TSelector> expectedConfig)[] datas
            )
            where TQuery : LinkedPackageRecipientQuery, new()
            where TSelector : DocumentManagementService.LinkedRecipientQueryBase, new()
        {
            // Arrange
            int companyId = 2;
            int packageId = 3;
            int pageSize = 4;
            int page = 5;
            Dictionary<string, List<string>> filter = null;
            SortDTO sortDto = null;
            DateTime now = DateTime.Now;
            var packageDtoQuery = new PackageDtoQuery()
            {
                PackageType = packageType,
                EffectiveDate = effectiveDate,
                CompanyId = companyId,
                Id = packageId,
            };
            var releaseRecipient = new DocumentManagementService.ReleasePackageRecipientQuery() { IsValid = !invalidStaticRecipients, RecipientType = RecipientType.EquityHolder };

            configurePackage(packageDtoQuery);

            Expression<Func<TQuery, TSelector>> selector = null;
            Action<Expression<Func<TQuery, TSelector>>> a = x => selector = x;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>() { releaseRecipient });

            docManagementRepoConfig(companyId, packageId, page, pageSize, documentManagementRepository, a);

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => phoneValid);
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => emailValid);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            ITransactionEnumTranslator transactionEnumTranslator = Substitute.For<ITransactionEnumTranslator>();
            IExerciseEnumTranslator exerciseEnumTranslator = Substitute.For<IExerciseEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<string>()).Returns(ci => Enum.Parse(typeof(AwardType), ci[0].ToString()));
            transactionEnumTranslator.TranslateTransactionType(Arg.Any<string>()).Returns(ci => Enum.Parse(typeof(ExerciseStatus), ci[0].ToString()));
            exerciseEnumTranslator.TranslateExerciseStatus(Arg.Any<string>()).Returns(ci => Enum.Parse(typeof(TransactionType), ci[0].ToString()));

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator,
                transactionEnumTranslator: transactionEnumTranslator,
                exerciseEnumTranslator: exerciseEnumTranslator);
            (List<TOut> pageData, int totalCount) = execute(companyId, packageId, page, pageSize, filter, sortDto, uut);

            // Assert
            foreach ((Action<TQuery> dataConfig, Action<TQuery, TSelector> expectedConfig) in datas)
            {
                var d = new TQuery()
                {
                    PackageEnvelope = envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                    {
                        EnvelopeStatus = envelopeStatus.Value,
                        EnvelopeStatusLastModDateTime = envelopeStatusDateTime.Value,
                        SequenceNumber = 345678,
                        Id = 086543
                    } : null,
                    PackageEnvelopeRecipient = envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 8,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 7,
                        Email = "email",
                        EntityId = 1234567,
                        FirstName = "fn",
                        LastName = "ln",
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 6,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 5,
                        PackageRecipientId = 1
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        PackageRecipientLinkId = 4
                    },
                };
                dataConfig(d);

                var dExpected = new TSelector()
                {
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTIme,
                    EnvelopeSequenceNumber = d.PackageEnvelope?.SequenceNumber,
                    EnvelopeId = d.PackageEnvelope?.Id,
                    LinkType = d.PackageRecipientLink.LinkType,
                };
                expectedConfig(d, dExpected);
                selector.Compile()(d).Should().BeEquivalentTo(dExpected);
            }
        }

        private static void Should_Filter_LinkedEntities<TQuery, TOut>(FilterData<TQuery> linkedEquityHolderFilter,
                Action<PackageDtoQuery> configurePackage,
                Action<int, int, int, int, IDocumentManagementRepository, Action<Func<IQueryable<TQuery>, IQueryable<TQuery>>>> docManagementRepoConfig,
                Func<int, int, int, int, Dictionary<string, List<string>>, SortDTO, DocumentManagementService, (List<TOut> pageData, int totalCount)> execute
            )
        {
            // Arrange
            int companyId = 2;
            int packageId = 3;
            int pageSize = 4;
            int page = 5;
            SortDTO sortDto = null;
            var packageDtoQuery = new PackageDtoQuery()
            {
                CompanyId = companyId,
                Id = packageId,
            };
            configurePackage(packageDtoQuery);

            Func<IQueryable<TQuery>, IQueryable<TQuery>> filterFunc = null;
            Action<Func<IQueryable<TQuery>, IQueryable<TQuery>>> a = x => filterFunc = x;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, page, pageSize, documentManagementRepository, a);

            // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
            IEquityHolderEnumTranslator equityHolderEnumTranslator = new EquityHolderEnumTranslator();
            IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

            persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                .Returns(s => true);

            ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
            companyRepository.GetCompanyExtendedById(companyId).Returns(new CompanyExtendedShallow() { ParticipantPortalConfiguration = new ParticipantPortalConfiguration() { OtherSettings = new OtherSettings() { EnableGrantAcceptance = true } } });

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository, equityHolderEnumTranslator: equityHolderEnumTranslator, persistenceHelper: persistenceHelper, awardEnumTranslator: awardEnumTranslator, companyRepository: companyRepository);
            (List<TOut> pageData, int totalCount) = execute(companyId, packageId, page, pageSize, linkedEquityHolderFilter.Filter, sortDto, uut);

            // Assert
            filterFunc(linkedEquityHolderFilter.Data.AsQueryable()).Should().BeEquivalentTo(linkedEquityHolderFilter.Expected.AsQueryable());
        }

        private static void Should_Sort_LinkedEntities<TQuery, TOut>(
            SortDTO sortDTO,
            List<TQuery> data,
            List<TQuery> expected,
            Action<PackageDtoQuery> configurePackage,
            Action<int, int, int, int, IDocumentManagementRepository, Action<Func<IQueryable<TQuery>, IQueryable<TQuery>>>> docManagementRepoConfig,
            Func<int, int, int, int, Dictionary<string, List<string>>, SortDTO, DocumentManagementService, (List<TOut> pageData, int totalCount)> execute)
        {
            // Arrange
            int companyId = 2;
            int packageId = 3;
            int pageSize = 4;
            int page = 5;
            Dictionary<string, List<string>> filter = null;
            var packageDtoQuery = new PackageDtoQuery()
            {
                CompanyId = companyId,
                Id = packageId,
            };
            configurePackage(packageDtoQuery);

            Func<IQueryable<TQuery>, IQueryable<TQuery>> filterAndSortFunc = null;
            Action<Func<IQueryable<TQuery>, IQueryable<TQuery>>> a = x => filterAndSortFunc = x;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, page, pageSize, documentManagementRepository, a);

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

            persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                .Returns(s => true);

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
            (List<TOut> pageData, int totalCount) = execute(companyId, packageId, page, pageSize, filter, sortDTO, uut);

            // Assert
            var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
            foreach ((TQuery o, TQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
            {
                o.Should().BeEquivalentTo(e);
            }
        }

        private static void Should_Map_QueryToDTO<TSelector, TExpected>(List<TSelector> data,
            List<TExpected> expected,
            Action<PackageDtoQuery> configurePackage,
            Action<int, int, int, int, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, Dictionary<string, List<string>>, SortDTO, DocumentManagementService, (List<TExpected> pageData, int totalCount)> execute)
        {
            // Arrange
            int companyId = 2;
            int packageId = 3;
            int pageSize = 4;
            int page = 5;
            Dictionary<string, List<string>> filter = null;
            SortDTO sortDto = null;
            var packageDtoQuery = new PackageDtoQuery()
            {
                CompanyId = companyId,
                Id = packageId,
            };
            configurePackage(packageDtoQuery);

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, page, pageSize, documentManagementRepository);

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            IEquityHolderEnumTranslator equityHolderEnumTranslator = new EquityHolderEnumTranslator();
            IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();
            ITransactionEnumTranslator transactionEnumTranslator = new TransactionEnumTranslator();
            IExerciseEnumTranslator exerciseEnumTranslator = new ExerciseEnumTranslator();

            persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                .Returns(s => true);

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper, equityHolderEnumTranslator: equityHolderEnumTranslator, awardEnumTranslator: awardEnumTranslator,
                transactionEnumTranslator: transactionEnumTranslator, exerciseEnumTranslator: exerciseEnumTranslator);
            (List<TExpected> pageData, int totalCount) = execute(companyId, packageId, page, pageSize, filter, sortDto, uut);

            // Assert
            pageData.Should().BeEquivalentTo(expected);
        }

        private static async Task ShouldNot_Release_If_Invalid_Recipients(RecipientAuth recipientAuth,
            RecipientRole recipientRole,
            RecipientType recipientType,
            Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
        {
            // Arrange
            int companyId = 5;
            int packageId = 6;
            int userId = 8;
            int roleId = 10;

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                        new DocumentManagementService.ReleasePackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            RecipientRole = recipientRole,
                            RecipientType = recipientType,
                            Email = "email",
                            Cell = "phone",
                            FistName = "first",
                            LastName = "last",
                            RecipientIndex = 1,
                            SignOrder = 1,
                            IsValid = false,
                        }
                });

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            result.Successful.Should().BeFalse();
        }

        private static async Task Should_Validate_EquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery,
            bool expectation,
            Action<PackageDtoQuery> configurePackage,
            Action<int, int, int, int, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
        {
            // Arrange
            int companyId = 5;
            int packageId = 6;
            int userId = 8;
            int roleId = 10;
            var packageDtoQuery = new PackageDtoQuery()
            {
                CompanyId = companyId,
                Id = packageId,
            };
            configurePackage(packageDtoQuery);

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

            Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            docManagementRepoConfig(companyId, packageId, 1, 1, documentManagementRepository);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>()).Returns(ci => ci[0].ToString());

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            selector.Should().NotBeNull();
            selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
        }

        private static async Task Should_Validate_CompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery,
            bool expectation,
            Action<PackageDtoQuery> configurePackage,
            Action<int, int, int, int, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
        {
            // Arrange
            int companyId = 5;
            int packageId = 6;
            int userId = 8;
            int roleId = 10;
            var packageDtoQuery = new PackageDtoQuery()
            {
                CompanyId = companyId,
                Id = packageId,
            };
            configurePackage(packageDtoQuery);

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

            Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            docManagementRepoConfig(companyId, packageId, 1, 1, documentManagementRepository);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>()).Returns(ci => ci[0].ToString());

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            selector.Should().NotBeNull();
            selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
        }

        private static async Task Should_Validate_CompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery,
            bool expectation,
            Action<PackageDtoQuery> configurePackage,
            Action<int, int, int, int, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
        {
            // Arrange
            int companyId = 5;
            int packageId = 6;
            int userId = 8;
            int roleId = 10;
            var packageDtoQuery = new PackageDtoQuery()
            {
                CompanyId = companyId,
                Id = packageId,
            };
            configurePackage(packageDtoQuery);

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

            Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(packageDtoQuery);

            docManagementRepoConfig(companyId, packageId, 1, 1, documentManagementRepository);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>()).Returns(ci => ci[0].ToString());

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            selector.Should().NotBeNull();
            selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
        }

        private static async Task Should_Select_LinkedData<TQuery, TSelect>(PackageType packageType,
                DateTimeOffset? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid,
                Action<PackageDtoQuery> configurePackage,
                Action<int, int, Action<Expression<Func<TQuery, TSelect>>>, IDocumentManagementRepository> docManagementRepoConfig,
                Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute,
                params (Action<TQuery> dataConfig, Action<TQuery, TSelect> expectedConfig)[] datas
                )
            where TQuery : LinkedPackageRecipientQuery, new()
            where TSelect : DocumentManagementService.ReleaseLinkedRecipientQuery, new()
        {
            // Arrange
            int companyId = 2;
            int userId = 9;
            int roleId = 20;
            int packageId = 3;
            DateTime now = DateTime.Now;
            var dto = new LinkedDistributionGroupEnvelopeDTO()
            {
                EntityId = 1,
                DisplayName = null,
                EquityHolderCode = null,
                FirstName = null,
                LastName = null,
                MiddleName = null,
                Status = null,
                StatusDate = null,
                CompanyName = null,
                EnvelopeCode = null,
                EnvelopeId = null,
                LinkType = null,
                Title = null
            };
            var package = new PackageDtoQuery()
            {
                PackageType = packageType,
                EffectiveDate = effectiveDate,
                CompanyId = companyId,
                Id = packageId
            };
            configurePackage(package);
            Expression<Func<TQuery, TSelect>> selector = null;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(package);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, x => selector = x, documentManagementRepository);

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => phoneValid);
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => emailValid);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

            ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
            companyRepository.GetCompanyExtendedById(companyId).Returns(new CompanyExtendedShallow() { ParticipantPortalConfiguration = new ParticipantPortalConfiguration() { OtherSettings = new OtherSettings() { EnableGrantAcceptance = true } } });

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator,
                companyRepository: companyRepository);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            foreach ((Action<TQuery> dataConfig, Action<TQuery, TSelect> expectedConfig) in datas)
            {
                var queryData = new TQuery()
                {
                    PackageEnvelope = envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                    {
                        EnvelopeStatus = envelopeStatus.Value,
                        EnvelopeStatusLastModDateTime = envelopeStatusDateTime.Value,
                    } : null,
                    PackageEnvelopeRecipient = envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 1,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                        PackageId = packageId
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        PackageRecipientLinkId = 654
                    },
                };

                dataConfig(queryData);

                var expected = new TSelect()
                {
                    AuthType = queryData.PackageRecipient.AuthType,
                    EnvelopeStatus = queryData.PackageEnvelope?.EnvelopeStatus,
                    IsValid = expectedValid,
                    PackageRecipientId = queryData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = queryData.PackageRecipient.RecipientIndex,
                    RecipientRole = queryData.PackageRecipient.RecipientRole,
                    RecipientType = queryData.PackageRecipient.RecipientType,
                    SignOrder = queryData.PackageRecipient.SignOrder,
                };

                expectedConfig(queryData, expected);
                selector.Compile()(queryData).Should().BeEquivalentTo(expected);
            }
        }

        private static async Task Should_Filter_LinkedData<TQuery, TDto>(List<TDto> dtos,
            List<TQuery> data,
            List<TQuery> expected,
            Action<PackageDtoQuery> configurePackage,
            Action<int, int, Action<Func<IQueryable<TQuery>, IQueryable<TQuery>>>, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
        {
            // Arrange
            int companyId = 2;
            int userId = 9;
            int roleId = 20;
            int packageId = 3;
            DateTime now = DateTime.Now;

            ISaveResult saveResult = Substitute.For<ISaveResult>();
            saveResult.CreatedIds.Returns(new List<int>());
            saveResult.Errors.Returns(new List<string>());
            saveResult.Messages.Returns(new List<string>());
            saveResult.RecordsChanged.Returns(0);
            saveResult.Warnings.Returns(new List<string>());

            var package = new PackageDtoQuery()
            {
                CompanyId = companyId,
                Id = packageId
            };
            configurePackage(package);
            var filters = new List<Func<IQueryable<TQuery>, IQueryable<TQuery>>>();

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(package);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, x => filters.Add(x), documentManagementRepository);

            documentManagementRepository.CreateRelease(companyId)
                .Returns(new PackageRelease());

            documentManagementRepository.GetDocuments(companyId, packageId)
                .Returns(new List<BusinessLogic.Documents.Document>());

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => true);
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => true);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                .Returns(ci => ci[0].ToString());

            documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                .Returns(saveResult);

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            expected.Zip(filters, (e, f) => (e, f))
                .ToList()
                .ForEach(e => e.f(data.AsQueryable()).First()
                    .Should()
                    .BeEquivalentTo(e.e));
        }

        private static async Task Should_Not_Release_If_No_Match(Action<PackageDtoQuery> configurePackage,
            Action<int, int, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
        {
            // Arrange
            int companyId = 2;
            int userId = 9;
            int roleId = 20;
            int packageId = 3;
            DateTime now = DateTime.Now;

            ISaveResult saveResult = Substitute.For<ISaveResult>();
            saveResult.CreatedIds.Returns(new List<int>());
            saveResult.Errors.Returns(new List<string>());
            saveResult.Messages.Returns(new List<string>());
            saveResult.RecordsChanged.Returns(0);
            saveResult.Warnings.Returns(new List<string>());
            var package = new PackageDtoQuery()
            {
                CompanyId = companyId,
                Id = packageId
            };
            configurePackage(package);

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(package);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, documentManagementRepository);

            documentManagementRepository.CreateRelease(companyId)
                .Returns(new PackageRelease());

            documentManagementRepository.GetDocuments(companyId, packageId)
                .Returns(new List<BusinessLogic.Documents.Document>());

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => true);
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => true);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                .Returns(ci => ci[0].ToString());

            documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                .Returns(saveResult);

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            result.Successful.Should().BeFalse();
        }

        private static async Task Should_Not_Release_If_Already_Released<TRecipient>(EnvelopeStatus envelopeStatus,
            Action<PackageDtoQuery> configurePackage,
            Action<TRecipient> configureReleaseRecipient,
            Action<int, int, TRecipient, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
            where TRecipient : DocumentManagementService.ReleaseLinkedRecipientQuery, new()
        {
            // Arrange
            int companyId = 2;
            int userId = 9;
            int roleId = 20;
            int packageId = 3;
            DateTime now = DateTime.Now;

            ISaveResult saveResult = Substitute.For<ISaveResult>();
            saveResult.CreatedIds.Returns(new List<int>());
            saveResult.Errors.Returns(new List<string>());
            saveResult.Messages.Returns(new List<string>());
            saveResult.RecordsChanged.Returns(0);
            saveResult.Warnings.Returns(new List<string>());
            var package = new PackageDtoQuery()
            {
                PackageType = PackageType.Signature,
                CompanyId = companyId,
                Id = packageId
            };
            configurePackage(package);
            TRecipient releaseRecipient = new TRecipient()
            {
                AuthType = RecipientAuth.EmailTwoFactor,
                CellPhone = "1234567890",
                Email = "email@email.com",
                EnvelopeStatus = envelopeStatus,
                FirstName = "first",
                IsValid = true,
                LastName = "last",
                PackageRecipientId = 9,
                RecipientIndex = 1,
                RecipientRole = RecipientRole.Approver,
                RecipientType = RecipientType.Dynamic,
                SignOrder = 1
            };
            configureReleaseRecipient(releaseRecipient);

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(package);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, releaseRecipient, documentManagementRepository);

            documentManagementRepository.CreateRelease(companyId)
                .Returns(new PackageRelease());

            documentManagementRepository.GetDocuments(companyId, packageId)
                .Returns(new List<BusinessLogic.Documents.Document>());

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => true);
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => true);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                .Returns(ci => ci[0].ToString());

            documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                .Returns(saveResult);

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            result.Successful.Should().BeFalse();
        }

        private static async Task Should_Not_Release_If_Invalid<TRecipient>(Action<PackageDtoQuery> configurePackage,
            Action<TRecipient> configureReleaseRecipient,
            Action<int, int, TRecipient, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
            where TRecipient : DocumentManagementService.ReleaseLinkedRecipientQuery, new()
        {
            // Arrange
            int companyId = 2;
            int userId = 9;
            int roleId = 20;
            int packageId = 3;
            DateTime now = DateTime.Now;

            ISaveResult saveResult = Substitute.For<ISaveResult>();
            saveResult.CreatedIds.Returns(new List<int>());
            saveResult.Errors.Returns(new List<string>());
            saveResult.Messages.Returns(new List<string>());
            saveResult.RecordsChanged.Returns(0);
            saveResult.Warnings.Returns(new List<string>());
            var package = new PackageDtoQuery()
            {
                PackageType = PackageType.Signature,
                CompanyId = companyId,
                Id = packageId
            };
            configurePackage(package);
            TRecipient releaseRecipient = new TRecipient()
            {
                AuthType = RecipientAuth.EmailTwoFactor,
                CellPhone = "1234567890",
                Email = "email@email.com",
                EnvelopeStatus = EnvelopeStatus.Pending,
                FirstName = "first",
                IsValid = true,
                LastName = "last",
                PackageRecipientId = 9,
                RecipientIndex = 1,
                RecipientRole = RecipientRole.Approver,
                RecipientType = RecipientType.Dynamic,
                SignOrder = 1
            };
            configureReleaseRecipient(releaseRecipient);

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(package);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

            docManagementRepoConfig(companyId, packageId, releaseRecipient, documentManagementRepository);

            documentManagementRepository.CreateRelease(companyId)
                .Returns(new PackageRelease());

            documentManagementRepository.GetDocuments(companyId, packageId)
                .Returns(new List<BusinessLogic.Documents.Document>());

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => true);
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => true);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                .Returns(ci => ci[0].ToString());

            documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                .Returns(saveResult);

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, uut);

            // Assert
            result.Successful.Should().BeFalse();
        }

        private static async Task Should_Merge_Documents<TRecipient>(
            RecipientLinkType recipientLinkType,
            Action<PackageDtoQuery> configurePackage,
            Action<int, TRecipient> configureReleaseRecipient,
            Action<int, int, TRecipient, IDocumentManagementRepository> docManagementRepoConfig,
            Func<int, int, int, int, int, DocumentManagementService, Task<ISaveResult>> execute)
            where TRecipient : DocumentManagementService.ReleaseLinkedRecipientQuery, new()
        {
            // Arrange
            int companyId = 2;
            int userId = 9;
            int roleId = 20;
            int packageId = 3;
            int entityId = 5;
            DateTime now = DateTime.Now;

            ISaveResult saveResult = Substitute.For<ISaveResult>();
            saveResult.CreatedIds.Returns(new List<int>());
            saveResult.Errors.Returns(new List<string>());
            saveResult.Messages.Returns(new List<string>());
            saveResult.RecordsChanged.Returns(0);
            saveResult.Warnings.Returns(new List<string>());
            saveResult.Successful.Returns(true);
            var package = new PackageDtoQuery()
            {
                PackageType = PackageType.Signature,
                CompanyId = companyId,
                Id = packageId
            };
            configurePackage(package);
            TRecipient releaseRecipient = new TRecipient()
            {
                AuthType = RecipientAuth.EmailTwoFactor,
                CellPhone = "1234567890",
                Email = "email@email.com",
                EnvelopeStatus = null,
                FirstName = "first",
                IsValid = true,
                LastName = "last",
                PackageRecipientId = 9,
                RecipientIndex = 1,
                RecipientRole = RecipientRole.Approver,
                RecipientType = RecipientType.Dynamic,
                SignOrder = 1
            };
            configureReleaseRecipient(entityId, releaseRecipient);

            var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    // Reverse order to ensure that recipient 1 tags are generated correctly
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true
                    },
                };
            var wordDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 1, UseMergeTags = true, FileName = "file.docx" };
            var htmlDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 2, UseMergeTags = true, FileName = "file.html" };
            var pdfDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 3, UseMergeTags = false, FileName = "file.pdf" };
            var tagReplacements = new Dictionary<string, string>()
                {
                    {"SIGNATURE_1", "TagSignature2" },
                    {"SIGNATURE_DATE_1", "TagDateSigned2" },
                    {"SIGNATURE_INITIAL_1", "TagSignerInitials2" },
                    {"SIGNATURE_NAME_1", "TagSignerName2" },

                    {"SIGNATURE_2", "TagSignature1" },
                    {"SIGNATURE_DATE_2", "TagDateSigned1" },
                    {"SIGNATURE_INITIAL_2", "TagSignerInitials1" },
                    {"SIGNATURE_NAME_2", "TagSignerName1" },

                    {"SIGNATURE", "TagSignature2" },
                    {"SIGNATURE_DATE", "TagDateSigned2" },
                };
            var documents = new List<BusinessLogic.Documents.Document>() { wordDoc, htmlDoc, pdfDoc };

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();

            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(package);

            documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                   Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                   Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                .ReturnsForAnyArgs(packageRecipients);

            docManagementRepoConfig(companyId, packageId, releaseRecipient, documentManagementRepository);

            documentManagementRepository.CreateRelease(companyId)
                .Returns(new PackageRelease());

            documentManagementRepository.GetDocuments(companyId, packageId)
                .Returns(documents);

            int c = 1;
            foreach (DocumentManagementService.ReleasePackageRecipientQuery recipient in packageRecipients)
            {
                var tag = Substitute.For<ITag>();
                tag.RecipientIndex.Returns(recipient.RecipientIndex);
                tag.TagSignature.Returns("TagSignature" + c);
                tag.TagDateSigned.Returns("TagDateSigned" + c);
                tag.TagSignerInitials.Returns("TagSignerInitials" + c);
                tag.TagSignerName.Returns("TagSignerName" + c);
                ++c;

                docMgmtEnvelopeService.GetRecipientTags(Arg.Is<ITagSpec>(ts => ts.RecipientIndex == recipient.RecipientIndex))
                    .Returns(tag);
            }

            // Expect returned docs to be updated
            documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, recipientLinkType, entityId, companyId,
                Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                .Returns(wordDoc);
            documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, recipientLinkType, entityId, companyId,
                Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                .Returns(htmlDoc);

            IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                .Returns(phone => true);
            persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                .Returns(email => true);

            IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
            awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>()).Returns(ci => ci[0].ToString());

            documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                .Returns(saveResult);

            // Act
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                persistenceHelper: persistenceHelper,
                awardEnumTranslator: awardEnumTranslator,
                docMgmtEnvelopeService: docMgmtEnvelopeService);
            ISaveResult result = await execute(companyId, userId, roleId, packageId, entityId, uut);

            // Assert

            documentManagementRepository.Received(1)
                .GetMergedDocument(DocumentFormat.PDF, wordDoc, recipientLinkType, entityId, companyId,
                Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
            documentManagementRepository.Received(1)
                .GetMergedDocument(DocumentFormat.PDF, htmlDoc, recipientLinkType, entityId, companyId,
                Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
            documentManagementRepository.Received(2)
                .GetMergedDocument(Arg.Any<DocumentFormat>(),
                    Arg.Any<EM.BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    Arg.Any<int>(),
                    Arg.Any<Dictionary<string, string>>());

            wordDoc.FileName.Should().Be("file.pdf");
            htmlDoc.FileName.Should().Be("file.pdf");
            pdfDoc.FileName.Should().Be("file.pdf");
        }

        private static DocumentManagementService CreateUUT(
            IDocumentManagementRepository documentManagementRepository = null,
            IDistributionPackageCreateValidator distributionCreateValidator = null,
            IDistributionPackageUpdateValidator distributionUpdateValidator = null,
            IEnvelopeEventValidator envelopeEventValidator = null,
            IExerciseAgreementPackageCreateValidator exerciseAgreementCreateValidator = null,
            IExerciseAgreementPackageUpdateValidator exerciseAgreementUpdateValidator = null,
            IGrantAcceptancePackageCreateValidator grantAcceptanceCreateValidator = null,
            IGrantAcceptancePackageUpdateValidator grantAcceptanceUpdateValidator = null,
            ICertificateRepresentationPackageCreateValidator certificateRepresentationCreateValidator = null,
            ICertificateRepresentationPackageUpdateValidator certificateRepresentationUpdateValidator = null,
            IPackageDeleteValidator packageDeleteValidator = null,
            ISeedCapitalAcceptancePackageCreateValidator seedCapitalAcceptanceCreateValidator = null,
            ISeedCapitalAcceptancePackageUpdateValidator seedCapitalAcceptanceUpdateValidator = null,
            ISignaturePackageCreateValidator signatureCreateValidator = null,
            ISignaturePackageUpdateValidator signatureUpdateValidator = null,
            IStandAlonePackageCreateValidator standAlonePackageCreateValidator = null,
            IEquityHolderEnumTranslator equityHolderEnumTranslator = null,
            IAwardEnumTranslator awardEnumTranslator = null,
            IDocMgmtEnvelopeService docMgmtEnvelopeService = null,
            IPersistenceHelper persistenceHelper = null,
            IEnvironmentService environmentService = null,
            ICompanyRepository companyRepository = null,
            INotificationRepository notificationRepository = null,
            ILogger<DocumentManagementService> logger = null,
            IAwardRepository awardRepository = null,
            ICommunicationRepository communicationRepository = null,
            IExerciseEnumTranslator exerciseEnumTranslator = null,
            ITransactionEnumTranslator transactionEnumTranslator = null,
            IPhoneNumberUtil phoneNumberUtil = null)
        {
            return new DocumentManagementService(
                documentManagementRepository,
                distributionCreateValidator,
                distributionUpdateValidator,
                envelopeEventValidator,
                exerciseAgreementCreateValidator,
                exerciseAgreementUpdateValidator,
                grantAcceptanceCreateValidator,
                grantAcceptanceUpdateValidator,
                certificateRepresentationCreateValidator,
                certificateRepresentationUpdateValidator,
                packageDeleteValidator,
                seedCapitalAcceptanceCreateValidator,
                seedCapitalAcceptanceUpdateValidator,
                signatureCreateValidator,
                signatureUpdateValidator,
                standAlonePackageCreateValidator,
                equityHolderEnumTranslator,
                awardEnumTranslator,
                docMgmtEnvelopeService,
                persistenceHelper,
                environmentService,
                companyRepository,
                notificationRepository,
                logger,
                awardRepository,
                communicationRepository,
                exerciseEnumTranslator,
                transactionEnumTranslator,
                phoneNumberUtil);
        }
    }
}
