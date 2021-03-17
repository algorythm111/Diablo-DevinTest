using EM.BusinessLogic.Interfaces.Results;
using EM.Entities;
using EM.Entities.Functions;
using EM.Entities.Importer.Enums;
using EM.Entities.Results;
using EM.Imports.Common.DataAccess;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using EM.Imports.UploadDocuments.DataAccess.Interfaces;
using EM.Imports.UploadDocuments.DataAccess.Models;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Linq;

namespace EM.Imports.UploadDocuments.DataAccess
{
    public class UploadDocumentsDal : IUploadDocumentsDal
    {
        private readonly IOracleContext _context;
        private readonly ILogger<UploadDocumentsDal> _logger;

        public UploadDocumentsDal(IOracleContext context, ILogger<UploadDocumentsDal> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Transaction]
        public IDbContextTransactionProxy BeginTransaction()
        {
            return new DbContextTransactionProxy(_context);
        }

        [Transaction]
        public IQueryable<DocumentCategory> GetDocumentCategories()
        {
            return _context.EMS_PARTICIPANT_DOCUMENT_CAT
                .Select(x => new DocumentCategory()
                {
                    CategoryId = x.CATEGORYID,
                    Prefix = x.PREFIX
                });
        }

        [Transaction]
        public decimal GetMinimumErrorLogRowNumber(decimal runLogId)
        {
            return _context.IMP_ERRORLOG
                .Where(x => x.RUNLOGID == runLogId)
                .Select(x => x.ROWNO)
                .OrderBy(x => x)
                .FirstOrDefault();
        }

        [Transaction]
        public IQueryable<UploadDocument> GetRecord(decimal runLogId, decimal fileRecNum, string dateFormat)
        {
            return _context.IMP_UPLOAD_DOCUMENTS_STAGINGS
                .Where(x => x.RUNLOGID == runLogId && x.FILERECNUM == fileRecNum)
                .GroupJoin(
                    _context.IMP_ATTACHMENTS_STAGINGS,
                    x => new { x.RUNLOGID, FileName = x.FILENAME },
                    y => new { y.RUNLOGID, FileName = y.NAME },
                    (x, y) => new { AttachmentNumber = y.Select(z => (decimal?)z.ATTACHMENTNUMBER).FirstOrDefault(), Data = y.Select(z => z.DATA).FirstOrDefault(), Staging = x })
                .GroupJoin(
                    _context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID.HasValue),
                    x => new { x.Staging.IMP_RUNLOG.COMPANYID, EquityHolderCode = x.Staging.LINKEDPARTICIPANTID },
                    y => new { y.COMPANYID, EquityHolderCode = y.EQUITYHOLDERCODE },
                    (x, y) => new { x.AttachmentNumber, x.Data, EQUITYHOLDERID = y.Select(z => (decimal?)z.EQUITYHOLDERID).FirstOrDefault(), x.Staging })
                .GroupJoin(
                    _context.EMS_AWARD_TYPES,
                    x => x.Staging.LINKEDGRANTTYPE,
                    y => y.EMSAWARDTYPECODE,
                    (x, y) => new { x.AttachmentNumber, x.Data, x.EQUITYHOLDERID, SECONDARYCODE = y.Select(z => z.SECONDARYCODE).FirstOrDefault(), x.Staging })
                .GroupJoin(
                    _context.BS__EMS_OPTION_GRANTS.Select(x => new { x.COMPANYID, EMSAWARDTYPECODE = x.OPTIONTYPECODE, x.EQUITYHOLDERID, GRANTDATE = OracleFunctions.F_DATE_TO_CHAR(x.GRANTDATE, dateFormat), x.GRANTID, x.GRANTNUMBER }),
                    x => new { x.Staging.IMP_RUNLOG.COMPANYID, EMSAWARDTYPECODE = x.Staging.LINKEDGRANTTYPE, x.EQUITYHOLDERID, GRANTDATE = x.Staging.LINKEDGRANTDATE, GRANTNUMBER = x.Staging.LINKEDGRANTNUMBER },
                    y => new { y.COMPANYID, y.EMSAWARDTYPECODE, y.EQUITYHOLDERID, y.GRANTDATE, y.GRANTNUMBER },
                    (x, y) => new { x.AttachmentNumber, x.Data, x.EQUITYHOLDERID, GrantId = y.Select(z => (decimal?)z.GRANTID).FirstOrDefault(), x.SECONDARYCODE, x.Staging })
                .GroupJoin(
                    _context.EMS_RS_AWARDS.Select(x => new { x.COMPANYID, AWARDDATE = OracleFunctions.F_DATE_TO_CHAR(x.AWARDDATE, dateFormat), x.AWARDNUMBER, EMSAWARDTYPECODE = x.RESTRICTEDSTOCKTYPECODE, x.EQUITYHOLDERID, x.RSAWARDID }),
                    x => new { x.Staging.IMP_RUNLOG.COMPANYID, AWARDDATE = x.Staging.LINKEDGRANTDATE, AWARDNUMBER = x.Staging.LINKEDGRANTNUMBER, EMSAWARDTYPECODE = x.Staging.LINKEDGRANTTYPE, x.EQUITYHOLDERID },
                    y => new { y.COMPANYID, y.AWARDDATE, y.AWARDNUMBER, y.EMSAWARDTYPECODE, y.EQUITYHOLDERID },
                    (x, y) => new UploadDocument()
                    {
                        AttachmentNumber = x.AttachmentNumber,
                        CategoryCode = x.Staging.CATEGORYCODE,
                        ClientCompanyId = x.Staging.IMP_RUNLOG.BS__EMS_COMPANY == null ? null : x.Staging.IMP_RUNLOG.BS__EMS_COMPANY.CLIENTCOMPANYID,
                        CompanyId = x.Staging.IMP_RUNLOG.COMPANYID,
                        Data = x.Data,
                        EquityHolderId = x.EQUITYHOLDERID,
                        FileName = x.Staging.FILENAME,
                        FileRecNum = x.Staging.FILERECNUM,
                        FriendlyName = x.Staging.FRIENDLYNAME,
                        GrantId = x.GrantId,
                        LinkedGrantDate = x.Staging.LINKEDGRANTDATE,
                        LinkedGrantNumber = x.Staging.LINKEDGRANTNUMBER,
                        LinkedGrantType = x.Staging.LINKEDGRANTTYPE,
                        LinkedParticipantId = x.Staging.LINKEDPARTICIPANTID,
                        LinkType = x.Staging.LINKTYPE,
                        RsAwardId = y.Select(z => (decimal?)z.RSAWARDID).FirstOrDefault(),
                        RunLogid = x.Staging.RUNLOGID,
                        SecondaryCode = x.SECONDARYCODE
                    });
        }

        [Transaction]
        public IQueryable<StagingInfo> GetStagingInfo(decimal runLogId)
        {
            return _context.IMP_UPLOAD_DOCUMENTS_STAGINGS
                .Where(x => x.RUNLOGID == runLogId)
                .GroupBy(x => 1)
                .Select(x => new StagingInfo()
                {
                    CompletedCount = x.Count(y => y.Status.HasValue && y.Status.Value == RecordStatus.Complete),
                    FirstUnprocessedFileRecordNumber = x.Where(y => !y.Status.HasValue || y.Status.Value == RecordStatus.None).Select(y => (decimal?)y.FILERECNUM).FirstOrDefault()
                });
        }

        [Transaction]
        public IQueryable<UnassociatedUploadDocument> GetUnassociatedAttachments(decimal runLogId)
        {
            return _context.IMP_ATTACHMENTS_STAGINGS
                .Where(x => x.RUNLOGID == runLogId)
                .GroupJoin(
                    _context.IMP_UPLOAD_DOCUMENTS_STAGINGS,
                    x => new { x.RUNLOGID, FileName = x.NAME },
                    y => new { y.RUNLOGID, FileName = y.FILENAME },
                    (x, y) => new { Staging = x, Associated = y.Any() })
                .Where(x => x.Associated == false)
                .Select(x => new UnassociatedUploadDocument()
                {
                    AttachmentNumber = x.Staging.ATTACHMENTNUMBER,
                    Name = x.Staging.NAME,
                    RunLogId = x.Staging.RUNLOGID
                });
        }

        [Transaction]
        public ISaveResult UpdateRecordStatus(decimal runLogId, decimal fileRecNum, RecordStatus? status)
        {
            var result = new SaveResult();
            try
            {
                var entity = _context.IMP_UPLOAD_DOCUMENTS_STAGINGS
                    .Where(x => x.RUNLOGID == runLogId && x.FILERECNUM == fileRecNum)
                    .FirstOrDefault();
                if (entity == null)
                {
                    _logger.LogError("Record not found (FileRecNumber: {FileRecNum}).", fileRecNum);
                    result.Errors.Add($"Record not found.");
                    return result;
                }
                if (entity.Status.HasValue)
                {
                    if (status.HasValue && entity.Status.Value == status.Value)
                    {
                        result.RecordsChanged = 0;
                        return result;
                    }
                }
                else
                {
                    if (!status.HasValue)
                    {
                        result.RecordsChanged = 0;
                        return result;
                    }
                }
                entity.Status = status;
                entity.STATUSTIME = DateTimeOffset.Now;
                result.RecordsChanged = _context.SaveChanges();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error during save operation (FileRecNumber: {FileRecNum}).", fileRecNum);
                result.Errors.Add("Error during save operation.");
            }
            return result;
        }
    }
}
