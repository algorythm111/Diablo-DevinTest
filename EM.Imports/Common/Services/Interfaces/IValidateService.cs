using EM.BusinessLogic.Workflow.Enums;
using System;

namespace EM.Imports.Common.Services.Interfaces
{
    public interface IValidateService
    {
        bool CompanyIdHasValue(decimal runLogId, decimal fileRecNum, int errorCode, decimal? companyId, string clientCompanyId);
        bool EquityHolderIdHasValue(decimal runLogId, decimal fileRecNum, int errorCode, decimal? equityHolderId, string equityHolderCode);
        void InsertErrorLog(decimal runLogId, decimal fileRecNum, ImportErrorType importErrorType, decimal errorCode, string keyValue = null, string fieldName = null, string fieldValue = null, string errorMessage = null);
        bool RequiredFieldHasValue(decimal runLogId, decimal fileRecNum, int errorCode, string fieldName, string fieldValue, string keyValue = null);
        bool TryParseDate(decimal runLogId, decimal fileRecNum, int errorCode, string fieldName, string fieldValue, string[] formats, out DateTime? date);
        bool TryParseDecimal(decimal runLogId, decimal fileRecNum, int errorCode, string fieldName, string fieldValue, out decimal? value);
    }
}
