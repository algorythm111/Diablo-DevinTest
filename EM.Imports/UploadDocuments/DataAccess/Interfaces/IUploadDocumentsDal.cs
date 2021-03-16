using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Importer.Enums;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.UploadDocuments.DataAccess.Models;
using System.Linq;

namespace EM.Imports.UploadDocuments.DataAccess.Interfaces
{
    public interface IUploadDocumentsDal
    {
        IDbContextTransactionProxy BeginTransaction();
        IQueryable<DocumentCategory> GetDocumentCategories();
        decimal GetMinimumErrorLogRowNumber(decimal runLogId);
        IQueryable<UnassociatedUploadDocument> GetUnassociatedAttachments(decimal runLogId);
        IQueryable<decimal?> GetUnprocessedFileRecordNumbers(decimal runLogId);
        IQueryable<UploadDocument> GetRecord(decimal runLogId, decimal fileRecNum, string dateFormat);
        ISaveResult UpdateRecordStatus(decimal runLogId, decimal fileRecNum, RecordStatus? status);
    }
}
