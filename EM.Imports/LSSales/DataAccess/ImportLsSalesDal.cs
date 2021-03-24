using EM.BusinessLogic.Interfaces.Results;
using EM.Entities;
using EM.Entities.Importer.Enums;
using EM.Entities.LongShares;
using EM.Entities.Results;
using EM.Imports.Common.DataAccess;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using EM.Imports.LSSales.DataAccess.Interfaces;
using EM.Imports.LSSales.DataAccess.Models;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Imports.LSSales.DataAccess
{
    public class ImportLsSalesDal : IImportLsSalesDal
    {
        private readonly IOracleContext _context;
        private readonly ILogger<ImportLsSalesDal> _logger;

        public ImportLsSalesDal(IOracleContext context, ILogger<ImportLsSalesDal> logger)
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
        public IQueryable<StagingInfo> GetStagingInfo(decimal runLogId)
        {
            return _context.IMP_LSSALES_STAGINGS
                .Where(x => x.RUNLOGID == runLogId)
                .GroupBy(x => 1)
                .Select(x => new StagingInfo()
                {
                    CompletedCount = x.Count(y => y.Status.HasValue && y.Status.Value == RecordStatus.Complete),
                    FirstUnprocessedFileRecordNumber = x.Where(y => !y.Status.HasValue || y.Status.Value == RecordStatus.None).Select(y => (decimal?)y.FILERECNUM).FirstOrDefault()
                });
        }

        [Transaction]
        public IQueryable<LsSaleRecord> GetRecord(decimal runLogId, decimal fileRecNum, string dateFormat)
        {
            return _context.IMP_LSSALES_STAGINGS
               .Where(x => x.RUNLOGID == runLogId && x.FILERECNUM == fileRecNum)
                .Join(
               _context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID.HasValue),
               x => x.PARTICIPANTID,
               y => y.EQUITYHOLDERCODE,
               (x, y) => new { x, y })
                .Where(m => m.x.CLIENTCOMPANYID == m.y.BS__EMS_COMPANY.CLIENTCOMPANYID)             
                .Select(r => new LsSaleRecord
                {
                    ParticipantId = r.x.PARTICIPANTID,
                    LotId = r.x.LOTID,
                    NumberOfShares =r.x.NUMBEROFSHARES,
                    SalePrice = r.x.SALEPRICE,
                    SaleDate = r.x.SALEDATE,
                    RunLogid = r.x.RUNLOGID,
                    FileRecNum = r.x.FILERECNUM,
                    ClientCompanyId = r.x.CLIENTCOMPANYID
                });
        }

        public EMS_LONG_SHARES_LOT GetLongsharesLot(decimal lotId, decimal companyId, string equityHolderCode)
        {
            return _context.EMS_LONG_SHARES_LOTS
                .Where(l => l.LOTID == lotId && l.COMPANYID == companyId && l.EMS_EQUITYHOLDER.EQUITYHOLDERCODE == equityHolderCode).FirstOrDefault();
        }

        [Transaction]
        public ISaveResult UpdateRecordStatus(decimal runLogId, decimal fileRecNum, RecordStatus? status)
        {
            var result = new SaveResult();
            try
            {
                var entity = _context.IMP_LSSALES_STAGINGS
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during save operation (FileRecNumber: {FileRecNum}).", fileRecNum);
                result.Errors.Add("Error during save operation.");
            }
            return result;
        }
    }
}
