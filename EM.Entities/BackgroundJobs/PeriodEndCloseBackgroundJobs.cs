using System;
using Certent.EM.Logging;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BackgroundJobs;
using Microsoft.Extensions.Logging;

namespace EM.Entities.BackgroundJobs
{
    public class PeriodEndCloseBackgroundJobs : IPeriodEndCloseBackgroundJobs
    {
        private readonly IOracleContext _oracleContext;
        private readonly ILogger<PeriodEndCloseBackgroundJobs> _logger;

        /// <summary>
        /// Creates a new instance of <see cref="PeriodEndCloseBackgroundJobs"/> class.
        /// </summary>
        /// <param name="oracleContext"></param>
        /// <param name="logger"></param>
        public PeriodEndCloseBackgroundJobs(
            IOracleContext oracleContext,
            ILogger<PeriodEndCloseBackgroundJobs> logger)
        {
            _oracleContext = oracleContext;
            _logger = logger;
        }

        [Trace]
        public void RunPeriodEndCloseJob(int companyId, DateTime beginDate, DateTime endDate, int pecMasterId, bool useFda)
        {
            using (_logger.CreateContext(
                x => x.WithProperty("CompanyId", companyId)
                      .WithProperty("ReportBeginDate", beginDate)
                      .WithProperty("ReportEndDate", endDate)
                      .WithProperty("PecMasterId", pecMasterId)
                      .WithProperty("UseFda", useFda)))
            {
                try
                {
                    if (useFda)
                    {
                        _oracleContext.Database.ExecuteSqlCommand("BEGIN SP_PERIOD_END_CLOSE_JOB_FDA(:pecMasterId); END;", pecMasterId);
                        return;
                    }
                    _oracleContext.Database.ExecuteSqlCommand(
                        "BEGIN SP_PERIOD_END_CLOSE_JOB(:companyId, :beginDate, :endDate, :pecMasterId); END;",
                        companyId, beginDate, endDate, pecMasterId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error running scheduled Period End Close Job {Message}", ex.Message);
                }
            }
        }
    }
}
