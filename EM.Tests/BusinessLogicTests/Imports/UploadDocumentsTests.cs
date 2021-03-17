using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Interfaces.Services;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using EM.Imports.Common.Services;
using EM.Imports.Common.Services.Interfaces;
using EM.Imports.UploadDocuments.DataAccess.Interfaces;
using EM.Imports.UploadDocuments.DataAccess.Models;
using EM.Imports.UploadDocuments.Services;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Imports
{
    public class UploadDocumentsTests
    {
        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, null, null, null, "Participant01", "Participants", null, 1, null)]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", 1, "01/01/2021", "Grant01", "I", "Participant01", "Grants", null, 1, "ISO")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", 1, "01/01/2021", "Grant01", "N", "Participant01", "Grants", null, 1, "NQSO")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", 1, "01/01/2021", "Grant01", "CSAR", "Participant01", "Grants", null, 1, "CSAR")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", 1, "01/01/2021", "Grant01", "SSAR", "Participant01", "Grants", null, 1, "SSAR")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", 1, "01/01/2021", "Grant01", "PNQ", "Participant01", "Grants", null, 1, "PNQ")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "A", "Participant01", "Grants", 1, 1, "RSA")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "P", "Participant01", "Grants", 1, 1, "RSP")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "U", "Participant01", "Grants", 1, 1, "RSU")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "PSU", "Participant01", "Grants", 1, 1, "PSU")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "PSS", "Participant01", "Grants", 1, 1, "PSS")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "DSU", "Participant01", "Grants", 1, 1, "DSU")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "CRSU", "Participant01", "Grants", 1, 1, "CRSU")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "CPSU", "Participant01", "Grants", 1, 1, "CPSU")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "DIV", "Participant01", "Grants", 1, 1, "DIV")]
        [InlineData(true, 0, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "PIU", "Participant01", "Grants", 1, 1, "PIU")]
        [InlineData(false, 1, 1, "MISC", "TestCompany", null, 1, "file.pdf", 1, "FriendlyName", null, null, null, null, "Participant01", "Participants", null, 1, null)]
        [InlineData(false, 5, 1, null, "TestCompany", 1, 1, null, 1, null, 1, "01/01/2021", "Grant01", "I", null, null, null, 1, "ISO")]
        [InlineData(false, 3, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, null, null, null, "Participant01", "Grants", null, 1, null)]
        [InlineData(false, 1, 1, "MISC", "TestCompany", 1, null, "file.pdf", 1, "FriendlyName", null, null, null, null, "Participant01", "Participants", null, 1, null)]
        [InlineData(false, 1, 1, "UnknownCategory", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, null, null, null, "Participant01", "Participants", null, 1, null)]
        [InlineData(false, 1, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, null, null, null, "Participant01", "Transactions", null, 1, null)]
        [InlineData(false, 2, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "2021/01/01", "Grant01", "UnknownGrantType", "Participant01", "Grants", null, 1, null)]
        [InlineData(false, 1, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Grant01", "I", "Participant01", "Grants", null, 1, "ISO")]
        [InlineData(false, 1, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", 1, "01/01/2021", "Grant01", "I", "Participant01", "Grants", 1, 1, "ISO")]
        [InlineData(false, 1, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", null, "01/01/2021", "Award01", "A", "Participant01", "Grants", null, 1, "RSA")]
        [InlineData(false, 1, 1, "MISC", "TestCompany", 1, 1, "file.pdf", 1, "FriendlyName", 1, "01/01/2021", "Award01", "A", "Participant01", "Grants", 1, 1, "RSA")]
        [InlineData(false, 2, null, "MISC", "TestCompany", 1, 1, "file.xml", 1, "FriendlyName", null, null, null, null, "Participant01", "Participants", null, 1, null)]
        public void ImportTest(
            bool successful,
            int errorCount,
            int? attachmentNumber,
            string categoryCode,
            string clientCompanyId,
            int? companyId,
            int? equityHolderId,
            string fileName,
            int fileRecNum,
            string friendlyName,
            int? grantId,
            string linkedGrantDate,
            string linkedGrantNumber,
            string linkedGrantType,
            string linkedParticipantId,
            string linkType,
            int? rsAwardId,
            int runLogid,
            string secondaryCode)
        {
            IDbContextTransactionProxy dbContextTransactionProxy = Substitute.For<IDbContextTransactionProxy>();
            IDocumentManagementService documentManagmentService = Substitute.For<IDocumentManagementService>();
            IImportDal importDal = Substitute.For<IImportDal>();
            IImportService importService = Substitute.For<IImportService>();
            ILogger<UploadDocumentsService> logger = Substitute.For<ILogger<UploadDocumentsService>>();
            IUploadDocumentsDal uploadDocumentsDal = Substitute.For<IUploadDocumentsDal>();

            documentManagmentService.CreatePackage(Arg.Any<StandAlonePackage>(), default, default).ReturnsForAnyArgs(new SaveResult() { CreatedIds = new List<int>() { 1 } });

            uploadDocumentsDal.BeginTransaction().Returns(dbContextTransactionProxy);
            uploadDocumentsDal.GetDocumentCategories().Returns(new DocumentCategory[]
            {
                new DocumentCategory() { CategoryId = 1, Prefix = "PART" },
                new DocumentCategory() { CategoryId = 2, Prefix = "PLAN" },
                new DocumentCategory() { CategoryId = 3, Prefix = "TC" },
                new DocumentCategory() { CategoryId = 5, Prefix = "GRNT" },
                new DocumentCategory() { CategoryId = 6, Prefix = "VEXR" },
                new DocumentCategory() { CategoryId = 7, Prefix = "CXFE" },
                new DocumentCategory() { CategoryId = 8, Prefix = "DISP" },
                new DocumentCategory() { CategoryId = 9, Prefix = "ACCT" },
                new DocumentCategory() { CategoryId = 10, Prefix = "SEC" },
                new DocumentCategory() { CategoryId = 11, Prefix = "TAX" },
                new DocumentCategory() { CategoryId = 12, Prefix = "FORM" },
                new DocumentCategory() { CategoryId = 13, Prefix = "EDTR" },
                new DocumentCategory() { CategoryId = 14, Prefix = "MISC" },
                new DocumentCategory() { CategoryId = 15, Prefix = "STMT" },
                new DocumentCategory() { CategoryId = 16, Prefix = "FAQ" },
                new DocumentCategory() { CategoryId = 17, Prefix = "PATT" }
            }.AsQueryable());
            uploadDocumentsDal.GetMinimumErrorLogRowNumber(default).ReturnsForAnyArgs(-1);
            uploadDocumentsDal.GetRecord(default, default, default).ReturnsForAnyArgs(new List<UploadDocument>()
            {
                new UploadDocument()
                {
                    AttachmentNumber = attachmentNumber,
                    CategoryCode = categoryCode,
                    ClientCompanyId = clientCompanyId,
                    CompanyId = companyId,
                    Data = null,
                    EquityHolderId = equityHolderId,
                    FileName = fileName,
                    FileRecNum = fileRecNum,
                    FriendlyName = friendlyName,
                    GrantId = grantId,
                    LinkedGrantDate = linkedGrantDate,
                    LinkedGrantNumber = linkedGrantNumber,
                    LinkedGrantType = linkedGrantType,
                    LinkedParticipantId  = linkedParticipantId,
                    LinkType = linkType,
                    RsAwardId = rsAwardId,
                    RunLogid = runLogid,
                    SecondaryCode = secondaryCode
                }
            }.AsQueryable());
            uploadDocumentsDal.GetStagingInfo(default).ReturnsForAnyArgs(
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
            uploadDocumentsDal.UpdateRecordStatus(default, default, default).ReturnsForAnyArgs(new SaveResult() { RecordsChanged = 1 });

            // Act
            var uut = CreateUUT(
                documentManagmentService: documentManagmentService,
                importService: importService,
                logger: logger,
                uploadDocumentsDal: uploadDocumentsDal,
                validateService: new ValidateService(importDal, new WorkflowEnumTranslator()));

            uut.Import(runLogid, clientCompanyId);

            // Assert
            if (successful)
            {
                importDal.DidNotReceiveWithAnyArgs().InsertErrorLog(default);
                documentManagmentService.ReceivedWithAnyArgs().CreatePackage(Arg.Any<StandAlonePackage>(), default, default);
            }
            else
            {
                documentManagmentService.DidNotReceiveWithAnyArgs().CreatePackage(Arg.Any<StandAlonePackage>(), default, default);
                importDal.ReceivedWithAnyArgs(errorCount).InsertErrorLog(default);
            }
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, 1, "TestCompany", 1, -1, "NotInHeader.pdf", 1)]
        [InlineData(false, 1, "TestCompany", 1, 0, "NotInHeader.pdf", 1)]
        public void ImportUnassociatedFileTest(
            bool successful,
            int attachmentNumber,
            string clientCompanyId,
            int fileRecNum,
            int minErrorLogRowNumber,
            string name,
            int runLogid
            )
        {
            IDbContextTransactionProxy dbContextTransactionProxy = Substitute.For<IDbContextTransactionProxy>();
            IDocumentManagementService documentManagmentService = Substitute.For<IDocumentManagementService>();
            IImportDal importDal = Substitute.For<IImportDal>();
            IImportService importService = Substitute.For<IImportService>();
            ILogger<UploadDocumentsService> logger = Substitute.For<ILogger<UploadDocumentsService>>();
            IUploadDocumentsDal uploadDocumentsDal = Substitute.For<IUploadDocumentsDal>();

            documentManagmentService.CreatePackage(Arg.Any<StandAlonePackage>(), default, default).ReturnsForAnyArgs(new SaveResult() { CreatedIds = new List<int>() { 1 } });

            uploadDocumentsDal.BeginTransaction().Returns(dbContextTransactionProxy);
            uploadDocumentsDal.GetDocumentCategories().Returns(new DocumentCategory[]
            {
                new DocumentCategory() { CategoryId = 1, Prefix = "PART" },
                new DocumentCategory() { CategoryId = 2, Prefix = "PLAN" },
                new DocumentCategory() { CategoryId = 3, Prefix = "TC" },
                new DocumentCategory() { CategoryId = 5, Prefix = "GRNT" },
                new DocumentCategory() { CategoryId = 6, Prefix = "VEXR" },
                new DocumentCategory() { CategoryId = 7, Prefix = "CXFE" },
                new DocumentCategory() { CategoryId = 8, Prefix = "DISP" },
                new DocumentCategory() { CategoryId = 9, Prefix = "ACCT" },
                new DocumentCategory() { CategoryId = 10, Prefix = "SEC" },
                new DocumentCategory() { CategoryId = 11, Prefix = "TAX" },
                new DocumentCategory() { CategoryId = 12, Prefix = "FORM" },
                new DocumentCategory() { CategoryId = 13, Prefix = "EDTR" },
                new DocumentCategory() { CategoryId = 14, Prefix = "MISC" },
                new DocumentCategory() { CategoryId = 15, Prefix = "STMT" },
                new DocumentCategory() { CategoryId = 16, Prefix = "FAQ" },
                new DocumentCategory() { CategoryId = 17, Prefix = "PATT" }
            }.AsQueryable());
            uploadDocumentsDal.GetMinimumErrorLogRowNumber(default).ReturnsForAnyArgs(minErrorLogRowNumber);
            uploadDocumentsDal.GetRecord(default, default, default).ReturnsForAnyArgs(new List<UploadDocument>()
            {
                new UploadDocument()
                {
                    AttachmentNumber = 1,
                    CategoryCode = "MISC",
                    ClientCompanyId = clientCompanyId,
                    CompanyId = 1,
                    Data = new byte[] { 0 },
                    EquityHolderId = 1,
                    FileName = "file.pdf",
                    FileRecNum = fileRecNum,
                    FriendlyName = "FriendlyName",
                    GrantId = null,
                    LinkedGrantDate = null,
                    LinkedGrantNumber = null,
                    LinkedGrantType = null,
                    LinkedParticipantId  = "Participant01",
                    LinkType = "Participants",
                    RsAwardId = 1,
                    RunLogid = runLogid,
                    SecondaryCode = null
                }
            }.AsQueryable());
            uploadDocumentsDal.GetUnassociatedAttachments(default).ReturnsForAnyArgs(new List<UnassociatedUploadDocument>()
            {
                new UnassociatedUploadDocument()
                {
                    AttachmentNumber = attachmentNumber,
                    Name = name,
                    RunLogId = runLogid
                }
            }.AsQueryable());
            uploadDocumentsDal.GetStagingInfo(default).ReturnsForAnyArgs(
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
            uploadDocumentsDal.UpdateRecordStatus(default, default, default).ReturnsForAnyArgs(new SaveResult() { RecordsChanged = 1 });

            // Act
            var uut = CreateUUT(
                documentManagmentService: documentManagmentService,
                importService: importService,
                logger: logger,
                uploadDocumentsDal: uploadDocumentsDal,
                validateService: new ValidateService(importDal, new WorkflowEnumTranslator()));

            uut.Import(runLogid, clientCompanyId);

            // Assert
            if (successful)
            {
                importDal.DidNotReceiveWithAnyArgs().InsertErrorLog(default);
            }
            else
            {
                importDal.ReceivedWithAnyArgs().InsertErrorLog(default);
            }
            documentManagmentService.ReceivedWithAnyArgs().CreatePackage(Arg.Any<StandAlonePackage>(), default, default);
        }

        private static UploadDocumentsService CreateUUT(
            IDocumentManagementService documentManagmentService = null,
            IImportService importService = null,
            ILogger<UploadDocumentsService> logger = null,
            IUploadDocumentsDal uploadDocumentsDal = null,
            IValidateService validateService = null)
        {
            return new UploadDocumentsService(
                documentManagmentService,
                importService,
                logger,
                uploadDocumentsDal,
                validateService);
        }
    }
}
