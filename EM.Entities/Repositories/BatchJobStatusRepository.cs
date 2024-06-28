using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using EM.DTO.BatchStatus;

namespace EM.Entities.Repositories
{
    public class BatchJobStatusRepository : SessionInfoRepository, IBatchJobStatusRepository
    {
        private const string BatchTypeforREBatchLogs = "RE Date Calculation";
        private const string SystemTriggeredREBatch = "System";

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<BatchJobStatusRepository>();

        public BatchJobStatusRepository(IOracleContext databaseContext)
            : base(databaseContext)
        {
        }

        [Transaction]
        public List<BatchStatusLogsDTO> GetBatchStatusLogs(int companyId, int pageSize, int pageNum, out int totalCount)
        {

            var batchStatusLogs =
                context.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS.Where(y => y.COMPANYID == companyId).Select(x => new
                {
                    batchNumber = x.BATCHNO,
                    batchType = BatchTypeforREBatchLogs,
                    Triggeredby = x.TRIGGEREDBY == 0 ? SystemTriggeredREBatch : context.BS__EMS_USERS.Where(y => y.USERID == x.TRIGGEREDBY)
                                    .Select(z => z.LOGINID)
                                    .FirstOrDefault(),
                    StartTime = x.STARTTIME,
                    EndTime = x.ENDTIME,
                    StatusRemarks = x.STATUSREMARKS,
                    Status = (BatchJobStatusEnum)x.STATUS,
                    planId = x.PLANID,
                    planName = context.BS__EMS_STOCK_OPTION_PLANS.Where(y=> y.STOCKOPTIONPLANID == x.PLANID)
                                    .Select(z => z.STOCKOPTIONPLANNAME)
                                    .FirstOrDefault()
                }).ToList();
            totalCount = batchStatusLogs.Count();

            var page = batchStatusLogs
                .OrderByDescending(x => x.batchNumber)
                .Skip(pageSize * (pageNum - 1))
                .Take(pageSize)
                .ToList();

            List<BatchStatusLogsDTO> batchStatusLogsDTOs = new List<BatchStatusLogsDTO>();

            foreach (var batch in page)
            {
                BatchStatusLogsDTO batchStatusDTO = new BatchStatusLogsDTO();
                batchStatusDTO.BatchNumber = (int)batch.batchNumber;
                batchStatusDTO.BatchType = batch.batchType;
                batchStatusDTO.StartTime = batch.StartTime;
                batchStatusDTO.EndTime = batch.EndTime;
                batchStatusDTO.StatusRemarks = batch.StatusRemarks;
                batchStatusDTO.Status = batch.Status.ToString();
                batchStatusDTO.TriggeredBy = batch.Triggeredby;
                batchStatusDTO.PlanId = (int)batch.planId;
                batchStatusDTO.PlanName = batch.planName;

                batchStatusLogsDTOs.Add(batchStatusDTO);
            }
            return batchStatusLogsDTOs;
        }

    }
}