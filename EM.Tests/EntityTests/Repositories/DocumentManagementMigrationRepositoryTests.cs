using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Migrations;
using EM.BusinessLogic.Services.Interfaces;
using EM.DTO.Documents.Enums;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Lookups;
using EM.Entities.Migrations;
using EM.Entities.Plans;
using EM.Entities.Repositories;
using EM.Entities.Views;
using EM.Tests.Helpers;
using EM.Utilities;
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
                .WithMockData(o => o.DOCUMENT_PACKAGES, new List<DOCUMENT_PACKAGE>())
                .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>())
                .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>());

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
                .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>())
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

            appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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
                .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>())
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

            appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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

        [Fact]
        public void MigrateCompanies_Should_Migrate_WithError_OneDocumentLinkType_Unknown()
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
                       MigrationDate = DateTimeOffset.Now.AddDays(-1)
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
                .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>())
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

            appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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
                                Type = d.DOCID == docId ? "equityholder" : "unknown"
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
            migrationSchedules[0].MIGSTATUS.Should().Be(MigrationStatus.CompletedWithError);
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
        public void MigrateCompanies_Should_Not_Migrate_DocumentLinkType_Unknown()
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
                       MigrationDate = DateTimeOffset.Now.AddDays(-1)
                   }),
                   MIGSCHEDULETYPE = MigrationScheduleType.OneTime,
                   MIGSTATUS = MigrationStatus.Processing,
                   MIGMIGRATIONTYPE = MigrationType.DocumentManagement,
               }
            };
            var documents = new List<EMS_PARTICIPANT_DOCUMENT>()
            {
                new EMS_PARTICIPANT_DOCUMENT(){ DOCID = docId, COMPANYID = companyId, EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT(){PREFIX = "pre" } },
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
                .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>())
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

            appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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
                                Type = "unknown"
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
            migrationSchedules[0].MIGSTATUS.Should().Be(MigrationStatus.Error);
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
                    DocumentName = "Distribution Package",
                    EffectiveDate = DateTime.Now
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
                    EFFECTIVEDATE = DateTime.Now,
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
                }, DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder);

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
                    DocumentName = "Distribution Package",
                    EffectiveDate = DateTime.Now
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
                    EFFECTIVEDATE = DateTime.Now,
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
                }, DocumentManagementMigrationRepository.DocumentLinkType.Plan);

            [Fact]
            public void MigrateCompanies_Should_Migrate_If_Distribution_Grants()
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
                 DocumentName = "Distribution Package",
                 EffectiveDate = DateTime.Now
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
                 EFFECTIVEDATE = DateTime.Now,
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
             }, DocumentManagementMigrationRepository.DocumentLinkType.RsAward);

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
                .WithMockSequence("seq_mig_migrated_data", 300)
             , DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder);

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
                   .WithMockSequence("seq_mig_migrated_data", 300)
               , DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder);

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
                   .WithMockSequence("seq_mig_migrated_data", 300)
               , DocumentManagementMigrationRepository.DocumentLinkType.EquityHolder);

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
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>())
                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                    .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>());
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

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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
                    DocumentName = "Distribution Package",
                    EffectiveDate = DateTime.Now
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
                        .Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, precision: TimeSpan.FromMinutes(1))).WhenTypeIs<DateTime>()
                        .Using<DateTimeOffset>(ctx => ctx.Subject.Should().BeCloseTo(DateTimeOffset.Now, precision: TimeSpan.FromMinutes(1))).WhenTypeIs<DateTimeOffset>());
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
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>())
                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                    .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>());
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

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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
                   ISDELETED = "Y",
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
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>())
                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                    .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>());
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
                migrationScheduleDal.GetGrantDocuments(companyId)
                   .Returns(new List<EMS_GRANT_DOCUMENT>().AsQueryable());

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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
                        // Expect datetime and datetimeoffset to be within a minute of now. As functionality expands, the execution time will increase. This
                        // should be sufficient buffer.
                        .Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMinutes(1))).When(x => x.Path.EndsWith(nameof(DOCUMENT_PACKAGE.LASTMODDATETIME))));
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
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>())
                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                    .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>());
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

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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
                    .WithMockData(o => o.MIG_MIGRATED_DATAS, new List<MIG_MIGRATED_DATA>())
                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                    .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>())
                    ;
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

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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
                        .Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, precision: TimeSpan.FromMinutes(1))).When(x => x.Path.EndsWith(nameof(DOCUMENT_PACKAGE.LASTMODDATETIME))));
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

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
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

        [Trait("TestCategory", "UnitTest")]
        public class GrantAcceptancePackage
        {
            [Fact]
            public void Migrate_Companies_Should_Migrate_GrantAcceptancePackage_NoGrants()
            {
                int gpcId = 11;
                string expectedPhone = "the phone";
                var equityHolder = new EMS_EQUITYHOLDER()
                {
                    FIRSTNAME = "fname",
                    LASTNAME = "lname",
                    EQUITYHOLDERCODE = "eqh code",
                    EMAILADDRESS = "the email",
                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                    {
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-3),
                            CELLPHONE = "123456789",
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-2),
                            CELLPHONE = expectedPhone,
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-1),
                            CELLPHONE = "159483726",
                            LOCATIONTYPECODE = "W"
                        }
                    }
                };
                this.Migrate_Companies_Should_Migrate_GrantAcceptancePackage_WithGrants(gpcId,
                    expectedPhone,
                    equityHolder,
                    new List<(decimal, List<EMS_GRANT_DOCUMENT>)>()
                    {
                        (1, new List<EMS_GRANT_DOCUMENT>())
                    },
                    new List<(BS__EMS_OPTION_GRANT, EnvelopeStatus, RecipientStatus)>()
                    {
                    },
                    new List<(EMS_RS_AWARD, EnvelopeStatus, RecipientStatus)>()
                    {
                    });
            }

            [Theory]
            [InlineData(GrantActionStatus.Accepted, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            [InlineData(GrantActionStatus.Declined, EnvelopeStatus.Declined, RecipientStatus.Declined)]
            [InlineData(GrantActionStatus.Acknowledged, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            public void Migrate_Companies_Should_Migrate_GrantAcceptancePackage_StockOptionGrants(GrantActionStatus grantActionStatus, EnvelopeStatus envelopeStatus, RecipientStatus recipientStatus)
            {
                int gpcId = 11;
                string expectedPhone = "the phone";
                var equityHolder = new EMS_EQUITYHOLDER()
                {
                    FIRSTNAME = "fname",
                    LASTNAME = "lname",
                    EQUITYHOLDERCODE = "eqh code",
                    EMAILADDRESS = "the email",
                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                    {
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-3),
                            CELLPHONE = "123456789",
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-2),
                            CELLPHONE = expectedPhone,
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-1),
                            CELLPHONE = "159483726",
                            LOCATIONTYPECODE = "W"
                        }
                    }
                };
                this.Migrate_Companies_Should_Migrate_GrantAcceptancePackage_WithGrants(gpcId,
                    expectedPhone,
                    equityHolder,
                    new List<(decimal, List<EMS_GRANT_DOCUMENT>)>()
                    {
                        (1, new List<EMS_GRANT_DOCUMENT>())
                    },
                    new List<(BS__EMS_OPTION_GRANT, EnvelopeStatus, RecipientStatus)>()
                    {
                        (new BS__EMS_OPTION_GRANT()
                        {
                            GRANTID = 10,
                            GRANTACTIONSTATUSCODE = (decimal)grantActionStatus,
                            GRANTPACKAGECODEID = gpcId,
                            COMPANYID = companyId,
                            EMS_EQUITYHOLDER = equityHolder,
                        }, envelopeStatus, recipientStatus)
                    },
                    new List<(EMS_RS_AWARD, EnvelopeStatus, RecipientStatus)>()
                    {
                    });
            }

            [Theory]
            [InlineData(GrantActionStatus.Accepted, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            [InlineData(GrantActionStatus.Declined, EnvelopeStatus.Declined, RecipientStatus.Declined)]
            [InlineData(GrantActionStatus.Acknowledged, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            public void Migrate_Companies_Should_Migrate_GrantAcceptancePackage_RsAwardGrants(GrantActionStatus grantActionStatus, EnvelopeStatus envelopeStatus, RecipientStatus recipientStatus)
            {
                int gpcId = 11;
                string expectedPhone = "the phone";
                var equityHolder = new EMS_EQUITYHOLDER()
                {
                    FIRSTNAME = "fname",
                    LASTNAME = "lname",
                    EQUITYHOLDERCODE = "eqh code",
                    EMAILADDRESS = "the email",
                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                    {
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-3),
                            CELLPHONE = "123456789",
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-2),
                            CELLPHONE = expectedPhone,
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-1),
                            CELLPHONE = "159483726",
                            LOCATIONTYPECODE = "W"
                        }
                    }
                };
                this.Migrate_Companies_Should_Migrate_GrantAcceptancePackage_WithGrants(gpcId,
                    expectedPhone,
                    equityHolder,
                    new List<(decimal, List<EMS_GRANT_DOCUMENT>)>()
                    {
                        (1, new List<EMS_GRANT_DOCUMENT>())
                    },
                    new List<(BS__EMS_OPTION_GRANT, EnvelopeStatus, RecipientStatus)>()
                    {
                    },
                    new List<(EMS_RS_AWARD, EnvelopeStatus, RecipientStatus)>()
                    {
                        (new EMS_RS_AWARD()
                        {
                            RSAWARDID = 10,
                            GRANTACTIONSTATUSCODE = (decimal)grantActionStatus,
                            GRANTPACKAGECODEID = gpcId,
                            COMPANYID = companyId,
                            EMS_EQUITYHOLDER = equityHolder,
                        }, envelopeStatus, recipientStatus)
                    });
            }

            [Fact]
            // This test case is to handle multiple source documents where some of the documents are merge tagged
            // which generates an ems_grant_document when accepting grant

            public void Migrate_Companies_Should_Migrate_GrantAcceptancePackage_Complex()
            {
                int gpcId = 11;
                string expectedPhone = "the phone";
                var equityHolder = new EMS_EQUITYHOLDER()
                {
                    FIRSTNAME = "fname",
                    LASTNAME = "lname",
                    EQUITYHOLDERCODE = "eqh code",
                    EMAILADDRESS = "the email",
                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                    {
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-3),
                            CELLPHONE = "123456789",
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-2),
                            CELLPHONE = expectedPhone,
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-1),
                            CELLPHONE = "159483726",
                            LOCATIONTYPECODE = "W"
                        }
                    }
                };
                this.Migrate_Companies_Should_Migrate_GrantAcceptancePackage_WithGrants(gpcId,
                    expectedPhone,
                    equityHolder,
                    new List<(decimal, List<EMS_GRANT_DOCUMENT>)>()
                    {
                        (1, new List<EMS_GRANT_DOCUMENT>()
                        {
                            new EMS_GRANT_DOCUMENT()
                            {
                                GRANTID = 10,
                                COMPANYID = companyId,
                                DOCID = 1,
                                FILENAME = "stock option grant doc 1",
                                GRANTDOCID = 1100,
                                DOCUMENT = new byte[]{ 9, 8, 7 },
                                CONTENTTYPE = "so grant doc content type 1",
                            },
                            new EMS_GRANT_DOCUMENT()
                            {
                                RSAWARDID = 11,
                                COMPANYID = companyId,
                                DOCID = 1,
                                FILENAME = "rsaward grant doc 1",
                                GRANTDOCID = 1102,
                                DOCUMENT = new byte[]{ 9, 8, 7 },
                                CONTENTTYPE = "rs grant doc content type 1"
                            },
                        }),
                        (2, new List<EMS_GRANT_DOCUMENT>()
                        {
                            new EMS_GRANT_DOCUMENT()
                            {
                                GRANTID = 10,
                                COMPANYID = companyId,
                                DOCID = 2,
                                FILENAME = "stock option grant doc 2",
                                GRANTDOCID = 1101,
                                DOCUMENT = new byte[]{ 19, 18, 17 },
                                CONTENTTYPE = "so grant doc content type 2"
                            },
                            new EMS_GRANT_DOCUMENT()
                            {
                                RSAWARDID = 11,
                                COMPANYID = companyId,
                                DOCID = 2,
                                FILENAME = "rsaward grant doc 2",
                                GRANTDOCID = 1103,
                                DOCUMENT = new byte[]{ 19, 18, 17 },
                                CONTENTTYPE = "rs grant doc content type 2"
                            }
                        }),
                    },
                    new List<(BS__EMS_OPTION_GRANT, EnvelopeStatus, RecipientStatus)>()
                    {
                        (new BS__EMS_OPTION_GRANT()
                        {
                            GRANTID = 10,
                            GRANTACTIONSTATUSCODE = (decimal)GrantActionStatus.Accepted,
                            GRANTPACKAGECODEID = gpcId,
                            COMPANYID = companyId,
                            EMS_EQUITYHOLDER = equityHolder,
                        }, EnvelopeStatus.Completed, RecipientStatus.Completed)
                    },
                    new List<(EMS_RS_AWARD, EnvelopeStatus, RecipientStatus)>()
                    {
                        (new EMS_RS_AWARD()
                        {
                            RSAWARDID = 11,
                            GRANTACTIONSTATUSCODE = (decimal)GrantActionStatus.Accepted,
                            GRANTPACKAGECODEID = gpcId,
                            COMPANYID = companyId,
                            EMS_EQUITYHOLDER = equityHolder,
                        }, EnvelopeStatus.Completed, RecipientStatus.Completed)
                    });
            }

            private void Migrate_Companies_Should_Migrate_GrantAcceptancePackage_WithGrants(
                int gpcId,
                string expectedPhone,
                EMS_EQUITYHOLDER equityHolder,
                List<(decimal, List<EMS_GRANT_DOCUMENT>)> docIds,
                List<(BS__EMS_OPTION_GRANT, EnvelopeStatus, RecipientStatus)> stockOptions,
                List<(EMS_RS_AWARD, EnvelopeStatus, RecipientStatus)> awards)
            {
                int docNumber = 123;
                int categoryId = 43;
                var documents = docIds.Select(docData => new EMS_PARTICIPANT_DOCUMENT()
                {
                    COMPANYID = companyId,
                    DOCID = docData.Item1,
                    DOCNUMBER = docNumber,
                    ASOFDATE = DateTime.Now.AddDays(-5),
                    CATEGORYID = categoryId,
                    CONTENTTYPE = "the content type" + docData.Item1,
                    DOCTITLE = "The doc title" + docData.Item1,
                    FILENAME = "the file name" + docData.Item1,
                    FILESIZE = 1098,
                    MERGETYPEDOCUMENT = "merge type doc" + docData.Item1,
                    PUBLICFLAG = "the public flag" + docData.Item1,
                    TYPE = "the type" + docData.Item1,
                    EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                    {
                        PREFIX = "pre" + docData.Item1,
                        CATEGORYID = categoryId,
                    },
                    EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_LINK()
                            {
                                COMPANYID = companyId,
                                DOCID = docData.Item1,
                                GRANTPACKAGECODEID = gpcId,
                                SOURCETYPE = null
                            }
                        },
                    EMS_GRANT_DOCUMENT = docData.Item2,
                    EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                    {
                        DOCUMENT = new byte[] { 1, 2, 3 }
                    }
                }).ToList();

                this.Migrate_Companies_Should_Migrate_GrantAcceptancePackage_WithGrants(gpcId, expectedPhone, equityHolder, documents, stockOptions, awards);
            }

            private void Migrate_Companies_Should_Migrate_GrantAcceptancePackage_WithGrants(
                int gpcId,
                string expectedPhone,
                EMS_EQUITYHOLDER equityHolder,
                List<EMS_PARTICIPANT_DOCUMENT> documents,
                List<(BS__EMS_OPTION_GRANT, EnvelopeStatus, RecipientStatus)> stockOptions,
                List<(EMS_RS_AWARD, EnvelopeStatus, RecipientStatus)> awards)
            {
                // sequence variable names must match name in db. Currently re-using variable name for sequence in mock.
                const int seq_document_package = 20;
                const int seq_document_package_recipient = 30;
                const int seq_document_package_recipient_link = 40;
                const int seq_document_envelope = 50;
                const int seq_document_package_release = 60;
                const int seq_document_envelope_event = 70;
                const int seq_document_envelope_rcpt = 80;
                const int seq_document_envl_rcpt_link = 90;
                const int seq_ems_participant_docs = 100;
                const int seq_document_envelope_document = 110;
                decimal docNumber = documents.Max(d => d.DOCNUMBER);
                string gpcValue = "gpc code";

                this.Migrate_Companies_Should_Migrate_GrantAcceptancePackage(documents,
                    o => o.WithMockData(x => x.V_EMS_P_DOC_LINK, documents.Select(d => d.DOCID).Select(docId => new V_EMS_P_DOC_LINK()
                    {
                        DOCID = docId,
                        COMPANYID = companyId,
                        SOURCEID = gpcId,
                        SOURCENAME = DocumentManagementMigrationRepository.DocumentLinkType.GrantPackageCode
                    }).ToList())
                        .WithMockData(x => x.BS__EMS_OPTION_GRANTS, stockOptions.Select(x => x.Item1).ToList())
                        .WithMockData(x => x.EMS_RS_AWARDS, awards.Select(x => x.Item1).ToList())
                        .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>()
                        {
                            new BS__LOOKUP_VALUE()
                            {
                                LOOKUPID = gpcId,
                                VALUE = gpcValue
                            },
                            new BS__LOOKUP_VALUE()
                            {
                                LOOKUPID = gpcId + 1,
                                VALUE = gpcValue + " bad"
                            }
                        })
                        .WithMockSequence(nameof(seq_document_package), seq_document_package)
                        .WithMockSequence(nameof(seq_document_package_recipient), seq_document_package_recipient)
                        .WithMockSequence(nameof(seq_document_package_recipient_link), seq_document_package_recipient_link)
                        .WithMockSequence(nameof(seq_document_envelope), seq_document_envelope)
                        .WithMockSequence(nameof(seq_document_package_release), seq_document_package_release)
                        .WithMockSequence(nameof(seq_document_envelope_event), seq_document_envelope_event)
                        .WithMockSequence(nameof(seq_document_envelope_rcpt), seq_document_envelope_rcpt)
                        .WithMockSequence(nameof(seq_document_envl_rcpt_link), seq_document_envl_rcpt_link)
                        .WithMockSequence(nameof(seq_ems_participant_docs), seq_ems_participant_docs)
                        .WithMockSequence(nameof(seq_document_envelope_document), seq_document_envelope_document),
                    (dr, d) =>
                    {
                        documents.ForEach(doc =>
                        {
                            dr.GetDocumentById((int)companyId, (int)doc.DOCID, "LTIP").Returns(null as Document);
                            dr.GetDocumentById((int)companyId, (int)doc.DOCID, null)
                            .Returns(new Document()
                            {
                                Id = (int)doc.DOCID,
                                CompanyId = (int)companyId,
                                Links = new List<DocumentLink>()
                                {
                                    new DocumentLink()
                                    {
                                        Id = gpcId,
                                        Type = DocumentManagementMigrationRepository.DocumentLinkType.GrantPackageCode,
                                    }
                                }
                            });
                        });
                    },
                    dal =>
                    {
                        dal.GetEmsParticipantDocuments(companyId).Returns(documents.AsQueryable());
                        dal.GetDocumentPackageReleases(companyId).Returns(new List<DOCUMENT_PACKAGE_RELEASE>().AsQueryable());
                        dal.GetGrantPackageCodeLinks().Returns(new List<DocumentPackageRecipientLinkGrantPackageCode>().AsQueryable());
                        dal.GetEmsParticipantDocumentCounters(companyId).Returns(new List<EMS_PARTICIPANT_DOCUMENT_CNTR>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_CNTR()
                            {
                                COMPANYID = companyId,
                                NEXTNUMBER = docNumber + 1
                            }
                        }.AsQueryable());

                        dal.GetViewEmsParticipantDocumentLink(companyId).Returns(documents.Select(doc => new V_EMS_P_DOC_LINK()
                        {
                            SOURCEID = gpcId,
                            SOURCETYPE = DocumentManagementMigrationRepository.DocumentLinkType.GrantPackageCode,
                            DOCID = doc.DOCID
                        }).AsQueryable());

                        dal.GetGrantPackageCodeLinks()
                            .Returns(new List<DocumentPackageRecipientLinkGrantPackageCode>().AsQueryable(), new List<DocumentPackageRecipientLinkGrantPackageCode>()
                            {
                                new DocumentPackageRecipientLinkGrantPackageCode()
                                {
                                    GRANTPACKAGECODEID = gpcId,
                                    DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                                    {
                                        DOCUMENT_PACKAGE = new DocumentPackageGrantAcceptance()
                                        {
                                            COMPANYID = companyId,
                                            DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                                        }
                                    }
                                }
                            }.AsQueryable());
                    },
                    p =>
                    {
                        p.Should().BeEquivalentTo(new DocumentPackageGrantAcceptance()
                        {
                            BS__EMS_COMPANY = null,
                            BS__LOOKUP_VALUE_GrantPackageCode = null,
                            COMPANYID = companyId,
                            DESCRIPTION = null,
                            DOCUMENTPACKAGEID = seq_document_package,
                            GRANTPACKAGECODEID = gpcId,
                            ISDELETED = null,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                            NAME = gpcValue,
                            DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                            {
                                new DocumentPackageRecipientDynamic()
                                {
                                    DOCUMENTPACKAGERECIPIENTID = seq_document_package_recipient,
                                    LASTMODDATETIME = DateTime.Now,
                                    LASTMODUSERID = 0,
                                    RecipientAuth = RecipientAuth.Portal,
                                    RecipientDynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                    RECIPIENTINDEX = 1,
                                    RecipientRole = RecipientRole.Signer,
                                    SIGNORDER = 1,
                                    DOCUMENT_PKG_RCPT_LINKS = new List<DOCUMENT_PKG_RCPT_LINK>()
                                    {
                                        new DocumentPackageRecipientLinkGrantPackageCode()
                                        {
                                            DOCUMENTPKGRCPTLINKID = seq_document_package_recipient_link,
                                            GRANTPACKAGECODEID = gpcId,
                                            LASTMODDATETIME = DateTime.Now,
                                            LASTMODUSERID = 0,
                                        }
                                    }
                                }
                            },
                            DOCUMENT_PACKAGE_DOCUMENTS = documents.Select((x, i) => new DOCUMENT_PACKAGE_DOCUMENT()
                            {
                                DOCID = x.DOCID,
                                DOCUMENTINDEX = i + 1,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0
                            }).ToList(),
                            DOCUMENT_ENVELOPES = stockOptions.Select(x => new { EntityId = x.Item1.GRANTID, LinkType = RecipientLinkType.StockOption, EnvelopeStatus = x.Item2, RecipientStatus = x.Item3 })
                            .Concat(awards.Select(x => new { EntityId = x.Item1.RSAWARDID, LinkType = RecipientLinkType.RsAward, EnvelopeStatus = x.Item2, RecipientStatus = x.Item3 }))
                            .Select((x, i) => new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = seq_document_envelope + i,
                                EnvelopeStatus = x.EnvelopeStatus,
                                EXTERNALID = null,
                                VENDORURL = null,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COMPANYID = companyId,
                                    COUNTER = 1 + i,
                                    DOCUMENTPACKAGERELEASEID = seq_document_package_release + i,
                                },
                                DOCUMENT_ENVELOPE_EVENTS = new List<DOCUMENT_ENVELOPE_EVENT>()
                                {
                                    new DOCUMENT_ENVELOPE_EVENT()
                                    {
                                        DOCUMENTENVELOPEEVENTID = seq_document_envelope_event + (2 * i),
                                        EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                                        EnvelopeEventType = EnvelopeEventType.Created,
                                        PERFORMEDBY = ConstantProvider.SystemUserName,
                                        TIMESTAMP = DateTime.Now,
                                        USERID = 0,
                                    },
                                    new DOCUMENT_ENVELOPE_EVENT()
                                    {
                                        DOCUMENTENVELOPEEVENTID = seq_document_envelope_event + (2 * i) + 1,
                                        EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                                        EnvelopeEventType = EnvelopeEventType.Migration,
                                        PERFORMEDBY = ConstantProvider.SystemUserName,
                                        TIMESTAMP = DateTime.Now,
                                        USERID = 0,
                                    },
                                },
                                DOCUMENT_ENVELOPE_RECIPIENTS = new List<DOCUMENT_ENVELOPE_RECIPIENT>()
                                {
                                    new DOCUMENT_ENVELOPE_RECIPIENT()
                                    {
                                        DOCUMENTENVELOPERECIPIENTID = seq_document_envelope_rcpt + i,
                                        EMAIL = equityHolder.EMAILADDRESS,
                                        EXTERNALID = null,
                                        FIRSTNAME = equityHolder.FIRSTNAME,
                                        LASTNAME =equityHolder.LASTNAME,
                                        RecipientAuth = RecipientAuth.Portal,
                                        RECIPIENTINDEX = 1,
                                        RecipientRole = RecipientRole.Signer,
                                        RecipientStatus = x.RecipientStatus,
                                        RecipientType = RecipientType.Dynamic,
                                        SIGNORDER = 1,
                                        SMSPHONE = expectedPhone,
                                        VENDORURL = null,
                                        DOCUMENT_ENVELOPE_RCPT_LINKS = new List<DOCUMENT_ENVELOPE_RCPT_LINK>()
                                        {
                                            new DOCUMENT_ENVELOPE_RCPT_LINK()
                                            {
                                                DOCUMENTENVELOPERCPTLINKID = seq_document_envl_rcpt_link + i,
                                                DOCUMENTPACKAGERECIPIENTID = seq_document_package_recipient,
                                                ENTITYLINKID = x.EntityId,
                                                RecipientLinkType = x.LinkType,
                                            }
                                        },
                                        DOCUMENT_ENVELOPE_EVENTS = new  List<DOCUMENT_ENVELOPE_EVENT>()
                                    }
                                },
                                DOCUMENT_ENVELOPE_DOCUMENTS = documents.Select((document, docIndex) => new DOCUMENT_ENVELOPE_DOCUMENT()
                                {
                                    DOCUMENTENVELOPEDOCUMENTID = seq_document_envelope_document + (documents.Count * i) + docIndex,
                                    DOCUMENTINDEX = docIndex + 1,
                                    EXTERNALID = null,
                                    EMS_PARTICIPANT_DOCUMENT = new EMS_PARTICIPANT_DOCUMENT()
                                    {
                                        ACCEPTANCEREQUIRED = "N",
                                        ASOFDATE = document.ASOFDATE,
                                        CATEGORYID = document.CATEGORYID,
                                        COMPANYID = companyId,
                                        CONTENTTYPE = document.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.GRANTID == x.EntityId || gd.RSAWARDID == x.EntityId)?.CONTENTTYPE ?? document.CONTENTTYPE,
                                        DELETEDFLAG = "N",
                                        DESCR = null,
                                        DOCNUMBER = docNumber + (documents.Count * i) + 1 + docIndex,
                                        DOCID = seq_ems_participant_docs + (documents.Count * i) + docIndex,
                                        DOCTITLE = document.DOCTITLE,
                                        EXTSVC_EXTID = null,
                                        EXTSVC_VENDOR_SERVICE_ID = null,
                                        FILENAME = document.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.GRANTID == x.EntityId || gd.RSAWARDID == x.EntityId)?.FILENAME ?? document.FILENAME,
                                        FILESIZE = document.FILESIZE,
                                        ISRESTRICTED = "N",
                                        ISSECURITYCERTIFICATE = "N",
                                        ISSECURITYISSUECERTIFICATE = "Y",
                                        LASTMODDATETIME = DateTime.Now,
                                        LASTMODUSERID = 0,
                                        MERGETYPEDOCUMENT = document.MERGETYPEDOCUMENT,
                                        PUBLICFLAG = document.PUBLICFLAG,
                                        TYPE = null,
                                        EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                                        {
                                            DOCID = seq_ems_participant_docs + (documents.Count * i) + docIndex,
                                            DOCUMENT = document.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.GRANTID == x.EntityId || gd.RSAWARDID == x.EntityId)?.DOCUMENT ?? document.EMS_PARTICIPANT_DOCUMENT_FILE.DOCUMENT,
                                            COMPANYID = companyId,
                                        }
                                    },
                                    EMS_PARTICIPANT_DOCUMENT_Signed = new EMS_PARTICIPANT_DOCUMENT()
                                    {
                                        ACCEPTANCEREQUIRED = "N",
                                        ASOFDATE = document.ASOFDATE,
                                        CATEGORYID = document.CATEGORYID,
                                        COMPANYID = companyId,
                                        CONTENTTYPE = document.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.GRANTID == x.EntityId || gd.RSAWARDID == x.EntityId)?.CONTENTTYPE ?? document.CONTENTTYPE,
                                        DELETEDFLAG = "N",
                                        DESCR = null,
                                        DOCNUMBER = docNumber + (documents.Count * i) + 1 + docIndex,
                                        DOCID = seq_ems_participant_docs + (documents.Count * i) + docIndex,
                                        DOCTITLE = document.DOCTITLE,
                                        EXTSVC_EXTID = null,
                                        EXTSVC_VENDOR_SERVICE_ID = null,
                                        FILENAME = document.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.GRANTID == x.EntityId || gd.RSAWARDID == x.EntityId)?.FILENAME ?? document.FILENAME,
                                        FILESIZE = document.FILESIZE,
                                        ISRESTRICTED = "N",
                                        ISSECURITYCERTIFICATE = "N",
                                        ISSECURITYISSUECERTIFICATE = "Y",
                                        LASTMODDATETIME = DateTime.Now,
                                        LASTMODUSERID = 0,
                                        MERGETYPEDOCUMENT = document.MERGETYPEDOCUMENT,
                                        PUBLICFLAG = document.PUBLICFLAG,
                                        TYPE = null,
                                        EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                                        {
                                            DOCID = seq_ems_participant_docs + (documents.Count * i) + docIndex,
                                            DOCUMENT = document.EMS_GRANT_DOCUMENT.FirstOrDefault()?.DOCUMENT ?? document.EMS_PARTICIPANT_DOCUMENT_FILE.DOCUMENT,
                                            COMPANYID = companyId,
                                        }
                                    }
                                }).ToList()
                            }).ToList()
                        },
                        o =>
                        {
                            o.Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMinutes(1))).When(x => x.RuntimeType == typeof(DateTime) && x.Path.EndsWith(nameof(DOCUMENT_PACKAGE.LASTMODDATETIME)));
                            o.Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMinutes(1))).When(x => x.RuntimeType == typeof(DateTime) && x.Path.EndsWith(nameof(DOCUMENT_ENVELOPE_EVENT.TIMESTAMP)));
                            o.Using<DateTimeOffset>(ctx => ctx.Subject.Should().BeCloseTo(DateTimeOffset.Now, TimeSpan.FromMinutes(1))).When(x => x.RuntimeType == typeof(DateTimeOffset) && x.Path.EndsWith(nameof(DOCUMENT_PACKAGE.LASTMODDATETIME)));
                            o.Using<DateTimeOffset>(ctx => ctx.Subject.Should().BeCloseTo(DateTimeOffset.Now, TimeSpan.FromMinutes(1))).When(x => x.RuntimeType == typeof(DateTimeOffset) && x.Path.EndsWith(nameof(DOCUMENT_ENVELOPE_EVENT.TIMESTAMP)));
                            return o;
                        });
                    });
            }

            private void Migrate_Companies_Should_Migrate_GrantAcceptancePackage(
                List<EMS_PARTICIPANT_DOCUMENT> documents,
                Action<IOracleContext> configure,
                Action<IDocumentRepository, EMS_PARTICIPANT_DOCUMENT> configureDocumentRepository,
                Action<IMigrationScheduleDal> configureDal,
                Action<DocumentPackageGrantAcceptance> assert)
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

                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                    .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENT_FILES, new List<EMS_PARTICIPANT_DOCUMENT_FILE>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>())
                    // DEV NOTE: Explicitly calling out to not set EMS_PARITICIPANT_DOCUMENT_CNTR as we want it to be null. 
                    // In practice, this entity should never need to be populated and should therefor never need to not be null
                    //.WithMockData(o => o.EMS_PARTICIPANT_DOCUMENT_CNTR, null as List<EMS_PARTICIPANT_DOCUMENT_CNTR>) 
                    ;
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
                configureDal(migrationScheduleDal);

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
                    .Returns(Task.CompletedTask);

                documents.ForEach(d => configureDocumentRepository(documentRepository, d));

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
                assert(oracleContext.DOCUMENT_PACKAGES.Should()
                    .ContainSingle()
                    .Which
                    .Should()
                    .BeOfType<DocumentPackageGrantAcceptance>()
                    .Which);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class ExerciseAgreementPackage
        {

            [Fact]
            public void Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_NoExercises()
            {
                int exercisePackageId = 11;
                int planId = 11;
                string expectedPhone = "the phone";
                var equityHolder = new EMS_EQUITYHOLDER()
                {
                    FIRSTNAME = "fname",
                    LASTNAME = "lname",
                    EQUITYHOLDERCODE = "eqh code",
                    EMAILADDRESS = "the email",
                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                    {
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-3),
                            CELLPHONE = "123456789",
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-2),
                            CELLPHONE = expectedPhone,
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-1),
                            CELLPHONE = "159483726",
                            LOCATIONTYPECODE = "W"
                        }
                    }
                };

                var plans = new List<BS__EMS_STOCK_OPTION_PLAN>()
                {
                    new BS__EMS_STOCK_OPTION_PLAN()
                    {
                        STOCKOPTIONPLANID = planId,
                        EXERCISEPACKAGECODEID = exercisePackageId
                    }
                };
                this.Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_WithExercises(exercisePackageId, planId,
                    expectedPhone,
                    equityHolder,
                    new List<EMS_GRANT_DOCUMENT>()
                    {
                    },
                    new List<(decimal, List<EMS_GRANT_DOCUMENT>)>()
                    {
                        (1, new List<EMS_GRANT_DOCUMENT>())
                    },
                    plans,
                    new List<(BS__EMS_STOCK_OPTION_EXERCISE, EnvelopeStatus, RecipientStatus)>()
                    {
                    },
                    new List<BS__EMS_STOCK_OPTION_EXERCISE>()
                    {
                    },
                    new List<EMS_PARTICIPANT_DOCUMENT>() { });
            }

            [Theory]
            [InlineData(GrantActionStatus.Accepted, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            [InlineData(GrantActionStatus.Declined, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            [InlineData(GrantActionStatus.Acknowledged, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            public void Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_SingleExercise(GrantActionStatus grantActionStatus, EnvelopeStatus envelopeStatus, RecipientStatus recipientStatus)
            {
                int exercisePackageId = 11;
                int planId = 11;
                int exerciseId = 1;
                int docNumber = 123;
                int categoryId = 43;
                string expectedPhone = "the phone";
                var equityHolder = new EMS_EQUITYHOLDER()
                {
                    FIRSTNAME = "fname",
                    LASTNAME = "lname",
                    EQUITYHOLDERCODE = "eqh code",
                    EMAILADDRESS = "the email",
                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                    {
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-3),
                            CELLPHONE = "123456789",
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-2),
                            CELLPHONE = expectedPhone,
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-1),
                            CELLPHONE = "159483726",
                            LOCATIONTYPECODE = "W"
                        }
                    }
                };
                var plans = new List<BS__EMS_STOCK_OPTION_PLAN>()
                {
                    new BS__EMS_STOCK_OPTION_PLAN()
                    {
                        STOCKOPTIONPLANID = planId,
                        EXERCISEPACKAGECODEID = exercisePackageId
                    }
                };

                var exerciseDocuments = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                         COMPANYID = companyId,
                         DOCID = 2,
                         DESCR = "",
                         DOCNUMBER = docNumber,
                         ASOFDATE = DateTime.Now.AddDays(-5),
                         CATEGORYID = categoryId,
                         FILESIZE = 1000,
                         MERGETYPEDOCUMENT = "N",
                         PUBLICFLAG = "N",
                         TYPE = "the type" + 2,
                        EMS_GRANT_DOCUMENT = new List<EMS_GRANT_DOCUMENT>()
                        {
                            new EMS_GRANT_DOCUMENT()
                            {
                                EXERCISEID = exerciseId
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_LINK()
                            {
                                COMPANYID = companyId,
                                DOCID = 2,
                                SOURCEID = exerciseId,
                                SOURCETYPE = "EXERCISE"
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                        {
                            DOCUMENT = new byte[] { 1, 2, 3 }
                        }
                    }
                };

                var stockOptionExercise1 = new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    EXERCISEID = exerciseId,
                    BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = equityHolder,
                        GRANTACTIONSTATUSCODE = (decimal)grantActionStatus,
                        COMPANYID = companyId,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = planId,
                            EXERCISEPACKAGECODEID = exercisePackageId
                        }
                    }
                };

                this.Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_WithExercises(exercisePackageId, planId,
                    expectedPhone,
                    equityHolder,
                     new List<EMS_GRANT_DOCUMENT>()
                     {
                         new EMS_GRANT_DOCUMENT()
                         {
                             EXERCISEID = exerciseId
                         }
                     },
                    new List<(decimal, List<EMS_GRANT_DOCUMENT>)>()
                    {
                        (1, new List<EMS_GRANT_DOCUMENT>())
                    },
                    plans,
                    new List<(BS__EMS_STOCK_OPTION_EXERCISE, EnvelopeStatus, RecipientStatus)>()
                    {
                        (stockOptionExercise1, envelopeStatus, recipientStatus)
                    },
                    new List<BS__EMS_STOCK_OPTION_EXERCISE>() {
                        stockOptionExercise1
                    },
                    exerciseDocuments);
            }

            [Theory]
            [InlineData(GrantActionStatus.Accepted, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            [InlineData(GrantActionStatus.Declined, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            [InlineData(GrantActionStatus.Acknowledged, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            public void Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_MultipleExercises(GrantActionStatus grantActionStatus, EnvelopeStatus envelopeStatus, RecipientStatus recipientStatus)
            {
                int exercisePackageId = 11;
                int planId = 11;
                int exerciseId1 = 1;
                int exerciseId2 = 2;
                int docNumber = 123;
                int categoryId = 43;
                string expectedPhone = "the phone";
                var equityHolder = new EMS_EQUITYHOLDER()
                {
                    FIRSTNAME = "fname",
                    LASTNAME = "lname",
                    EQUITYHOLDERCODE = "eqh code",
                    EMAILADDRESS = "the email",
                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                    {
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-3),
                            CELLPHONE = "123456789",
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-2),
                            CELLPHONE = expectedPhone,
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-1),
                            CELLPHONE = "159483726",
                            LOCATIONTYPECODE = "W"
                        }
                    }
                };
                var plans = new List<BS__EMS_STOCK_OPTION_PLAN>()
                {
                    new BS__EMS_STOCK_OPTION_PLAN()
                    {
                        STOCKOPTIONPLANID = planId,
                        EXERCISEPACKAGECODEID = exercisePackageId
                    }
                };

                var exerciseDocuments = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                         COMPANYID = companyId,
                         DOCID = 2,
                         DESCR = "",
                         DOCNUMBER = docNumber,
                         ASOFDATE = DateTime.Now.AddDays(-5),
                         CATEGORYID = categoryId,
                         FILESIZE = 1000,
                         MERGETYPEDOCUMENT = "N",
                         PUBLICFLAG = "N",
                         TYPE = "the type" + 2,
                        EMS_GRANT_DOCUMENT = new List<EMS_GRANT_DOCUMENT>()
                        {
                            new EMS_GRANT_DOCUMENT()
                            {
                                EXERCISEID = exerciseId1
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_LINK()
                            {
                                COMPANYID = companyId,
                                DOCID = 2,
                                SOURCEID = exerciseId1,
                                SOURCETYPE = "EXERCISE"
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                        {
                            DOCUMENT = new byte[] { 1, 2, 3 }
                        }
                    },
                     new EMS_PARTICIPANT_DOCUMENT()
                    {
                         COMPANYID = companyId,
                         DOCID = 3,
                         DESCR = "",
                         DOCNUMBER = docNumber+1,
                         ASOFDATE = DateTime.Now.AddDays(-5),
                         CATEGORYID = categoryId,
                         FILESIZE = 1000,
                         MERGETYPEDOCUMENT = "N",
                         PUBLICFLAG = "N",
                         TYPE = "the type" + 2,
                        EMS_GRANT_DOCUMENT = new List<EMS_GRANT_DOCUMENT>()
                        {
                            new EMS_GRANT_DOCUMENT()
                            {
                                EXERCISEID = exerciseId2
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_LINK()
                            {
                                COMPANYID = companyId,
                                DOCID = 3,
                                SOURCEID = exerciseId2,
                                SOURCETYPE = "EXERCISE"
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                        {
                            DOCUMENT = new byte[] { 1, 2, 3 }
                        }
                    }
                };

                var stockOptionExercise1 = new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    EXERCISEID = exerciseId1,
                    BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = equityHolder,
                        GRANTACTIONSTATUSCODE = (decimal)grantActionStatus,
                        COMPANYID = companyId,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = planId,
                            EXERCISEPACKAGECODEID = exercisePackageId
                        }
                    }
                };


                var stockOptionExercise2 = new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    EXERCISEID = exerciseId2,
                    BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = equityHolder,
                        GRANTACTIONSTATUSCODE = (decimal)grantActionStatus,
                        COMPANYID = companyId,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = planId,
                            EXERCISEPACKAGECODEID = exercisePackageId
                        }
                    }
                };

                this.Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_WithExercises(exercisePackageId, planId,
                    expectedPhone,
                    equityHolder,
                     new List<EMS_GRANT_DOCUMENT>()
                     {
                         new EMS_GRANT_DOCUMENT()
                         {
                             EXERCISEID = exerciseId1
                         },
                         new EMS_GRANT_DOCUMENT()
                         {
                             EXERCISEID = exerciseId2
                         }
                     },
                    new List<(decimal, List<EMS_GRANT_DOCUMENT>)>()
                    {
                        (1, new List<EMS_GRANT_DOCUMENT>())
                    },
                    plans,
                    new List<(BS__EMS_STOCK_OPTION_EXERCISE, EnvelopeStatus, RecipientStatus)>()
                    {
                        (stockOptionExercise1, envelopeStatus, recipientStatus),
                        (stockOptionExercise2, envelopeStatus, recipientStatus)
                    },
                    new List<BS__EMS_STOCK_OPTION_EXERCISE>() {
                        stockOptionExercise1,stockOptionExercise2
                    },
                    exerciseDocuments);
            }

            [Theory]
            [InlineData(GrantActionStatus.Accepted, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            [InlineData(GrantActionStatus.Declined, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            [InlineData(GrantActionStatus.Acknowledged, EnvelopeStatus.Completed, RecipientStatus.Completed)]
            public void Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_MultipleDocumentsExercise(GrantActionStatus grantActionStatus, EnvelopeStatus envelopeStatus, RecipientStatus recipientStatus)
            {
                int exercisePackageId = 11;
                int planId = 11;
                int exerciseId1 = 1;
                int docNumber = 123;
                int categoryId = 43;
                string expectedPhone = "the phone";
                var equityHolder = new EMS_EQUITYHOLDER()
                {
                    FIRSTNAME = "fname",
                    LASTNAME = "lname",
                    EQUITYHOLDERCODE = "eqh code",
                    EMAILADDRESS = "the email",
                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                    {
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-3),
                            CELLPHONE = "123456789",
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-2),
                            CELLPHONE = expectedPhone,
                            LOCATIONTYPECODE = "R"
                        },
                        new EMS_EQUITYHOLDER_LOCATION()
                        {
                            ASOFDATE = DateTime.Now.AddDays(-1),
                            CELLPHONE = "159483726",
                            LOCATIONTYPECODE = "W"
                        }
                    }
                };
                var plans = new List<BS__EMS_STOCK_OPTION_PLAN>()
                {
                    new BS__EMS_STOCK_OPTION_PLAN()
                    {
                        STOCKOPTIONPLANID = planId,
                        EXERCISEPACKAGECODEID = exercisePackageId
                    }
                };

                var exerciseDocuments = new List<EMS_PARTICIPANT_DOCUMENT>()
                {
                    new EMS_PARTICIPANT_DOCUMENT()
                    {
                         COMPANYID = companyId,
                         DOCID = 2,
                         DESCR = "",
                         DOCNUMBER = docNumber,
                         ASOFDATE = DateTime.Now.AddDays(-5),
                         CATEGORYID = categoryId,
                         FILESIZE = 1000,
                         MERGETYPEDOCUMENT = "N",
                         PUBLICFLAG = "N",
                         TYPE = "the type" + 2,
                        EMS_GRANT_DOCUMENT = new List<EMS_GRANT_DOCUMENT>()
                        {
                            new EMS_GRANT_DOCUMENT()
                            {
                                EXERCISEID = exerciseId1
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_LINK()
                            {
                                COMPANYID = companyId,
                                DOCID = 2,
                                SOURCEID = exerciseId1,
                                SOURCETYPE = "EXERCISE"
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                        {
                            DOCUMENT = new byte[] { 1, 2, 3 }
                        }
                    },
                     new EMS_PARTICIPANT_DOCUMENT()
                    {
                         COMPANYID = companyId,
                         DOCID = 3,
                         DESCR = "",
                         DOCNUMBER = docNumber+1,
                         ASOFDATE = DateTime.Now.AddDays(-5),
                         CATEGORYID = categoryId,
                         FILESIZE = 1000,
                         MERGETYPEDOCUMENT = "N",
                         PUBLICFLAG = "N",
                         TYPE = "the type" + 2,
                        EMS_GRANT_DOCUMENT = new List<EMS_GRANT_DOCUMENT>()
                        {
                            new EMS_GRANT_DOCUMENT()
                            {
                                EXERCISEID = exerciseId1
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_LINK()
                            {
                                COMPANYID = companyId,
                                DOCID = 3,
                                SOURCEID = exerciseId1,
                                SOURCETYPE = "EXERCISE"
                            }
                        },
                        EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                        {
                            DOCUMENT = new byte[] { 1, 2, 3 }
                        }
                    }
                };

                var stockOptionExercise1 = new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    EXERCISEID = exerciseId1,
                    BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = equityHolder,
                        GRANTACTIONSTATUSCODE = (decimal)grantActionStatus,
                        COMPANYID = companyId,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = planId,
                            EXERCISEPACKAGECODEID = exercisePackageId
                        }
                    }
                };

                this.Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_WithExercises(exercisePackageId, planId,
                    expectedPhone,
                    equityHolder,
                     new List<EMS_GRANT_DOCUMENT>()
                     {
                         new EMS_GRANT_DOCUMENT()
                         {
                             EXERCISEID = exerciseId1
                         },
                         new EMS_GRANT_DOCUMENT()
                         {
                             EXERCISEID = exerciseId1
                         }
                     },
                    new List<(decimal, List<EMS_GRANT_DOCUMENT>)>()
                    {
                        (1, new List<EMS_GRANT_DOCUMENT>())
                    },
                    plans,
                    new List<(BS__EMS_STOCK_OPTION_EXERCISE, EnvelopeStatus, RecipientStatus)>()
                    {
                        (stockOptionExercise1, envelopeStatus, recipientStatus)
                    },
                    new List<BS__EMS_STOCK_OPTION_EXERCISE>() {
                        stockOptionExercise1
                    },
                    exerciseDocuments);
            }


            private void Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_WithExercises(
                int exercisePackageId,
                int planId,
                string expectedPhone,
                EMS_EQUITYHOLDER equityHolder,
                List<EMS_GRANT_DOCUMENT> grantDocs,
                List<(decimal, List<EMS_GRANT_DOCUMENT>)> docIds,
                List<BS__EMS_STOCK_OPTION_PLAN> plans,
                List<(BS__EMS_STOCK_OPTION_EXERCISE, EnvelopeStatus, RecipientStatus)> stockOptionExercises,
                List<BS__EMS_STOCK_OPTION_EXERCISE> exercices,
                List<EMS_PARTICIPANT_DOCUMENT> exerciseDocuments)
            {
                int docNumber = 123;
                int categoryId = 43;
                var documents = docIds.Select(docData => new EMS_PARTICIPANT_DOCUMENT()
                {
                    COMPANYID = companyId,
                    DOCID = docData.Item1,
                    DOCNUMBER = docNumber,
                    ASOFDATE = DateTime.Now.AddDays(-5),
                    CATEGORYID = categoryId,
                    CONTENTTYPE = "the content type" + docData.Item1,
                    DOCTITLE = "The doc title" + docData.Item1,
                    FILENAME = "the file name" + docData.Item1,
                    FILESIZE = 1098,
                    MERGETYPEDOCUMENT = "merge type doc" + docData.Item1,
                    PUBLICFLAG = "the public flag" + docData.Item1,
                    TYPE = "the type" + docData.Item1,
                    EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                    {
                        PREFIX = "pre" + docData.Item1,
                        CATEGORYID = categoryId,
                    },
                    EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_LINK()
                            {
                                COMPANYID = companyId,
                                DOCID = docData.Item1,
                                EXERCISEPACKAGECODEID = exercisePackageId,
                                SOURCETYPE = null
                            }
                        },
                    EMS_GRANT_DOCUMENT = docData.Item2,
                    EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                    {
                        DOCUMENT = new byte[] { 1, 2, 3 }
                    }
                }).ToList();

                this.Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_WithExercises(exercisePackageId, planId, expectedPhone, equityHolder, grantDocs, documents, plans, stockOptionExercises, exercices, exerciseDocuments);
            }
            private void Migrate_Companies_Should_Migrate_ExerciseAgreementPackage_WithExercises(
               int exercisePackageId,
               int planId,
               string expectedPhone,
               EMS_EQUITYHOLDER equityHolder,
               List<EMS_GRANT_DOCUMENT> grantDocs,
               List<EMS_PARTICIPANT_DOCUMENT> documents,
               List<BS__EMS_STOCK_OPTION_PLAN> plans,
               List<(BS__EMS_STOCK_OPTION_EXERCISE, EnvelopeStatus, RecipientStatus)> stockOptionExercises,
               List<BS__EMS_STOCK_OPTION_EXERCISE> exercices,
               List<EMS_PARTICIPANT_DOCUMENT> exerciseDocuments)
            {
                // sequence variable names must match name in db. Currently re-using variable name for sequence in mock.
                const int seq_document_package = 20;
                const int seq_document_package_recipient = 30;
                const int seq_document_package_recipient_link = 40;
                const int seq_document_envelope = 50;
                const int seq_document_package_release = 60;
                const int seq_document_envelope_event = 70;
                const int seq_document_envelope_rcpt = 80;
                const int seq_document_envl_rcpt_link = 90;
                const int seq_ems_participant_docs = 100;
                const int seq_document_envelope_document = 110;
                decimal docNumber = documents.Max(d => d.DOCNUMBER);
                string epcValue = "gpc code";

                int expectedEnvelopeCount = (exerciseDocuments.GroupBy(d => d.EMS_PARTICIPANT_DOCUMENT_LINK.FirstOrDefault().SOURCEID)
                .Select(d => d)).Count();

                this.Migrate_Companies_Should_Migrate_ExerciseAgreementPackage(documents,
                    o => o.WithMockData(x => x.V_EMS_P_DOC_LINK, documents.Select(d => d.DOCID).Select(docId => new V_EMS_P_DOC_LINK()
                    {
                        DOCID = docId,
                        COMPANYID = companyId,
                        SOURCEID = exercisePackageId,
                        SOURCENAME = DocumentManagementMigrationRepository.DocumentLinkType.ExercisePackage
                    }).ToList())
                        .WithMockData(x => x.BS__EMS_STOCK_OPTION_EXERCISES, stockOptionExercises.Select(x => x.Item1).ToList())
                        .WithMockData(x => x.BS__LOOKUP_VALUES, new List<BS__LOOKUP_VALUE>()
                        {
                            new BS__LOOKUP_VALUE()
                            {
                                LOOKUPID = exercisePackageId,
                                VALUE = epcValue
                            },
                            new BS__LOOKUP_VALUE()
                            {
                                LOOKUPID = exercisePackageId + 1,
                                VALUE = epcValue + " bad"
                            }
                        })
                        .WithMockSequence(nameof(seq_document_package), seq_document_package)
                        .WithMockSequence(nameof(seq_document_package_recipient), seq_document_package_recipient)
                        .WithMockSequence(nameof(seq_document_package_recipient_link), seq_document_package_recipient_link)
                        .WithMockSequence(nameof(seq_document_envelope), seq_document_envelope)
                        .WithMockSequence(nameof(seq_document_package_release), seq_document_package_release)
                        .WithMockSequence(nameof(seq_document_envelope_event), seq_document_envelope_event)
                        .WithMockSequence(nameof(seq_document_envelope_rcpt), seq_document_envelope_rcpt)
                        .WithMockSequence(nameof(seq_document_envl_rcpt_link), seq_document_envl_rcpt_link)
                        .WithMockSequence(nameof(seq_ems_participant_docs), seq_ems_participant_docs)
                        .WithMockSequence(nameof(seq_document_envelope_document), seq_document_envelope_document),
                    (dr, d) =>
                    {
                        documents.ForEach(doc =>
                        {
                            dr.GetDocumentById((int)companyId, (int)doc.DOCID, null).Returns(null as Document);
                            dr.GetDocumentById((int)companyId, (int)doc.DOCID, "LTIP")
                            .Returns(new Document()
                            {
                                Id = (int)doc.DOCID,
                                CompanyId = (int)companyId,
                                Links = new List<DocumentLink>()
                                {
                                    new DocumentLink()
                                    {
                                        Id = exercisePackageId,
                                        Type = DocumentManagementMigrationRepository.DocumentLinkType.ExercisePackage,
                                    }
                                }
                            });
                        });
                    },
                    dal =>
                    {
                        dal.GetEmsParticipantDocuments(companyId).Returns(documents.AsQueryable());
                        dal.GetDocumentPackageReleases(companyId).Returns(new List<DOCUMENT_PACKAGE_RELEASE>().AsQueryable());
                        dal.GetEmsParticipantDocumentCounters(companyId).Returns(new List<EMS_PARTICIPANT_DOCUMENT_CNTR>()
                        {
                            new EMS_PARTICIPANT_DOCUMENT_CNTR()
                            {
                                COMPANYID = companyId,
                                NEXTNUMBER = docNumber + 1
                            }
                        }.AsQueryable());
                        dal.GetStockOptionPlans(companyId).Returns(plans.AsQueryable());
                        dal.GetGrantDocuments(companyId).Returns(grantDocs.AsQueryable());
                        dal.GetStockOptionExercises(companyId).Returns(exercices.AsQueryable());

                        dal.GetViewEmsParticipantDocumentLink(companyId).Returns(documents.Select(doc => new V_EMS_P_DOC_LINK()
                        {
                            SOURCEID = exercisePackageId,
                            SOURCETYPE = DocumentManagementMigrationRepository.DocumentLinkType.ExercisePackage,
                            DOCID = doc.DOCID
                        }).AsQueryable());
                    },
                    p =>
                    {
                        p.Should().BeEquivalentTo(new DocumentPackageExerciseAgreement()
                        {
                            BS__EMS_COMPANY = null,
                            COMPANYID = companyId,
                            DESCRIPTION = null,
                            DOCUMENTPACKAGEID = seq_document_package,
                            EXERCISEPACKAGECODEID = exercisePackageId,
                            ISDELETED = null,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                            NAME = epcValue,
                            DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                            {
                                new DocumentPackageRecipientDynamic()
                                {
                                    DOCUMENTPACKAGERECIPIENTID = seq_document_package_recipient,
                                    LASTMODDATETIME = DateTime.Now,
                                    LASTMODUSERID = 0,
                                    RecipientAuth = RecipientAuth.Portal,
                                    RecipientDynamicType = RecipientDynamicType.LinkedPlans,
                                    RECIPIENTINDEX = 1,
                                    RecipientRole = RecipientRole.Signer,
                                    SIGNORDER = 1,
                                    DOCUMENT_PKG_RCPT_LINKS = new List<DOCUMENT_PKG_RCPT_LINK>()
                                    {
                                        new DocumentPackageRecipientLinkPlan()
                                        {
                                            DOCUMENTPKGRCPTLINKID = seq_document_package_recipient_link,
                                            STOCKOPTIONPLANID = planId,
                                            LASTMODDATETIME = DateTime.Now,
                                            LASTMODUSERID = 0,
                                        }
                                    }
                                }
                            },
                            DOCUMENT_PACKAGE_DOCUMENTS = documents.Select((x, i) => new DOCUMENT_PACKAGE_DOCUMENT()
                            {
                                DOCID = x.DOCID,
                                DOCUMENTINDEX = i + 1,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0
                            }).ToList(),
                            DOCUMENT_ENVELOPES = stockOptionExercises.Select(x => new { EntityId = x.Item1.EXERCISEID, LinkType = RecipientLinkType.Exercise, EnvelopeStatus = x.Item2, RecipientStatus = x.Item3 })
                            .Select((x, i) => new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = seq_document_envelope + i,
                                EnvelopeStatus = x.EnvelopeStatus,
                                EXTERNALID = null,
                                VENDORURL = null,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COMPANYID = companyId,
                                    COUNTER = 1 + i,
                                    DOCUMENTPACKAGERELEASEID = seq_document_package_release + i,
                                },
                                DOCUMENT_ENVELOPE_EVENTS = new List<DOCUMENT_ENVELOPE_EVENT>()
                                {
                                    new DOCUMENT_ENVELOPE_EVENT()
                                    {
                                        DOCUMENTENVELOPEEVENTID = seq_document_envelope_event + (2 * i),
                                        EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                                        EnvelopeEventType = EnvelopeEventType.Created,
                                        PERFORMEDBY = ConstantProvider.SystemUserName,
                                        TIMESTAMP = DateTime.Now,
                                        USERID = 0,
                                    },
                                    new DOCUMENT_ENVELOPE_EVENT()
                                    {
                                        DOCUMENTENVELOPEEVENTID = seq_document_envelope_event + (2 * i) + 1,
                                        EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                                        EnvelopeEventType = EnvelopeEventType.Migration,
                                        PERFORMEDBY = ConstantProvider.SystemUserName,
                                        TIMESTAMP = DateTime.Now,
                                        USERID = 0,
                                    },
                                },
                                DOCUMENT_ENVELOPE_RECIPIENTS = new List<DOCUMENT_ENVELOPE_RECIPIENT>()
                                {
                                    new DOCUMENT_ENVELOPE_RECIPIENT()
                                    {
                                        DOCUMENTENVELOPERECIPIENTID = seq_document_envelope_rcpt + i,
                                        EMAIL = equityHolder.EMAILADDRESS,
                                        EXTERNALID = null,
                                        FIRSTNAME = equityHolder.FIRSTNAME,
                                        LASTNAME =equityHolder.LASTNAME,
                                        RecipientAuth = RecipientAuth.Portal,
                                        RECIPIENTINDEX = 1,
                                        RecipientRole = RecipientRole.Signer,
                                        RecipientStatus = x.RecipientStatus,
                                        RecipientType = RecipientType.Dynamic,
                                        SIGNORDER = 1,
                                        SMSPHONE = expectedPhone,
                                        VENDORURL = null,
                                        DOCUMENT_ENVELOPE_RCPT_LINKS = new List<DOCUMENT_ENVELOPE_RCPT_LINK>()
                                        {
                                            new DOCUMENT_ENVELOPE_RCPT_LINK()
                                            {
                                                DOCUMENTENVELOPERCPTLINKID = seq_document_envl_rcpt_link + i,
                                                DOCUMENTPACKAGERECIPIENTID = seq_document_package_recipient,
                                                ENTITYLINKID = x.EntityId,
                                                RecipientLinkType = x.LinkType,
                                            }
                                        },
                                        DOCUMENT_ENVELOPE_EVENTS = new  List<DOCUMENT_ENVELOPE_EVENT>()
                                    }
                                },
                                DOCUMENT_ENVELOPE_DOCUMENTS = exerciseDocuments.Select((document, docIndex) => new DOCUMENT_ENVELOPE_DOCUMENT()
                                {
                                    DOCUMENTENVELOPEDOCUMENTID = seq_document_envelope_document + (grantDocs.Count * i) + docIndex,
                                    DOCUMENTINDEX = docIndex + 1,
                                    EXTERNALID = null,
                                    EMS_PARTICIPANT_DOCUMENT = new EMS_PARTICIPANT_DOCUMENT()
                                    {
                                        ACCEPTANCEREQUIRED = "N",
                                        ASOFDATE = document.ASOFDATE,
                                        CATEGORYID = document.CATEGORYID,
                                        COMPANYID = companyId,
                                        CONTENTTYPE = document.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.EXERCISEID == x.EntityId || gd.RSAWARDID == x.EntityId)?.CONTENTTYPE ?? document.CONTENTTYPE,
                                        DELETEDFLAG = "N",
                                        DESCR = null,
                                        DOCNUMBER = docNumber + (documents.Count * i) + 1 + docIndex,
                                        DOCID = seq_ems_participant_docs + (documents.Count * i) + docIndex,
                                        DOCTITLE = document.DOCTITLE,
                                        EXTSVC_EXTID = null,
                                        EXTSVC_VENDOR_SERVICE_ID = null,
                                        FILENAME = document.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.EXERCISEID == x.EntityId || gd.RSAWARDID == x.EntityId)?.FILENAME ?? document.FILENAME,
                                        FILESIZE = document.FILESIZE,
                                        ISRESTRICTED = "N",
                                        ISSECURITYCERTIFICATE = "N",
                                        ISSECURITYISSUECERTIFICATE = "Y",
                                        LASTMODDATETIME = DateTime.Now,
                                        LASTMODUSERID = 0,
                                        MERGETYPEDOCUMENT = document.MERGETYPEDOCUMENT,
                                        PUBLICFLAG = document.PUBLICFLAG,
                                        TYPE = null,
                                        EMS_PARTICIPANT_DOCUMENT_FILE = new EMS_PARTICIPANT_DOCUMENT_FILE()
                                        {
                                            DOCID = seq_ems_participant_docs + (documents.Count * i) + docIndex,
                                            DOCUMENT = document.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.EXERCISEID == x.EntityId || gd.RSAWARDID == x.EntityId)?.DOCUMENT ?? document.EMS_PARTICIPANT_DOCUMENT_FILE.DOCUMENT,
                                            COMPANYID = companyId,
                                        }
                                    }
                                }).ToList()
                            }).ToList()
                        },
                        o =>
                        {
                            o.Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMinutes(1))).When(x => x.RuntimeType == typeof(DateTime) && x.Path.EndsWith(nameof(DOCUMENT_PACKAGE.LASTMODDATETIME)));
                            o.Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMinutes(1))).When(x => x.RuntimeType == typeof(DateTime) && x.Path.EndsWith(nameof(DOCUMENT_ENVELOPE_EVENT.TIMESTAMP)));
                            o.Using<DateTimeOffset>(ctx => ctx.Subject.Should().BeCloseTo(DateTimeOffset.Now, TimeSpan.FromMinutes(1))).When(x => x.RuntimeType == typeof(DateTimeOffset) && x.Path.EndsWith(nameof(DOCUMENT_PACKAGE.LASTMODDATETIME)));
                            o.Using<DateTimeOffset>(ctx => ctx.Subject.Should().BeCloseTo(DateTimeOffset.Now, TimeSpan.FromMinutes(1))).When(x => x.RuntimeType == typeof(DateTimeOffset) && x.Path.EndsWith(nameof(DOCUMENT_ENVELOPE_EVENT.TIMESTAMP)));
                            o.Excluding(ctx => ctx.DOCUMENT_ENVELOPES);
                            return o;
                        });
                        p.DOCUMENT_ENVELOPES.Should().HaveCount(expectedEnvelopeCount);
                    });
            }


            private void Migrate_Companies_Should_Migrate_ExerciseAgreementPackage(
                List<EMS_PARTICIPANT_DOCUMENT> documents,
                Action<IOracleContext> configure,
                Action<IDocumentRepository, EMS_PARTICIPANT_DOCUMENT> configureDocumentRepository,
                Action<IMigrationScheduleDal> configureDal,
                Action<DocumentPackageExerciseAgreement> assert)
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

                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENTS, new List<EMS_PARTICIPANT_DOCUMENT>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_RCPT_LINKS, new List<DOCUMENT_ENVELOPE_RCPT_LINK>())
                    .WithMockData(o => o.DOCUMENT_PACKAGE_DOCUMENTS, new List<DOCUMENT_PACKAGE_DOCUMENT>())
                    .WithMockData(o => o.EMS_PARTICIPANT_DOCUMENT_FILES, new List<EMS_PARTICIPANT_DOCUMENT_FILE>())
                    .WithMockData(o => o.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>())
                    // DEV NOTE: Explicitly calling out to not set EMS_PARITICIPANT_DOCUMENT_CNTR as we want it to be null. 
                    // In practice, this entity should never need to be populated and should therefor never need to not be null
                    //.WithMockData(o => o.EMS_PARTICIPANT_DOCUMENT_CNTR, null as List<EMS_PARTICIPANT_DOCUMENT_CNTR>) 
                    ;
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
                configureDal(migrationScheduleDal);

                featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId)
                    .Returns(new IsFeatureEnabledResult(null, false, false, null));

                appMonitoringEventService.SubmitDocumentManagementMigrationEvent(Arg.Any<DocumentManagementCompanyDataMigrationEvent>())
                    .Returns(Task.CompletedTask);

                documents.ForEach(d => configureDocumentRepository(documentRepository, d));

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
                assert(oracleContext.DOCUMENT_PACKAGES.Should()
                    .ContainSingle()
                    .Which
                    .Should()
                    .BeOfType<DocumentPackageExerciseAgreement>()
                    .Which);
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
