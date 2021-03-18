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

namespace EM.Imports.LSSales.Services
{
    public class ImportLsSalesService : IImportLsSalesService
    {
        private readonly ILogger<ImportLsSalesService> _logger;
        private readonly IValidateService _validateService;
        private readonly IImportLsSalesDal _importLsSalesDal;
        private readonly IImportService _importService;

        private const string DateFormatOracle = "MM/DD/YYYY";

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

                }
                stagingInfo = _importLsSalesDal.GetStagingInfo(runLogId).FirstOrDefault();
                counter++;
            }
            _importService.UpdateRunLog(runLogId, stagingInfo?.CompletedCount ?? 0, true);
        }
    }
}
