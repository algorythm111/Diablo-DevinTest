using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using EM.BusinessLogic.Integrations;
using EM.BusinessLogic.Integrations.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Helpers;
using EM.Entities.Integrations;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class IntegrationRepository : SessionInfoRepository, IIntegrationRepository
    {
        public IntegrationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Transaction]
        public List<IssuerIntegrationTransferStatus> GetIssuerIntegrationTransferStatus(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, string sortColumn = "timestamp", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<EMS_INTG_EVENT_LOG>();
            var translator = new IntegrationEnumTranslator();
            var noDataToProcess = translator.TranslateIntegrationStatus(IntegrationStatus.NoDataToProcess);

            predicate = predicate.And(x => x.EMS_INTG.COMPANYID == companyId);

            var errCount = int.MinValue;
            var showNoDataRows = false;

            if (filters != null && filters.Count > 0)
            {
                var filterPredicate = BuildFilterPredicate(filters, noDataToProcess, ref showNoDataRows);
                predicate = predicate.And(filterPredicate);
            }

            if (!showNoDataRows)
                predicate = predicate.And(x => !x.EMS_INTG_LOG_STATUS.STATUSDESCRIPTION.Contains(noDataToProcess));

            if (filters != null && filters.ContainsKey("errorCount"))
                int.TryParse(filters["errorCount"].FirstOrDefault(), out errCount);

            var entities = context.EMS_INTG_EVENT_LOGS.Where(predicate.Expand())
            .Select(x => new
            {
                x.EMS_INTG.INTGID,
                x.EMS_INTG.INTGNAME,
                x.EMS_INTG.EMS_INTG_PROVIDER.PROVIDERNAME,
                x.EMS_INTG.EMS_INTG_TYPE.INTGTYPENAME,
                x.DATASETNAME,
                x.EMS_INTG_LOG_STATUS.STATUSDESCRIPTION,
                x.TIMESTAMP,
                x.RUNID,
                x.MESSAGE,
                ErrCount = context.EMS_INTG_VALIDATION_ERRORS.Count(y => y.RUNID == x.RUNID),
                x.EVENTID
            }).OrderByDescending(x => x.TIMESTAMP).ThenByDescending(x => x.EVENTID);

            if (errCount != int.MinValue)
            {
                entities = context.EMS_INTG_EVENT_LOGS.Where(predicate.Expand())
                .Select(x => new
                {
                    x.EMS_INTG.INTGID,
                    x.EMS_INTG.INTGNAME,
                    x.EMS_INTG.EMS_INTG_PROVIDER.PROVIDERNAME,
                    x.EMS_INTG.EMS_INTG_TYPE.INTGTYPENAME,
                    x.DATASETNAME,
                    x.EMS_INTG_LOG_STATUS.STATUSDESCRIPTION,
                    x.TIMESTAMP,
                    x.RUNID,
                    x.MESSAGE,
                    ErrCount = context.EMS_INTG_VALIDATION_ERRORS.Count(y => y.RUNID == x.RUNID),
                    x.EVENTID
                }).Where(x => x.ErrCount == errCount).OrderByDescending(x => x.TIMESTAMP).ThenByDescending(x => x.EVENTID);
            }


            var transfers = new List<IssuerIntegrationTransferStatus>();
            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            HashSet<string> usedRuns = new HashSet<string>();
            foreach (var entity in materializedEntities)
            {
                if (usedRuns.Contains(entity.RUNID)) continue;
                if (errCount != int.MinValue && entity.ErrCount != errCount) continue;
                var transfer = new IssuerIntegrationTransferStatus();
                transfer.Id = entity.INTGID.ToInt();
                transfer.IntegrationName = entity.INTGNAME ?? "";
                transfer.ProviderName = entity.PROVIDERNAME ?? "";
                transfer.IntegrationType = translator.TranslateIntegrationType(entity.INTGTYPENAME);
                transfer.DatasetName = entity.DATASETNAME;
                transfer.IntegrationStatus = translator.TranslateIntegrationStatus(entity.STATUSDESCRIPTION);
                transfer.Timestamp = entity.TIMESTAMP.Value;
                transfer.MessageDetail = entity.MESSAGE;
                transfer.RunId = entity.RUNID;
                transfer.Message = entity.MESSAGE;
                transfer.ErrorCount = entity.ErrCount;
                usedRuns.Add(entity.RUNID);
                transfers.Add(transfer);
            }

            return transfers;
        }

        [Trace]
        private Expression<Func<EMS_INTG_EVENT_LOG, bool>> BuildFilterPredicate(Dictionary<string, List<string>> filters, string noDataToProcess, ref bool showNoDataRows)
        {
            var predicate = PredicateBuilder.True<EMS_INTG_EVENT_LOG>();

            if (filters.ContainsKey("timestamp"))
            {
                var startDate = DateTime.MinValue;
                var endDate = DateTime.MaxValue;

                DateTime.TryParse(filters["timestamp"][0], out startDate);
                DateTime.TryParse(filters["timestamp"][1], out endDate);

                if (startDate != DateTime.MinValue || endDate != DateTime.MaxValue)
                    predicate = predicate.And(x => x.TIMESTAMP >= startDate && x.TIMESTAMP <= endDate);
            }

            if (filters.ContainsKey("providerName"))
            {
                var str = filters["providerName"].FirstOrDefault();
                if (!string.IsNullOrEmpty(str))
                    predicate = predicate.And(x => x.EMS_INTG.EMS_INTG_PROVIDER.PROVIDERNAME.Equals(str));
            }

            if (filters.ContainsKey("datasetName"))
            {
                var str = filters["datasetName"].FirstOrDefault();
                if (!string.IsNullOrEmpty(str))
                    predicate = predicate.And(x => x.DATASETNAME.Contains(str));
            }

            if (filters.ContainsKey("integrationStatus"))
            {
                var stats = filters["integrationStatus"];

                if (stats != null && stats.Count > 0)
                {
                    foreach (var str in stats)
                    {
                        if (str == noDataToProcess)
                        {
                            predicate = predicate.And(x => x.EMS_INTG_LOG_STATUS.STATUSDESCRIPTION.Contains(noDataToProcess));
                            showNoDataRows = true;
                        }
                        else
                            predicate = predicate.And(x => x.EMS_INTG_LOG_STATUS.STATUSDESCRIPTION.Contains(str));
                    }
                }
            }

            if (filters.ContainsKey("message"))
            {
                var str = filters["message"].FirstOrDefault();
                if (!string.IsNullOrEmpty(str))
                    predicate = predicate.And(x => x.MESSAGE.Contains(str));
            }
            return predicate;
        }

        [Transaction]
        public List<IssuerIntegrationTransferStatusError> GetIssuerIntegrationTransferStatusErrors(int companyId, string runId)
        {
            var entities =
                context.EMS_INTG_VALIDATION_ERRORS.Where(x => x.RUNID == runId && x.EMS_INTG.COMPANYID == companyId)
                    .Select(x => new
                    {
                        x.RUNID,
                        x.LINENUMBER,
                        x.RELAVENTKEYNAME,
                        x.RELAVENTKEYVALUE,
                        x.ERRORTEXT
                    });

            var errs = new List<IssuerIntegrationTransferStatusError>();
            foreach (var entity in entities.ToList())
            {
                var err = new IssuerIntegrationTransferStatusError();
                err.RunId = entity.RUNID;
                err.RowNumber = entity.LINENUMBER?.ToInt() ?? 0;
                err.FieldName = entity.RELAVENTKEYNAME;
                err.FieldValue = entity.RELAVENTKEYVALUE;
                err.ErrorMessage = entity.ERRORTEXT;
                errs.Add(err);
            }

            return errs;
        }

        [Transaction]
        public int GetIssuerIntegrationTransferJobCount(int companyId)
        {
            int count = context.EMS_INTG_EVENT_LOGS.Count(x => x.EMS_INTG.COMPANYID == companyId);
            return count;
        }

        [Transaction]
        public IssuerIntegrationImportFilterOptions GetIssuerIntegrationImportFilterOptions(int companyId)
        {
            var providers = context.EMS_INTG_EVENT_LOGS.Where(x => x.EMS_INTG.COMPANYID == companyId)
            .Select(x => new
            {
                x.EMS_INTG.EMS_INTG_PROVIDER.PROVIDERID,
                x.EMS_INTG.EMS_INTG_PROVIDER.PROVIDERNAME,
            }).Distinct().OrderBy(x => x.PROVIDERNAME);

            var statuses = context.EMS_INTG_EVENT_LOGS.Where(x => x.EMS_INTG.COMPANYID == companyId)
            .Select(x => new
            {
                x.EMS_INTG_LOG_STATUS.STATUSDESCRIPTION
            }).Distinct().OrderBy(x => x.STATUSDESCRIPTION);

            var options = new IssuerIntegrationImportFilterOptions();

            foreach (var item in providers)
                options.Provider.Add(item.PROVIDERNAME);

            foreach (var item in statuses)
                options.Status.Add(item.STATUSDESCRIPTION);

            return options;
        }

    }
}
