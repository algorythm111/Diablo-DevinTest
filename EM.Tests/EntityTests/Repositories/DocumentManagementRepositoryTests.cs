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
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Plans;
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
using System.Collections.Immutable;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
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

        [Trait("TestCategory", "UnitTest")]
        public class GetPackage
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetPackages.Should_SelectData), MemberType = typeof(DocumentManagementRepositoryTestData.GetPackages))]
            public void Should_SelectData(DOCUMENT_PACKAGE package, PackageDTO packageDTO)
            {
                // Arrange
                int companyId = 18;

                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                documentManagementDal.GetPackages(companyId).Returns(new List<DOCUMENT_PACKAGE>() { package }.AsQueryable());
                documentManagementDal.GetPackageTypeSelector().Returns(x => x.PackageType);

                // Act
                DocumentManagementRepository uut = CreateUUT(documentManagementDal: documentManagementDal);
                var result = uut.GetPackage(companyId, (int)packageDTO.Id);

                // Assert
                result.Should().BeEquivalentTo(packageDTO);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetEquityHolderEnvelopesByEquityHolder
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetEquityHolderEnvelopesByEquityHolder.Should_SelectData), MemberType = typeof(DocumentManagementRepositoryTestData.GetEquityHolderEnvelopesByEquityHolder))]
            public void Should_SelectData(DocumentPackageRecipientLinkEquityHolder prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EquityHolderDataContainer entity, LinkedEquityHolderEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                int pageSize = 3;
                int page = 4;
                Dictionary<string, List<string>> filters = null;
                SortDTO sortDTO = null;
                var eqhDataContainers = new List<EquityHolderDataContainer>().AsQueryable();
                Expression<Func<DocumentPackageRecipientLinkEquityHolder, DOCUMENT_ENVELOPE_RCPT_LINK, EquityHolderDataContainer, LinkedEquityHolderEnvelopeDTO>> selector = null;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<EMS_EQUITYHOLDER>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.StatusTranslator().Returns(x => expected.EquityHolderStatus);
                equityHolderQueryFactory.RelationshipTranslator().Returns(x => expected.RelationshipToCompany);
                equityHolderQueryFactory.GetEquityHolderDataContainers(companyId).Returns(eqhDataContainers);
                equityHolderQueryFactory.F_EMS_EQH_MOST_RECENT_STAT_CHG().Returns((x1, x2, x3) => expected.HireDate);
                equityHolderQueryFactory.F_WRAP_PKG_EQH_TERM_DATE().Returns((x1, x2) => expected.TerminationDate);
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>());

                documentManagementDal.QueryEnvelopeDatas(packageId, companyId, RecipientLinkType.EquityHolder,
                    Arg.Any<IQueryable<DocumentPackageRecipientLinkEquityHolder>>(),
                    eqhDataContainers,
                    Arg.Any<Expression<Func<DocumentPackageRecipientLinkEquityHolder, decimal>>>(),
                    Arg.Any<Expression<Func<EquityHolderDataContainer, decimal>>>(),
                    Arg.Any<Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, decimal>>>(),
                    Arg.Do<Expression<Func<DocumentPackageRecipientLinkEquityHolder, DOCUMENT_ENVELOPE_RCPT_LINK, EquityHolderDataContainer, LinkedEquityHolderEnvelopeDTO>>>(x => selector = x))
                    .Returns(new List<LinkedEquityHolderEnvelopeDTO>().AsQueryable());

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<EMS_EQUITYHOLDER, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector()
                    .Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetEquityHolderDynamicRecipientValidations(companyId, packageId))
                    .DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations())
                    .DoNotCallBase();
                uut.GetEquityHolderDynamicRecipientValidations(companyId, packageId).Returns(dynValidations);
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                (int filterCount, List<LinkedEquityHolderEnvelopeDTO> envelopes) result = uut.GetEquityHolderEnvelopesByEquityHolder(companyId, packageId, pageSize, page, filters, sortDTO);

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(prl, erl, entity).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedEquityHolderEnvelopeDTOData.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedEquityHolderEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedEquityHolderEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedEquityHolderEnvelopeDTO>))]
            internal void Should_Filter(FilterData<LinkedEquityHolderEnvelopeDTO> filterData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedEquityHolderEnvelopeDTO> result = uut.FilterAndSort(filterData.Data.AsQueryable(), filterData.Filter, null);

                // Assert
                result.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedEquityHolderEnvelopeDTOData.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedEquityHolderEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedEquityHolderEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedEquityHolderEnvelopeDTO>))]
            internal void Should_Sort(SortData<LinkedEquityHolderEnvelopeDTO> sortData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedEquityHolderEnvelopeDTO> result = uut.FilterAndSort(sortData.Data.AsQueryable(), null, sortData.SortDTO);

                // Assert
                result.Should().BeEquivalentTo(sortData.Expecation);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedGrantsEnvelopesByGrant
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByGrant.Should_SelectData_StockOption), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByGrant))]
            public void Should_SelectData_StockOption(DocumentPackageRecipientLinkStockOption prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, BS__EMS_OPTION_GRANT entity, LinkedGrantEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                int pageSize = 3;
                int page = 4;
                Dictionary<string, List<string>> filters = null;
                SortDTO sortDTO = null;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<BS__EMS_OPTION_GRANT>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IGrantDal grantDal = Substitute.For<IGrantDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.BS__EMS_OPTION_GRANTS, new List<BS__EMS_OPTION_GRANT>())
                    .WithMockData(x => x.EMS_RS_AWARDS, new List<EMS_RS_AWARD>())
                    .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>() {
                            new BS__LOOKUP_VALUE()
                            {
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = (int)LookupCategory.GrantPackageCode,
                                LOOKUPID = entity.GRANTPACKAGECODEID ?? 100000,
                                VALUE = expected.GrantPackageCode
                            }
                    });

                grantDal.StockOptionAwardTypeSelector().Returns(x => expected.GrantType);
                grantDal.StockOptionGrantStatusString().Returns((x1, x2) => expected.GrantStatus);
                grantDal.RsAwardAwardTypeSelector().Returns(x => "");
                grantDal.RsAwardGrantStatusString().Returns((x1, x2) => "");

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal,
                    grantDal: grantDal);

                uut.GetStockOptionDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, BS__EMS_OPTION_GRANT>>>()).Returns(dynValidations);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetStockOptionDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, BS__EMS_OPTION_GRANT>>>())).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                var result = uut.GetLinkedGrantsEnvelopesByGrantSelector(companyId, packageId);

                // Assert
                result.Should().NotBeNull();
                result.Compile()(prl, erl, entity, null, RecipientLinkType.StockOption, default).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByGrant.Should_SelectData_RsAward), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByGrant))]
            public void Should_SelectData_RsAward(DocumentPackageRecipientLinkStockOption prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_RS_AWARD entity, LinkedGrantEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<EMS_RS_AWARD>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IGrantDal grantDal = Substitute.For<IGrantDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.BS__EMS_OPTION_GRANTS, new List<BS__EMS_OPTION_GRANT>())
                    .WithMockData(x => x.EMS_RS_AWARDS, new List<EMS_RS_AWARD>())
                    .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>() {
                            new BS__LOOKUP_VALUE()
                            {
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = (int)LookupCategory.GrantPackageCode,
                                LOOKUPID = entity.GRANTPACKAGECODEID ?? 100000,
                                VALUE = expected.GrantPackageCode
                            }
                    });

                grantDal.StockOptionAwardTypeSelector().Returns(x => "");
                grantDal.StockOptionGrantStatusString().Returns((x1, x2) => "");
                grantDal.RsAwardAwardTypeSelector().Returns(x => expected.GrantType);
                grantDal.RsAwardGrantStatusString().Returns((x1, x2) => expected.GrantStatus);

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal,
                    grantDal: grantDal);

                uut.GetRsAwardDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<EMS_RS_AWARD, EMS_RS_AWARD>>>()).Returns(dynValidations);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<EMS_RS_AWARD, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetRsAwardDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<EMS_RS_AWARD, EMS_RS_AWARD>>>())).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                var result = uut.GetLinkedGrantsEnvelopesByGrantSelector(companyId, packageId);

                // Assert
                result.Should().NotBeNull();
                result.Compile()(prl, erl, null, entity, RecipientLinkType.RsAward, default).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedGrantEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedGrantEnvelopeDTO>))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedGrantEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedGrantEnvelopeDTO>))]
            internal void Should_Filter(FilterData<LinkedGrantEnvelopeDTO> filterData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedGrantEnvelopeDTO> result = uut.FilterAndSort(filterData.Data.AsQueryable(), filterData.Filter, null);

                // Assert
                result.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedGrantEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedGrantEnvelopeDTO>))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedGrantEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedGrantEnvelopeDTO>))]
            internal void Should_Sort(SortData<LinkedGrantEnvelopeDTO> sortData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedGrantEnvelopeDTO> result = uut.FilterAndSort(sortData.Data.AsQueryable(), null, sortData.SortDTO);

                // Assert
                result.Should().BeEquivalentTo(sortData.Expecation);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedGrantsEnvelopesByPlan
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByPlan.Should_SelectData_StockOption), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByPlan))]
            public void Should_SelectData_StockOption(DocumentPackageRecipientLinkPlan prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, BS__EMS_OPTION_GRANT entity, LinkedPlanEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<BS__EMS_OPTION_GRANT>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IGrantDal grantDal = Substitute.For<IGrantDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.BS__EMS_OPTION_GRANTS, new List<BS__EMS_OPTION_GRANT>())
                    .WithMockData(x => x.EMS_RS_AWARDS, new List<EMS_RS_AWARD>())
                    .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>() {
                            new BS__LOOKUP_VALUE()
                            {
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = (int)LookupCategory.GrantPackageCode,
                                LOOKUPID = entity.GRANTPACKAGECODEID ?? 100000,
                                VALUE = expected.GrantPackageCode
                            }
                    })
                    .WithMockData(x => x.BS__EMS_STOCK_OPTION_PLANS, new List<BS__EMS_STOCK_OPTION_PLAN>())
                    ;

                grantDal.StockOptionAwardTypeSelector().Returns(x => expected.GrantType);
                grantDal.StockOptionGrantStatusString().Returns((x1, x2) => expected.GrantStatus);
                grantDal.RsAwardAwardTypeSelector().Returns(x => "");
                grantDal.RsAwardGrantStatusString().Returns((x1, x2) => "");

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal,
                    grantDal: grantDal);

                uut.GetStockOptionDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, BS__EMS_OPTION_GRANT>>>()).Returns(dynValidations);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetStockOptionDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, BS__EMS_OPTION_GRANT>>>())).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                var result = uut.GetLinkedGrantsEnvelopesByPlanSelector(companyId, packageId);

                // Assert
                result.Should().NotBeNull();
                result.Compile()(prl, erl, entity, null, RecipientLinkType.StockOption, default).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByPlan.Should_SelectData_RsAward), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByPlan))]
            public void Should_SelectData_RsAward(DocumentPackageRecipientLinkPlan prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_RS_AWARD entity, LinkedPlanEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<EMS_RS_AWARD>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IGrantDal grantDal = Substitute.For<IGrantDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.BS__EMS_OPTION_GRANTS, new List<BS__EMS_OPTION_GRANT>())
                    .WithMockData(x => x.EMS_RS_AWARDS, new List<EMS_RS_AWARD>())
                    .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>() {
                            new BS__LOOKUP_VALUE()
                            {
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = (int)LookupCategory.GrantPackageCode,
                                LOOKUPID = entity.GRANTPACKAGECODEID ?? 100000,
                                VALUE = expected.GrantPackageCode
                            }
                    })
                    .WithMockData(x => x.BS__EMS_STOCK_OPTION_PLANS, new List<BS__EMS_STOCK_OPTION_PLAN>())
                    ;

                grantDal.StockOptionAwardTypeSelector().Returns(x => "");
                grantDal.StockOptionGrantStatusString().Returns((x1, x2) => "");
                grantDal.RsAwardAwardTypeSelector().Returns(x => expected.GrantType);
                grantDal.RsAwardGrantStatusString().Returns((x1, x2) => expected.GrantStatus);

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal,
                    grantDal: grantDal);

                uut.GetRsAwardDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<EMS_RS_AWARD, EMS_RS_AWARD>>>()).Returns(dynValidations);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<EMS_RS_AWARD, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetRsAwardDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<EMS_RS_AWARD, EMS_RS_AWARD>>>())).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                var result = uut.GetLinkedGrantsEnvelopesByPlanSelector(companyId, packageId);

                // Assert
                result.Should().NotBeNull();
                result.Compile()(prl, erl, null, entity, RecipientLinkType.RsAward, default).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedPlanEnvelopeDTOData.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedPlanEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedPlanEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedPlanEnvelopeDTO>))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedPlanEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedPlanEnvelopeDTO>))]
            internal void Should_Filter(FilterData<LinkedPlanEnvelopeDTO> filterData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedGrantEnvelopeDTO> result = uut.FilterAndSort(filterData.Data.AsQueryable(), filterData.Filter, null);

                // Assert
                result.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedPlanEnvelopeDTOData.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedPlanEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedPlanEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedPlanEnvelopeDTO>))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedPlanEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedPlanEnvelopeDTO>))]
            internal void Should_Sort(SortData<LinkedPlanEnvelopeDTO> sortData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedGrantEnvelopeDTO> result = uut.FilterAndSort(sortData.Data.AsQueryable(), null, sortData.SortDTO);

                // Assert
                result.Should().BeEquivalentTo(sortData.Expecation);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedGrantsEnvelopesByGrantPackageCode
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByGrantPackageCode.Should_SelectData_StockOption), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByGrantPackageCode))]
            public void Should_SelectData_StockOption(DocumentPackageRecipientLinkGrantPackageCode prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, BS__EMS_OPTION_GRANT entity, LinkedGrantPackageCodeEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<BS__EMS_OPTION_GRANT>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IGrantDal grantDal = Substitute.For<IGrantDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.BS__EMS_OPTION_GRANTS, new List<BS__EMS_OPTION_GRANT>())
                    .WithMockData(x => x.EMS_RS_AWARDS, new List<EMS_RS_AWARD>())
                    .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>() {
                            new BS__LOOKUP_VALUE()
                            {
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = (int)LookupCategory.GrantPackageCode,
                                LOOKUPID = entity.GRANTPACKAGECODEID ?? 100000,
                                VALUE = expected.GrantPackageCode
                            }
                    })
                    .WithMockData(x => x.BS__EMS_STOCK_OPTION_PLANS, new List<BS__EMS_STOCK_OPTION_PLAN>())
                    ;

                grantDal.StockOptionAwardTypeSelector().Returns(x => expected.GrantType);
                grantDal.StockOptionGrantStatusString().Returns((x1, x2) => expected.GrantStatus);
                grantDal.RsAwardAwardTypeSelector().Returns(x => "");
                grantDal.RsAwardGrantStatusString().Returns((x1, x2) => "");

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal,
                    grantDal: grantDal);

                uut.GetStockOptionDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, BS__EMS_OPTION_GRANT>>>()).Returns(dynValidations);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetStockOptionDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<BS__EMS_OPTION_GRANT, BS__EMS_OPTION_GRANT>>>())).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                var result = uut.GetLinkedGrantsEnvelopesByPlanSelector(companyId, packageId);

                // Assert
                result.Should().NotBeNull();
                result.Compile()(prl, erl, entity, null, RecipientLinkType.StockOption, default).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByGrantPackageCode.Should_SelectData_RsAward), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedGrantsEnvelopesByGrantPackageCode))]
            public void Should_SelectData_RsAward(DocumentPackageRecipientLinkGrantPackageCode prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_RS_AWARD entity, LinkedGrantPackageCodeEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<EMS_RS_AWARD>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IGrantDal grantDal = Substitute.For<IGrantDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.BS__EMS_OPTION_GRANTS, new List<BS__EMS_OPTION_GRANT>())
                    .WithMockData(x => x.EMS_RS_AWARDS, new List<EMS_RS_AWARD>())
                    .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>() {
                            new BS__LOOKUP_VALUE()
                            {
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = (int)LookupCategory.GrantPackageCode,
                                LOOKUPID = entity.GRANTPACKAGECODEID ?? 100000,
                                VALUE = expected.GrantPackageCode
                            }
                    })
                    .WithMockData(x => x.BS__EMS_STOCK_OPTION_PLANS, new List<BS__EMS_STOCK_OPTION_PLAN>())
                    ;

                grantDal.StockOptionAwardTypeSelector().Returns(x => "");
                grantDal.StockOptionGrantStatusString().Returns((x1, x2) => "");
                grantDal.RsAwardAwardTypeSelector().Returns(x => expected.GrantType);
                grantDal.RsAwardGrantStatusString().Returns((x1, x2) => expected.GrantStatus);

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal,
                    grantDal: grantDal);

                uut.GetRsAwardDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<EMS_RS_AWARD, EMS_RS_AWARD>>>()).Returns(dynValidations);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<EMS_RS_AWARD, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetRsAwardDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<EMS_RS_AWARD, EMS_RS_AWARD>>>())).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                var result = uut.GetLinkedGrantsEnvelopesByPlanSelector(companyId, packageId);

                // Assert
                result.Should().NotBeNull();
                result.Compile()(prl, erl, null, entity, RecipientLinkType.RsAward, default).Should().BeEquivalentTo(expected);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedCompanyContactsEnvelopesByDistributionGroup
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedCompanyContactsEnvelopesByDistributionGroup.Should_SelectData), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedCompanyContactsEnvelopesByDistributionGroup))]
            public void Should_SelectData(DocumentPackageRecipientLinkDistributionGroup prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, COMPANY_CONTACT entity, LinkedDistributionGroupEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                int pageSize = 3;
                int page = 4;
                Dictionary<string, List<string>> filters = null;
                SortDTO sortDTO = null;
                var eqhDataContainers = new List<EquityHolderDataContainer>();
                Expression<Func<DocumentPackageRecipientLinkDistributionGroup, DOCUMENT_ENVELOPE_RCPT_LINK, COMPANY_CONTACT_DISTGROUP, LinkedDistributionGroupEnvelopeDTO>> selector = null;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<COMPANY_CONTACT>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();

                if (entity.EquityHolder != null)
                {
                    eqhDataContainers.Add(new EquityHolderDataContainer()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = entity.EquityHolder.EQUITYHOLDERID
                        },
                        JobTitle = new EMS_EQUITYHOLDER_LOOKUP_CATEG()
                        {
                            BS__LOOKUP_VALUE = new BS__LOOKUP_VALUE()
                            {
                                VALUE = expected.Title
                            }
                        }
                    });
                }

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.GetEquityHolderDataContainers(companyId).Returns(eqhDataContainers.AsQueryable());
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.COMPANY_CONTACT_DISTGROUP, new List<COMPANY_CONTACT_DISTGROUP>())
                    ;

                documentManagementDal.QueryEnvelopeDatas(packageId, companyId,
                    Arg.Do<RecipientLinkType[]>(x => x.Should().Contain(RecipientLinkType.CompanyContact)),
                    Arg.Any<IQueryable<DocumentPackageRecipientLinkDistributionGroup>>(),
                    Arg.Any<IQueryable<COMPANY_CONTACT_DISTGROUP>>(),
                    Arg.Any<Expression<Func<DocumentPackageRecipientLinkDistributionGroup, decimal>>>(),
                    Arg.Any<Expression<Func<COMPANY_CONTACT_DISTGROUP, decimal>>>(),
                    Arg.Any<Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, decimal>>>(),
                    Arg.Any<Expression<Func<COMPANY_CONTACT_DISTGROUP, decimal>>>(),
                    Arg.Do<Expression<Func<DocumentPackageRecipientLinkDistributionGroup, DOCUMENT_ENVELOPE_RCPT_LINK, COMPANY_CONTACT_DISTGROUP, LinkedDistributionGroupEnvelopeDTO>>>(x => selector = x))
                    .Returns(new List<LinkedDistributionGroupEnvelopeDTO>().AsQueryable());

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<COMPANY_CONTACT, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector()
                    .Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetCompanyContactDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<COMPANY_CONTACT, COMPANY_CONTACT>>>()))
                    .DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations())
                    .DoNotCallBase();
                uut.GetCompanyContactDynamicRecipientValidations(companyId, packageId, Arg.Any<Expression<Func<COMPANY_CONTACT, COMPANY_CONTACT>>>())
                    .Returns(dynValidations);
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                uut.GetLinkedCompanyContactsEnvelopesByDistributionGroup(companyId, packageId, pageSize, page, filters, sortDTO);

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(prl, erl, new COMPANY_CONTACT_DISTGROUP() { CompanyContact = entity }).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedDistributionGroupEnvelopeDTOData.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedDistributionGroupEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedDistributionGroupEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedDistributionGroupEnvelopeDTO>))]
            internal void Should_Filter(FilterData<LinkedDistributionGroupEnvelopeDTO> filterData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedDistributionGroupEnvelopeDTO> result = uut.FilterAndSort(filterData.Data.AsQueryable(), filterData.Filter, null);

                // Assert
                result.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedDistributionGroupEnvelopeDTOData.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedDistributionGroupEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedDistributionGroupEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedDistributionGroupEnvelopeDTO>))]
            internal void Should_Sort(SortData<LinkedDistributionGroupEnvelopeDTO> sortData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedDistributionGroupEnvelopeDTO> result = uut.FilterAndSort(sortData.Data.AsQueryable(), null, sortData.SortDTO);

                // Assert
                result.Should().BeEquivalentTo(sortData.Expecation);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        /// This unit test class also serves to test <see cref="DocumentManagementRepositor.GetLinkedTransactionsEnvelopesByGrantPackageCode"/> and
        /// <see cref="DocumentManagementRepositor.GetLinkedTransactionsEnvelopesByPlan"/> since they use the same selector. Remainder of queries need
        /// to be integration tested to be meaningful
        public class GetLinkedTransactionEnvelopesByTransaction
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedTransactionEnvelopesByTransaction.Should_SelectData_StockOptionExercise), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedTransactionEnvelopesByTransaction))]
            public void Should_SelectData_StockOptionExercise(DocumentPackageRecipientLinkExercise prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, BS__EMS_STOCK_OPTION_EXERCISE entity, LinkedTransactionEnvelopeDTO expected)
            {
                this.Should_SelectData(prl, erl, entity, expected, entity.BS__EMS_OPTION_GRANT.GRANTPACKAGECODEID);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedTransactionEnvelopesByTransaction.Should_SelectData_RsEvent), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedTransactionEnvelopesByTransaction))]
            public void Should_SelectData_RsAward(DocumentPackageRecipientLinkRsEvent prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_RS_TAXABLE_EVENT entity, LinkedTransactionEnvelopeDTO expected)
            {
                this.Should_SelectData(prl, erl, entity, expected, entity.EMS_RS_AWARD.GRANTPACKAGECODEID);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedTransactionEnvelopesByTransaction.Should_SelectData_PIU), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedTransactionEnvelopesByTransaction))]
            public void Should_SelectData_PIU(DocumentPackageRecipientLinkPIURepurchase prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_STOCK_REPURCHASE entity, LinkedTransactionEnvelopeDTO expected)
            {
                this.Should_SelectData(prl, erl, entity, expected, entity.EMS_RS_AWARD.GRANTPACKAGECODEID);
            }

            private void Should_SelectData<T>(DOCUMENT_PKG_RCPT_LINK prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, T entity, LinkedTransactionEnvelopeDTO expected, decimal? grantPackageCodeId)
                where T : class
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IGrantDal grantDal = Substitute.For<IGrantDal>();
                ITransactionDal transactionDal = Substitute.For<ITransactionDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());
                equityHolderQueryFactory.GetEquityHolderLocationSelector().Returns((eqh, loc, asof) => eqh.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));
                oracleFunctions.F_REGEXP_INSTR.Returns((x1, x2) => Regex.IsMatch(x1, x2) ? 1 : -1);

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.BS__EMS_OPTION_GRANTS, new List<BS__EMS_OPTION_GRANT>())
                    .WithMockData(x => x.EMS_RS_AWARDS, new List<EMS_RS_AWARD>())
                    .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>() {
                        new BS__LOOKUP_VALUE()
                        {
                            COMPANYID = companyId,
                            LOOKUPCATEGORYID = (int)LookupCategory.GrantPackageCode,
                            LOOKUPID = grantPackageCodeId ?? 100000,
                            VALUE = expected.GrantPackageCode
                        }
                    })
                    .WithMockData(x => x.BS__EMS_STOCK_OPTION_EXERCISES, new List<BS__EMS_STOCK_OPTION_EXERCISE>())
                    .WithMockData(x => x.EMS_RS_TAXABLE_EVENTS, new List<EMS_RS_TAXABLE_EVENT>())
                    .WithMockData(x => x.EMS_STOCK_REPURCHASES, new List<EMS_STOCK_REPURCHASE>())
                    ;

                grantDal.StockOptionAwardTypeSelector().Returns(x => entity is BS__EMS_STOCK_OPTION_EXERCISE ? expected.GrantType : null);
                grantDal.StockOptionGrantStatusString().Returns((x1, x2) => entity is BS__EMS_STOCK_OPTION_EXERCISE ? expected.GrantStatus : null);
                grantDal.RsAwardAwardTypeSelector().Returns(x => entity is EMS_RS_TAXABLE_EVENT || entity is EMS_STOCK_REPURCHASE ? expected.GrantType : null);
                grantDal.RsAwardGrantStatusString().Returns((x1, x2) => entity is EMS_RS_TAXABLE_EVENT || entity is EMS_STOCK_REPURCHASE ? expected.GrantStatus : null);

                transactionDal.StockOptionExerciseStatusSelector().Returns((BS__EMS_STOCK_OPTION_EXERCISE x) => entity is BS__EMS_STOCK_OPTION_EXERCISE ? expected.TransactionStatus : null);
                transactionDal.StockOptionTransactionTypeSelector().Returns((BS__EMS_STOCK_OPTION_EXERCISE x) => entity is BS__EMS_STOCK_OPTION_EXERCISE ? expected.TransactionType : null);
                transactionDal.RsEventTransactionTypeSelector().Returns((EMS_RS_TAXABLE_EVENT x) => entity is EMS_RS_TAXABLE_EVENT ? expected.TransactionType : null);
                transactionDal.PiuRepurchaseTransactionTypeSelector().Returns((EMS_STOCK_REPURCHASE x) => entity is EMS_STOCK_REPURCHASE ? expected.TransactionType : null);

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal,
                    grantDal: grantDal,
                    transactionDal: transactionDal);
                uut.WhenForAnyArgs(x => x.GetStockOptionExerciseDynamicRecipientValidations(companyId, packageId)).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetRsTaxableEventDynamicRecipientValidations(companyId, packageId)).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStockRepurchaseDynamicRecipientValidations(companyId, packageId)).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusSelector(companyId, packageId,
                  Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<BS__EMS_STOCK_OPTION_EXERCISE>>>(),
                  staticValidations,
                  Arg.Any<Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>>>()))
              .DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusSelector(companyId, packageId,
                  Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<EMS_RS_TAXABLE_EVENT>>>(),
                  staticValidations,
                  Arg.Any<Expression<Func<EMS_RS_TAXABLE_EVENT, string>>>()))
              .DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusSelector(companyId, packageId,
                  Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<EMS_STOCK_REPURCHASE>>>(),
                  staticValidations,
                  Arg.Any<Expression<Func<EMS_STOCK_REPURCHASE, string>>>()))
              .DoNotCallBase();
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                if (entity is BS__EMS_STOCK_OPTION_EXERCISE)
                {
                    var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<BS__EMS_STOCK_OPTION_EXERCISE>>();
                    uut.GetEnvelopeStatusSelector(companyId, packageId,
                        dynValidations,
                        staticValidations,
                        Arg.Any<Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>>>())
                        .Returns((x1, x2, x3) => expected.Status);
                    uut.GetStockOptionExerciseDynamicRecipientValidations(companyId, packageId).Returns(dynValidations);
                }
                else if (entity is EMS_RS_TAXABLE_EVENT)
                {
                    var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<EMS_RS_TAXABLE_EVENT>>();
                    uut.GetEnvelopeStatusSelector(companyId, packageId,
                        dynValidations,
                        staticValidations,
                        Arg.Any<Expression<Func<EMS_RS_TAXABLE_EVENT, string>>>())
                        .Returns((x1, x2, x3) => expected.Status);
                    uut.GetRsTaxableEventDynamicRecipientValidations(companyId, packageId).Returns(dynValidations);
                }
                else if (entity is EMS_STOCK_REPURCHASE)
                {
                    var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<EMS_STOCK_REPURCHASE>>();
                    uut.GetEnvelopeStatusSelector(companyId, packageId,
                        dynValidations,
                        staticValidations,
                        Arg.Any<Expression<Func<EMS_STOCK_REPURCHASE, string>>>())
                        .Returns((x1, x2, x3) => expected.Status);
                    uut.GetStockRepurchaseDynamicRecipientValidations(companyId, packageId).Returns(dynValidations);
                }
                uut.GetStaticRecipientValidations().Returns(staticValidations);
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);

                // Act
                var result = uut.GetLinkedTransactionEnvelopesByTransactionSelector(companyId, packageId);

                // Assert
                result.Should().NotBeNull();
                if (entity is BS__EMS_STOCK_OPTION_EXERCISE exer)
                {
                    result.Compile()(prl, erl, exer, null, null, RecipientLinkType.Exercise).Should().BeEquivalentTo(expected);
                }
                else if (entity is EMS_RS_TAXABLE_EVENT rstax)
                {
                    result.Compile()(prl, erl, null, rstax, null, RecipientLinkType.RsEvent).Should().BeEquivalentTo(expected);
                }
                else if (entity is EMS_STOCK_REPURCHASE piu)
                {
                    result.Compile()(prl, erl, null, null, piu, RecipientLinkType.PIURepurchase).Should().BeEquivalentTo(expected);
                }
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedTransactionEnvelopeDTOData.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedTransactionEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedTransactionEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedTransactionEnvelopeDTO>))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedTransactionEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedTransactionEnvelopeDTO>))]
            internal void Should_Filter(FilterData<LinkedTransactionEnvelopeDTO> filterData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedTransactionEnvelopeDTO> result = uut.FilterAndSort(filterData.Data.AsQueryable(), filterData.Filter, null);

                // Assert
                result.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedTransactionEnvelopeDTOData.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedTransactionEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedTransactionEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedGrantEnvelopeDTOData<LinkedTransactionEnvelopeDTO>))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedTransactionEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedTransactionEnvelopeDTO>))]
            internal void Should_Sort(SortData<LinkedTransactionEnvelopeDTO> sortData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedTransactionEnvelopeDTO> result = uut.FilterAndSort(sortData.Data.AsQueryable(), null, sortData.SortDTO);

                // Assert
                result.Should().BeEquivalentTo(sortData.Expecation);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance
        {
            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance.Should_SelectData), MemberType = typeof(DocumentManagementRepositoryTestData.GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance))]
            public void Should_SelectData(DocumentPackageRecipientLinkGrantPackageCode prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_SEEDCAPITAL_SECURITY_ISSUE entity, LinkedSeedCapitalIssuanceEnvelopeDTO expected)
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                int pageSize = 3;
                int page = 4;
                Dictionary<string, List<string>> filters = null;
                SortDTO sortDTO = null;
                Expression<Func<DocumentPackageRecipientLinkGrantPackageCode, DOCUMENT_ENVELOPE_RCPT_LINK, EMS_SEEDCAPITAL_SECURITY_ISSUE, LinkedSeedCapitalIssuanceEnvelopeDTO>> selector = null;
                var dynValidations = new List<DocumentManagementRepository.DynamicValidationContainer<EMS_SEEDCAPITAL_SECURITY_ISSUE>>();
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IEquityHolderQueryFactory equityHolderQueryFactory = Substitute.For<IEquityHolderQueryFactory>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();

                equityHolderQueryFactory.DisplayNameSelector().Returns(x => $"{x.LASTNAME}, {x.FIRSTNAME} {x.MIDDLENAME}".Trim());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));

                oracleContext.WithMockData(x => x.DOCUMENT_PKG_RCPT_LINKS, new List<DOCUMENT_PKG_RCPT_LINK>())
                    .WithMockData(x => x.EMS_SEEDCAPITAL_SEC_ISSUE, new List<EMS_SEEDCAPITAL_SECURITY_ISSUE>())
                    .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>() {
                        new BS__LOOKUP_VALUE()
                        {
                            COMPANYID = companyId,
                            LOOKUPCATEGORYID = (int)LookupCategory.GrantPackageCode,
                            LOOKUPID = entity.GRANTPKGCODE ?? 100000,
                            VALUE = expected.GrantPackageCode
                        }
                    })
                    ;

                documentManagementDal.QueryEnvelopeDatas(packageId,
                    companyId,
                    Arg.Do<RecipientLinkType[]>(x => x.Should().Contain(RecipientLinkType.SeedCapitalIssue)),
                    Arg.Any<IQueryable<DocumentPackageRecipientLinkGrantPackageCode>>(),
                    Arg.Any<IQueryable<EMS_SEEDCAPITAL_SECURITY_ISSUE>>(),
                    Arg.Any<Expression<Func<DocumentPackageRecipientLinkGrantPackageCode, decimal?>>>(),
                    Arg.Any<Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, decimal?>>>(),
                    Arg.Any<Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, decimal>>>(),
                    Arg.Any<Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, decimal>>>(),
                    Arg.Do<Expression<Func<DocumentPackageRecipientLinkGrantPackageCode, DOCUMENT_ENVELOPE_RCPT_LINK, EMS_SEEDCAPITAL_SECURITY_ISSUE, LinkedSeedCapitalIssuanceEnvelopeDTO>>>(x => selector = x))
                    .Returns(new List<LinkedSeedCapitalIssuanceEnvelopeDTO>().AsQueryable());

                DocumentManagementRepository uut = CreateUUTForParts(equityHolderQueryFactory: equityHolderQueryFactory,
                    oracleFunctions: oracleFunctions,
                    databaseContext: oracleContext,
                    documentManagementDal: documentManagementDal);
                // DEV NOTE: Actual envelope status selector is tested in different methods. Because we are mocking the expected methods
                // that return validators, we can assert that this method is called with the returned data and be confident that
                // the validation tests will be accurate for getting envelope status
                uut.GetEnvelopeStatusSelector(companyId, packageId,
                    dynValidations,
                    staticValidations,
                    Arg.Any<Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, string>>>())
                    .Returns((x1, x2, x3) => expected.Status);
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, _) => expected.StatusDate);
                uut.WhenForAnyArgs(x => x.GetSeedCapitalSecurityIssueDynamicRecipientValidations(companyId, packageId)).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.GetSeedCapitalSecurityIssueDynamicRecipientValidations(companyId, packageId).Returns(dynValidations);
                uut.GetStaticRecipientValidations().Returns(staticValidations);

                // Act
                uut.GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance(companyId, packageId, pageSize, page, filters, sortDTO);

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(prl, erl, entity).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedSeedCapitalIssuanceEnvelopeDTOData.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedSeedCapitalIssuanceEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedSeedCapitalIssuanceEnvelopeDTO>.Should_Filter), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedSeedCapitalIssuanceEnvelopeDTO>))]
            internal void Should_Filter(FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO> filterData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedSeedCapitalIssuanceEnvelopeDTO> result = uut.FilterAndSort(filterData.Data.AsQueryable(), filterData.Filter, null);

                // Assert
                result.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedSeedCapitalIssuanceEnvelopeDTOData.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedSeedCapitalIssuanceEnvelopeDTOData))]
            [MemberData(nameof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedSeedCapitalIssuanceEnvelopeDTO>.Should_Sort), MemberType = typeof(DocumentManagementRepositoryTestData.LinkedRecipientEnvelopeDTOData<LinkedSeedCapitalIssuanceEnvelopeDTO>))]
            internal void Should_Sort(SortData<LinkedSeedCapitalIssuanceEnvelopeDTO> sortData)
            {
                // Arrange
                // Act
                DocumentManagementRepository uut = CreateUUT();
                IQueryable<LinkedSeedCapitalIssuanceEnvelopeDTO> result = uut.FilterAndSort(sortData.Data.AsQueryable(), null, sortData.SortDTO);

                // Assert
                result.Should().BeEquivalentTo(sortData.Expecation);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLinkedNoneEnvelopes
        {
            [Fact]
            public void ShouldReturnSingleWhenNoEnvelopes()
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                DateTimeOffset? statusDate = null;
                EnvelopeStatus status = EnvelopeStatus.Pending;
                var package = new DocumentPackageSignature()
                {
                    DOCUMENTPACKAGEID = packageId,
                    COMPANYID = companyId,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                };
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();

                documentManagementDal.GetPackages(companyId).Returns(new List<DOCUMENT_PACKAGE>() { package }.AsQueryable());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));

                DocumentManagementRepository uut = CreateUUTForParts(documentManagementDal: documentManagementDal, oracleFunctions: oracleFunctions);
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusDateSelector()).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusSelector(companyId, packageId, Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<string>>>(), staticValidations, Arg.Any<Expression<Func<string, string>>>()))
                    .DoNotCallBase();
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, x6) => statusDate);
                uut.GetStaticRecipientValidations().Returns(staticValidations);
                uut.GetEnvelopeStatusSelector(companyId, packageId, Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<string>>>(), staticValidations, Arg.Any<Expression<Func<string, string>>>())
                    .Returns((x1, x2, x3) => status);

                // Act
                (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) results = uut.GetLinkedNoneEnvelopes(companyId, packageId);

                // Assert
                results.Should()
                    .BeEquivalentTo((new List<LinkedRecipientEnvelopeDTO>()
                    {
                        new LinkedRecipientEnvelopeDTO()
                        {
                            DisplayName = null,
                            EntityId = packageId,
                            EnvelopeCode = null,
                            EnvelopeId = null,
                            EquityHolderCode = null,
                            FirstName = null,
                            LastName = null,
                            LinkType = null,
                            MiddleName = null,
                            Status = status,
                            StatusDate = statusDate
                        }
                    }, 1));
            }

            [Fact]
            public void ShouldReturnSingleWhenSingleEnvelopes()
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                int envelopeId = 3;
                DateTimeOffset? statusDate = null;
                EnvelopeStatus status = EnvelopeStatus.Pending;
                var package = new DocumentPackageSignature()
                {
                    DOCUMENTPACKAGEID = packageId,
                    COMPANYID = companyId,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                    {
                        new DOCUMENT_ENVELOPE()
                        {
                            DOCUMENTENVELOPEID = envelopeId,
                            DOCUMENTPACKAGEID = packageId,
                            EnvelopeStatus = EnvelopeStatus.Released,
                            DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                            {
                                COUNTER = 20
                            }
                        }
                    }
                };
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();

                documentManagementDal.GetPackages(companyId).Returns(new List<DOCUMENT_PACKAGE>() { package }.AsQueryable());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));

                DocumentManagementRepository uut = CreateUUTForParts(documentManagementDal: documentManagementDal, oracleFunctions: oracleFunctions);
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusDateSelector()).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusSelector(companyId, packageId, Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<string>>>(), staticValidations, Arg.Any<Expression<Func<string, string>>>()))
                    .DoNotCallBase();
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, x6) => statusDate);
                uut.GetStaticRecipientValidations().Returns(staticValidations);
                uut.GetEnvelopeStatusSelector(companyId, packageId, Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<string>>>(), staticValidations, Arg.Any<Expression<Func<string, string>>>())
                    .Returns((x1, x2, x3) => status);

                // Act
                (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) results = uut.GetLinkedNoneEnvelopes(companyId, packageId);

                // Assert
                // Because we are doing a full outer join in memory (with concrete types), we get duplicate records.
                // Verify all records are equivalent, and rely on db to do union as expected.
                results.pageData.Should().AllBeEquivalentTo(new LinkedRecipientEnvelopeDTO()
                {
                    DisplayName = null,
                    EntityId = packageId,
                    EnvelopeCode = "ENV-20",
                    EnvelopeId = envelopeId,
                    EquityHolderCode = null,
                    FirstName = null,
                    LastName = null,
                    LinkType = null,
                    MiddleName = null,
                    Status = EnvelopeStatus.Released,
                    StatusDate = statusDate
                });
                results.totalCount.Should().Be(2);
            }

            [Fact]
            public void ShouldReturnMultipleWhenVoidedEnvelopes()
            {
                // Arrange
                int companyId = 1;
                int packageId = 2;
                int envelopeId = 3;
                DateTimeOffset? statusDate = null;
                EnvelopeStatus status = EnvelopeStatus.Pending;
                var package = new DocumentPackageSignature()
                {
                    DOCUMENTPACKAGEID = packageId,
                    COMPANYID = companyId,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                    {
                        new DOCUMENT_ENVELOPE()
                        {
                            DOCUMENTENVELOPEID = envelopeId,
                            DOCUMENTPACKAGEID = packageId,
                            EnvelopeStatus = EnvelopeStatus.Voided,
                            DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                            {
                                COUNTER = 20
                            }
                        }
                    }
                };
                var staticValidations = new List<DocumentManagementRepository.StaticValidationContainer>();

                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();

                documentManagementDal.GetPackages(companyId).Returns(new List<DOCUMENT_PACKAGE>() { package }.AsQueryable());

                oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
                oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));

                DocumentManagementRepository uut = CreateUUTForParts(documentManagementDal: documentManagementDal, oracleFunctions: oracleFunctions);
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusDateSelector()).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetStaticRecipientValidations()).DoNotCallBase();
                uut.WhenForAnyArgs(x => x.GetEnvelopeStatusSelector(companyId, packageId, Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<string>>>(), staticValidations, Arg.Any<Expression<Func<string, string>>>()))
                    .DoNotCallBase();
                uut.GetEnvelopeStatusDateSelector().Returns((x1, x2, x3, x4, x5, x6) => statusDate);
                uut.GetStaticRecipientValidations().Returns(staticValidations);
                uut.GetEnvelopeStatusSelector(companyId, packageId, Arg.Any<List<DocumentManagementRepository.DynamicValidationContainer<string>>>(), staticValidations, Arg.Any<Expression<Func<string, string>>>())
                    .Returns((x1, x2, x3) => status);

                // Act
                (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) results = uut.GetLinkedNoneEnvelopes(companyId, packageId);

                // Assert
                results.Should()
                    .BeEquivalentTo((new List<LinkedRecipientEnvelopeDTO>()
                    {
                        new LinkedRecipientEnvelopeDTO()
                        {
                            DisplayName = null,
                            EntityId = packageId,
                            EnvelopeCode = null,
                            EnvelopeId = null,
                            EquityHolderCode = null,
                            FirstName = null,
                            LastName = null,
                            LinkType = null,
                            MiddleName = null,
                            Status = status,
                            StatusDate = null
                        },
                        new LinkedRecipientEnvelopeDTO()
                        {
                            DisplayName = null,
                            EntityId = packageId,
                            EnvelopeCode = "ENV-20",
                            EnvelopeId = envelopeId,
                            EquityHolderCode = null,
                            FirstName = null,
                            LastName = null,
                            LinkType = null,
                            MiddleName = null,
                            Status = EnvelopeStatus.Voided,
                            StatusDate = statusDate
                        }
                    }, 2));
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

        private static DocumentManagementRepository CreateUUTForParts(IOracleContext databaseContext = null,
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
            return Substitute.ForPartsOf<DocumentManagementRepository>(databaseContext, lookUpCategoryTranslator, communicationRepository, equityHolderQueryFactory,
                logger, notificationEnumTranslator, securityEnumTranslator, documentManagementDal, oracleFunctions,
                equityHolderEnumTranslator, contactInfoDal, grantDal, transactionDal, awardEnumTranslator);
        }
    }
}
