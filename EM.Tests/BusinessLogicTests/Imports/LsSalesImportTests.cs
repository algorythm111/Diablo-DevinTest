using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using EM.Entities.Results;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using EM.Imports.Common.Services;
using EM.Imports.Common.Services.Interfaces;
using EM.Imports.LSSales.DataAccess.Interfaces;
using EM.Imports.LSSales.DataAccess.Models;
using EM.Imports.LSSales.Services;
using EM.Imports.LSSales.Services.Interfaces;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Imports
{
    public class LsSalesImportTests
    {
        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(1, 1, "TestCompany", "Participant01", "10","8","4.50", "01/01/2021",1)]
        [InlineData(2, 1, "TestCompany", "Participant01", "10", "8", "4.50", "01/01/2019", 1)]
        [InlineData(2, 1, "TestCompany", "Participant01", "10", "101", "4.50", "01/01/2021", 1)]
        [InlineData(3, 1, "TestCompany", "Participant01", "10", "101", "4.50", "01/01/2019", 1)]
        [InlineData(2, 1, "TestCompany", "", "10", "8", "4.50", "01/01/2021", 1)]
        [InlineData(3, 1, "TestCompany", "", "", "8", "4.50", "01/01/2021", 1)]
        public void ImportTest(
            int errorCount,
            int runLogid, 
            string clientCompanyId,            
            string participantId,
            string lotId,
            string numberOfShares,
            string salePrice,
            string saleDate,
            int fileRecNum)
        {
            IDbContextTransactionProxy dbContextTransactionProxy = Substitute.For<IDbContextTransactionProxy>();
            IImportDal importDal = Substitute.For<IImportDal>();
            IImportService importService = Substitute.For<IImportService>();
            ILogger<ImportLsSalesService> logger = Substitute.For<ILogger<ImportLsSalesService>>();
            IImportLsSalesDal importLsSalesDal = Substitute.For<IImportLsSalesDal>();
            ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            ILongSharesRepository longSharesRepository = Substitute.For<ILongSharesRepository>();
            IPartnerIntegrationRepository partnerIntegrationRepository = Substitute.For<IPartnerIntegrationRepository>();

            longSharesRepository.CreateLongShareSaleTransaction(default, default, default).ReturnsForAnyArgs(1);

            importLsSalesDal.BeginTransaction().Returns(dbContextTransactionProxy);
            

            importLsSalesDal.GetRecord(default, default, default).ReturnsForAnyArgs(new List<LsSaleRecord>()
            {
                new LsSaleRecord()
                {
                    ParticipantId = participantId,
                    LotId = lotId,
                    NumberOfShares =numberOfShares,
                    SalePrice = salePrice,
                    SaleDate = saleDate,
                    RunLogid = runLogid,
                    FileRecNum = fileRecNum,
                    ClientCompanyId = clientCompanyId
                }
            }.AsQueryable());

            importLsSalesDal.GetStagingInfo(default).ReturnsForAnyArgs(
              new StagingInfo[]
              {
                    new StagingInfo()
                    {
                        CompletedCount = default,
                        FirstUnprocessedFileRecordNumber = fileRecNum
                    }
              }.AsQueryable(),
              new StagingInfo[]
              {
                    new StagingInfo()
                    {
                        CompletedCount = default,
                        FirstUnprocessedFileRecordNumber = null
                    }
              }.AsQueryable());

            companyRepository.GetCompanyByClientCompanyID(default).ReturnsForAnyArgs(new Company() { Id = 1 });
            partnerIntegrationRepository.GetPartnerIdByCompanyId(default).ReturnsForAnyArgs(1);
            importLsSalesDal.GetLongsharesLot(default, default, default).ReturnsForAnyArgs(new EMS_LONG_SHARES_LOT() { LOTID = 10, STATUS = "Active", LOTDATE = new DateTime(2020,01,10) });
            longSharesRepository.GetOutstandingSharesInLot(default).ReturnsForAnyArgs(100);
            featureRepository.IsFeatureEnabled(FeatureCode.LongShares, default).ReturnsForAnyArgs(new IsFeatureEnabledResult());
            

            importLsSalesDal.UpdateRecordStatus(default, default, default).ReturnsForAnyArgs(new SaveResult() { RecordsChanged = 1 });
            // Act
            var uut = CreateUUT(
                importLsSalesDal: importLsSalesDal,
                logger: logger,
                validateService: new ValidateService(importDal, new WorkflowEnumTranslator()),
                importService: importService,
                companyRepository: companyRepository,
                featureRepository: featureRepository,
                longSharesRepository: longSharesRepository,
                longSharesEnumTranslator: new LongSharesEnumTranslator(),
                partnerIntegrationRepository : partnerIntegrationRepository
                );

            uut.Import(runLogid, clientCompanyId);
            
            //Feature Enabled has a private set and hence one error always happens for this test
            // Assert
            longSharesRepository.DidNotReceiveWithAnyArgs().CreateLongShareSaleTransaction(default, default, default);
            importDal.ReceivedWithAnyArgs(errorCount).InsertErrorLog(default);
        }

        private static ImportLsSalesService CreateUUT(
           IImportLsSalesDal importLsSalesDal = null,
           ILogger<ImportLsSalesService> logger = null,
           IValidateService validateService = null,
           IImportService importService = null,
           ICompanyRepository companyRepository = null,
           IFeatureRepository featureRepository = null,
           ILongSharesRepository longSharesRepository = null,
           LongSharesEnumTranslator longSharesEnumTranslator= null,
           IPartnerIntegrationRepository partnerIntegrationRepository = null
         )
        {
            return new ImportLsSalesService(
                importLsSalesDal,
                logger,
                validateService,
                importService,
                companyRepository,
                featureRepository,
                longSharesRepository,
                longSharesEnumTranslator,
                partnerIntegrationRepository
                );
        }
    }
}
