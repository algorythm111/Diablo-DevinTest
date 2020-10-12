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
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.Users;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Envelopes;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Tests.Helpers;
using EM.Utilities;
using EM.Utilities.Extensions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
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
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedEquityHolders });
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                 Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                 Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => eqhSelector = e),
                 Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                 Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                 Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
              .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedEquityHolders });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                 .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedEquityHolders });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.SelectLinkedEquityHolderData), MemberType = typeof(DocumentManagementServiceTestData))]
            internal void Should_SelectLinkedEquityHolder(PackageType packageType,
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
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                DateTime now = DateTime.Now;

                Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>() { new DocumentManagementService.ReleasePackageRecipientQuery() { RecipientType = RecipientType.EquityHolder, IsValid = !invalidStaticRecipients } });

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                var data = new LinkedEquityHolderRecipientEnvelopeQuery()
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
                        RecipientType = RecipientType.EquityHolder,
                        SignOrder = 7,
                        Email = "email",
                        EntityId = 1234567,
                        FirstName = "fn",
                        LastName = "ln",
                        RecipientLinkType = RecipientLinkType.StockOption,
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.EquityHolder,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 6,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.EquityHolder,
                        SignOrder = 5,
                        PackageRecipientId = 1
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.EquityHolder,
                        PackageRecipientLinkId = 4
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                };

                var expected = new DocumentManagementService.LinkedEquityHolderDtoQuery()
                {
                    Department = data.EquityHolder.Department,
                    Email = data.EquityHolder.Email,
                    EquityHolderCode = data.EquityHolder.EquityHolderCode,
                    EquityHolderStatus = data.EquityHolder.EquityHolderStatus,
                    ExperienceGroup = data.EquityHolder.ExperienceGroup,
                    FirstName = data.EquityHolder.FirstName,
                    HireDate = data.EquityHolder.HireDate,
                    HomeCellPhone = data.EquityHolder.HomeCellPhone,
                    EquityHolderId = data.EquityHolder.Id,
                    JobTitle = data.EquityHolder.JobTitle,
                    LastName = data.EquityHolder.LastName,
                    MiddleName = data.EquityHolder.MiddleName,
                    RelationshipToCompany = data.EquityHolder.RelationshipToCompany,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTIme,
                    Subsidiary = data.EquityHolder.Subsidiary,
                    TerminationDate = data.EquityHolder.TerminationDate,
                    EnvelopeSequenceNumber = data.PackageEnvelope?.SequenceNumber,
                    EnvelopeId = data.PackageEnvelope?.Id,
                    LinkType = data.PackageRecipientLink.LinkType
                };
                selector.Compile()(data).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes.FilterLinkedEquityHolderData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes))]
            internal void Should_FilterLinkedEquityHolder(FilterData<LinkedEquityHolderRecipientEnvelopeQuery> linkedEquityHolderFilter)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedEquityHolders });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IEquityHolderEnumTranslator equityHolderEnumTranslator = new EquityHolderEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, equityHolderEnumTranslator: equityHolderEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, linkedEquityHolderFilter.Filter, sortDto);

                // Assert
                filterFunc(linkedEquityHolderFilter.Data.AsQueryable()).Should().BeEquivalentTo(linkedEquityHolderFilter.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes.SortLinkedEquityHolderData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes))]
            internal void Should_SortLinkedEquityHolder(
                SortDTO sortDTO,
                List<LinkedEquityHolderRecipientEnvelopeQuery> data,
                List<LinkedEquityHolderRecipientEnvelopeQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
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
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((LinkedEquityHolderRecipientEnvelopeQuery o, LinkedEquityHolderRecipientEnvelopeQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedEquityHoldersEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedEquityHolderDtoQuery> data,
                List<LinkedEquityHolderEnvelopeDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedEquityHolders });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IEquityHolderEnumTranslator equityHolderEnumTranslator = Substitute.For<IEquityHolderEnumTranslator>();
                foreach ((DocumentManagementService.LinkedEquityHolderDtoQuery d, LinkedEquityHolderEnvelopeDTO e) in data.Zip(expected, (d, z) => (d, z)))
                {
                    var equityHolderStatus = (EquityHolderStatus)Enum.Parse(typeof(EquityHolderStatus), e.EquityHolderStatus);
                    var equityHolderRelationship = (EquityHolderRelationship)Enum.Parse(typeof(EquityHolderRelationship), e.RelationshipToCompany);

                    equityHolderEnumTranslator.TranslateEquityHolderStatus(d.EquityHolderStatus)
                        .Returns(equityHolderStatus);
                    equityHolderEnumTranslator.TranslateEquityHolderRelationship(d.RelationshipToCompany).Returns(equityHolderRelationship);
                }

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper,
                    equityHolderEnumTranslator: equityHolderEnumTranslator);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedAwardEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrants });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrants });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrants });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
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

                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                DateTime now = DateTime.Now;

                Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>() { new DocumentManagementService.ReleasePackageRecipientQuery() { IsValid = !invalidStaticRecipients, RecipientType = RecipientType.CompanyContact } });

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((arq, rl) => shareBalance);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                var soData = new LinkedAwardRecipientEnvelopeQuery()
                {
                    PackageEnvelope = envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                    {
                        EnvelopeStatus = envelopeStatus.Value,
                        EnvelopeStatusLastModDateTime = envelopeStatusDateTime.Value,
                        SequenceNumber = 876543,
                        Id = 765
                    } : null,
                    PackageEnvelopeRecipient = envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 1,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                        Email = "email",
                        EntityId = 1234567,
                        FirstName = "fn",
                        LastName = "ln",
                        RecipientLinkType = RecipientLinkType.StockOption,
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 654,
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                        TerminationDate = now.AddYears(1),
                    },
                    GrantQuery = new GrantQuery()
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
                    }
                };
                var rsData = new LinkedAwardRecipientEnvelopeQuery()
                {
                    PackageEnvelope = envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                    {
                        EnvelopeStatus = envelopeStatus.Value,
                        EnvelopeStatusLastModDateTime = envelopeStatusDateTime.Value,
                        SequenceNumber = 876543,
                        Id = 852,
                    } : null,
                    PackageEnvelopeRecipient = envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 1,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                        Email = "email",
                        EntityId = 1234567,
                        FirstName = "fn",
                        LastName = "ln",
                        RecipientLinkType = RecipientLinkType.RsAward,
                        Status = RecipientStatus.Viewed,
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 654,
                    },
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        GrantPackageCodeId = 456789,
                        PlanId = 8920435
                    }
                };

                var soExpected = new DocumentManagementService.LinkedAwardDtoQuery()
                {
                    EquityHolderCode = soData.EquityHolder.EquityHolderCode,
                    FirstName = soData.EquityHolder.FirstName,
                    LastName = soData.EquityHolder.LastName,
                    MiddleName = soData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = soData.GrantQuery.GrantDate,
                    GrantId = soData.GrantQuery.Id,
                    GrantNumber = soData.GrantQuery.GrantNumber,
                    GrantType = soData.GrantQuery.GrantType,
                    GrantPackageCode = soData.GrantQuery.GrantPackageCode,
                    PlanName = soData.GrantQuery.PlanName,
                    GrantStatus = expectedGrantStatus,
                    EnvelopeSequenceNumber = soData.PackageEnvelope?.SequenceNumber,
                    EnvelopeId = soData.PackageEnvelope?.Id,
                    LinkType = soData.PackageRecipientLink.LinkType,
                };
                var rsExpected = new DocumentManagementService.LinkedAwardDtoQuery()
                {
                    EquityHolderCode = rsData.EquityHolder.EquityHolderCode,
                    FirstName = rsData.EquityHolder.FirstName,
                    LastName = rsData.EquityHolder.LastName,
                    MiddleName = rsData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = rsData.GrantQuery.GrantDate,
                    GrantId = rsData.GrantQuery.Id,
                    GrantNumber = rsData.GrantQuery.GrantNumber,
                    GrantType = rsData.GrantQuery.GrantType,
                    GrantPackageCode = rsData.GrantQuery.GrantPackageCode,
                    PlanName = rsData.GrantQuery.PlanName,
                    GrantStatus = expectedGrantStatus,
                    EnvelopeSequenceNumber = rsData.PackageEnvelope?.SequenceNumber,
                    EnvelopeId = rsData.PackageEnvelope?.Id,
                    LinkType = rsData.PackageRecipientLink.LinkType,
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes))]
            internal void Should_FilterLinkedData(FilterData<LinkedAwardRecipientEnvelopeQuery> filterData)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrants });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, awardEnumTranslator: awardEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filterData.Filter, sortDto);

                // Assert
                filterFunc(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes))]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<LinkedAwardRecipientEnvelopeQuery> data,
                List<LinkedAwardRecipientEnvelopeQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrants });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((LinkedAwardRecipientEnvelopeQuery o, LinkedAwardRecipientEnvelopeQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedAwardDtoQuery> data,
                List<LinkedGrantEnvelopeDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrants });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                IAwardEnumTranslator wardEnumTranslator = new AwardEnumTranslator();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);
                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository,
                    awardEnumTranslator: wardEnumTranslator,
                    persistenceHelper: persistenceHelper);
                (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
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
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Queued, PerformedBy = "System", TimeStamp = now.AddDays(1)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Released, PerformedBy = "System", TimeStamp = now.AddDays(2)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 5},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 3},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 7},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "Chief Bigwig", TimeStamp = now.AddDays(4), EnvelopeRecipientId = 6},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "John Doe", TimeStamp = now.AddDays(5), EnvelopeRecipientId = 4},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "Meatloaf", TimeStamp = now.AddDays(6), EnvelopeRecipientId = 10},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientSigned, PerformedBy = "John Doe", TimeStamp = now.AddDays(7), EnvelopeRecipientId = 4},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientApproved, PerformedBy = "Chief Bigwig", TimeStamp = now.AddDays(8), EnvelopeRecipientId = 6},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientDeclined, PerformedBy = "Meatloaf", TimeStamp = now.AddDays(9), EnvelopeRecipientId = 10},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(10)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.DeletedAtVendor, PerformedBy = "System", TimeStamp = now.AddDays(11)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Voided, PerformedBy = "Space Ghost", TimeStamp = now.AddDays(12)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientValidationError, PerformedBy = "System", TimeStamp = now.AddDays(13), EnvelopeRecipientId = 4, MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." },
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Error, PerformedBy = "System", TimeStamp = now.AddDays(14), MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." },
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientError, PerformedBy = "System", TimeStamp = now.AddDays(15), EnvelopeRecipientId = 10, MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." }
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
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, null);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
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

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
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

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;
                var dto = new LinkedEquityHolderEnvelopeDTO()
                {
                    EntityId = 1,
                    DisplayName = null,
                    EquityHolderCode = null,
                    FirstName = null,
                    LastName = null,
                    MiddleName = null,
                    Status = null,
                    StatusDate = null,
                    Department = null,
                    EquityHolderStatus = null,
                    ExperienceGroup = null,
                    HireDate = null,
                    JobTitle = null,
                    RelationshipToCompany = null,
                    Subsidiary = null,
                    TerminationDate = null
                };

                Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { dto });

                // Assert
                var soData = new LinkedEquityHolderRecipientEnvelopeQuery()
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
                        LinkType = RecipientLinkType.StockOption,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                };
                var soExpected = new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                {
                    AuthType = soData.PackageRecipient.AuthType,
                    EquityHolderId = soData.EquityHolder.Id,
                    CellPhone = soData.EquityHolder.HomeCellPhone,
                    Email = soData.EquityHolder.Email,
                    EnvelopeStatus = soData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = soData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = soData.EquityHolder.LastName,
                    PackageRecipientId = soData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = soData.PackageRecipient.RecipientIndex,
                    RecipientRole = soData.PackageRecipient.RecipientRole,
                    RecipientType = soData.PackageRecipient.RecipientType,
                    SignOrder = soData.PackageRecipient.SignOrder,
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseEquityHolderEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseEquityHolderEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedEquityHolderEnvelopeDTO> dtos,
                List<LinkedEquityHolderRecipientEnvelopeQuery> data,
                List<LinkedEquityHolderRecipientEnvelopeQuery> expected)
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

                var filters = new List<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(f => filters.Add(f)),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()));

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
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, dtos);

                // Assert
                expected.Zip(filters, (e, f) => (e, f))
                    .ToList()
                    .ForEach(e => e.f(data.AsQueryable()).First()
                        .Should()
                        .BeEquivalentTo(e.e));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()));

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
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            EquityHolderId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = envelopeStatus,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfInvalid()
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolderEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            EquityHolderId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = EnvelopeStatus.Pending,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int equityHolderId = 5;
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
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                        {
                            IsValid = true,
                            EnvelopeStatus = null,
                            EquityHolderId = equityHolderId,
                            RecipientType = RecipientType.EquityHolder
                        }
                    }));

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
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.EquityHolder, equityHolderId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(wordDoc);
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.EquityHolder, equityHolderId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(htmlDoc);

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
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() {
                    new LinkedEquityHolderEnvelopeDTO(){EntityId = equityHolderId } });

                // Assert

                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.EquityHolder, equityHolderId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.EquityHolder, equityHolderId, companyId,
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
                var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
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
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(userId).Returns(user);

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
                    userManagementRepository: userManagementRepository,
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(user.Id).Returns(user);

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

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    userManagementRepository: userManagementRepository,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { null });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId));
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
                                    ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                        });
                    }
                });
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
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, null);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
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

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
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

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;
                var dto = new LinkedGrantEnvelopeDTO()
                {
                    GrantDate = null,
                    EntityId = 1,
                    GrantNumber = null,
                    GrantType = AwardType.ISO.ToString(),
                    DisplayName = null,
                    EquityHolderCode = null,
                    FirstName = null,
                    GrantPackageCode = null,
                    LastName = null,
                    MiddleName = null,
                    PlanName = null,
                    Status = null,
                    StatusDate = null
                };

                Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
                companyRepository.GetCompanyExtendedById(companyId).Returns(new CompanyExtendedShallow()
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
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    companyRepository: companyRepository);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>() { dto });

                // Assert
                var soData = new LinkedAwardRecipientEnvelopeQuery()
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
                        LinkType = RecipientLinkType.StockOption,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantActionSetup = GrantActionSetup.AcceptanceRequested
                    }
                };
                var rsData = new LinkedAwardRecipientEnvelopeQuery()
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
                        LinkType = RecipientLinkType.RsAward,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantActionSetup = GrantActionSetup.AcceptanceRequested
                    }
                };

                var soExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = soData.PackageRecipient.AuthType,
                    AwardId = soData.GrantQuery.Id,
                    AwardType = soData.GrantQuery.GrantType,
                    CellPhone = soData.EquityHolder.HomeCellPhone,
                    Email = soData.EquityHolder.Email,
                    EnvelopeStatus = soData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = soData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = soData.EquityHolder.LastName,
                    LinkType = soData.PackageRecipientLink.LinkType,
                    PackageRecipientId = soData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = soData.PackageRecipient.RecipientIndex,
                    RecipientRole = soData.PackageRecipient.RecipientRole,
                    RecipientType = soData.PackageRecipient.RecipientType,
                    SignOrder = soData.PackageRecipient.SignOrder
                };
                var rsExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = rsData.PackageRecipient.AuthType,
                    AwardId = rsData.GrantQuery.Id,
                    AwardType = rsData.GrantQuery.GrantType,
                    CellPhone = rsData.EquityHolder.HomeCellPhone,
                    Email = rsData.EquityHolder.Email,
                    EnvelopeStatus = rsData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = rsData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = rsData.EquityHolder.LastName,
                    LinkType = rsData.PackageRecipientLink.LinkType,
                    PackageRecipientId = rsData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = rsData.PackageRecipient.RecipientIndex,
                    RecipientRole = rsData.PackageRecipient.RecipientRole,
                    RecipientType = rsData.PackageRecipient.RecipientType,
                    SignOrder = rsData.PackageRecipient.SignOrder
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseAwardEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseAwardEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedGrantEnvelopeDTO> dtos,
                List<LinkedAwardRecipientEnvelopeQuery> data,
                List<LinkedAwardRecipientEnvelopeQuery> expected)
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

                var filters = new List<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(f => filters.Add(f)),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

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
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, dtos);

                // Assert
                expected.Zip(filters, (e, f) => (e, f))
                    .ToList()
                    .ForEach(e => e.f(data.AsQueryable()).First()
                        .Should()
                        .BeEquivalentTo(e.e));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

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
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = envelopeStatus,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = new Random().Next(0, 100)% 2 == 0 ? RecipientLinkType.StockOption : RecipientLinkType.RsAward,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(RecipientLinkType.StockOption)]
            [InlineData(RecipientLinkType.RsAward)]
            internal async Task ShouldNot_ReleaseIfInvalid(RecipientLinkType recipientLinkType)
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwardEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = EnvelopeStatus.Pending,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = recipientLinkType,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            internal async Task Should_MergeDocuments()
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
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            IsValid = true,
                            EnvelopeStatus = null,
                            LinkType = RecipientLinkType.StockOption,
                            AwardId = awardId
                        }
                    }));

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
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(wordDoc);
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(htmlDoc);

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
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantEnvelopeDTO>() { new LinkedGrantEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString(), EntityId = awardId } });

                // Assert

                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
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
                var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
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
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(userId).Returns(user);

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
                    userManagementRepository: userManagementRepository,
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(user.Id).Returns(user);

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

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    userManagementRepository: userManagementRepository,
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
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId));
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
                                    ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                        });
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedPlanEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                 .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipientsForExerciseAgreement(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans, PackageType = PackageType.ExerciseAgreement });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                 .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(),
                    page,
                    pageSize,
                    packageId)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipientsForExerciseAgreement(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans, PackageType = PackageType.ExerciseAgreement });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(),
                    page,
                    pageSize,
                    packageId)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipientsForExerciseAgreement(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans, PackageType = PackageType.ExerciseAgreement });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(),
                    page,
                    pageSize,
                    packageId)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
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

                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                DateTime now = DateTime.Now;
                var soData = new LinkedPlanRecipientEnvelopeQuery()
                {
                    PackageEnvelope = envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                    {
                        EnvelopeStatus = envelopeStatus.Value,
                        EnvelopeStatusLastModDateTime = envelopeStatusDateTime.Value,
                        Id = 567,
                        SequenceNumber = 0987
                    } : null,
                    PackageEnvelopeRecipient = envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 1,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                        Email = "email",
                        EntityId = 1234567,
                        FirstName = "fn",
                        LastName = "ln",
                        RecipientLinkType = RecipientLinkType.StockOption,
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 654,
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        GrantPackageCodeId = 982043894,
                        PlanId = 829438473
                    },
                    PlanQuery = new PlanQuery()
                    {
                        EffectiveDate = now.AddYears(-10),
                        Id = 46,
                        PlanName = "the plan name",
                        SecurityName = "the security name",
                        SequenceNumber = 908,
                    }
                };
                var rsData = new LinkedPlanRecipientEnvelopeQuery()
                {
                    PackageEnvelope = envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                    {
                        EnvelopeStatus = envelopeStatus.Value,
                        EnvelopeStatusLastModDateTime = envelopeStatusDateTime.Value,
                        SequenceNumber = 345,
                        Id = 456
                    } : null,
                    PackageEnvelopeRecipient = envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 1,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                        Email = "email",
                        EntityId = 1234567,
                        FirstName = "fn",
                        LastName = "ln",
                        RecipientLinkType = RecipientLinkType.RsAward,
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        GrantPackageCodeId = 6678,
                        PlanId = 789
                    },
                    PlanQuery = new PlanQuery()
                    {
                        EffectiveDate = now.AddYears(-10),
                        Id = 46,
                        PlanName = "the plan name",
                        SecurityName = "the security name",
                        SequenceNumber = 908
                    }
                };

                Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>() { new DocumentManagementService.ReleasePackageRecipientQuery() { RecipientType = RecipientType.CompanyContact, IsValid = !invalidStaticRecipients } });

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((aq, rl) => shareBalance);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                var soExpected = new DocumentManagementService.LinkedPlanDtoQuery()
                {
                    EquityHolderCode = soData.EquityHolder.EquityHolderCode,
                    FirstName = soData.EquityHolder.FirstName,
                    LastName = soData.EquityHolder.LastName,
                    MiddleName = soData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = soData.GrantQuery.GrantDate,
                    GrantId = soData.GrantQuery.Id,
                    GrantNumber = soData.GrantQuery.GrantNumber,
                    GrantType = soData.GrantQuery.GrantType,
                    PlanName = soData.GrantQuery.PlanName,
                    GrantStatus = expectedGrantStatus,
                    PlanId = soData.PlanQuery.Id,
                    PlanSequenceNumber = soData.PlanQuery.SequenceNumber,
                    EnvelopeSequenceNumber = soData.PackageEnvelope?.SequenceNumber,
                    GrantPackageCode = soData.GrantQuery.GrantPackageCode,
                    EnvelopeId = soData.PackageEnvelope?.Id,
                    LinkType = soData.PackageRecipientLink.LinkType
                };
                var rsExpected = new DocumentManagementService.LinkedPlanDtoQuery()
                {
                    EquityHolderCode = rsData.EquityHolder.EquityHolderCode,
                    FirstName = rsData.EquityHolder.FirstName,
                    LastName = rsData.EquityHolder.LastName,
                    MiddleName = rsData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = rsData.GrantQuery.GrantDate,
                    GrantId = rsData.GrantQuery.Id,
                    GrantNumber = rsData.GrantQuery.GrantNumber,
                    GrantType = rsData.GrantQuery.GrantType,
                    PlanName = rsData.GrantQuery.PlanName,
                    GrantStatus = expectedGrantStatus,
                    PlanId = rsData.PlanQuery.Id,
                    PlanSequenceNumber = rsData.PlanQuery.SequenceNumber,
                    EnvelopeSequenceNumber = rsData.PackageEnvelope?.SequenceNumber,
                    GrantPackageCode = rsData.GrantQuery.GrantPackageCode,
                    EnvelopeId = rsData.PackageEnvelope?.Id,
                    LinkType = rsData.PackageRecipientLink.LinkType
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_FilterLinkedData(FilterData<LinkedPlanRecipientEnvelopeQuery> filterData)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, awardEnumTranslator: awardEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filterData.Filter, sortDto);

                // Assert
                filterFunc(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.FilterLinkedDataForExerciseAgreement), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_FilterLinkedDataForExerciseAgreement(FilterData<ExerciseAcceptanceLinkedExerciseRecipientQuery> filterData)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans, PackageType = PackageType.ExerciseAgreement });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(f => filterFunc = f),
                    page,
                    pageSize,
                    packageId)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, awardEnumTranslator: awardEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filterData.Filter, sortDto);

                // Assert
                filterFunc(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<LinkedPlanRecipientEnvelopeQuery> data,
                List<LinkedPlanRecipientEnvelopeQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((LinkedPlanRecipientEnvelopeQuery o, LinkedPlanRecipientEnvelopeQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedPlanDtoQuery> data,
                List<LinkedPlanEnvelopeDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedPlans });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                IAwardEnumTranslator wardEnumTranslator = new AwardEnumTranslator();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);
                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository,
                    awardEnumTranslator: wardEnumTranslator,
                    persistenceHelper: persistenceHelper);
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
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
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, null);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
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

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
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

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;
                var dto = new LinkedPlanEnvelopeDTO()
                {
                    GrantDate = null,
                    EntityId = 1,
                    GrantNumber = null,
                    GrantType = AwardType.ISO.ToString(),
                    DisplayName = null,
                    EquityHolderCode = null,
                    FirstName = null,
                    LastName = null,
                    MiddleName = null,
                    PlanName = null,
                    Status = null,
                    StatusDate = null
                };

                Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
                companyRepository.GetCompanyExtendedById(companyId).Returns(new CompanyExtendedShallow()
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
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    companyRepository: companyRepository);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>() { dto });

                // Assert
                var soData = new LinkedPlanRecipientEnvelopeQuery()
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
                        LinkType = RecipientLinkType.StockOption,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantActionSetup = GrantActionSetup.AcceptanceRequested
                    }
                };
                var rsData = new LinkedPlanRecipientEnvelopeQuery()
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
                        LinkType = RecipientLinkType.RsAward,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantActionSetup = GrantActionSetup.AcceptanceRequested
                    }
                };

                var soExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = soData.PackageRecipient.AuthType,
                    AwardId = soData.GrantQuery.Id,
                    AwardType = soData.GrantQuery.GrantType,
                    CellPhone = soData.EquityHolder.HomeCellPhone,
                    Email = soData.EquityHolder.Email,
                    EnvelopeStatus = soData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = soData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = soData.EquityHolder.LastName,
                    LinkType = soData.PackageRecipientLink.LinkType,
                    PackageRecipientId = soData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = soData.PackageRecipient.RecipientIndex,
                    RecipientRole = soData.PackageRecipient.RecipientRole,
                    RecipientType = soData.PackageRecipient.RecipientType,
                    SignOrder = soData.PackageRecipient.SignOrder
                };
                var rsExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = rsData.PackageRecipient.AuthType,
                    AwardId = rsData.GrantQuery.Id,
                    AwardType = rsData.GrantQuery.GrantType,
                    CellPhone = rsData.EquityHolder.HomeCellPhone,
                    Email = rsData.EquityHolder.Email,
                    EnvelopeStatus = rsData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = rsData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = rsData.EquityHolder.LastName,
                    LinkType = rsData.PackageRecipientLink.LinkType,
                    PackageRecipientId = rsData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = rsData.PackageRecipient.RecipientIndex,
                    RecipientRole = rsData.PackageRecipient.RecipientRole,
                    RecipientType = rsData.PackageRecipient.RecipientType,
                    SignOrder = rsData.PackageRecipient.SignOrder
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleasePlanEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleasePlanEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedPlanEnvelopeDTO> dtos,
                List<LinkedPlanRecipientEnvelopeQuery> data,
                List<LinkedPlanRecipientEnvelopeQuery> expected)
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

                var filters = new List<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(f => filters.Add(f)),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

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
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, dtos);

                // Assert
                expected.Zip(filters, (e, f) => (e, f))
                    .ToList()
                    .ForEach(e => e.f(data.AsQueryable()).First().Should()
                        .BeEquivalentTo(e.e));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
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
                saveResult.Successful.Returns(true);

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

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
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = envelopeStatus,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = new Random().Next(0, 100)% 2 == 0 ? RecipientLinkType.StockOption : RecipientLinkType.RsAward,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(RecipientLinkType.StockOption)]
            [InlineData(RecipientLinkType.RsAward)]
            internal async Task ShouldNot_ReleaseIfInvalid(RecipientLinkType recipientLinkType)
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = EnvelopeStatus.Pending,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = recipientLinkType,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            internal async Task Should_MergeDocuments()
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
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            IsValid = true,
                            EnvelopeStatus = null,
                            LinkType = RecipientLinkType.StockOption,
                            AwardId = awardId
                        }
                    }));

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
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(wordDoc);
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(htmlDoc);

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
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString(), EntityId = awardId } });

                // Assert

                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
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
                var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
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
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(userId).Returns(user);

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
                    userManagementRepository: userManagementRepository,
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(user.Id).Returns(user);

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

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    userManagementRepository: userManagementRepository,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    awardEnumTranslator: awardEnumTranslator,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanEnvelopeDTO>() { new LinkedPlanEnvelopeDTO() { GrantType = releaseLinkedPlanRecipientQuery.AwardType } });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId));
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
                                    ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                        });
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedGrantPackageCodeEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipientsForExerciseAgreement(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes, PackageType = PackageType.ExerciseAgreement });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(),
                    page,
                    pageSize,
                    packageId)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipientsForExerciseAgreement(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes, PackageType = PackageType.ExerciseAgreement });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(),
                    page,
                    pageSize,
                    packageId)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }


            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipientsForExerciseAgreement(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes, PackageType = PackageType.ExerciseAgreement });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                         Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                         Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(),
                         page,
                         pageSize,
                         packageId)
                         .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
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

                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                DateTime now = DateTime.Now;

                Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>() { new DocumentManagementService.ReleasePackageRecipientQuery() { IsValid = !invalidStaticRecipients, RecipientType = RecipientType.CompanyContact } });

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((arq, rl) => shareBalance);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                var soData = new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                {
                    PackageEnvelope = envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                    {
                        EnvelopeStatus = envelopeStatus.Value,
                        EnvelopeStatusLastModDateTime = envelopeStatusDateTime.Value,
                        SequenceNumber = 1234,
                        Id = 12678
                    } : null,
                    PackageEnvelopeRecipient = envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 1,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                        Email = "email",
                        EntityId = 1234567,
                        FirstName = "fn",
                        LastName = "ln",
                        RecipientLinkType = RecipientLinkType.StockOption,
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 654,
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        GrantPackageCodeId = 0989,
                        PlanId = 12354,
                    }
                };
                var rsData = new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                {
                    PackageEnvelope = envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                    {
                        EnvelopeStatus = envelopeStatus.Value,
                        EnvelopeStatusLastModDateTime = envelopeStatusDateTime.Value,
                        SequenceNumber = 1234,
                        Id = 098890
                    } : null,
                    PackageEnvelopeRecipient = envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        RecipientIndex = 1,
                        RecipientRole = recipientRole,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                        Email = "email",
                        EntityId = 1234567,
                        FirstName = "fn",
                        LastName = "ln",
                        RecipientLinkType = RecipientLinkType.RsAward,
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 654,
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        GrantPackageCodeId = 0989,
                        PlanId = 12354,
                    }
                };

                var soExpected = new DocumentManagementService.LinkedGrantPackageCodeDtoQuery()
                {
                    EquityHolderCode = soData.EquityHolder.EquityHolderCode,
                    FirstName = soData.EquityHolder.FirstName,
                    LastName = soData.EquityHolder.LastName,
                    MiddleName = soData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = soData.GrantQuery.GrantDate,
                    GrantId = soData.GrantQuery.Id,
                    GrantNumber = soData.GrantQuery.GrantNumber,
                    GrantType = soData.GrantQuery.GrantType,
                    GrantPackageCode = soData.GrantQuery.GrantPackageCode,
                    PlanName = soData.GrantQuery.PlanName,
                    GrantStatus = expectedGrantStatus,
                    EnvelopeSequenceNumber = soData.PackageEnvelope?.SequenceNumber,
                    EnvelopeId = soData.PackageEnvelope?.Id,
                    LinkType = soData.PackageRecipientLink.LinkType,
                };
                var rsExpected = new DocumentManagementService.LinkedGrantPackageCodeDtoQuery()
                {
                    EquityHolderCode = rsData.EquityHolder.EquityHolderCode,
                    FirstName = rsData.EquityHolder.FirstName,
                    LastName = rsData.EquityHolder.LastName,
                    MiddleName = rsData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = rsData.GrantQuery.GrantDate,
                    GrantId = rsData.GrantQuery.Id,
                    GrantNumber = rsData.GrantQuery.GrantNumber,
                    GrantType = rsData.GrantQuery.GrantType,
                    GrantPackageCode = rsData.GrantQuery.GrantPackageCode,
                    PlanName = rsData.GrantQuery.PlanName,
                    GrantStatus = expectedGrantStatus,
                    EnvelopeSequenceNumber = rsData.PackageEnvelope?.SequenceNumber,
                    EnvelopeId = rsData.PackageEnvelope?.Id,
                    LinkType = rsData.PackageRecipientLink.LinkType,
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_FilterLinkedData(FilterData<LinkedGrantPackageCodeRecipientEnvelopeQuery> filterData)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, awardEnumTranslator: awardEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filterData.Filter, sortDto);

                // Assert
                filterFunc(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.FilterLinkedDataForExerciseAgreement), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_FilterLinkedDataForExerciseAgreement(FilterData<ExerciseAcceptanceLinkedExerciseRecipientQuery> filterData)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes, PackageType = PackageType.ExerciseAgreement });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(f => filterFunc = f),
                    page,
                    pageSize,
                    packageId)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, awardEnumTranslator: awardEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filterData.Filter, sortDto);

                // Assert
                filterFunc(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<LinkedGrantPackageCodeRecipientEnvelopeQuery> data,
                List<LinkedGrantPackageCodeRecipientEnvelopeQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));

                documentManagementRepository.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((LinkedGrantPackageCodeRecipientEnvelopeQuery o, LinkedGrantPackageCodeRecipientEnvelopeQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery> data,
                List<LinkedGrantPackageCodeEnvelopeDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedGrantPackageCodes });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                IAwardEnumTranslator wardEnumTranslator = new AwardEnumTranslator();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository,
                    awardEnumTranslator: wardEnumTranslator,
                    persistenceHelper: persistenceHelper);
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedGrantPackageCodeEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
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
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, null);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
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

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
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

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;
                var dto = new LinkedGrantPackageCodeEnvelopeDTO()
                {
                    GrantDate = null,
                    EntityId = 1,
                    GrantNumber = null,
                    GrantType = AwardType.ISO.ToString(),
                    DisplayName = null,
                    EquityHolderCode = null,
                    FirstName = null,
                    GrantPackageCode = null,
                    LastName = null,
                    MiddleName = null,
                    PlanName = null,
                    Status = null,
                    StatusDate = null
                };

                Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
                companyRepository.GetCompanyExtendedById(companyId).Returns(new CompanyExtendedShallow()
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
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    companyRepository: companyRepository);
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>() { dto });

                // Assert
                var soData = new LinkedGrantPackageCodeRecipientEnvelopeQuery()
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
                        LinkType = RecipientLinkType.StockOption,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.StockOption,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantActionSetup = GrantActionSetup.AcceptanceRequested
                    }
                };
                var rsData = new LinkedGrantPackageCodeRecipientEnvelopeQuery()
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
                        LinkType = RecipientLinkType.RsAward,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.RsAward,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EquityHolder = new EquityHolderQuery()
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
                    },
                    GrantQuery = new GrantQuery()
                    {
                        GrantDate = now.AddMonths(-5),
                        GrantNumber = "award number",
                        GrantType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantActionSetup = GrantActionSetup.AcceptanceRequested
                    }
                };

                var soExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = soData.PackageRecipient.AuthType,
                    AwardId = soData.GrantQuery.Id,
                    AwardType = soData.GrantQuery.GrantType,
                    CellPhone = soData.EquityHolder.HomeCellPhone,
                    Email = soData.EquityHolder.Email,
                    EnvelopeStatus = soData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = soData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = soData.EquityHolder.LastName,
                    LinkType = soData.PackageRecipientLink.LinkType,
                    PackageRecipientId = soData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = soData.PackageRecipient.RecipientIndex,
                    RecipientRole = soData.PackageRecipient.RecipientRole,
                    RecipientType = soData.PackageRecipient.RecipientType,
                    SignOrder = soData.PackageRecipient.SignOrder
                };
                var rsExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = rsData.PackageRecipient.AuthType,
                    AwardId = rsData.GrantQuery.Id,
                    AwardType = rsData.GrantQuery.GrantType,
                    CellPhone = rsData.EquityHolder.HomeCellPhone,
                    Email = rsData.EquityHolder.Email,
                    EnvelopeStatus = rsData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = rsData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = rsData.EquityHolder.LastName,
                    LinkType = rsData.PackageRecipientLink.LinkType,
                    PackageRecipientId = rsData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = rsData.PackageRecipient.RecipientIndex,
                    RecipientRole = rsData.PackageRecipient.RecipientRole,
                    RecipientType = rsData.PackageRecipient.RecipientType,
                    SignOrder = rsData.PackageRecipient.SignOrder
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseGrantPackageCodeEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseGrantPackageCodeEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedGrantPackageCodeEnvelopeDTO> dtos,
                List<LinkedGrantPackageCodeRecipientEnvelopeQuery> data,
                List<LinkedGrantPackageCodeRecipientEnvelopeQuery> expected)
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

                var filters = new List<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(f => filters.Add(f)),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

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
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, dtos);

                // Assert
                expected.Zip(filters, (e, f) => (e, f))
                    .ToList()
                    .ForEach(e => e.f(data.AsQueryable()).First()
                        .Should()
                        .BeEquivalentTo(e.e));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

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
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = envelopeStatus,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = new Random().Next(0, 100)% 2 == 0 ? RecipientLinkType.StockOption : RecipientLinkType.RsAward,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(RecipientLinkType.StockOption)]
            [InlineData(RecipientLinkType.RsAward)]
            internal async Task ShouldNot_ReleaseIfInvalid(RecipientLinkType recipientLinkType)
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = EnvelopeStatus.Pending,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = recipientLinkType,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            internal async Task Should_MergeDocuments()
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
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            IsValid = true,
                            EnvelopeStatus = null,
                            LinkType = RecipientLinkType.StockOption,
                            AwardId = awardId
                        }
                    }));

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
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(wordDoc);
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(htmlDoc);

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
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService);
                ISaveResult result = await uut.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO()
                {GrantType = AwardType.ISO.ToString(), EntityId = awardId } });

                // Assert

                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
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
                var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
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
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(userId).Returns(user);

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
                    userManagementRepository: userManagementRepository,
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(user.Id).Returns(user);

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

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, docMgmtEnvelopeService: docMgmtEnvelopeService,
                    userManagementRepository: userManagementRepository,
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
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId));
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
                                    ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                        });
                    }
                });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedDistributionGroupEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedDistributionGroups });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedDistributionGroups });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedDistributionGroups });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).IsValid.Should().Be(expected);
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
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                DateTime now = DateTime.Now;

                Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
                        CompanyId = companyId,
                        Id = packageId,
                        LinkType = RecipientDynamicType.LinkedDistributionGroups
                    });

                List<DocumentManagementService.ReleasePackageRecipientQuery> recipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery(){RecipientType = RecipientType.EquityHolder, IsValid = !invalidStaticRecipients}
                };
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(recipients);

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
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
                var ciData = new LinkedDistributionGroupEnvelopeRecipientQuery()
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
                        RecipientLinkType = RecipientLinkType.CompanyContact,
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.CompanyContact,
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
                        LinkType = RecipientLinkType.CompanyContact,
                        PackageRecipientLinkId = 4
                    },
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = defaultAuth.HasValue ? defaultAuth.Value : default,
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        {
                            EmailAddress = "ci email",
                            CellPhone = "ci phone",
                            CompanyName = "ci company name",
                            FirstName = "ci fname",
                            LastName = "ci lname",
                            Title = "ci title",
                        },
                        EquityHolderQuery = null,
                        Id = 3456
                    },
                    EquityHolder = null,
                };
                var eqhCompanyContactdata = new LinkedDistributionGroupEnvelopeRecipientQuery()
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
                        RecipientLinkType = RecipientLinkType.CompanyContact,
                        Status = RecipientStatus.Viewed
                    } : null,
                    PackageEnvelopeRecipientLink = envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.EquityHolder,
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
                        LinkType = RecipientLinkType.CompanyContact,
                        PackageRecipientLinkId = 4
                    },
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = defaultAuth.HasValue ? defaultAuth.Value : default,
                        CompanyContactInfoQuery = null,
                        EquityHolderQuery = eqhData,
                        Id = 3456
                    },
                    EquityHolder = eqhData,
                };

                var ciExpected = new DocumentManagementService.LinkedDistributionGroupDtoQuery()
                {
                    EquityHolderCode = null,
                    FirstName = ciData.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                    LastName = ciData.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                    MiddleName = null,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTIme,
                    EnvelopeSequenceNumber = ciData.PackageEnvelope?.SequenceNumber,
                    EnvelopeId = ciData.PackageEnvelope?.Id,
                    LinkType = ciData.PackageRecipientLink.LinkType,
                    CompanyContactId = ciData.CompanyContactQuery.Id,
                    CompanyName = ciData.CompanyContactQuery.CompanyContactInfoQuery.CompanyName,
                    Title = ciData.CompanyContactQuery.CompanyContactInfoQuery.Title
                };

                var eqhExpected = new DocumentManagementService.LinkedDistributionGroupDtoQuery()
                {
                    EquityHolderCode = eqhCompanyContactdata.CompanyContactQuery.EquityHolderQuery.EquityHolderCode,
                    FirstName = eqhCompanyContactdata.CompanyContactQuery.EquityHolderQuery.FirstName,
                    LastName = eqhCompanyContactdata.CompanyContactQuery.EquityHolderQuery.LastName,
                    MiddleName = eqhCompanyContactdata.CompanyContactQuery.EquityHolderQuery.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTIme,
                    EnvelopeSequenceNumber = eqhCompanyContactdata.PackageEnvelope?.SequenceNumber,
                    EnvelopeId = eqhCompanyContactdata.PackageEnvelope?.Id,
                    LinkType = eqhCompanyContactdata.PackageRecipientLink.LinkType,
                    CompanyContactId = eqhCompanyContactdata.CompanyContactQuery.Id,
                    CompanyName = eqhCompanyContactdata.CompanyContactQuery.EquityHolderQuery.CompanyName,
                    Title = eqhCompanyContactdata.CompanyContactQuery.EquityHolderQuery.JobTitle
                };

                selector.Compile()(ciData).Should().BeEquivalentTo(ciExpected);
                selector.Compile()(eqhCompanyContactdata).Should().BeEquivalentTo(eqhExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes.FilterLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes))]
            internal void Should_FilterLinkedEntities(FilterData<LinkedDistributionGroupEnvelopeRecipientQuery> linkedEquityHolderFilter)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedDistributionGroups });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>()));

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IEquityHolderEnumTranslator equityHolderEnumTranslator = new EquityHolderEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, equityHolderEnumTranslator: equityHolderEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, linkedEquityHolderFilter.Filter, sortDto);

                // Assert
                filterFunc(linkedEquityHolderFilter.Data.AsQueryable()).Should().BeEquivalentTo(linkedEquityHolderFilter.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes.SortLinkedData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes))]
            internal void Should_SortLinkedEntities(
                SortDTO sortDTO,
                List<LinkedDistributionGroupEnvelopeRecipientQuery> data,
                List<LinkedDistributionGroupEnvelopeRecipientQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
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
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((LinkedDistributionGroupEnvelopeRecipientQuery o, LinkedDistributionGroupEnvelopeRecipientQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedDistributionGroupDtoQuery> data,
                List<LinkedDistributionGroupEnvelopeDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, LinkType = RecipientDynamicType.LinkedDistributionGroups });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>())
                    .Returns(s => true);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedDistributionGroupEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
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
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, null);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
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

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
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

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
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

                Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { dto });

                // Assert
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

                var ciData = new LinkedDistributionGroupEnvelopeRecipientQuery()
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
                        LinkType = RecipientLinkType.CompanyContact,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.DistributionGroup,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = new CompanyContactQuery()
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
                    },
                    EquityHolder = null
                };
                var eqhCompanyContactData = new LinkedDistributionGroupEnvelopeRecipientQuery()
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
                        LinkType = RecipientLinkType.CompanyContact,
                    } : null,
                    PackageRecipient = new PackageRecipientQuery()
                    {
                        AuthType = linkedAuth,
                        PackageRecipientId = 1,
                        RecipientRole = recipientRole,
                        RecipientIndex = 1,
                        RecipientType = RecipientType.Dynamic,
                        SignOrder = 1,
                    },
                    PackageRecipientLink = new PackageRecipientLinkQuery()
                    {
                        LinkType = RecipientLinkType.DistributionGroup,
                        PackageRecipientLinkId = 654
                    },
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        RecipientAuth = defaultAuth.HasValue ? defaultAuth.Value : RecipientAuth.None,
                        CompanyContactInfoQuery = null,
                        EquityHolderQuery = eqhData,
                        Id = 980
                    },
                    EquityHolder = eqhData
                };
                var ciExpected = new DocumentManagementService.ReleaseCompanyContactRecipientQuery()
                {
                    CompanyContactId = ciData.CompanyContactQuery.Id,
                    AuthType = ciData.PackageRecipient.AuthType,
                    CellPhone = ciData.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                    Email = ciData.CompanyContactQuery.CompanyContactInfoQuery.EmailAddress,
                    EnvelopeStatus = ciData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = ciData.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                    IsValid = expectedValid,
                    LastName = ciData.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                    PackageRecipientId = ciData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = ciData.PackageRecipient.RecipientIndex,
                    RecipientRole = ciData.PackageRecipient.RecipientRole,
                    RecipientType = ciData.PackageRecipient.RecipientType,
                    SignOrder = ciData.PackageRecipient.SignOrder,
                };
                var eqhCompanyContactExpected = new DocumentManagementService.ReleaseCompanyContactRecipientQuery()
                {
                    CompanyContactId = eqhCompanyContactData.CompanyContactQuery.Id,
                    AuthType = eqhCompanyContactData.PackageRecipient.AuthType,
                    CellPhone = eqhCompanyContactData.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                    Email = eqhCompanyContactData.CompanyContactQuery.EquityHolderQuery.Email,
                    EnvelopeStatus = eqhCompanyContactData.PackageEnvelope?.EnvelopeStatus,
                    FirstName = eqhCompanyContactData.CompanyContactQuery.EquityHolderQuery.FirstName,
                    IsValid = expectedValid,
                    LastName = eqhCompanyContactData.CompanyContactQuery.EquityHolderQuery.LastName,
                    PackageRecipientId = eqhCompanyContactData.PackageRecipient.PackageRecipientId,
                    RecipientIndex = eqhCompanyContactData.PackageRecipient.RecipientIndex,
                    RecipientRole = eqhCompanyContactData.PackageRecipient.RecipientRole,
                    RecipientType = eqhCompanyContactData.PackageRecipient.RecipientType,
                    SignOrder = eqhCompanyContactData.PackageRecipient.SignOrder,
                };
                selector.Compile()(ciData).Should().BeEquivalentTo(ciExpected);
                selector.Compile()(eqhCompanyContactData).Should().BeEquivalentTo(eqhCompanyContactExpected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ReleaseDistributionGroupEnvelopes.FilterReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTestData.ReleaseDistributionGroupEnvelopes))]
            internal async Task Should_FilterLinkedData(List<LinkedDistributionGroupEnvelopeDTO> dtos,
                List<LinkedDistributionGroupEnvelopeRecipientQuery> data,
                List<LinkedDistributionGroupEnvelopeRecipientQuery> expected)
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

                var filters = new List<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(f => filters.Add(f)),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>()));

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
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, dtos);

                // Assert
                expected.Zip(filters, (e, f) => (e, f))
                    .ToList()
                    .ForEach(e => e.f(data.AsQueryable()).First()
                        .Should()
                        .BeEquivalentTo(e.e));
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfNoMatch()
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>()));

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
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseCompanyContactRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            CompanyContactId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = envelopeStatus,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            internal async Task ShouldNot_ReleaseIfInvalid()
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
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
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.ReleaseCompanyContactRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseCompanyContactRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            CompanyContactId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = EnvelopeStatus.Pending,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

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
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedDistributionGroupEnvelopeDTO>() { new LinkedDistributionGroupEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            internal async Task Should_MergeDocuments()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int companyContactId = 5;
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
                    .Returns((0, new List<DocumentManagementService.ReleaseCompanyContactRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseCompanyContactRecipientQuery()
                        {
                            IsValid = true,
                            EnvelopeStatus = null,
                            CompanyContactId = companyContactId,
                            RecipientType = RecipientType.EquityHolder
                        }
                    }));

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
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.CompanyContact, companyContactId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(wordDoc);
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.CompanyContact, companyContactId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(htmlDoc);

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
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService);
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() {
                    new LinkedDistributionGroupEnvelopeDTO(){EntityId = companyContactId } });

                // Assert

                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.CompanyContact, companyContactId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.CompanyContact, companyContactId, companyId,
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
                var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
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
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(userId).Returns(user);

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
                    userManagementRepository: userManagementRepository,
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

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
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

                userManagementRepository.GetUser(user.Id).Returns(user);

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

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    userManagementRepository: userManagementRepository,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    envelopeEventValidator: envelopeEventValidator,
                    notificationRepository: notificationRepository);
                ISaveResult result = await uut.ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, new List<LinkedDistributionGroupEnvelopeDTO>() { null });

                // Assert
                Received.InOrder(() =>
                {
                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[1].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[1].Id, companyId, RecipientStatus.Released);

                    documentManagementRepository.Received(1)
                        .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == envelopeRecipients[2].Id &&
                            ee.EventType == EnvelopeEventType.Released &&
                            ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                    documentManagementRepository.Received(1).UpdateEnvelopeRecipientStatus(envelopeRecipients[2].Id, companyId, RecipientStatus.Released);
                    if (notificationsSuccessful)
                    {
                        releaseRecipients.ForEach(r => documentManagementRepository.Received(1)
                            .AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.EnvelopeRecipientId == r.Id &&
                                ee.EventType == EnvelopeEventType.NotificationQueueIdCreated &&
                                ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId));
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
                                    ee.PerformedBy == $"{user.FirstName} {user.LastName}"), userId, roleId);
                        });
                    }
                });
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
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = 5 },
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = 6 },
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
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = 5 },
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = 6 },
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
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = 5, EnvelopeStatus = EnvelopeStatus.Pending },
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = 5, EnvelopeStatus = EnvelopeStatus.Released },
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
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = 5, EnvelopeStatus = EnvelopeStatus.Pending },
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = 5, EnvelopeStatus = EnvelopeStatus.Released },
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
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                companyRepository.GetExerciseAgreementType(companyId).Returns(exerciseAgreementType);
                documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery() { PackageId = packageId, EnvelopeStatus = null, ExerciseId = exerciseId },
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = packageId, EnvelopeStatus = EnvelopeStatus.Voided },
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

                userManagementRepository.GetUser(userId)
                    .Returns(new User() { FirstName = "fname", LastName = "lname" });

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.PerformedBy == "fname, lname"), userId, roleId)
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
                    userManagementRepository: userManagementRepository,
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
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();

                companyRepository.GetExerciseAgreementType(companyId).Returns(exerciseAgreementType);
                documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopes(companyId,
                    Arg.Any<Expression<Func<ExerciseAcceptanceLinkedExerciseRecipientQuery, DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>, IQueryable<ExerciseAcceptanceLinkedExerciseRecipientQuery>>>(), 1, int.MaxValue)
                .Returns((2, new List<DocumentManagementService.ReleaseLinkedExerciseRecipientQuery>()
                {
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery() { PackageId = packageId, EnvelopeStatus = null, ExerciseId = exerciseId },
                    new DocumentManagementService.ReleaseLinkedExerciseRecipientQuery(){PackageId = packageId, EnvelopeStatus = EnvelopeStatus.Voided },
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

                userManagementRepository.GetUser(userId)
                    .Returns(new User() { FirstName = "fname", LastName = "lname" });

                documentManagementRepository.AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(ee => ee.PerformedBy == "fname, lname"), userId, roleId)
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
                    userManagementRepository: userManagementRepository,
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
            ISignaturePackageCreateValidator signatureCreateValidator = null,
            ISignaturePackageUpdateValidator signatureUpdateValidator = null,
            IStandAlonePackageCreateValidator standAlonePackageCreateValidator = null,
            IEquityHolderEnumTranslator equityHolderEnumTranslator = null,
            IAwardEnumTranslator awardEnumTranslator = null,
            IUserManagementRepository userManagementRepository = null,
            IDocMgmtEnvelopeService docMgmtEnvelopeService = null,
            IPersistenceHelper persistenceHelper = null,
            IEnvironmentService environmentService = null,
            ICompanyRepository companyRepository = null,
            INotificationRepository notificationRepository = null,
            ILogger<DocumentManagementService> logger = null,
            IAwardRepository awardRepository = null,
            ICommunicationRepository communicationRepository = null)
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
                signatureCreateValidator,
                signatureUpdateValidator,
                standAlonePackageCreateValidator,
                equityHolderEnumTranslator,
                awardEnumTranslator,
                userManagementRepository,
                docMgmtEnvelopeService,
                persistenceHelper,
                environmentService,
                companyRepository,
                notificationRepository,
                logger,
                awardRepository,
                communicationRepository);
        }
    }
}
