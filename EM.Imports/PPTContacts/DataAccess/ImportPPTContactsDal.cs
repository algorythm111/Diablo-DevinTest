using EM.BusinessLogic.Interfaces.Results;
using EM.Entities;
using EM.Entities.Importer.Enums;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Imports.Common.DataAccess;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using EM.Imports.PPTContacts.DataAccess.Interfaces;
using EM.Imports.PPTContacts.DataAccess.Models;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using EM.Entities.CompanyContacts;
using EM.DTO.Documents.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Enums;

namespace EM.Imports.PPTContacts.DataAccess
{
    public class ImportPPTContactsDal : IImportPPTContactsDal
    {
        private readonly IOracleContext _context;
        private readonly ILogger<ImportPPTContactsDal> _logger;

        public ImportPPTContactsDal(IOracleContext context, ILogger<ImportPPTContactsDal> logger)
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
        public IQueryable<PPTContactsRecord> GetRecord(decimal runLogId, decimal fileRecNum, string dateFormat)
        {
            return _context.IMP_PPT_CONTACTS_STAGINGS
              .Where(x => x.RUNLOGID == runLogId && x.FILERECNUM == fileRecNum)
              .Select(r => new PPTContactsRecord
              {
                  EquityholderCode = r.EQUITYHOLDERCODE,
                  ContactType = r.CONTACTTYPE,
                  FirstName = r.FIRSTNAME,
                  LastName = r.LASTNAME,
                  Phone = r.PHONE,
                  Email = r.EMAIL,
                  AuthType = r.AUTHTYPE,
                  RunLogid = r.RUNLOGID,
                  FileRecNum = r.FILERECNUM
              });
        }

        [Transaction]
        public IQueryable<StagingInfo> GetStagingInfo(decimal runLogId)
        {
            return _context.IMP_PPT_CONTACTS_STAGINGS
                .Where(x => x.RUNLOGID == runLogId)
                .GroupBy(x => 1)
                .Select(x => new StagingInfo()
                {
                    CompletedCount = x.Count(y => y.Status.HasValue && y.Status.Value == RecordStatus.Complete),
                    FirstUnprocessedFileRecordNumber = x.Where(y => !y.Status.HasValue || y.Status.Value == RecordStatus.None).Select(y => (decimal?)y.FILERECNUM).FirstOrDefault()
                });
        }

        [Transaction]
        public ISaveResult UpdateRecordStatus(decimal runLogId, decimal fileRecNum, RecordStatus? status)
        {
            var result = new SaveResult();
            try
            {
                var entity = _context.IMP_PPT_CONTACTS_STAGINGS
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

        public bool IsEquityHolderByCode(string equityholderCode, int companyId)
        {
            return _context.EMS_EQUITYHOLDERS.Any(x => x.EQUITYHOLDERCODE == equityholderCode && x.COMPANYID == companyId);
        }
        public int GetEquityHolderId(string equityholderCode, int companyId)
        {
            return (int)_context.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERCODE == equityholderCode && x.COMPANYID == companyId).EQUITYHOLDERID;
        }

        public int GetLookUpId(string contactType)
        {
            return (int)_context.BS__LOOKUP_VALUES.Where(x => x.VALUE == contactType && x.LOOKUPCATEGORYID == (int)LookupCategory.Beneficiary)
                        .Select(y => y.LOOKUPID).FirstOrDefault();
        }

        public List<string> GetLookUpNames()
        {
            return _context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.Beneficiary)
                        .Select(y => y.VALUE.ToLower()).ToList();
        }

        public int GetCompanyContactId(string equityholderCode, int companyId, int lookUpId)
        {
            return (int)(_context.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERCODE == equityholderCode && x.COMPANYID == companyId).EQUITYHOLDER_COMPANY_CONTACTS.FirstOrDefault(x=>x.LOOKUPID == lookUpId)?.COMPANYCONTACTID??-1);
        }
    }
}
