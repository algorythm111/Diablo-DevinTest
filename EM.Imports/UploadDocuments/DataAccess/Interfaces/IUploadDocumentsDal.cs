using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Importer.Enums;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using EM.Imports.UploadDocuments.DataAccess.Models;
using System.Linq;

namespace EM.Imports.UploadDocuments.DataAccess.Interfaces
{
    public interface IUploadDocumentsDal
    {
        IDbContextTransactionProxy BeginTransaction();
        IQueryable<DocumentCategory> GetDocumentCategories();
        decimal GetMinimumErrorLogRowNumber(decimal runLogId);
        IQueryable<UploadDocument> GetRecord(decimal runLogId, decimal fileRecNum, string dateFormat);
        IQueryable<StagingInfo> GetStagingInfo(decimal runLogId);
        IQueryable<UnassociatedUploadDocument> GetUnassociatedAttachments(decimal runLogId);
        ISaveResult UpdateRecordStatus(decimal runLogId, decimal fileRecNum, RecordStatus? status);
    }
}
