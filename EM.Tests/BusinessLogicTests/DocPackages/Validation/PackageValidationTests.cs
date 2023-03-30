using Certent.EM.DocumentManagement.Abstractions;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.DocPackages.Validation;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Envelopes.Validation.Interfaces;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Services;
using EM.DTO.Documents.Enums;
using EM.Tests.BusinessLogicTests.Documents;
using EM.Tests.DataGeneration;
using EM.Utilities.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Document = EM.BusinessLogic.Documents.Document;
using IRecipient = EM.BusinessLogic.Documents.Recipients.IRecipient;

namespace EM.Tests.BusinessLogicTests.DocPackages.Validation
{
    public class PackageValidationTests
    {
        [Theory]
        [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentPackages.GetDistributionPackageData), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentPackages))]
        [Trait("TestCategory", "UnitTest")]
        internal void Should_ValidateDistributionPackage(DistributionPackage package)
        {
            // Arrange 
            int companyId = 3;
            int userId = 1;
            int packageId = 2;
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            IEnumerable<string> result = new List<string> { "Test Name 1", "Dist Name Invalid", "Test Name 2" };

            documentManagementRepository.GetOtherPackageNames(companyId, packageId).Returns(result);
            documentManagementRepository.EquityholderLinkExists(companyId, packageId).Returns(true);
            documentManagementRepository.PlanLinksExists(companyId, packageId).Returns(true);
            documentManagementRepository.GrantLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityIssueLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SeedCapitialLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GrantPackageCodeLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, Status = PackageStatus.Released, LinkType = RecipientDynamicType.LinkedEquityHolders, PackageType = PackageType.ExerciseAgreement });

            IDistributionPackageUpdateValidator distributionPackageUpdateValidator = new DistributionPackageUpdateValidator(documentManagementRepository);

            // Act 
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, distributionUpdateValidator: distributionPackageUpdateValidator);
            var results = uut.UpdatePackage(package, userId, companyId);

            // Assert
            results.Errors.Count.Should().Be(3);
            results.Errors.Should().Contain("Package name must be unique.");
            results.Errors.Should().Contain("Package type change is not allowed after creation.");
            results.Errors.Should().Contain("Link type can't be changes after package has been released.");
        }

        [Theory]
        [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentPackages.GetExercisePackageData), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentPackages))]
        [Trait("TestCategory", "UnitTest")]
        internal void Should_ValidateExercisePackage(ExerciseAgreementPackage package)
        {
            // Arrange 
            int companyId = 3;
            int userId = 1;
            int packageId = 2;
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            IEnumerable<string> result = new List<string> { "Test Name 1", "Dist Name Invalid", "Test Name 2" };

            documentManagementRepository.GetOtherPackageNames(companyId, packageId).Returns(result);
            documentManagementRepository.EquityholderLinkExists(companyId, packageId).Returns(true);
            documentManagementRepository.PlanLinksExists(companyId, packageId).Returns(true);
            documentManagementRepository.GrantLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityIssueLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SeedCapitialLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GrantPackageCodeLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, Status = PackageStatus.Released, LinkType = RecipientDynamicType.LinkedEquityHolders, PackageType = PackageType.Distribution });
            documentManagementRepository.GetLinkedGrantPackageCodeDetailsNotInPackageExerciseAgreement(companyId, packageId).Returns(new List<LookupRecipientLinkQuery>
                {
                    new LookupRecipientLinkQuery
                    {
                        Id = 1
                    }
                });
            documentManagementRepository.GetLinkedPlanDetailsNotInPackageExerciseAgreement(companyId, packageId).Returns(new List<PackageLinkRecipientQuery<PlanQuery>>
                {
                    new PackageLinkRecipientQuery<PlanQuery>
                    {
                        LinkedItemQuery = new PlanQuery()
                        {
                            Id = 2
                        }
                    }
                });

            IExerciseAgreementPackageUpdateValidator exerciseAgreementUpdateValidator = new ExerciseAgreementPackageUpdateValidator(documentManagementRepository);

            // Act 
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, exerciseAgreementUpdateValidator: exerciseAgreementUpdateValidator);
            var results = uut.UpdatePackage(package, userId, companyId);

            // Assert
            results.Errors.Count.Should().Be(5);
            results.Errors.Should().Contain("'Id. Value' must be greater than '0'.");
            results.Errors.Should().Contain("Package name must be unique.");
            results.Errors.Should().Contain("Package type change is not allowed after creation.");
            results.Errors.Should().Contain("Link type can't be changes after package has been released.");
            results.Errors.Should().Contain("Grant Package Code(s) are attached to another Exercise Agreement Package");
        }

        [Theory]
        [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentPackages.GetCertificatePackageData), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentPackages))]
        [Trait("TestCategory", "UnitTest")]
        internal void Should_ValidateCertificatePackage(CertificateRepresentationPackage package)
        {
            // Arrange 
            int companyId = 3;
            int userId = 1;
            int packageId = 2;
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            IEnumerable<string> result = new List<string> { "Test Name 1", "Dist Name Invalid", "Test Name 2" };

            documentManagementRepository.GetOtherPackageNames(companyId, packageId).Returns(result);
            documentManagementRepository.EquityholderLinkExists(companyId, packageId).Returns(true);
            documentManagementRepository.PlanLinksExists(companyId, packageId).Returns(true);
            documentManagementRepository.GrantLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityIssueLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SeedCapitialLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GrantPackageCodeLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, Status = PackageStatus.Released, LinkType = RecipientDynamicType.LinkedEquityHolders, PackageType = PackageType.Distribution });
            documentManagementRepository.GetLinkedSecurityDetailsNotInPackageCertificateRepresentation(companyId, packageId).Returns(new List<PackageLinkRecipientQuery<Security>>
                {
                    new PackageLinkRecipientQuery<Security>
                    {
                        LinkedItemQuery = new Security()
                        {
                            Id = 2
                        }
                    }
                });

            ICertificateRepresentationPackageUpdateValidator certificateRepresentationUpdateValidator = new CertificateRepresentationPackageUpdateValidator(documentManagementRepository);

            // Act 
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, certificateRepresentationUpdateValidator: certificateRepresentationUpdateValidator);
            var results = uut.UpdatePackage(package, userId, companyId);

            // Assert
            results.Errors.Count.Should().Be(6);
            results.Errors.Should().Contain("'Sign Order' must be greater than '0'.");
            results.Errors.Should().Contain("'Id. Value' must be greater than '0'.");
            results.Errors.Should().Contain("Package name must be unique.");
            results.Errors.Should().Contain("Package type change is not allowed after creation.");
            results.Errors.Should().Contain("Link type can't be changes after package has been released.");
            results.Errors.Should().Contain("Security Link(s) are attached to another Certificate Representation Package");
        }

        [Theory]
        [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentPackages.GetGrantPackageData), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentPackages))]
        [Trait("TestCategory", "UnitTest")]
        internal void Should_ValidateGrantPackage(GrantAcceptancePackage package)
        {
            // Arrange 
            int companyId = 3;
            int userId = 1;
            int packageId = 2;
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            IEnumerable<string> result = new List<string> { "Test Name 1", "Dist Name Invalid", "Test Name 2" };

            documentManagementRepository.GetOtherPackageNames(companyId, packageId).Returns(result);
            documentManagementRepository.EquityholderLinkExists(companyId, packageId).Returns(true);
            documentManagementRepository.PlanLinksExists(companyId, packageId).Returns(true);
            documentManagementRepository.GrantLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityIssueLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SeedCapitialLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GrantPackageCodeLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.PackageExists(packageId, companyId).Returns(true);
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, Status = PackageStatus.Released, LinkType = RecipientDynamicType.LinkedEquityHolders, PackageType = PackageType.Distribution });
            documentManagementRepository.GetLinkedGrantPackageCodeDetailsNotInPackageGrantAcceptance(companyId, packageId).Returns(new List<LookupRecipientLinkQuery>
                {
                    new LookupRecipientLinkQuery
                    {
                        Id = 1
                    }
                });

            IGrantAcceptancePackageUpdateValidator grantAcceptanceUpdateValidator = new GrantAcceptancePackageUpdateValidator(documentManagementRepository);

            // Act 
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, grantAcceptanceUpdateValidator: grantAcceptanceUpdateValidator);
            var results = uut.UpdatePackage(package, userId, companyId);

            // Assert
            results.Errors.Count.Should().Be(4);
            results.Errors.Should().Contain("Package name must be unique.");
            results.Errors.Should().Contain("Package type change is not allowed after creation.");
            results.Errors.Should().Contain("Link type can't be changes after package has been released.");
            results.Errors.Should().Contain("Grant Package Code(s) are attached to another Grant Acceptance Package");
        }

        [Theory]
        [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentPackages.GetSignaturePackageData), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentPackages))]
        [Trait("TestCategory", "UnitTest")]
        internal void Should_ValidateSignaturePackage(SignaturePackage package)
        {
            // Arrange 
            int companyId = 3;
            int userId = 1;
            int packageId = 2;
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            IEnumerable<string> result = new List<string> { "Test Name 1", "Dist Name Invalid", "Test Name 2" };

            documentManagementRepository.GetOtherPackageNames(companyId, packageId).Returns(result);
            documentManagementRepository.EquityholderLinkExists(companyId, packageId).Returns(true);
            documentManagementRepository.PlanLinksExists(companyId, packageId).Returns(true);
            documentManagementRepository.GrantLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityIssueLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SeedCapitialLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GrantPackageCodeLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.PackageExists(packageId, companyId).Returns(true);
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, Status = PackageStatus.Released, LinkType = RecipientDynamicType.LinkedEquityHolders, PackageType = PackageType.Distribution });

            ISignaturePackageUpdateValidator signatureUpdateValidator = new SignaturePackageUpdateValidator(documentManagementRepository);

            // Act 
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, signatureUpdateValidator: signatureUpdateValidator);
            var results = uut.UpdatePackage(package, userId, companyId);

            // Assert
            results.Errors.Count.Should().Be(4);
            results.Errors.Should().Contain("'Equity Holder Id' must be greater than '0'.");
            results.Errors.Should().Contain("Package name must be unique.");
            results.Errors.Should().Contain("Package type change is not allowed after creation.");
            results.Errors.Should().Contain("Link type can't be changes after package has been released.");
        }

        [Theory]
        [MemberData(nameof(DocumentManagementServiceTestData.GetDocumentPackages.GetPackageNameValidationData), MemberType = typeof(DocumentManagementServiceTestData.GetDocumentPackages))]
        [Trait("TestCategory", "UnitTest")]
        internal void Should_ValidateNameLength(DistributionPackage package)
        {
            // Arrange 
            int companyId = 3;
            int userId = 1;
            int packageId = 2;
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            IEnumerable<string> result = new List<string> { "Test Name 1", "Dist Name Invalid", "Test Name 2" };

            documentManagementRepository.GetOtherPackageNames(companyId, packageId).Returns(result);
            documentManagementRepository.EquityholderLinkExists(companyId, packageId).Returns(true);
            documentManagementRepository.PlanLinksExists(companyId, packageId).Returns(true);
            documentManagementRepository.GrantLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityIssueLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SeedCapitialLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GrantPackageCodeLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.PackageExists(packageId, companyId).Returns(true);
            documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(new PackageDtoQuery() { CompanyId = companyId, Id = packageId, Status = PackageStatus.Released, LinkType = RecipientDynamicType.LinkedEquityHolders, PackageType = PackageType.Distribution });

            IDistributionPackageCreateValidator createValidator = new DistributionPackageCreateValidator(documentManagementRepository);
            IDistributionPackageUpdateValidator updateValidator = new DistributionPackageUpdateValidator(documentManagementRepository);

            // Act 
            DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, distributionCreateValidator: createValidator, distributionUpdateValidator: updateValidator);
            var resultsCreate = uut.CreatePackage(package, userId, companyId);
            var resultsUpdate = uut.UpdatePackage(package, userId, companyId);

            // Assert
            resultsCreate.Errors.Should().Contain("Package name can't be more than 100 characters.");
            resultsUpdate.Errors.Should().Contain("Package name can't be more than 100 characters.");
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        internal void Should_ValidateRecipientsOfDifferentTypes()
        {
            // Arrange 
            int companyId = 3;
            int packageId = 0;

            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetOtherPackageNames(companyId, packageId).Returns(new List<string>());
            documentManagementRepository.EquityholderLinkExists(companyId, packageId).Returns(true);
            documentManagementRepository.PlanLinksExists(companyId, packageId).Returns(true);
            documentManagementRepository.GrantLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityIssueLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SeedCapitialLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GrantPackageCodeLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.SecurityLinksExists(companyId, packageId).Returns(false);
            documentManagementRepository.GetLinkedGrantPackageCodeDetailsNotInPackageExerciseAgreement(companyId, packageId).Returns(new List<LookupRecipientLinkQuery>());
            documentManagementRepository.GetLinkedPlanDetailsNotInPackageExerciseAgreement(companyId, packageId).Returns(new List<PackageLinkRecipientQuery<PlanQuery>>());

            var package = new ExerciseAgreementPackage
            {
                Id = 0,
                Name = "UnitTest " + Randomizer.RandomString(8),
                CompanyId = companyId,
                Recipients = new List<IRecipient>
                {
                    new CompanyContactRecipient { CompanyContactId = -1 },
                    new EquityHolderRecipient { EquityHolderId = -1 },
                    new DynamicRecipient
                    {
                        Authentication = RecipientAuth.Portal,
                        Links = new List<ILink>
                        {
                            new CompanyContactLink { CompanyContactId = -1 },
                            new EquityHolderLink { EquityHolderId = -1 },
                            new PlanLink { StockOptionPlanId = -1 }
                        }
                    }
                }
            };

            // Act 
            var exerciseAgreementPackageCreateValidator = new ExerciseAgreementPackageCreateValidator(documentManagementRepository);
            var result = exerciseAgreementPackageCreateValidator.Validate(package);

            // Assert
            var errors = result.Errors.Select(e => (e.PropertyName, e.ErrorMessage)).ToArray();
            errors.Should().Contain(("Recipients[0].CompanyContactId", "'Company Contact Id' must be greater than '0'."));
            errors.Should().Contain(("Recipients[1].EquityHolderId", "'Equity Holder Id' must be greater than '0'."));
            errors.Should().Contain(("Recipients[2].Links[1].EquityHolderId", "'Equity Holder Id' must be greater than '0'."));
            errors.Should().Contain(("Recipients[2].Links[2].StockOptionPlanId", "'Stock Option Plan Id' must be greater than '0'."));
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        internal void Should_ValidateDocumentIndex()
        {
            // Arrange 
            int companyId = 1;
            int userId = 2;
            int packageId = 3;

            var documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository
                .GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                .Returns(new PackageDtoQuery()
                {
                    CompanyId = companyId,
                    Id = packageId,
                    Status = PackageStatus.PendingRelease,
                    LinkType = RecipientDynamicType.LinkedEquityHolders,
                    PackageType = PackageType.Distribution
                });

            var package = new DistributionPackage()
            {
                Name = "Package with duplicate DocumentIndex",
                Documents = new List<Document>()
                {
                    new Document()
                    {
                        Name = "file1",
                        FileName = "file2",
                        DocumentIndex = 1,
                        Data = new byte[]{0x0},
                    },
                    new Document()
                    {
                        Name = "file2",
                        FileName = "file2",
                        DocumentIndex = 1,
                        Data = new byte[]{0x0},
                    },
                },
                Recipients = new List<IRecipient>
                {
                    new EquityHolderRecipient
                    {
                        Authentication = RecipientAuth.Portal,
                        SignOrder = 1,
                        EquityHolderId = 1,
                    }
                }
            };

            DocumentManagementService uut = CreateUUT(
                documentManagementRepository: documentManagementRepository,
                distributionCreateValidator: new DistributionPackageCreateValidator(documentManagementRepository),
                distributionUpdateValidator: new DistributionPackageUpdateValidator(documentManagementRepository));

            // Act
            var resultsCreate = uut.CreatePackage(package, userId, companyId);
            package.Id = packageId;
            var resultsUpdate = uut.UpdatePackage(package, userId, companyId);

            // Assert
            resultsCreate.Errors.Should().BeEquivalentTo(new[] { "DocumentIndex must be unique." });
            resultsUpdate.Errors.Should().BeEquivalentTo(new[] { "DocumentIndex must be unique." });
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
               IPhoneNumberUtil phoneNumberUtil = null,
               IEmConfiguration emConfiguration = null,
               ICompanyContactService companyContactService = null,
               ISeedCapitalTransactionRepository seedCapitalTransactionRepository = null,
               IEquityHolderRepository equityHolderRepository = null)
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
                phoneNumberUtil,
                emConfiguration,
                companyContactService,
                seedCapitalTransactionRepository,
                equityHolderRepository);
        }
    }
}
