using EM.Entities;
using EM.Imports.Common.DataAccess;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.UploadDocuments.DataAccess.Interfaces;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Imports.UploadDocuments.DataAccess
{
    public class ImportLsSalesDal : IImportLsSalesDal
    {
        private readonly IOracleContext _context;
        private readonly ILogger<ImportLsSalesDal> _logger;

        public ImportLsSalesDal(IOracleContext context, ILogger<ImportLsSalesDal> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Transaction]
        public IDbContextTransactionProxy BeginTransaction()
        {
            return new DbContextTransactionProxy(_context);
        }
    }
}
