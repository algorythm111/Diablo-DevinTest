using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Translators;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Helpers;
using EM.Entities.Repositories;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using FluentAssertions;
using LinqKit;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using Xunit;

namespace EM.Tests.EntityTests.Repositories
{

    public class DocumentManagementRepositoryTests
    {
        [Trait("TestCategory", "UnitTest")]
        public class GetEnvelopeDocumentLibraryList
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList.Should_SelectEnvelopeData), MemberType = typeof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList))]
            public void Should_SelectEnvelopeData(DocumentEnvelopeRecipientLinkDocumentDatas envelopeData, string attachmentId, string subCode, EnvelopeDocumentLibraryDTO expected)
            {
                // Arrange
                int companyId = 123;
                Dictionary<string, List<string>> filters = null;
                SortDTO sortDTO = null;
                int page = 1;
                int pageSize = 15;

                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();

                documentManagementDal.AttachedAttributeSelector().Returns(this.StringReturningExpression(attachmentId));
                documentManagementDal.SubCodeSelector().Returns(this.StringReturningExpression(subCode));
                documentManagementDal.PackageTypeSelector().Returns(x => x.PackageType);
                documentManagementDal.PackageRecipientLinkTypeSelector().Returns(x => x.RecipientLinkType);

                documentManagementDal.GetEnvelopeRecipientLinkDocumentDatas(companyId)
                    .Returns(new List<DocumentEnvelopeRecipientLinkDocumentDatas>() { envelopeData }.AsQueryable());
                documentManagementDal.GetPackageRecipientLinkDocumentDatas(companyId)
                    .Returns(new List<DocumentPackageRecipientDocumentDatas>().AsQueryable());

                oracleFunctions.F_TO_CHAR.Returns((v, f) => v.ToString(f));
                oracleFunctions.F_CONCAT.Returns((s1, s2) => s1 + s2);

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal, oracleFunctions: oracleFunctions);
                (int count, List<EnvelopeDocumentLibraryDTO> data) = uut.GetEnvelopeDocumentLibraryList(companyId, filters, sortDTO, page, pageSize);

                // Assert
                count.Should().Be(1);
                data.Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList.Should_SelectPackageData), MemberType = typeof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList))]
            public void Should_SelectPackageData(DocumentPackageRecipientDocumentDatas packageData, string attachmentId, string subCode, EnvelopeDocumentLibraryDTO expected)
            {
                // Arrange
                int companyId = 123;
                Dictionary<string, List<string>> filters = null;
                SortDTO sortDTO = null;
                int page = 1;
                int pageSize = 15;

                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();

                documentManagementDal.AttachedAttributeSelector().Returns(this.StringReturningExpression(attachmentId));
                documentManagementDal.SubCodeSelector().Returns(this.StringReturningExpression(subCode));
                documentManagementDal.PackageTypeSelector().Returns(x => x.PackageType);
                documentManagementDal.PackageRecipientLinkTypeSelector().Returns(x => x.RecipientLinkType);

                documentManagementDal.GetEnvelopeRecipientLinkDocumentDatas(companyId)
                    .Returns(new List<DocumentEnvelopeRecipientLinkDocumentDatas>().AsQueryable());
                documentManagementDal.GetPackageRecipientLinkDocumentDatas(companyId)
                    .Returns(new List<DocumentPackageRecipientDocumentDatas>() { packageData }.AsQueryable());

                oracleFunctions.F_TO_CHAR.Returns((v, f) => v.ToString(f));
                oracleFunctions.F_CONCAT.Returns((s1, s2) => s1 + s2);

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal, oracleFunctions: oracleFunctions);
                (int count, List<EnvelopeDocumentLibraryDTO> data) = uut.GetEnvelopeDocumentLibraryList(companyId, filters, sortDTO, page, pageSize);

                // Assert
                count.Should().Be(1);
                data.Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList.Should_FilterData), MemberType = typeof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList))]
            public void Should_FilterData(List<EnvelopeDocumentLibraryDTO> data,
                Dictionary<string, List<string>> filters,
                List<EnvelopeDocumentLibraryDTO> expected)
            {
                // Arrange
                var translator = new AwardEnumTranslator();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                documentManagementDal.GetAwardTypeEnumTranslator()
                    .Returns(x => translator.TranslateAwardType(x));

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal);
                IQueryable<EnvelopeDocumentLibraryDTO> result = uut.FilterAndSort(data.AsQueryable(), filters, null);

                // Assert
                try
                {
                    result.Should().BeEquivalentTo(expected);
                }
                catch (Exception ex)
                {
                    throw;
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList.Should_SortData), MemberType = typeof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList))]
            public void Should_SortData(List<EnvelopeDocumentLibraryDTO> data,
                SortDTO sortDTO,
                List<EnvelopeDocumentLibraryDTO> expected)
            {
                // Arrange
                var translator = new AwardEnumTranslator();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                documentManagementDal.GetAwardTypeEnumTranslator()
                    .Returns(x => translator.TranslateAwardType(x));

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal);
                IQueryable<EnvelopeDocumentLibraryDTO> result = uut.FilterAndSort(data.AsQueryable(), null, sortDTO);

                // Assert
                result.Should().BeEquivalentTo(expected, c => c.WithStrictOrdering());
            }

            private Expression<Func<RecipientLinkType, COMPANY_CONTACT, EMS_EQUITYHOLDER, BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_AWARD,
                    BS__EMS_SECURITY_ISSUE, EMS_SEEDCAPITAL_SECURITY_ISSUE, BS__EMS_OPTION_GRANT, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, string>> StringReturningExpression(string value)
            {
                return (x1, x2, x3, x4, x5, x6, x7, x8, x9, x10) => value;
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetPackages
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetPackages.Should_SelectData), MemberType = typeof(DocumentManagementRepositoryTestData.GetPackages))]
            public void Should_SelectData(DOCUMENT_PACKAGE package, PackageDTO packageDTO)
            {
                // Arrange
                int companyId = 18;
                int pageSize = 10;
                int page = 1;
                Dictionary<string, List<string>> filters = null;
                SortDTO sortDTO = null;

                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();

                documentManagementDal.GetPackages(companyId).Returns(new List<DOCUMENT_PACKAGE>() { package }.AsQueryable());
                documentManagementDal.GetPackageTypeSelector().Returns(x => x.PackageType);

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filters, sortDTO);

                // Assert
                pageData.Should()
                    .ContainSingle()
                    .Which
                    .Should()
                    .BeEquivalentTo(packageDTO);
            }

            [Fact]
            public void Should_FilterOutStandAlone()
            {
                // Arrange
                int companyId = 18;
                int pageSize = 10;
                int page = 1;
                Dictionary<string, List<string>> filters = null;
                SortDTO sortDTO = null;

                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();

                documentManagementDal.GetPackages(companyId).Returns(new List<DOCUMENT_PACKAGE>() { new DocumentPackageStandAlone(){
                    COMPANYID = companyId,
                    DESCRIPTION = "desc",
                    DOCUMENTPACKAGEID = 22,
                    DOCUMENT_ENVELOPES = new    List<DOCUMENT_ENVELOPE>(),
                    DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                        new DocumentPackageRecipientDynamic()
                        {
                            RecipientDynamicType = RecipientDynamicType.LinkedEquityHolders
                        }
                    },
                    EFFECTIVEDATE = DateTimeOffset.Now.AddDays(-2),
                    ISDELETED = null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 23,
                    NAME = "Stand Alone",
                }}.AsQueryable());
                documentManagementDal.GetPackageTypeSelector().Returns(x => x.PackageType);

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filters, sortDTO);

                // Assert
                pageData.Should().BeEmpty();
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetPackages.Should_FilterData), MemberType = typeof(DocumentManagementRepositoryTestData.GetPackages))]
            internal void Should_FilterData(FilterData<PackageDTO> filterData)
            {
                // Arrange
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal);
                IQueryable<PackageDTO> result = uut.FilterAndSort(filterData.Data.AsQueryable(), filterData.Filter, null);

                // Assert
                result.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetPackages.Should_SortData), MemberType = typeof(DocumentManagementRepositoryTestData.GetPackages))]
            public void Should_SortData(SortData<PackageDTO> sortData)
            {
                // Arrange
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal);
                IQueryable<PackageDTO> result = uut.FilterAndSort(sortData.Data.AsQueryable(), null, sortData.SortDTO);

                // Assert
                result.Should().BeEquivalentTo(sortData.Expecation, c => c.WithStrictOrdering());
            }
        }

        private static DocumentManagementRepository CreateUUT(IOracleContext databaseContext = null,
            LookUpCategoryTranslator lookUpCategoryTranslator = null,
            ICommunicationRepository communicationRepository = null,
            IEquityHolderQueryFactory equityHolderQueryFactory = null,
            ILogger<DocumentManagementRepository> logger = null,
            NotificationEnumTranslator notificationEnumTranslator = null,
            SecurityEnumTranslator securityEnumTranslator = null,
            IDocumentManagementDal documentManagementDal = null,
            IOracleFunctions oracleFunctions = null,
            IEquityHolderEnumTranslator equityHolderEnumTranslator = null,
            IContactInfoDal contactInfoDal = null,
            IGrantDal grantDal = null,
            ITransactionDal transactionDal = null,
            IAwardEnumTranslator awardEnumTranslator = null)
        {
            return new DocumentManagementRepository(databaseContext, lookUpCategoryTranslator, communicationRepository, equityHolderQueryFactory,
                logger, notificationEnumTranslator, securityEnumTranslator, documentManagementDal, oracleFunctions,
                equityHolderEnumTranslator, contactInfoDal, grantDal, transactionDal, awardEnumTranslator);
        }
    }
}
