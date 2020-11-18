using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Migrations;
using EM.BusinessLogic.Services.Interfaces;
using EM.Entities;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Migrations;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.EntityTests.Repositories
{
    [Trait("TestCategory", "UnitTest")]
    public class DocumentManagementMigrationRepositoryTests
    {
        private const decimal companyId = 12;

        [Fact]
        public void MigrateCompanies_Should_NotThrow_IfNoMigrations()
        {
            // Arrange
            var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>();

            ILogger<DocumentManagementMigrationRepository> logger = Substitute.For<ILogger<DocumentManagementMigrationRepository>>();
            IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();

            migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                .Returns(migrationSchedules.AsQueryable());

            // Act
            DocumentManagementMigrationRepository uut = CreateUUT(logger: logger, migrationScheduleDal: migrationScheduleDal);
            Action a = () => uut.MigrateCompanies();

            // Assert
            a.Should().NotThrow();
        }

        [Fact]
        public void MigrateCompanies_Should_NotThrow_IfNoDocuments()
        {
            // Arrange
            var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
            {
               new MIG_MIGRATION_SCHEDULE()
               {
                   COMPANYID  = companyId,
                   MIGMIGRATIONSCHEDULEID = 112,
                   MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                   {
                       AllowRemigration = false,
                       MigrationDate = DateTimeOffset.Now.AddDays(-1)
                   }),
                   MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                   MIGSTATUS = MigrationStatus.Processing,
                   MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
               }
            };
            var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
            {

            };
            var existingPackages = new List<DOCUMENT_PACKAGE>()
            {

            };
            var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
            {

            };
            var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
            {

            };

            ILogger<DocumentManagementMigrationRepository> logger = Substitute.For<ILogger<DocumentManagementMigrationRepository>>();
            IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
            IOracleContext oracleContext = Substitute.For<IOracleContext>()
                .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>());

            migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                .Returns(migrationSchedules.AsQueryable());
            migrationScheduleDal.GetDocumentsForMigration(companyId)
                .Returns(documents.AsQueryable());
            migrationScheduleDal.GetMigratedPackages(companyId)
                .Returns(existingPackages.AsQueryable());
            migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                .Returns(existingPackageDocuments.AsQueryable());
            migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                .Returns(existingEnvelopes.AsQueryable());

            featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                .Returns(new IsFeatureEnabledResult(null, false, false, null));

            // Act
            DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                migrationScheduleDal: migrationScheduleDal,
                featureRepository: featureRepository,
                appMonitoringEventService: appMonitoringEventService,
                oracleContext: oracleContext);
            uut.MigrateCompanies();

            // Assert
            featureRepository.Received(1).EnableFeatureForCompany(FeatureCode.DocumentManagement, companyId);
        }

        [Fact]
        public void MigrateCompanies_Should_Migrate_OnlyIncluded()
        {
            // Arrange
            decimal docId = 111112;
            var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
            {
               new MIG_MIGRATION_SCHEDULE()
               {
                   COMPANYID  = companyId,
                   BS__EMS_COMPANY = new Entities.Companies.BS__EMS_COMPANY()
                   {
                       COMPANYID = companyId,
                       CLIENTCOMPANYID = "ccid",
                       COMPANYNAME = "company name",
                   },
                   MIGMIGRATIONSCHEDULEID = 112,
                   MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                   {
                       AllowRemigration = false,
                       MigrationDate = DateTimeOffset.Now.AddDays(-1),
                       IncludedDocuments = new List<decimal>(){docId }
                   }),
                   MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                   MIGSTATUS = MigrationStatus.Processing,
                   MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
               }
            };
            var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
            {
                new EMS_PARTICIPANT_DOCUMENT(){ DOCID = docId, COMPANYID = companyId, EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT(){PREFIX = "pre" } },
                new EMS_PARTICIPANT_DOCUMENT(){ DOCID = docId + 1, COMPANYID = companyId, EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT(){PREFIX = "pre" } },
            };
            var existingPackages = new List<DOCUMENT_PACKAGE>()
            {
            };
            var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
            {
            };
            var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
            {
            };

            TestLogger<DocumentManagementMigrationRepository> logger = new TestLogger<DocumentManagementMigrationRepository>();
            IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
            IDocumentRepository documentRepository = Substitute.For<IDocumentRepository>();
            IOracleContext oracleContext = Substitute.For<IOracleContext>()
                .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>())
                .WithMockSequence("seq_document_package", 1)
                .WithMockSequence("seq_document_package_recipient", 100)
                .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                .WithMockSequence("seq_mig_migrated_data", 300);

            migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                .Returns(migrationSchedules.AsQueryable());
            migrationScheduleDal.GetDocumentsForMigration(companyId)
                .Returns(documents.AsQueryable());
            migrationScheduleDal.GetMigratedPackages(companyId)
                .Returns(existingPackages.AsQueryable());
            migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                .Returns(existingPackageDocuments.AsQueryable());
            migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                .Returns(existingEnvelopes.AsQueryable());

            featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                .Returns(new IsFeatureEnabledResult(null, false, false, null));

            appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementMigrationEvent>())
                .Returns(Task.CompletedTask);

            documents.ForEach(d =>
            {
                documentRepository.GetDocumentById((int)companyId, (int)d.DOCID)
                    .Returns(new Document()
                    {
                        Id = (int)d.DOCID,
                        CompanyId = (int)companyId,
                        Links = new List<DocumentLink>()
                        {
                            new DocumentLink()
                            {
                                Id = 1112,
                                Type = "equityholder"
                            }
                        }
                    });
            });

            // Act
            DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                migrationScheduleDal: migrationScheduleDal,
                featureRepository: featureRepository,
                appMonitoringEventService: appMonitoringEventService,
                oracleContext: oracleContext,
                documentRepository: documentRepository);
            uut.MigrateCompanies();

            // Assert
            migrationSchedules[0].MIGSTATUS.Should().Be(MigrationStatus.Completed);
            oracleContext.DOCUMENT_PACKAGES.Should()
                .ContainSingle()
                .Which
                .DOCUMENT_PACKAGE_DOCUMENTS
                .Should()
                .ContainSingle()
                .Which
                .DOCID
                .Should()
                .Be(docId);
        }

        [Fact]
        public void MigrateCompanies_Should_NotMigrate_Excluded()
        {
            // Arrange
            decimal docId = 111112;
            var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
            {
               new MIG_MIGRATION_SCHEDULE()
               {
                   COMPANYID  = companyId,
                   BS__EMS_COMPANY = new Entities.Companies.BS__EMS_COMPANY()
                   {
                       COMPANYID = companyId,
                       CLIENTCOMPANYID = "ccid",
                       COMPANYNAME = "company name",
                   },
                   MIGMIGRATIONSCHEDULEID = 112,
                   MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                   {
                       AllowRemigration = false,
                       MigrationDate = DateTimeOffset.Now.AddDays(-1),
                       ExcludedDocuments = new List<decimal>(){ docId }
                   }),
                   MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                   MIGSTATUS = MigrationStatus.Processing,
                   MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
               }
            };
            var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
            {
                new EMS_PARTICIPANT_DOCUMENT(){ DOCID = docId, COMPANYID = companyId, EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT(){PREFIX = "pre" } },
                new EMS_PARTICIPANT_DOCUMENT(){ DOCID = docId + 1, COMPANYID = companyId, EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT(){PREFIX = "pre" } },
            };
            var existingPackages = new List<DOCUMENT_PACKAGE>()
            {

            };
            var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
            {

            };
            var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
            {

            };

            TestLogger<DocumentManagementMigrationRepository> logger = new TestLogger<DocumentManagementMigrationRepository>();
            IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
            IDocumentRepository documentRepository = Substitute.For<IDocumentRepository>();
            IOracleContext oracleContext = Substitute.For<IOracleContext>()
                .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>())
                .WithMockSequence("seq_document_package", 1)
                .WithMockSequence("seq_document_package_recipient", 100)
                .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                .WithMockSequence("seq_mig_migrated_data", 300);

            migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                .Returns(migrationSchedules.AsQueryable());
            migrationScheduleDal.GetDocumentsForMigration(companyId)
                .Returns(documents.AsQueryable());
            migrationScheduleDal.GetMigratedPackages(companyId)
                .Returns(existingPackages.AsQueryable());
            migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                .Returns(existingPackageDocuments.AsQueryable());
            migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                .Returns(existingEnvelopes.AsQueryable());

            featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                .Returns(new IsFeatureEnabledResult(null, false, false, null));

            appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementMigrationEvent>())
                .Returns(Task.CompletedTask);

            documents.ForEach(d =>
            {
                documentRepository.GetDocumentById((int)companyId, (int)d.DOCID)
                    .Returns(new Document()
                    {
                        Id = (int)d.DOCID,
                        CompanyId = (int)companyId,
                        Links = new List<DocumentLink>()
                        {
                            new DocumentLink()
                            {
                                Id = 1112,
                                Type = "equityholder"
                            }
                        }
                    });
            });

            // Act
            DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                migrationScheduleDal: migrationScheduleDal,
                featureRepository: featureRepository,
                appMonitoringEventService: appMonitoringEventService,
                oracleContext: oracleContext,
                documentRepository: documentRepository);
            uut.MigrateCompanies();

            // Assert
            migrationSchedules[0].MIGSTATUS.Should().Be(MigrationStatus.Completed);
            oracleContext.DOCUMENT_PACKAGES.Should()
                .ContainSingle()
                .Which
                .DOCUMENT_PACKAGE_DOCUMENTS
                .Should()
                .ContainSingle()
                .Which
                .DOCID
                .Should()
                .Be(docId + 1);
        }

        [Trait("TestCategory", "UnitTest")]
        public class StandAlonePackages
        {
            [Fact]
            public void MigrateCompanies_Should_Migrate_StandAlonePackages_EquityHolder()
                => this.MigrateCompanies_Should_Migrate_StandAlonePackages(new EMS_PARTICIPANT_DOCUMENT_LINK()
                {
                    DOCID = 11112
                },
                new Document()
                {
                    Id = 11112,
                    DocumentName = "eqh document",
                    EffectiveDate = DateTime.Now.AddDays(-10),
                    CompanyId = (int)companyId,
                    Links = new List<DocumentLink>()
                    {
                        new DocumentLink()
                        {
                            Type = DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder,
                            Id = 1112
                        }
                    }
                },
                oc => oc.WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
               (entity, bo) => new DocumentPackageStandAlone()
               {
                   COMPANYID = companyId,
                   DESCRIPTION = null,
                   DOCUMENTPACKAGEID = 1,
                   DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                   EFFECTIVEDATE = bo.EffectiveDate,
                   ISDELETED = null,
                   LASTMODDATETIME = DateTime.Now,
                   LASTMODUSERID = 0,
                   NAME = "Stand Alone",
                   DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                        new DOCUMENT_PACKAGE_DOCUMENT()
                        {
                            DOCID = bo.Id,
                            DOCUMENTINDEX = 1,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                        }
                    },
                   DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                        new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENTPACKAGERECIPIENTID = 100,
                            LASTMODUSERID = 0,
                            LASTMODDATETIME = DateTime.Now,
                            RecipientAuth= RecipientAuth.Portal,
                            RecipientDynamicType = RecipientDynamicType.LinkedEquityHolders,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.CarbonCopy,
                            SIGNORDER = 1,
                            DOCUMENT_PKG_RCPT_LINKS = bo.Links.Select(l => new DocumentPackageRecipientLinkEquityHolder()
                            {
                                DOCUMENTPKGRCPTLINKID = 200,
                                EQUITYHOLDERID = l.Id,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0,
                            }).OfType<DOCUMENT_PKG_RCPT_LINK>().ToList()
                        }
                    }
               });

            [Fact]
            public void MigrateCompanies_Should_Migrate_StandAlonePackages_StockOption()
                => this.MigrateCompanies_Should_Migrate_StandAlonePackages(new EMS_PARTICIPANT_DOCUMENT_LINK()
                {
                    DOCID = 11112
                },
                new Document()
                {
                    Id = 11112,
                    DocumentName = "so document",
                    EffectiveDate = DateTime.Now.AddDays(-10),
                    CompanyId = (int)companyId,
                    Links = new List<DocumentLink>()
                    {
                        new DocumentLink()
                        {
                            Type = DocumentManagementMigrationRepository.DocumentLinkType.Grant,
                            Id = 1112
                        }
                    }
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
                (entity, bo) => new DocumentPackageStandAlone()
                {
                    COMPANYID = companyId,
                    DESCRIPTION = null,
                    DOCUMENTPACKAGEID = 1,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                    EFFECTIVEDATE = bo.EffectiveDate,
                    ISDELETED = null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                    NAME = "Stand Alone",
                    DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                        new DOCUMENT_PACKAGE_DOCUMENT()
                        {
                            DOCID = bo.Id,
                            DOCUMENTINDEX = 1,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                        }
                    },
                    DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                        new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENTPACKAGERECIPIENTID = 100,
                            LASTMODUSERID = 0,
                            LASTMODDATETIME = DateTime.Now,
                            RecipientAuth= RecipientAuth.Portal,
                            RecipientDynamicType = RecipientDynamicType.LinkedGrants,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.CarbonCopy,
                            SIGNORDER = 1,
                            DOCUMENT_PKG_RCPT_LINKS = bo.Links.Select(l => new DocumentPackageRecipientLinkStockOption()
                            {
                                DOCUMENTPKGRCPTLINKID = 200,
                                GRANTID = l.Id,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0,
                            }).OfType<DOCUMENT_PKG_RCPT_LINK>().ToList()
                        }
                    }
                });

            [Fact]
            public void MigrateCompanies_Should_Migrate_StandAlonePackages_RSAward()
                => this.MigrateCompanies_Should_Migrate_StandAlonePackages(new EMS_PARTICIPANT_DOCUMENT_LINK()
                {
                    DOCID = 11112
                },
                new Document()
                {
                    Id = 11112,
                    DocumentName = "rs document",
                    EffectiveDate = DateTime.Now.AddDays(-10),
                    CompanyId = (int)companyId,
                    Links = new List<DocumentLink>()
                    {
                        new DocumentLink()
                        {
                            Type = DocumentManagementMigrationRepository.DocumentLinkType.RsAward,
                            Id = 1112
                        }
                    }
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
                (entity, bo) => new DocumentPackageStandAlone()
                {
                    COMPANYID = companyId,
                    DESCRIPTION = null,
                    DOCUMENTPACKAGEID = 1,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                    EFFECTIVEDATE = bo.EffectiveDate,
                    ISDELETED = null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                    NAME = "Stand Alone",
                    DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                        new DOCUMENT_PACKAGE_DOCUMENT()
                        {
                            DOCID = bo.Id,
                            DOCUMENTINDEX = 1,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                        }
                    },
                    DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                        new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENTPACKAGERECIPIENTID = 100,
                            LASTMODUSERID = 0,
                            LASTMODDATETIME = DateTime.Now,
                            RecipientAuth= RecipientAuth.Portal,
                            RecipientDynamicType = RecipientDynamicType.LinkedGrants,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.CarbonCopy,
                            SIGNORDER = 1,
                            DOCUMENT_PKG_RCPT_LINKS = bo.Links.Select(l => new DocumentPackageRecipientLinkRsAward()
                            {
                                DOCUMENTPKGRCPTLINKID = 200,
                                RSAWARDID = l.Id,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0,
                            }).OfType<DOCUMENT_PKG_RCPT_LINK>().ToList()
                        }
                    }
                });

            [Fact]
            public void MigrateCompanies_Should_Migrate_StandAlonePackages_Source_Exercise()
                => this.MigrateCompanies_Should_Migrate_StandAlonePackages(new EMS_PARTICIPANT_DOCUMENT_LINK()
                {
                    DOCID = 11112
                },
                new Document()
                {
                    Id = 11112,
                    DocumentName = "exer document",
                    EffectiveDate = DateTime.Now.AddDays(-10),
                    CompanyId = (int)companyId,
                    Links = new List<DocumentLink>()
                    {
                        new DocumentLink()
                        {
                            Type = DocumentManagementMigrationRepository.DocumentLinkType.Exercise,
                            Id = 1112
                        }
                    }
                },
                oc => oc.WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
               (entity, bo) => new DocumentPackageStandAlone()
               {
                   COMPANYID = companyId,
                   DESCRIPTION = null,
                   DOCUMENTPACKAGEID = 1,
                   DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                   EFFECTIVEDATE = bo.EffectiveDate,
                   ISDELETED = null,
                   LASTMODDATETIME = DateTime.Now,
                   LASTMODUSERID = 0,
                   NAME = "Stand Alone",
                   DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                        new DOCUMENT_PACKAGE_DOCUMENT()
                        {
                            DOCID = bo.Id,
                            DOCUMENTINDEX = 1,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                        }
                    },
                   DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                        new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENTPACKAGERECIPIENTID = 100,
                            LASTMODUSERID = 0,
                            LASTMODDATETIME = DateTime.Now,
                            RecipientAuth= RecipientAuth.Portal,
                            RecipientDynamicType = RecipientDynamicType.LinkedTransactions,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.CarbonCopy,
                            SIGNORDER = 1,
                            DOCUMENT_PKG_RCPT_LINKS = bo.Links.Select(l => new DocumentPackageRecipientLinkExercise()
                            {
                                DOCUMENTPKGRCPTLINKID = 200,
                                EXERCISEID = l.Id,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0,
                            }).OfType<DOCUMENT_PKG_RCPT_LINK>().ToList()
                        }
                    }
               });

            [Theory]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.Security)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.SecurityIssueCertificate)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.SecurityType)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.SecurityCertificate)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.GrantPackageCode)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.Plan)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.ExercisePackage)]
            public void MigrateCompanies_Should_NotMigrate_UnsupportedStandAlonePackages_Source(string sourceType)
               => this.MigrateCompanies_Should_NotMigrate_UnsupportedStandAlonePackages(new EMS_PARTICIPANT_DOCUMENT_LINK()
               {
                   DOCID = 11112
               },
                new Document()
                {
                    Id = 11112,
                    Links = new List<DocumentLink>()
                    {
                        new DocumentLink()
                        {
                            Type = sourceType,
                            Id = 1112
                        }
                    }
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300));

            private void MigrateCompanies_Should_Migrate_StandAlonePackages(EMS_PARTICIPANT_DOCUMENT_LINK ems_participant_document_link,
                Document documentBusinessObject,
                Action<IOracleContext> configure,
                Func<EMS_PARTICIPANT_DOCUMENT_LINK, Document, DocumentPackageStandAlone> expectedGenerator)
            {
                // Arrange
                var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
                {
                   new MIG_MIGRATION_SCHEDULE()
                   {
                       COMPANYID  = companyId,
                       BS__EMS_COMPANY = new Entities.Companies.BS__EMS_COMPANY()
                       {
                           COMPANYID = companyId,
                           CLIENTCOMPANYID = "ccid",
                           COMPANYNAME = "company name",
                       },
                       MIGMIGRATIONSCHEDULEID = 112,
                       MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                       {
                           AllowRemigration = false,
                           MigrationDate = DateTimeOffset.Now.AddDays(-1),
                       }),
                       MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                       MIGSTATUS = MigrationStatus.Processing,
                       MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
                   }
                };
                var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                        DOCID = ems_participant_document_link.DOCID,
                        COMPANYID = companyId,
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            ems_participant_document_link
                        },
                        EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                        {
                            PREFIX = "pre",
                        }
                    }
                };
                var existingPackages = new List<DOCUMENT_PACKAGE>()
                {

                };
                var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {

                };
                var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
                {

                };

                TestLogger<DocumentManagementMigrationRepository> logger = new TestLogger<DocumentManagementMigrationRepository>();
                IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
                IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
                IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
                IDocumentRepository documentRepository = Substitute.For<IDocumentRepository>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>()
                    .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>());
                configure(oracleContext);

                migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                    .Returns(migrationSchedules.AsQueryable());
                migrationScheduleDal.GetDocumentsForMigration(companyId)
                    .Returns(documents.AsQueryable());
                migrationScheduleDal.GetMigratedPackages(companyId)
                    .Returns(existingPackages.AsQueryable());
                migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                    .Returns(existingPackageDocuments.AsQueryable());
                migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                    .Returns(existingEnvelopes.AsQueryable());

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementMigrationEvent>())
                    .Returns(Task.CompletedTask);

                documentRepository.GetDocumentById((int)companyId, (int)ems_participant_document_link.DOCID)
                    .Returns(documentBusinessObject);

                // Act
                DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                    migrationScheduleDal: migrationScheduleDal,
                    featureRepository: featureRepository,
                    appMonitoringEventService: appMonitoringEventService,
                    oracleContext: oracleContext,
                    documentRepository: documentRepository);
                uut.MigrateCompanies();

                // Assert
                migrationSchedules[0].MIGSTATUS.Should().Be(MigrationStatus.Completed);
                oracleContext.DOCUMENT_PACKAGES.Should()
                    .ContainSingle()
                    .Which
                    .Should()
                    .BeEquivalentTo(expectedGenerator(ems_participant_document_link, documentBusinessObject), o => o.RespectingRuntimeTypes()
                        // Expect datetime and datetimeoffset to be within a minute of now. Since this is a unit test, it should complete with milliseconds, 
                        // so a minute should be sufficient.
                        .Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, precision: 1000)).When(x => x.SelectedMemberPath.EndsWith(nameof(DOCUMENT_PACKAGE.LASTMODDATETIME))));
            }

            private void MigrateCompanies_Should_NotMigrate_UnsupportedStandAlonePackages(EMS_PARTICIPANT_DOCUMENT_LINK ems_participant_document_link,
                Document documentBusinessObject,
                Action<IOracleContext> configure)
            {
                // Arrange
                var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
                {
                   new MIG_MIGRATION_SCHEDULE()
                   {
                       COMPANYID  = companyId,
                       BS__EMS_COMPANY = new Entities.Companies.BS__EMS_COMPANY()
                       {
                           COMPANYID = companyId,
                           CLIENTCOMPANYID = "ccid",
                           COMPANYNAME = "company name",
                       },
                       MIGMIGRATIONSCHEDULEID = 112,
                       MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                       {
                           AllowRemigration = false,
                           MigrationDate = DateTimeOffset.Now.AddDays(-1),
                       }),
                       MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                       MIGSTATUS = MigrationStatus.Processing,
                       MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
                   }
                };
                var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                        DOCID = ems_participant_document_link.DOCID,
                        COMPANYID = companyId,
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            ems_participant_document_link
                        },
                        EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                        {
                            PREFIX = "pre",
                        }
                    }
                };
                var existingPackages = new List<DOCUMENT_PACKAGE>()
                {

                };
                var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {

                };
                var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
                {

                };

                TestLogger<DocumentManagementMigrationRepository> logger = new TestLogger<DocumentManagementMigrationRepository>();
                IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
                IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
                IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
                IDocumentRepository documentRepository = Substitute.For<IDocumentRepository>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>()
                    .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>());
                configure(oracleContext);

                migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                    .Returns(migrationSchedules.AsQueryable());
                migrationScheduleDal.GetDocumentsForMigration(companyId)
                    .Returns(documents.AsQueryable());
                migrationScheduleDal.GetMigratedPackages(companyId)
                    .Returns(existingPackages.AsQueryable());
                migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                    .Returns(existingPackageDocuments.AsQueryable());
                migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                    .Returns(existingEnvelopes.AsQueryable());

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementMigrationEvent>())
                    .Returns(Task.CompletedTask);

                documentRepository.GetDocumentById((int)companyId, (int)ems_participant_document_link.DOCID)
                    .Returns(documentBusinessObject);

                // Act
                DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                    migrationScheduleDal: migrationScheduleDal,
                    featureRepository: featureRepository,
                    appMonitoringEventService: appMonitoringEventService,
                    oracleContext: oracleContext,
                    documentRepository: documentRepository);
                uut.MigrateCompanies();

                // Assert
                oracleContext.DOCUMENT_PACKAGES.OfType<DocumentPackageStandAlone>().Should().BeEmpty();
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class DistributionPackages
        {
            [Fact]
            public void MigrateCompanies_Should_Migrate_If_Distribution_EquityHolders()
                => this.MigrateCompanies_Should_Migrate_DistributionPackages(new Document()
                {
                    Links = new List<DocumentLink>()
                    {
                            new DocumentLink()
                            {
                                Id = 1112,
                                Type = DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder
                            },
                                new DocumentLink()
                            {
                                Id = 1113,
                                Type = DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder
                            }
                    },
                    Id = 11112,
                    CompanyId = (int)companyId,
                    DocumentName = "Distribution Package"
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
                new DocumentPackageDistribution()
                {
                    COMPANYID = companyId,
                    DESCRIPTION = null,
                    DOCUMENTPACKAGEID = 1,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                    EFFECTIVEDATE = DateTimeOffset.Now,
                    ISDELETED = null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                    NAME = "Distribution Package",
                    DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                        new DOCUMENT_PACKAGE_DOCUMENT()
                        {
                            DOCID = 11112,
                            DOCUMENTINDEX = 1,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                        }
                    },
                    DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                        new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENTPACKAGERECIPIENTID = 100,
                            LASTMODUSERID = 0,
                            LASTMODDATETIME = DateTime.Now,
                            RecipientAuth= RecipientAuth.Portal,
                            RecipientDynamicType = RecipientDynamicType.LinkedEquityHolders,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.CarbonCopy,
                            SIGNORDER = 1,
                            DOCUMENT_PKG_RCPT_LINKS = new List<DOCUMENT_PKG_RCPT_LINK>()
                            {
                                new DocumentPackageRecipientLinkEquityHolder()
                                {
                                    DOCUMENTPKGRCPTLINKID = 200,
                                    EQUITYHOLDERID = 1112,
                                        LASTMODDATETIME = DateTime.Now,
                                        LASTMODUSERID = 0,
                                },
                                    new DocumentPackageRecipientLinkEquityHolder()
                                {
                                    DOCUMENTPKGRCPTLINKID = 201,
                                    EQUITYHOLDERID = 1113,
                                        LASTMODDATETIME = DateTime.Now,
                                        LASTMODUSERID = 0,
                                }
                            },
                        }
                    }
                }, 
                DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder);

            [Fact]
            public void MigrateCompanies_Should_Migrate_If_Distribution_Plans()
                => this.MigrateCompanies_Should_Migrate_DistributionPackages(new Document()
                {
                    Links = new List<DocumentLink>()
                    {
                    new DocumentLink()
                    {
                        Id = 1112,
                        Type = DocumentManagementMigrationRepository.DocumentLinkType.Plan
                    }
                    },
                    Id = 11112,
                    CompanyId = (int)companyId,
                    DocumentName = "Distribution Package"
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
                new DocumentPackageDistribution()
                {
                    COMPANYID = companyId,
                    DESCRIPTION = null,
                    DOCUMENTPACKAGEID = 1,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                    EFFECTIVEDATE = DateTimeOffset.Now,
                    ISDELETED = null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                    NAME = "Distribution Package",
                    DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = 11112,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                    },
                    DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = 100,
                        LASTMODUSERID = 0,
                        LASTMODDATETIME = DateTime.Now,
                        RecipientAuth= RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedPlans,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.CarbonCopy,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = new List<DOCUMENT_PKG_RCPT_LINK>()
                        {
                            new DocumentPackageRecipientLinkPlan()
                            {
                                DOCUMENTPKGRCPTLINKID = 200,
                                STOCKOPTIONPLANID = 1112,
                                 LASTMODDATETIME = DateTime.Now,
                                 LASTMODUSERID = 0,
                            },
                             new DocumentPackageRecipientLinkPlan()
                            {
                                DOCUMENTPKGRCPTLINKID = 201,
                                STOCKOPTIONPLANID = 1113,
                                 LASTMODDATETIME = DateTime.Now,
                                 LASTMODUSERID = 0,
                            }
                        },
                    }
                    }
                }, 
                DocumentManagementMigrationRepository.DocumentLinkType.Plan);

            [Fact]
            public void MigrateCompanies_Should_Migrate_If_Distribution_RsAwards()
                => this.MigrateCompanies_Should_Migrate_DistributionPackages(new Document()
                    {
                        Links = new List<DocumentLink>()
                        {
                        new DocumentLink()
                        {
                            Id = 1112,
                            Type = DocumentManagementMigrationRepository.DocumentLinkType.RsAward
                        },
                            new DocumentLink()
                        {
                            Id = 1113,
                            Type = DocumentManagementMigrationRepository.DocumentLinkType.RsAward
                        },
                        },
                        Id = 11112,
                        CompanyId = (int)companyId,
                        DocumentName = "Distribution Package"
                    },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
                new DocumentPackageDistribution()
                {
                    COMPANYID = companyId,
                    DESCRIPTION = null,
                    DOCUMENTPACKAGEID = 1,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                    EFFECTIVEDATE = DateTimeOffset.Now,
                    ISDELETED = null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                    NAME = "Distribution Package",
                    DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = 11112,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                    },
                    DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = 100,
                        LASTMODUSERID = 0,
                        LASTMODDATETIME = DateTime.Now,
                        RecipientAuth= RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedGrants,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.CarbonCopy,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = new List<DOCUMENT_PKG_RCPT_LINK>()
                        {
                            new DocumentPackageRecipientLinkRsAward()
                            {
                                DOCUMENTPKGRCPTLINKID = 200,
                                RSAWARDID = 1112,
                                    LASTMODDATETIME = DateTime.Now,
                                    LASTMODUSERID = 0,
                            },
                                new DocumentPackageRecipientLinkRsAward()
                            {
                                DOCUMENTPKGRCPTLINKID = 201,
                                RSAWARDID = 1113,
                                    LASTMODDATETIME = DateTime.Now,
                                    LASTMODUSERID = 0,
                            }
                        },
                    }
                    }
                }, 
                DocumentManagementMigrationRepository.DocumentLinkType.RsAward);

            [Fact]
            public void MigrateCompanies_Should_Migrate_If_Distribution_Unsupported_PublicFlag()
                => this.MigrateCompanies_Should_NotMigrate_UnsupportedDistributionPackages(new Document()
                {
                    Links = new List<DocumentLink>()
                    {
                       new DocumentLink()
                        {
                            Id = 1112,
                            Type = DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder
                        },
                         new DocumentLink()
                        {
                            Id = 1113,
                            Type = DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder
                        }
                    },
                    Id = 11112,
                    CompanyId = (int)companyId,
                    DocumentName = "Distribution Package",
                    PublicFlag = true
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300), 
                DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder);

            [Fact]
            public void MigrateCompanies_Should_Not_Migrate_If_Distribution_Single_EquityHolder()
               => this.MigrateCompanies_Should_NotMigrate_UnsupportedDistributionPackages(new Document()
               {
                   Links = new List<DocumentLink>()
                   {
                    new DocumentLink()
                    {
                        Id = 1112,
                        Type = DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder
                    }
                   },
                   Id = 11112,
                   CompanyId = (int)companyId,
                   DocumentName = "Distribution Package"
               },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300), 
                DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder);

            [Fact]
            public void MigrateCompanies_Should_Not_Migrate_If_Distribution_DifferentLinkTypes()
               => this.MigrateCompanies_Should_NotMigrate_UnsupportedDistributionPackages(new Document()
               {
                   Links = new List<DocumentLink>()
                   {
                    new DocumentLink()
                    {
                        Id = 1112,
                        Type = DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder
                    },
                     new DocumentLink()
                    {
                        Id = 1113,
                        Type = DocumentManagementMigrationRepository.DocumentLinkType.Grant
                    }
                   },
                   Id = 11112,
                   CompanyId = (int)companyId,
                   DocumentName = "Distribution Package"
               },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
                DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder);

            private void MigrateCompanies_Should_Migrate_DistributionPackages(Document documentBo,
                Action<IOracleContext> configure,
                DOCUMENT_PACKAGE expected, string type)
            {
                // Arrange
                var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
                {
                    new MIG_MIGRATION_SCHEDULE()
                    {
                        COMPANYID  = companyId,
                        BS__EMS_COMPANY = new Entities.Companies.BS__EMS_COMPANY()
                        {
                            COMPANYID = companyId,
                            CLIENTCOMPANYID = "ccid",
                            COMPANYNAME = "company name",
                        },
                        MIGMIGRATIONSCHEDULEID = 112,
                        MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                        {
                            AllowRemigration = false,
                            MigrationDate = DateTimeOffset.Now.AddDays(-1),
                        }),
                        MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                        MIGSTATUS = MigrationStatus.Processing,
                        MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
                    }
                };
                var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                        DOCID = documentBo.Id,
                        COMPANYID = companyId,
                        EMS_PARTICIPANT_DOCUMENT_LINK = documentBo.Links.Select(l =>
                        new EMS_PARTICIPANT_DOCUMENT_LINK()
                        {
                            DOCID = documentBo.Id,
                        }).ToList(),
                        EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                        {
                            PREFIX = "pre",
                        }
                    }

                };
                var existingPackages = new List<DOCUMENT_PACKAGE>()
                {

                };
                var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {

                };
                var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
                {

                };

                TestLogger<DocumentManagementMigrationRepository> logger = new TestLogger<DocumentManagementMigrationRepository>();
                IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
                IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
                IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
                IDocumentRepository documentRepository = Substitute.For<IDocumentRepository>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>()
                    .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>());
                configure(oracleContext);

                migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                    .Returns(migrationSchedules.AsQueryable());
                migrationScheduleDal.GetDocumentsForMigration(companyId)
                    .Returns(documents.AsQueryable());
                migrationScheduleDal.GetMigratedPackages(companyId)
                    .Returns(existingPackages.AsQueryable());
                migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                    .Returns(existingPackageDocuments.AsQueryable());
                migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                    .Returns(existingEnvelopes.AsQueryable());

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementMigrationEvent>())
                    .Returns(Task.CompletedTask);

                documentRepository.GetDocumentById((int)companyId, documentBo.Id).Returns(new Document()
                {
                    Links = new List<DocumentLink>()
                {
                    new DocumentLink()
                    {
                        Id = 1112,
                        Type = type
                    },
                     new DocumentLink()
                    {
                        Id = 1113,
                        Type = type
                    }
                },
                    Id = documentBo.Id,
                    CompanyId = (int)companyId,
                    DocumentName = "Distribution Package"
                });

                // Act
                DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                    migrationScheduleDal: migrationScheduleDal,
                    featureRepository: featureRepository,
                    appMonitoringEventService: appMonitoringEventService,
                    oracleContext: oracleContext,
                    documentRepository: documentRepository);
                uut.MigrateCompanies();

                // Assert
                migrationSchedules[0].MIGSTATUS.Should().Be(MigrationStatus.Completed);
                oracleContext.DOCUMENT_PACKAGES.Should()
                    .ContainSingle()
                    .Which
                    .Should()
                    .BeEquivalentTo(expected, o => o.RespectingRuntimeTypes()
                        // Expect datetime and datetimeoffset to be within a minute of now. Since this is a unit test, it should complete with milliseconds, 
                        // so a minute should be sufficient.
                        .Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, precision: 60000)).WhenTypeIs<DateTime>()
                        .Using<DateTimeOffset>(ctx => ctx.Subject.Should().BeCloseTo(DateTimeOffset.Now, precision: 60000)).WhenTypeIs<DateTimeOffset>());
            }

            private void MigrateCompanies_Should_NotMigrate_UnsupportedDistributionPackages(Document documentBo,
                Action<IOracleContext> configure, string type)
            {
                // Arrange
                var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
                {
                    new MIG_MIGRATION_SCHEDULE()
                    {
                        COMPANYID  = companyId,
                        BS__EMS_COMPANY = new Entities.Companies.BS__EMS_COMPANY()
                        {
                            COMPANYID = companyId,
                            CLIENTCOMPANYID = "ccid",
                            COMPANYNAME = "company name",
                        },
                        MIGMIGRATIONSCHEDULEID = 112,
                        MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                        {
                            AllowRemigration = false,
                            MigrationDate = DateTimeOffset.Now.AddDays(-1),
                        }),
                        MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                        MIGSTATUS = MigrationStatus.Processing,
                        MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
                    }
                };
                var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                        DOCID = documentBo.Id,
                        COMPANYID = companyId,
                        EMS_PARTICIPANT_DOCUMENT_LINK = documentBo.Links.Select(l =>
                            new EMS_PARTICIPANT_DOCUMENT_LINK()
                            {
                                DOCID = documentBo.Id,
                            }).ToList(),
                        EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                        {
                            PREFIX = "pre",
                        }
                    }
                };
                var existingPackages = new List<DOCUMENT_PACKAGE>()
                {

                };
                var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {

                };
                var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
                {

                };

                TestLogger<DocumentManagementMigrationRepository> logger = new TestLogger<DocumentManagementMigrationRepository>();
                IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
                IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
                IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>()
                    .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>());
                configure(oracleContext);

                migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                    .Returns(migrationSchedules.AsQueryable());
                migrationScheduleDal.GetDocumentsForMigration(companyId)
                    .Returns(documents.AsQueryable());
                migrationScheduleDal.GetMigratedPackages(companyId)
                    .Returns(existingPackages.AsQueryable());
                migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                    .Returns(existingPackageDocuments.AsQueryable());
                migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                    .Returns(existingEnvelopes.AsQueryable());

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementMigrationEvent>())
                    .Returns(Task.CompletedTask);

                // Act
                DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                    migrationScheduleDal: migrationScheduleDal,
                    featureRepository: featureRepository,
                    appMonitoringEventService: appMonitoringEventService,
                    oracleContext: oracleContext);
                uut.MigrateCompanies();

                // Assert
                oracleContext.DOCUMENT_PACKAGES.OfType<DocumentPackageDistribution>().Should().BeEmpty();
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class CertificateRepresentationPackage
        {
            [Theory]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.Security)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.SecurityIssueCertificate)]
            public void MigrateCompanies_Should_Migrate_CertificatePackage_SecurityIssues(string linkType)
                => this.MigrateCompanies_Should_Migrate_CertificatePackage(new EMS_PARTICIPANT_DOCUMENT_LINK()
                {
                    DOCID = 11112
                },
                new Document()
                {
                    Id = 11112,
                    DocumentName = "security document",
                    EffectiveDate = DateTime.Now.AddDays(-10),
                    CompanyId = (int)companyId,
                    Links = new List<DocumentLink>()
                    {
                        new DocumentLink()
                        {
                            Type = linkType,
                            Id = 1112,
                        },
                        new DocumentLink()
                        {
                            Type = linkType,
                            Id = 1113,
                        }
                    }
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
                (entityDoc, boDoc) => new DocumentPackageCertificateRepresentation()
                {
                    COMPANYID = companyId,
                    DESCRIPTION = null,
                    DOCUMENTPACKAGEID = 1,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                    EFFECTIVEDATE = boDoc.EffectiveDate,
                    ISDELETED = null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                    NAME = boDoc.DocumentName,
                    DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                        new DOCUMENT_PACKAGE_DOCUMENT()
                        {
                            DOCID = boDoc.Id,
                            DOCUMENTINDEX = 1,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                        }
                    },
                    DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                        new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENTPACKAGERECIPIENTID = 100,
                            LASTMODUSERID = 0,
                            LASTMODDATETIME = DateTime.Now,
                            RecipientAuth= RecipientAuth.Portal,
                            RecipientDynamicType = RecipientDynamicType.LinkedSecurityIssues,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.Signer,
                            SIGNORDER = 1,
                            DOCUMENT_PKG_RCPT_LINKS = boDoc.Links.Select(l => new DocumentPackageRecipientLinkSecurityIssue()
                            {
                                DOCUMENTPKGRCPTLINKID = 200 + boDoc.Links.IndexOf(l),
                                SECURITYISSUEID = l.Id,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0,
                            }).OfType<DOCUMENT_PKG_RCPT_LINK>().ToList()
                        }
                }
                });

            [Theory]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.SecurityType)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.SecurityCertificate)]
            public void MigrateCompanies_Should_Migrate_CertificatePackage_Securities(string linkType)
                => this.MigrateCompanies_Should_Migrate_CertificatePackage(new EMS_PARTICIPANT_DOCUMENT_LINK()
                {
                    DOCID = 11112
                },
                new Document()
                {
                    Id = 11112,
                    DocumentName = "security document",
                    EffectiveDate = DateTime.Now.AddDays(-10),
                    CompanyId = (int)companyId,
                    Links = new List<DocumentLink>()
                    {
                        new DocumentLink()
                        {
                            Type = linkType,
                            Id = 1112,
                        },
                        new DocumentLink()
                        {
                            Type = linkType,
                            Id = 1113,
                        }
                    }
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300),
                (entityDoc, boDoc) => new DocumentPackageCertificateRepresentation()
                {
                    COMPANYID = companyId,
                    DESCRIPTION = null,
                    DOCUMENTPACKAGEID = 1,
                    DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                    EFFECTIVEDATE = boDoc.EffectiveDate,
                    ISDELETED = null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                    NAME = boDoc.DocumentName,
                    DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                    {
                        new DOCUMENT_PACKAGE_DOCUMENT()
                        {
                            DOCID = boDoc.Id,
                            DOCUMENTINDEX = 1,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                        }
                    },
                    DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                    {
                        new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENTPACKAGERECIPIENTID = 100,
                            LASTMODUSERID = 0,
                            LASTMODDATETIME = DateTime.Now,
                            RecipientAuth= RecipientAuth.Portal,
                            RecipientDynamicType = RecipientDynamicType.LinkedSecurities,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.Signer,
                            SIGNORDER = 1,
                            DOCUMENT_PKG_RCPT_LINKS = boDoc.Links.Select(l => new DocumentPackageRecipientLinkSecurity()
                            {
                                DOCUMENTPKGRCPTLINKID = 200 + boDoc.Links.IndexOf(l),
                                SECURITYID = l.Id,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0,
                            }).OfType<DOCUMENT_PKG_RCPT_LINK>().ToList()
                        }
                }
                });

            [Theory]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.Plan)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.RsAward)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.Grant)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.GrantPackageCode)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.ExercisePackage)]
            [InlineData(DocumentManagementMigrationRepository.DocumentLinkType.Exercise)]
            public void MigrateCompanies_Should_NotMigrate_UnsupportedCertificateRepresentationPackages(string linkType)
             => this.MigrateCompanies_Should_Not_Migrate_Unsupported_CertificateRepresentationPackages_Types(new EMS_PARTICIPANT_DOCUMENT_LINK()
             {
                 DOCID = 11112
             },
                new Document()
                {
                    Id = 11112,
                    DocumentName = "security document",
                    EffectiveDate = DateTime.Now.AddDays(-10),
                    CompanyId = (int)companyId,
                    Links = new List<DocumentLink>()
                    {
                        new DocumentLink()
                        {
                            Type = linkType,
                            Id = 1112,
                        },
                        new DocumentLink()
                        {
                            Type = linkType,
                            Id = 1113,
                        }
                    }
                },
                oc => oc
                    .WithMockSequence("seq_document_package", 1)
                    .WithMockSequence("seq_document_package_recipient", 100)
                    .WithMockSequence("seq_document_pkg_rcpt_link", 200)
                    .WithMockSequence("seq_mig_migrated_data", 300));

            private void MigrateCompanies_Should_Migrate_CertificatePackage(EMS_PARTICIPANT_DOCUMENT_LINK ems_participant_document_link,
                Document documentBusinessObject,
                Action<IOracleContext> configure,
                Func<EMS_PARTICIPANT_DOCUMENT_LINK, Document, DocumentPackageCertificateRepresentation> expected)
            {
                // Arrange
                var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
                {
                   new MIG_MIGRATION_SCHEDULE()
                   {
                       COMPANYID  = companyId,
                       BS__EMS_COMPANY = new Entities.Companies.BS__EMS_COMPANY()
                       {
                           COMPANYID = companyId,
                           CLIENTCOMPANYID = "ccid",
                           COMPANYNAME = "company name",
                       },
                       MIGMIGRATIONSCHEDULEID = 112,
                       MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                       {
                           AllowRemigration = false,
                           MigrationDate = DateTimeOffset.Now.AddDays(-1),
                       }),
                       MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                       MIGSTATUS = MigrationStatus.Processing,
                       MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
                   }
                };
                var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                        DOCID = ems_participant_document_link.DOCID,
                        COMPANYID = companyId,
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            ems_participant_document_link
                        },
                        EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                        {
                            PREFIX = "pre",
                        },
                    }
                };
                var existingPackages = new List<DOCUMENT_PACKAGE>()
                {

                };
                var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {

                };
                var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
                {

                };

                TestLogger<DocumentManagementMigrationRepository> logger = new TestLogger<DocumentManagementMigrationRepository>();
                IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
                IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
                IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
                IDocumentRepository documentRepository = Substitute.For<IDocumentRepository>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>()
                    .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>());
                configure(oracleContext);

                migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                    .Returns(migrationSchedules.AsQueryable());
                migrationScheduleDal.GetDocumentsForMigration(companyId)
                    .Returns(documents.AsQueryable());
                migrationScheduleDal.GetMigratedPackages(companyId)
                    .Returns(existingPackages.AsQueryable());
                migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                    .Returns(existingPackageDocuments.AsQueryable());
                migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                    .Returns(existingEnvelopes.AsQueryable());

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementMigrationEvent>())
                    .Returns(Task.CompletedTask);

                documentRepository.GetDocumentById((int)companyId, (int)ems_participant_document_link.DOCID).Returns(documentBusinessObject);

                // Act
                DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                    migrationScheduleDal: migrationScheduleDal,
                    featureRepository: featureRepository,
                    appMonitoringEventService: appMonitoringEventService,
                    oracleContext: oracleContext,
                    documentRepository: documentRepository);
                uut.MigrateCompanies();

                // Assert
                migrationSchedules[0].MIGSTATUS.Should().Be(MigrationStatus.Completed);
                oracleContext.DOCUMENT_PACKAGES.Should()
                    .ContainSingle()
                    .Which
                    .Should()
                    .BeEquivalentTo(expected(ems_participant_document_link, documentBusinessObject), o => o.RespectingRuntimeTypes()
                        // Expect datetime and datetimeoffset to be within a 100ms of now. Since this is a unit test, it should complete with milliseconds, 
                        // so a minute should be sufficient.
                        .Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, precision: 1000)).When(x => x.SelectedMemberPath.EndsWith(nameof(DOCUMENT_PACKAGE.LASTMODDATETIME))));
            }

            private void MigrateCompanies_Should_Not_Migrate_Unsupported_CertificateRepresentationPackages_Types(EMS_PARTICIPANT_DOCUMENT_LINK ems_participant_document_link,
              Document documentBusinessObject,
              Action<IOracleContext> configure)
            {
                // Arrange
                var migrationSchedules = new List<MIG_MIGRATION_SCHEDULE>()
                {
                   new MIG_MIGRATION_SCHEDULE()
                   {
                       COMPANYID  = companyId,
                       BS__EMS_COMPANY = new Entities.Companies.BS__EMS_COMPANY()
                       {
                           COMPANYID = companyId,
                           CLIENTCOMPANYID = "ccid",
                           COMPANYNAME = "company name",
                       },
                       MIGMIGRATIONSCHEDULEID = 112,
                       MIGRATIONDATA = JsonConvert.SerializeObject(new DocumentManagementMigrationRepository.DocumentManagementMigrationData()
                       {
                           AllowRemigration = false,
                           MigrationDate = DateTimeOffset.Now.AddDays(-1),
                       }),
                       MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                       MIGSTATUS = MigrationStatus.Processing,
                       MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
                   }
                };
                var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                        DOCID = ems_participant_document_link.DOCID,
                        COMPANYID = companyId,
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            ems_participant_document_link
                        },
                        EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                        {
                            PREFIX = "pre",
                        }
                    }
                };
                var existingPackages = new List<DOCUMENT_PACKAGE>()
                {

                };
                var existingPackageDocuments = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {

                };
                var existingEnvelopes = new List<DOCUMENT_ENVELOPE>()
                {

                };

                TestLogger<DocumentManagementMigrationRepository> logger = new TestLogger<DocumentManagementMigrationRepository>();
                IMigrationScheduleDal migrationScheduleDal = Substitute.For<IMigrationScheduleDal>();
                IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
                IAppMonitoringEventService appMonitoringEventService = Substitute.For<IAppMonitoringEventService>();
                IDocumentRepository documentRepository = Substitute.For<IDocumentRepository>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>()
                    .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>());
                configure(oracleContext);

                migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                    .Returns(migrationSchedules.AsQueryable());
                migrationScheduleDal.GetDocumentsForMigration(companyId)
                    .Returns(documents.AsQueryable());
                migrationScheduleDal.GetMigratedPackages(companyId)
                    .Returns(existingPackages.AsQueryable());
                migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                    .Returns(existingPackageDocuments.AsQueryable());
                migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                    .Returns(existingEnvelopes.AsQueryable());

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementMigrationEvent>())
                    .Returns(Task.CompletedTask);

                documentRepository.GetDocumentById((int)companyId, (int)ems_participant_document_link.DOCID).Returns(documentBusinessObject);

                // Act
                DocumentManagementMigrationRepository uut = CreateUUT(logger: logger,
                    migrationScheduleDal: migrationScheduleDal,
                    featureRepository: featureRepository,
                    appMonitoringEventService: appMonitoringEventService,
                    oracleContext: oracleContext,
                    documentRepository: documentRepository);
                uut.MigrateCompanies();

                // Assert
                oracleContext.DOCUMENT_PACKAGES.Should()
                    .NotBeAssignableTo<DocumentPackageCertificateRepresentation>();
            }
        }

        private static DocumentManagementMigrationRepository CreateUUT(
            ILogger<DocumentManagementMigrationRepository> logger = null,
            IMigrationScheduleDal migrationScheduleDal = null,
            IOracleContext oracleContext = null,
            IAppMonitoringEventService appMonitoringEventService = null,
            IFeatureRepository featureRepository = null,
            IDocumentRepository documentRepository = null)
        {
            return new DocumentManagementMigrationRepository(logger,
                migrationScheduleDal,
                oracleContext,
                appMonitoringEventService,
                featureRepository,
                documentRepository);
        }
    }
}
