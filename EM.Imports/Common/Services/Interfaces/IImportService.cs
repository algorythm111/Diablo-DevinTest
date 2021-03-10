namespace EM.Imports.Common.Services.Interfaces
{
    public interface IImportService
    {
        decimal? GetCompanyId(decimal runLogId);
        //void InsertErrorLog(decimal runLogId, decimal fileRecNum, ImportErrorType importErrorType, decimal errorCode, string keyValue = null, string fieldName = null, string fieldValue = null, string errorMessage = null);
        void UpdateRunLog(decimal runLogId, decimal totalRecordsProcessed);
    }
}
