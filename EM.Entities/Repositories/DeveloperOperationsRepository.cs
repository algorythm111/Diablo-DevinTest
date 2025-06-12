using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class DeveloperOperationsRepository : SessionInfoRepository, IDeveloperOperationsRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<DeveloperOperationsRepository>();

        public DeveloperOperationsRepository(IOracleContext databaseContext) : base(databaseContext)
        {
        }

        private IQueryable<DeveloperOperations.APPLICATION_LOG> GetFilteredApplicationLogs(int companyId, DateTime asOfDate)
        {
            var companyIdStr = Convert.ToString(companyId);
            return context.APPLICATION_LOG
                .Where(x => x.Properties.Any(p => p.NAME == "CompanyID" && p.VALUE == companyIdStr))
                .Where(x => x.TIMESTAMP >= asOfDate)
                .Select(x => x);
        }

        [Trace]
        public List<dynamic> GetApplicationLogs(int companyId, int pageSize, int page, DateTime asOfDate, string sortColumn = null, bool sortDescending = false)
        {
            var entities = GetFilteredApplicationLogs(companyId, asOfDate);
            sortColumn = string.IsNullOrWhiteSpace(sortColumn) ? "TIMESTAMP" : sortColumn;

            entities = entities.Sort(sortColumn, sortDescending);
            entities = entities.Skip(pageSize * (page - 1)).Take(pageSize);

            var logs = new List<dynamic>();
            foreach (var entity in entities)
            {
                var ev = new
                {
                    Message = entity.MESSAGE,
                    Exception = entity.EXCEPTION,
                    Loglevel = entity.LOGLEVEL,
                    Timestamp = entity.TIMESTAMP,
                    Host = entity.HOST
                };
                logs.Add(ev);
            }

            return logs;
        }

        [Trace]
        public int GetApplicationLogsCount(int companyId, DateTime asOfDate)
        {
            return GetFilteredApplicationLogs(companyId, asOfDate).Count();
        }
    }
}