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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using NSubstitute;
using Serilog.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.EntityTests.Repositories
{
    [Trait("TestCategory", "UnitTest")]
    public class DocumentManagementMigrationRepositoryTests
    {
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
            DocumentManagementMigrationRepository uut = this.CreateUUT(logger: logger, migrationScheduleDal: migrationScheduleDal);
            Action a = () => uut.MigrateCompanies();

            // Assert
            a.Should().NotThrow();
        }

        [Fact]
        public void MigrateCompanies_Should_NotThrow_IfNoDocuments()
        {
            // Arrange
            decimal companyId = 12;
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
            DocumentManagementMigrationRepository uut = this.CreateUUT(logger: logger,
                migrationScheduleDal: migrationScheduleDal,
                featureRepository: featureRepository,
                appMonitoringEventService: appMonitoringEventService,
                oracleContext: oracleContext);
            uut.MigrateCompanies();

            // Assert
            featureRepository.Received(1).EnableFeatureForCompany(FeatureCode.DocumentManagement, companyId);
        }

        [Fact]
        // When we add support for stand alone package migration, add/update unit tests appropriately
        public void MigrateCompanies_Should_Throw_If_StandAlonePackage_EquityHolder()
            => this.MigrateCompanies_Should_Throw_If_NotSupported(new EMS_PARTICIPANT_DOCUMENT_LINK()
            {
                EQUITYHOLDERID = 1112
            });

        [Fact]
        // When we add support for stand alone package migration, add/update unit tests appropriately
        public void MigrateCompanies_Should_Throw_If_StandAlonePackage_Grant()
            => this.MigrateCompanies_Should_Throw_If_NotSupported(new EMS_PARTICIPANT_DOCUMENT_LINK()
            {
                GRANTID = 1112
            });

        [Fact]
        // When we add support for stand alone package migration, add/update unit tests appropriately
        public void MigrateCompanies_Should_Throw_If_StandAlonePackage_RSAward()
            => this.MigrateCompanies_Should_Throw_If_NotSupported(new EMS_PARTICIPANT_DOCUMENT_LINK()
            {
                RSAWARDID = 1112
            });

        private void MigrateCompanies_Should_Throw_If_NotSupported(EMS_PARTICIPANT_DOCUMENT_LINK ems_participant_document_link)
        {
            // Arrange
            decimal companyId = 12;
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
                new EMS_PARTICIPANT_DOCUMENT()
                {
                    EMS_PARTICIPANT_DOCUMENT_LINK = new List<EMS_PARTICIPANT_DOCUMENT_LINK>()
                    {
                        ems_participant_document_link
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

            // Act
            DocumentManagementMigrationRepository uut = this.CreateUUT(logger: logger,
                migrationScheduleDal: migrationScheduleDal,
                featureRepository: featureRepository,
                appMonitoringEventService: appMonitoringEventService,
                oracleContext: oracleContext);
            uut.MigrateCompanies();

            // Assert
            migrationSchedules[0].MIGSTATUS.Should().Be(MigrationStatus.Error);
            logger.Logs
                .Last()
                .exception
                .Should()
                .BeOfType<AggregateException>()
                .Which
                .InnerExceptions
                .Should()
                .ContainSingle()
                .Which
                .Should()
                .BeOfType<NotImplementedException>();
        }

        private DocumentManagementMigrationRepository CreateUUT(
            ILogger<DocumentManagementMigrationRepository> logger = null,
            IMigrationScheduleDal migrationScheduleDal = null,
            IOracleContext oracleContext = null,
            IAppMonitoringEventService appMonitoringEventService = null,
            IFeatureRepository featureRepository = null)
        {
            return new DocumentManagementMigrationRepository(logger,
                migrationScheduleDal,
                oracleContext,
                appMonitoringEventService,
                featureRepository);
        }
    }
}
