using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Importer.Enums;
using EM.Entities.LongShares;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using EM.Imports.LSSales.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Imports.LSSales.DataAccess.Interfaces
{
    public interface IImportLsSalesDal
    {
        IDbContextTransactionProxy BeginTransaction();
        IQueryable<StagingInfo> GetStagingInfo(decimal runLogId);
        ISaveResult UpdateRecordStatus(decimal runLogId, decimal fileRecNum, RecordStatus? status);
        IQueryable<LsSaleRecord> GetRecord(decimal runLogId, decimal fileRecNum, string dateFormat);
        EMS_LONG_SHARES_LOT GetLongsharesLot(decimal lotId, decimal companyId, string equityHolderCode);
    }
}
