using AutoMapper.Mappers;
using Certent.EM.DocumentManagement.Abstractions;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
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
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Providers;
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
        public class GetLinkedAwardEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient((companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    recipientQuery, expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactEquityHolderRecipients((companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                    recipientQuery,
                    expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_CompanyContactInfoRecipients((companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                        repo.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(e => linkSelector(e)),
                            Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((aq, rl) => shareBalance);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    data.PlanQuery = new PlanQuery();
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
                    expected.PlanId = data.GrantQuery.PlanId;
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
                        repo.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                        repo.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedAwardEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedAwardEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedAwardDtoQuery> data,
                List<LinkedGrantEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected,
                    p => p.LinkType = RecipientDynamicType.LinkedGrants,
                        (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedAwardRecipientEnvelopeQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedAwardEnvelopesOld(companyId, packageId, pageSize, page, filter, sort));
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
        public class GetLinkedPlanEnvelopes
        {
            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTestData))]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                Should_Validate_EquityHolderRecipient(
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedPlanEnvelopesOld(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedPlanEnvelopesOld(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedPlanEnvelopesOld(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                        repo.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(e => linkSelector(e)),
                            Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((aq, rl) => shareBalance);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                        repo.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                        repo.GetExerciseAcceptancePackageLinkedPlanEnvelopesOld(companyId,
                            Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize,
                            packageId)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                        repo.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedPlanEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedPlanDtoQuery> data,
                List<LinkedPlanEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected.OfType<LinkedGrantEnvelopeDTO>().ToList(),
                    p => p.LinkType = RecipientDynamicType.LinkedPlans,
                        (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedPlanRecipientEnvelopeQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedPlanEnvelopesOld(companyId, packageId, pageSize, page, filter, sort));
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopesOld(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopesOld(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopesOld(companyId,
                        Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize,
                        packageId)
                        .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                        repo.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(e => linkSelector(e)),
                            Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((aq, rl) => shareBalance);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    data.PlanQuery = new PlanQuery();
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
                        repo.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                        repo.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopesOld(companyId,
                            Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize,
                            packageId)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);

                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                        repo.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedGrantPackageCodeEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery> data,
                List<LinkedGrantPackageCodeEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected.OfType<LinkedGrantEnvelopeDTO>().ToList(),
                    p => p.LinkType = RecipientDynamicType.LinkedGrantPackageCodes,
                        (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DocumentManagementService.LinkedGrantPackageCodeDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sort));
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo, linkSelector) => repo.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
                        Arg.Do<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(x => linkSelector(x)),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo, filter) => repo.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(f => filter(f)),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                    (companyId, packageId, page, pageSize, repo, filter) => repo.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                        Arg.Do<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(f => filter(f)),
                        page,
                        pageSize)
                        .Returns((0, new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>())),
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedDistributionGroupEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
            }

            [Theory]
            [MemberData(nameof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes.MapQueryToDTOData), MemberType = typeof(DocumentManagementServiceTestData.GetLinkedDistributionGroupEnvelopes))]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedDistributionGroupDtoQuery> data,
                List<LinkedDistributionGroupEnvelopeDTO> expected)
            {
                Should_Map_QueryToDTO(data,
                    expected,
                    p => p.LinkType = RecipientDynamicType.LinkedDistributionGroups,
                        (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
                        Arg.Any<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DocumentManagementService.LinkedDistributionGroupDtoQuery>>>(),
                        Arg.Any<Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>>>(),
                        page,
                        pageSize)
                        .Returns((data.Count, data)),
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedDistributionGroupEnvelopesOld(companyId, packageId, pageSize, page, filter, sort));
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
                        StatusDate = statusDate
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

                documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidationsOld(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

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

                documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidationsOld(companyId, packageId, 0, RecipientLinkType.RsAward);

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

                documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidationsOld(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidationsOld(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidationsOld(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedAwardEnvelopeValidationsOld(companyId, packageId, LinkedAwardRecipientEnvelopeQuery.GrantQuery.Id, LinkedAwardRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedAwardRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedAwardRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedAwardRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidationsOld(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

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

                documentManagementRepository.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidationsOld(companyId, packageId, 0, RecipientLinkType.StockOption);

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

                documentManagementRepository.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidationsOld(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidationsOld(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidationsOld(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedPlanEnvelopeValidationsOld(companyId, packageId, LinkedPlanRecipientEnvelopeQuery.GrantQuery.Id, LinkedPlanRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedPlanRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedPlanRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedPlanRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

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

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, 0, RecipientLinkType.StockOption);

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

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, LinkedGrantPackageCodeRecipientEnvelopeQuery.GrantQuery.Id, LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedGrantPackageCodeRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedGrantPackageCodeRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedDistributionGroupEnvelopeValidationsOld(companyId, packageId, LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.Id);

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

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedDistributionGroupEnvelopeValidationsOld(companyId, packageId, 0);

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

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedDistributionGroupEnvelopeValidationsOld(companyId, packageId, LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.EquityHolderQuery.LastName}, {LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.EquityHolderQuery.FirstName}",
                        RecipientIndex = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedDistributionGroupEnvelopeValidationsOld(companyId, packageId, LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.LastName}, {LinkedDistributionGroupEnvelopeRecipientQuery.CompanyContactQuery.CompanyContactInfoQuery.FirstName}",
                        RecipientIndex = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedDistributionGroupEnvelopeRecipientQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
                        SignOrder =recipientQuery2 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                });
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                        repo.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(x => linkSelector(x)),
                            Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                        repo.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                        repo.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedTransactionDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedTransactionEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                            repo.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                                Arg.Any<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DocumentManagementService.LinkedTransactionDtoQuery>>>(),
                                Arg.Any<Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>>>(),
                                page,
                                pageSize)
                                .Returns((data.Count, data));
                            repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                        },
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedTransactionEnvelopesOld(companyId, packageId, pageSize, page, filter, sort));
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

                documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidationsOld(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.TransactionQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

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

                documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidationsOld(companyId, packageId, 0, RecipientLinkType.StockOption);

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

                documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidationsOld(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.GrantQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidationsOld(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.GrantQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidationsOld(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.GrantQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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

                documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedTransactionEnvelopeValidationsOld(companyId, packageId, LinkedTransactionRecipientEnvelopeQuery.GrantQuery.Id, LinkedTransactionRecipientEnvelopeQuery.PackageRecipientLink.LinkType);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedTransactionRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedTransactionRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedTransactionRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                    (companyId, packageId, page, pageSize, repo) => repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>())),
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                        repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                            Arg.Do<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(x => linkSelector(x)),
                            Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto),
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
                        repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>()));
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                        repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                            Arg.Do<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(f => filter(f)),
                            page,
                            pageSize)
                            .Returns((0, new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>()));
                        repo.GetSharesBalanceSelector(Arg.Any<DateTime>()).Returns((g, rl) => 1);
                    },
                    (companyId, packageId, page, pageSize, filter, sortDto, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sortDto));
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
                        repo.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                            Arg.Any<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>>>(),
                            Arg.Any<Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>>>(),
                            page,
                            pageSize)
                            .Returns((data.Count, data));
                    },
                    (companyId, packageId, page, pageSize, filter, sort, uut) => uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId, pageSize, page, filter, sort));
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

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, LinkedSeedCapitalIssueRecipientEnvelopeQuery.SeedCapitalIssuanceQuery.Id);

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

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, 0);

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

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, LinkedSeedCapitalIssueRecipientEnvelopeQuery.SeedCapitalIssuanceQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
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

                documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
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
                List<LinkedEnvelopeValidationDTO> res = uut.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidationsOld(companyId, packageId, LinkedSeedCapitalIssueRecipientEnvelopeQuery.SeedCapitalIssuanceQuery.Id);

                // Assert
                res.Should().BeEquivalentTo(new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.LastName}, {LinkedSeedCapitalIssueRecipientEnvelopeQuery.EquityHolder.FirstName}",
                        RecipientIndex = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientIndex,
                        RecipientRole = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.RecipientRole,
                        SignOrder = LinkedSeedCapitalIssueRecipientEnvelopeQuery.PackageRecipient.SignOrder,
                        ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery1.LastName}, {recipientQuery1.FistName}",
                        RecipientIndex = recipientQuery1.RecipientIndex,
                        RecipientRole = recipientQuery1.RecipientRole,
                        SignOrder =recipientQuery1 .SignOrder,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    },
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{recipientQuery2.LastName}, {recipientQuery2.FistName}",
                        RecipientIndex = recipientQuery2.RecipientIndex,
                        RecipientRole = recipientQuery2.RecipientRole,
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
                Status = default,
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
        private static DocumentManagementService CreateUUTForParts(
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
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository = null)
        {
            return Substitute.ForPartsOf<DocumentManagementService>(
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
                seedCapitalTransactionRepository);
        }
    }
}
