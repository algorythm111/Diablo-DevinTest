using Certent.EM.DocumentManagement.Abstractions;
using Certent.EM.DocumentManagement.Abstractions.Models;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Envelopes.Validation.Interfaces;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Equityholders;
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
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Entities.Helpers;
using EM.Tests.Helpers;
using EM.UI.MVC.Models.Common;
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
using System.ServiceModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Documents
{
    public class DocumentManagementServiceTests
    {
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
        public class ReleaseEnvelopeForExercise
        {
            [Fact]
            public async Task Should_RequireAtLeastOnePackage()
            {
                // Arrange
                int companyId = 1;
                int userId = 2;
                int roleId = 3;
                int exerciseId = 4;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ILogger<DocumentManagementService> logger = new TestLogger<DocumentManagementService>();

                documentManagementRepository.GetEnvelopeForExerciseRelease(companyId, exerciseId)
                    .Returns(new List<LinkedTransactionEnvelopeDTO>()
                    {
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, logger: logger);
                var result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            public async Task Should_RequireAtMostOnePackage()
            {
                // Arrange
                int companyId = 1;
                int userId = 2;
                int roleId = 3;
                int exerciseId = 4;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ILogger<DocumentManagementService> logger = new TestLogger<DocumentManagementService>();

                documentManagementRepository.GetEnvelopeForExerciseRelease(companyId, exerciseId)
                    .Returns(new List<LinkedTransactionEnvelopeDTO>()
                    {
                        new LinkedTransactionEnvelopeDTO(){PackageId = 1 },
                        new LinkedTransactionEnvelopeDTO(){PackageId = 2 },
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, logger: logger);
                var result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            public async Task Should_RequireOnePending()
            {
                // Arrange
                int companyId = 1;
                int userId = 2;
                int roleId = 3;
                int exerciseId = 4;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ILogger<DocumentManagementService> logger = new TestLogger<DocumentManagementService>();

                documentManagementRepository.GetEnvelopeForExerciseRelease(companyId, exerciseId)
                    .Returns(new List<LinkedTransactionEnvelopeDTO>()
                    {
                        new LinkedTransactionEnvelopeDTO(){PackageId = 1, Status = EnvelopeStatus.Released },
                        new LinkedTransactionEnvelopeDTO(){PackageId = 1, Status = EnvelopeStatus.Voided },
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, logger: logger);
                var result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(null, "ENV10.test.no-reply@testinc.com")]
            [InlineData("", "ENV10.test.no-reply@testinc.com")]
            [InlineData("   ", "ENV10.test.no-reply@testinc.com")]
            [InlineData("valid@email.com", "valid@email.com")]
            public async Task Should_NotRequireEmail(string email, string expectedEmail)
            {
                // Arrange
                int companyId = 1;
                int userId = 2;
                int roleId = 3;
                int exerciseId = 4;
                int grantId = 5;
                int packageId = 6;
                int packageRecipientId = 7;
                int recipientIndex = 8;
                RecipientRole recipientRole = RecipientRole.Signer;
                int signOrder = 9;
                RecipientType recipientType = RecipientType.Dynamic;
                RecipientAuth authType = RecipientAuth.Portal;
                int envelopeId = 10;
                int docId = 11;
                string environment = "test";
                string docName = "test-doc";
                string emailDomain = "testinc.com";
                BusinessLogic.Documents.Document document = new BusinessLogic.Documents.Document() { DocId = docId, FileName = docName };
                EquityHolder equityHolder = new EquityHolder() { EmailAddress = email };
                DocumentManagementService.ReleasePackageRecipientQuery packageRecipient = new DocumentManagementService.ReleasePackageRecipientQuery
                {
                    PackageRecipientId = packageRecipientId,
                    RecipientIndex = recipientIndex,
                    RecipientRole = recipientRole,
                    SignOrder = signOrder,
                    RecipientType = recipientType,
                    AuthType = authType,
                    Cell = null,
                    Email = null,
                    EntityId = null,
                    FistName = null,
                    IsValid = true,
                    LastName = null,
                    RecipientLinkType = null
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICommunicationRepository communicationRepository = Substitute.For<ICommunicationRepository>();
                IAwardRepository awardRepository = Substitute.For<IAwardRepository>();
                ILogger<DocumentManagementService> logger = new TestLogger<DocumentManagementService>();
                IStockOption stockOption = Substitute.For<IStockOption>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                IPhoneNumberUtil phoneNumberUtil = Substitute.For<IPhoneNumberUtil>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
                IEmConfiguration emConfiguration = Substitute.For<IEmConfiguration>();

                documentManagementRepository.GetEnvelopeForExerciseRelease(companyId, exerciseId)
                    .Returns(new List<LinkedTransactionEnvelopeDTO>()
                    {
                        new LinkedTransactionEnvelopeDTO(){PackageId = packageId, Status = EnvelopeStatus.Invalid, GrantId = grantId, Email = email },
                    });

                awardRepository.GetStockOption(companyId, grantId)
                    .Returns(stockOption);

                stockOption.EquityHolder.Returns(equityHolder);

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>(), // First call filters out dynamic
                        new List<DocumentManagementService.ReleasePackageRecipientQuery>() { packageRecipient } // Second call only selects dynamic
                    );

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern).Returns(x => Regex.IsMatch(x, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern).Returns(x => Regex.IsMatch(x, ConstantProvider.SimpleEmailRegexPattern));

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>() { document });

                documentManagementRepository.CreateRelease(companyId).Returns(new PackageRelease());
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, document, null, null, companyId, new Dictionary<string, string>(), new Dictionary<string, string>(), "[[", "]]")
                    .ReturnsForAnyArgs(document);

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>()).Returns(ci =>
                {
                    ISaveResult saveResult = Substitute.For<ISaveResult>();
                    try
                    {
                        List<decimal> created = ci.ArgAt<Func<Task<List<decimal>>>>(0)().Result;
                        saveResult.CreatedIds.Returns(created.Select(x => (int)x).ToList());
                        saveResult.Errors.Returns(new List<string>());
                        saveResult.Messages.Returns(new List<string>());
                        saveResult.RecordsChanged.Returns(1);
                        saveResult.Successful.Returns(true);
                        saveResult.Warnings.Returns(new List<string>());
                    }
                    catch (Exception ex)
                    {
                        saveResult.Successful.Returns(false);
                    }
                    return saveResult;
                });

                documentManagementRepository.CreateEnvelope(packageId, Arg.Any<BusinessLogic.Documents.Envelopes.Envelope>(), userId)
                    .Returns(x =>
                    {
                        var envelope = x.ArgAt<BusinessLogic.Documents.Envelopes.Envelope>(1);
                        envelope.Id = envelopeId;
                        return envelope;
                    });

                documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelopeId, Arg.Any<EnvelopeDocument>(), Arg.Any<BusinessLogic.Documents.Document>())
                    .Returns(ci => ci.ArgAt<EnvelopeDocument>(3));

                environmentService.GetEnvironmentUrl().Returns("testUrl");

                documentManagementRepository.CreateEnvelopeRecipient(envelopeId, Arg.Any<EnvelopeRecipient>())
                    .Returns(ci => ci.ArgAt<EnvelopeRecipient>(1));

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Any<IEnvelope>())
                    .Returns(ci =>
                    {
                        var env = ci.ArgAt<IEnvelope>(0);
                        var recipients = env.Recipients.Select(x =>
                        {
                            var recipient = Substitute.For<ISendRecipientResult>();
                            recipient.Index.Returns(x.Index);
                            return recipient;
                        }).ToList();
                        var documents = env.Documents.Select(x =>
                        {
                            var doc = Substitute.For<ISendDocumentResult>();
                            doc.Index = x.Index; ;
                            return doc;
                        }).ToList();

                        var res = Substitute.For<ISendEnvelopeResult>();
                        res.ExternalId.Returns("hello");
                        res.VendorUrl.Returns("world");
                        res.Recipients.Returns(recipients);
                        res.Documents.Returns(documents);
                        return Task.FromResult(res);
                    });

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { PackageType = PackageType.ExerciseAgreement, Id = packageId });

                communicationRepository.GetDocumentMergeInfo(Arg.Any<int>()).Returns(new BusinessLogic.Communications.DocumentMergeInfo()
                {
                    BeginMarker = "[[",
                    EndMarker = "]]"
                });

                communicationRepository.GetDocumentMergeFields(Arg.Any<int>()).Returns(new Dictionary<string, string>());

                companyRepository.GetCompanyExtendedById(companyId)
                    .Returns(new CompanyExtendedShallow());

                emConfiguration.Environment.Returns(environment);
                emConfiguration.EmailDomain.Returns(emailDomain);

                // Act
                DocumentManagementService uut = CreateUUT(
                    documentManagementRepository: documentManagementRepository,
                    communicationRepository: communicationRepository,
                    awardRepository: awardRepository,
                    persistenceHelper: persistenceHelper,
                    environmentService: environmentService,
                    phoneNumberUtil: phoneNumberUtil,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    companyRepository: companyRepository,
                    emConfiguration: emConfiguration,
                    logger: logger);
                var result = await uut.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);

                // Assert
                result.Successful.Should().BeTrue();
                await docMgmtEnvelopeService.Received(1).SendEnvelopeAsync(Arg.Is<IEnvelope>(x => x.Recipients.Single().Email == expectedEmail));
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

                Expression<Func<DocumentPackageQuery, PackageEnvelopeQuery, IQueryable<PackageEnvelopeEventQuery>, IQueryable<PackageEnvelopeRecipientQuery>, string, int, string, DocumentManagementService.EnvelopeDetailDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetEnvelopeDetails(companyId, envelopeId,
                    Arg.Do<Expression<Func<DocumentPackageQuery, PackageEnvelopeQuery, IQueryable<PackageEnvelopeEventQuery>, IQueryable<PackageEnvelopeRecipientQuery>, string, int, string, DocumentManagementService.EnvelopeDetailDtoQuery>>>(e => selector = e))
                    .Returns(ci => selector.Compile()(packageData, envelopeData, events, recipients, code, -1, ""));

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
                        StatusDate = statusDate,
                        AwardType = "",
                    });
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ReleaseEnvelopes
        {
            [Fact]
            public async Task Should_NotReleaseIfInvalidRecipients()
            {
                // Arrange
                int companyId = 1;
                int userId = 2;
                int roleId = 3;
                int packageId = 4;
                List<string> envelopes = new List<string>() { "" };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                ILogger<DocumentManagementService> logger = new TestLogger<DocumentManagementService>();
                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(ci => x => Regex.IsMatch(x, ci.ArgAt<string>(0)));

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                var uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    logger: logger);
                var result = await uut.ReleaseEnvelopes(companyId, userId, roleId, packageId, envelopes,
                        x => RecipientLinkType.EquityHolder,
                        x => 1,
                        (p, x) => new { },
                        x => EnvelopeStatus.Invalid, // Envelope statuses now include all static recipient validation
                        x => false,
                        x => new List<EnvelopeRecipient>(){
                            new EnvelopeRecipient()
                        {

                        } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            public async Task Should_ReleaseEnvelope()
            {
                // Arrange
                int companyId = 1;
                int userId = 2;
                int roleId = 3;
                int packageId = 4;
                List<string> envelopes = new List<string>() { "" };
                var doc = new BusinessLogic.Documents.Document()
                {
                    UseMergeTags = true,
                    DocId = 11
                };
                var envelope = new BusinessLogic.Documents.Envelopes.Envelope() { Id = 10 };
                var envelopeRecipient = new EnvelopeRecipient()
                {
                    Id = 1001,
                    RecipientIndex = 1,
                    Email = "eamil@email.com",
                    SignOrder = 1
                };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                ICommunicationRepository communicationRepository = Substitute.For<ICommunicationRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IDocMgmtEnvelopeService envelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IEnvironmentService environmentService = Substitute.For<IEnvironmentService>();
                INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
                ISaveResult saveResult = Substitute.For<ISaveResult>();
                ILogger<DocumentManagementService> logger = new TestLogger<DocumentManagementService>();

                persistenceHelper.CreateRegexSelector(Arg.Any<string>()).Returns(ci => x => Regex.IsMatch(x, ci.ArgAt<string>(0)));

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(new PackageDtoQuery() { Id = packageId });
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                    Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        new DocumentManagementService.ReleasePackageRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            Cell = null,
                            Email = null,
                            EntityId = null,
                            FistName = null,
                            IsValid = true,
                            LastName = null,
                            PackageRecipientId = 5,
                            RecipientIndex = 6,
                            RecipientLinkType = RecipientLinkType.EquityHolder,
                            RecipientRole = RecipientRole.Signer,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 7
                        }
                    });
                documentManagementRepository.GetDocuments(companyId, packageId).Returns(new List<BusinessLogic.Documents.Document>() { doc });
                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease() { CompanyId = companyId, Counter = 8, Id = 9 });
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, doc, RecipientLinkType.EquityHolder, 1, companyId, Arg.Any<IDictionary<string, string>>(), Arg.Any<IDictionary<string, string>>(), Arg.Any<string>(), Arg.Any<string>())
                    .Returns(doc);
                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(x => x().Wait()))
                    .Returns(saveResult);
                documentManagementRepository.CreateEnvelope(packageId,
                    Arg.Is<BusinessLogic.Documents.Envelopes.Envelope>(x => x.PackageId == packageId && x.ReleaseId == 9 && x.Status == EnvelopeStatus.Created),
                    userId)
                    .Returns(envelope);
                documentManagementRepository.GetUserName(userId, companyId).Returns(("fname", "lname", "login"));
                documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, envelopeRecipient)
                    .Returns(envelopeRecipient);
                documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope.Id, Arg.Is<EnvelopeDocument>(x => x.DocId == doc.DocId), doc)
                    .Returns(new EnvelopeDocument());
                
                communicationRepository.GetDocumentMergeInfo(Arg.Any<int>()).Returns(new BusinessLogic.Communications.DocumentMergeInfo()
                {
                    BeginMarker = "[[",
                    EndMarker = "]]"
                });

                communicationRepository.GetDocumentMergeFields(Arg.Any<int>()).Returns(new Dictionary<string, string>());

                envelopeService.SendEnvelopeAsync(Arg.Any<IEnvelope>()).Returns(Task.FromResult(new SendEnvelopeResult()
                {
                    Recipients = new List<ISendRecipientResult>()
                    {
                        new SendRecipientResult(){ VendorUrl = "rec vendor", ExternalId = "rec ext", Index = 1}
                    },
                    Documents = new List<ISendDocumentResult>()
                    {
                        new SendDocumentResult(){Index = 1, ExternalId = "doc ext" }
                    },
                    ExternalId = "ext id",
                    VendorUrl = "vend url"
                } as ISendEnvelopeResult));

                environmentService.GetEnvironmentUrl().Returns("some url");

                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(1);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);

                // Act
                var uut = CreateUUT(
                    documentManagementRepository: documentManagementRepository,
                    communicationRepository: communicationRepository,
                    persistenceHelper: persistenceHelper,
                    docMgmtEnvelopeService: envelopeService,
                    environmentService: environmentService,
                    notificationRepository: notificationRepository,
                    logger: logger);
                var result = await uut.ReleaseEnvelopes(companyId, userId, roleId, packageId, envelopes,
                        x => RecipientLinkType.EquityHolder,
                        x => 1,
                        (p, x) => new { },
                        x => EnvelopeStatus.Pending,
                        x => true,
                        x => new List<EnvelopeRecipient>() { envelopeRecipient });

                // Assert
                result.Successful.Should().BeTrue();
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(x => x.EventType == EnvelopeEventType.Created), userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(x => x.EventType == EnvelopeEventType.Released && x.EnvelopeRecipientId == null), userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(Arg.Is<EnvelopeEvent>(x => x.EventType == EnvelopeEventType.Released && x.EnvelopeRecipientId == envelopeRecipient.Id), null, null);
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
                Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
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
                Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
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
                Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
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
                Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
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
                Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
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
                Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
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
                Arg.Any<Expression<Func<DynamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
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
