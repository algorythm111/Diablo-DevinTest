using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EM.Imports.Common.Services.Interfaces;
using NewRelic.Api.Agent;
using EM.Entities.Importer.Enums;
using EM.Imports.LSSales.Services.Interfaces;
using EM.Imports.LSSales.DataAccess.Interfaces;
using EM.BusinessLogic.Workflow.Enums;
using EM.Imports.LSSales.DataAccess.Models;

namespace EM.Imports.LSSales.Services
{
    public class ImportLsSalesService : IImportLsSalesService
    {
        private readonly ILogger<ImportLsSalesService> _logger;
        private readonly IValidateService _validateService;
        private readonly IImportLsSalesDal _importLsSalesDal;
        private readonly IImportService _importService;

        private const string DateFormatOracle = "MM/DD/YYYY";

        private enum UploadDocumentsErrorCode
        {
            RowNumber,
            InvalidClientCompanyId,
            RowLevelError
        }

        public ImportLsSalesService(IImportLsSalesDal importLsSalesDal,
            ILogger<ImportLsSalesService> logger,
            IValidateService validateService,
            IImportService importService)
        {
            _importLsSalesDal = importLsSalesDal;
            _logger = logger;
            _validateService = validateService;
            _importService = importService;
        }

        [Transaction]
        public void Import(decimal runLogId, string clientCompanyId)
        {
            var stagingInfo = _importLsSalesDal.GetStagingInfo(runLogId).FirstOrDefault();
            int counter = 1;
            while (stagingInfo != null && stagingInfo.FirstUnprocessedFileRecordNumber.HasValue)
            {
                var result = _importLsSalesDal.UpdateRecordStatus(runLogId, stagingInfo.FirstUnprocessedFileRecordNumber.Value, RecordStatus.Processing);
                if (result.Successful && result.RecordsChanged > 0) //Only process the record if the status was actually updated
                {
                    var record = _importLsSalesDal.GetRecord(runLogId, stagingInfo.FirstUnprocessedFileRecordNumber.Value, DateFormatOracle).FirstOrDefault();
                    if (record == null)
                    {
                        _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)UploadDocumentsErrorCode.RowLevelError, errorMessage: "Staged record not found.");
                        continue;
                    }
                    _importLsSalesDal.UpdateRecordStatus(record.RunLogid, record.FileRecNum, RecordStatus.Complete);

                    //TODO: Below logic was ported from the stored procedure pattern. 
                    //      Values updated can be computed from existing data.  We may want the UI to compute on page refresh instead of updated this way. 
                    if (counter % 100 == 0) _importService.UpdateRunLog(runLogId, (stagingInfo?.CompletedCount ?? 0) + 1);
                }
                stagingInfo = _importLsSalesDal.GetStagingInfo(runLogId).FirstOrDefault();
                counter++;
            }
            _importService.UpdateRunLog(runLogId, stagingInfo?.CompletedCount ?? 0, true);
        }

        private bool IsValid(LsSaleRecord record, string clientCompanyId)
        {
            return false;
        }

    }
}
