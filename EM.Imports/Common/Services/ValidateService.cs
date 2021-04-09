using EM.BusinessLogic.Workflow.Enums;
using EM.Entities.Helpers;
using EM.Entities.Importer;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.Services.Interfaces;
using NewRelic.Api.Agent;
using System;

namespace EM.Imports.Common.Services
{
    public class ValidateService : IValidateService
    {
        private readonly IImportDal _importDal;
        private readonly WorkflowEnumTranslator _workflowEnumTranslator;

        public ValidateService(IImportDal importDal, WorkflowEnumTranslator workflowEnumTranslator)
        {
            _importDal = importDal;
            _workflowEnumTranslator = workflowEnumTranslator;
        }

        [Transaction]
        public bool CompanyIdHasValue(decimal runLogId, decimal fileRecNum, int errorCode, decimal? companyId, string clientCompanyId)
        {
            if (companyId.HasValue) return true;
            InsertErrorLog(runLogId, fileRecNum, ImportErrorType.ParentRecordNotFound, errorCode, keyValue: clientCompanyId);
            return false;
        }

        [Transaction]
        public bool EquityHolderIdHasValue(decimal runLogId, decimal fileRecNum, int errorCode, decimal? equityHolderId, string equityHolderCode)
        {
            if (equityHolderId.HasValue) return true;
            InsertErrorLog(runLogId, fileRecNum, ImportErrorType.ParentRecordNotFound, errorCode, keyValue: equityHolderCode);
            return false;
        }

        [Transaction]
        public void InsertErrorLog(decimal runLogId, decimal fileRecNum, ImportErrorType importErrorType, decimal errorCode, string keyValue = null, string fieldName = null, string fieldValue = null, string errorMessage = null)
        {
            _importDal.InsertErrorLog(new IMP_ERRORLOG()
            {
                ERRCODE = errorCode - 1, //TODO: Compensation for current UI index offset. This should be fixed once all imports have been ported from stored procedures
                ERRMSG = errorMessage,
                ERRORTYPE = _workflowEnumTranslator.TranslateImportErrorType(importErrorType),
                FIELDNAME = fieldName,
                FIELDVALUE = fieldValue,
                KEYVALUE = keyValue,
                ROWNO = fileRecNum,
                RUNLOGID = runLogId
            });
            _importDal.SaveChanges();
        }

        [Transaction]
        public bool RequiredFieldHasValue(decimal runLogId, decimal fileRecNum, int errorCode, string fieldName, string fieldValue, string keyValue = null)
        {
            if (!string.IsNullOrWhiteSpace(fieldValue)) return true;
            InsertErrorLog(runLogId, fileRecNum, ImportErrorType.MissingMandatoryValue, errorCode, fieldName: fieldName, keyValue : keyValue ?? "");
            return false;
        }

        [Transaction]
        public bool TryParseDate(decimal runLogId, decimal fileRecNum, int errorCode, string fieldName, string fieldValue, string[] formats, out DateTime? date)
        {
            date = null;
            if (!string.IsNullOrWhiteSpace(fieldValue)
                && !(formats == null || formats.Length == 0)
                && DateTime.TryParseExact(fieldValue, formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime tempDate))
            {
                    date = tempDate;
                    return true;
            };
            InsertErrorLog(runLogId, fileRecNum, ImportErrorType.DatatypeInvalid, errorCode, fieldName: fieldName, fieldValue: fieldValue ?? "null", keyValue: fieldValue ?? "null");
            return false;
        }

        [Transaction]
        public bool TryParseDecimal(decimal runLogId, decimal fileRecNum, int errorCode, string fieldName, string fieldValue, out decimal? value)
        {
            value = null;
            if (!string.IsNullOrWhiteSpace(fieldValue)
                && decimal.TryParse(fieldValue,out decimal result))
            {
                value = result;
                if(value > 0)
                {
                    return true;
                }
            };
            InsertErrorLog(runLogId, fileRecNum, ImportErrorType.DatatypeInvalid, errorCode, fieldName: fieldName, fieldValue: fieldValue ?? "null", keyValue: fieldValue);
            return false;
        }
    }
}
