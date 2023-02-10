using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Equityholders;
using EM.Entities.Importer.Enums;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using EM.Imports.PPTContacts.DataAccess.Models;
using System.Collections.Generic;
using System.Linq;

namespace EM.Imports.PPTContacts.DataAccess.Interfaces
{
    public interface IImportPPTContactsDal
    {
        IDbContextTransactionProxy BeginTransaction();
        IQueryable<StagingInfo> GetStagingInfo(decimal runLogId);
        ISaveResult UpdateRecordStatus(decimal runLogId, decimal fileRecNum, RecordStatus? status);
        IQueryable<PPTContactsRecord> GetRecord(decimal runLogId, decimal fileRecNum, string dateFormat);
        int GetEquityHolderId(string equityholderCode, int companyId);
        int GetLookUpId(string contactType);
        IQueryable<string> GetBeneficiaryNames();
        bool IsEquityHolderByCode(string equityholderCode, int companyId);
        int GetCompanyContactId(string equityholderCode, int companyId, int lookUpId);
    }
}
