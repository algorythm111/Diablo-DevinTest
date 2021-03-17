using EM.Imports.UploadDocuments.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EM.Imports.Common.Services.Interfaces;
using NewRelic.Api.Agent;
using EM.Imports.UploadDocuments.DataAccess.Interfaces;

namespace EM.Imports.UploadDocuments.Services
{
    public class ImportLsSalesService : IImportLsSalesService
    {
        private readonly ILogger<ImportLsSalesService> _logger;
        private readonly IValidateService _validateService;
        private readonly IImportLsSalesDal _importLsSalesDal;

        public ImportLsSalesService(IImportLsSalesDal importLsSalesDal, ILogger<ImportLsSalesService> logger, IValidateService validateService)
        {
            _importLsSalesDal = importLsSalesDal;
            _logger = logger;
            _validateService = validateService;
        }

        [Transaction]
        public void Import(decimal runLogId, string clientCompanyId)
        { 

        }
    }
}
