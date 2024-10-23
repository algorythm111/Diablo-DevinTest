using Certent.EM.Logging;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.Factories.Interfaces;
using EM.Imports.Common.Models.Enums;
using EM.Imports.LSSales.Services.Interfaces;
using EM.Imports.PPTContacts.Services.Interfaces;
using EM.Imports.UploadDocuments.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Datadog.Trace.Annotations;
using System;
using System.Linq;

namespace EM.Imports.Common.Factories
{
    public class ImportFactory : IImportFactory
    {
        private readonly ILogger<ImportFactory> _logger;
        private readonly IImportDal _importDal;
        private readonly IUploadDocumentsService _uploadDocumentsService;
        private readonly IImportLsSalesService _importLsSalesService;
        private readonly IImportPPTContactsService _importPPTContactsService;

        public ImportFactory(ILogger<ImportFactory> logger, IImportDal importDal, IUploadDocumentsService uploadDocumentsService, IImportLsSalesService importLsSalesService, IImportPPTContactsService importPPTContactsService)
        {
            _logger = logger;
            _importDal = importDal;
            _uploadDocumentsService = uploadDocumentsService;
            _importLsSalesService = importLsSalesService;
            _importPPTContactsService = importPPTContactsService;
        }

        [Trace]
        public void Import(decimal runLogId, string clientCompanyId, int importType)
        {
            try
            {
                using (_logger.CreateContext(c => c.WithProperty("RunLogId", runLogId)
                    .WithProperty("ClientCompanyId", clientCompanyId ?? "null")
                    .WithProperty("ImportTypeValue", importType)))
                {
                    var type = typeof(ImportType);
                    if (!Enum.IsDefined(type, importType))
                    {
                        FailImport(runLogId, "Import Type Not Defined");
                        return;
                    }
                    using (_logger.CreateContext(c => c.WithProperty("ImportType", Enum.GetName(typeof(ImportType), importType))))
                    {
                        switch ((ImportType)importType)
                        {
                            case ImportType.UploadDocuments:
                                _uploadDocumentsService.Import(runLogId, clientCompanyId);
                                break;
                            case ImportType.LsSales:
                                _importLsSalesService.Import(runLogId, clientCompanyId);
                                break;
                            case ImportType.PPTContacts:
                                _importPPTContactsService.Import(runLogId, clientCompanyId);
                                break;
                            default:
                                FailImport(runLogId, "Import Type Not Implemented");
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Import Exception (RunLogId:{RunLogId}, ImportTypeValue:{ImportTypeValue}).", runLogId, importType);
            }
        }

        private void FailImport(decimal runLogId, string errorMessage)
        {
            _logger.LogError("Import failed (ErrorMessage: {ErrorMessage}).", errorMessage ?? "null");
            try
            {
                var entity = _importDal.GetRunLog(runLogId).FirstOrDefault();
                if (entity == null)
                {
                    _logger.LogError("Unable to update import run log error message (ErrorMessage: {ErrorMessage}).  Run log ID not found.", errorMessage ?? "null");
                    return;
                }
                entity.ERRORMSG = errorMessage;
                entity.ENDTIME = DateTime.Now;
                _importDal.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update import run log error message exception (ErrorMessage: {ErrorMessage}).", errorMessage ?? "null");
            }
        }
    }
}
