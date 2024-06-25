using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Certent.EM.Logging;
using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.TransferAgent;
using EM.Utilities.Helpers;
using Hangfire;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;

namespace EM.Entities.BackgroundJobs
{
    /// <summary>
    /// Hosts background job methods related to Transfer Agent letter functionality.
    /// </summary>
    public class TaLetterBackgroundJobs : ITaLetterBackgroundJobs
    {
        private readonly IOracleContext _oracleContext;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<TaLetterBackgroundJobs> _logger;

        /// <summary>
        /// Creates a new instance of <see cref="TaLetterBackgroundJobs"/> class.
        /// </summary>
        /// <param name="oracleContext"></param>
        /// <param name="transactionRepository"></param>
        /// <param name="logger"></param>
        public TaLetterBackgroundJobs(
            IOracleContext oracleContext,
            ITransactionRepository transactionRepository,
            ILogger<TaLetterBackgroundJobs> logger)
        {
            _oracleContext = oracleContext;
            _transactionRepository = transactionRepository;
            _logger = logger;
        }

        // TODO Upgrade Hangfire to version 1.6+ and make methods async.

        [Transaction]
        public void EnqueueTaLetters(TimeZoneInfo timeZoneInfo)
        {
            if (timeZoneInfo == null) throw new ArgumentNullException(nameof(timeZoneInfo));

            DateTime now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZoneInfo);
            var codes = new[] { "T17", "T19", "T22" }.Where(x => int.TryParse(x.Substring(1), out int h) && h <= now.Hour);

            // Query TA letter entities
            var entitiesToProcess = _oracleContext.TA_LETTERS
                .Where(x => codes.Contains(x.SCHEDULE))
                .AsEnumerable();

            _logger.LogInformation("Enqueueing TA letters {Codes} as of {Date}...", codes, now.Date);

            EnqueueTaLetters(now.Date, entitiesToProcess);
        }

        [Transaction]
        public void EnqueueTaLetters(int companyId)
        {
            if (companyId <= 0) throw new ArgumentException("CompanyId must be greater than 0.", nameof(companyId));

            DateTime date = DateTime.Now.Date;
            string code = "F";

            // Query TA letter entities
            var entitiesToProcess = _oracleContext.TA_LETTERS
                .Where(x => x.TA_LETTER_TEMPLATE.COMPANYID == companyId && x.SCHEDULE == code)
                .AsEnumerable();

            _logger.LogInformation("Enqueueing TA letters {Codes} for company {CompanyId} as of {Date}...", code, companyId, date);

            EnqueueTaLetters(date, entitiesToProcess);
        }

        [Transaction]
        private void EnqueueTaLetters(DateTime date, IEnumerable<TA_LETTER> entitiesToProcess)
        {
            if (date == null) throw new ArgumentNullException(nameof(date));
            if (entitiesToProcess == null) throw new ArgumentNullException(nameof(entitiesToProcess));

            var jobIds = new List<string>();
            foreach (var taLetter in entitiesToProcess)
            {
                var jobId = BackgroundJob.Enqueue<ITaLetterBackgroundJobs>(
                    x => x.RunTaLetter(taLetter.TA_LETTER_TEMPLATE.COMPANYID, taLetter.LETTERID, date));
                jobIds.Add(jobId);
            }

            using (_logger.CreateContext(c => c.WithProperty("@JobIds", jobIds)))
            {
                _logger.LogInformation("Enqueued {Count} TA letter(s) as of {Date}", jobIds.Count(x => x != null), date);
            }
        }

        [Transaction]
        public void RunTaLetter(decimal companyId, long letterId, DateTime date)
        {
            if (companyId <= 0) throw new ArgumentException("CompanyId must be greater than 0.", nameof(companyId));
            if (letterId <= 0) throw new ArgumentException("LetterId must be greater than 0.", nameof(letterId));
            if (date == null) throw new ArgumentNullException(nameof(date));

            try
            {
                var result = _transactionRepository.RunTaLetter((int)companyId, letterId, date).Result;
                _logger.LogDebug("TA letter (ID: {LetterId}, CompanyID: {CompanyId}) scheduled run completed: {@Result}",
                    letterId, companyId, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running scheduled TA Letter (ID: {LetterId}, CompanyID: {CompanyId}): {Message}",
                    letterId, companyId, ex.Message);
            }
        }

        [Transaction]
        public void UploadTaLetter(long logId)
        {
            if (logId <= 0) throw new ArgumentException("LogId must be greater than 0.", nameof(logId));

            // Get file and data
            var item = _oracleContext.TA_LETTER_LOG
                .Where(x => x.LOGID == logId)
                .Select(x => new
                {
                    x.TA_LETTER_LOG_DATA.DATA,
                    x.BS__EMS_COMPANY.CLIENTCOMPANYID,
                    x.BS__EMS_COMPANY.COMPANYID,
                    x.TA_LETTER.LETTERNAME,
                    x.TA_LETTER.LETTERID,
                    x.SYSENTRYDATE,
                })
                .FirstOrDefault();

            if (item == null || item.DATA == null || item.CLIENTCOMPANYID == null)
            {
                _logger.LogError("TA letter (ID: {LetterId}, CompanyID: {CompanyId}, LogId: {LogId}) upload error: no data",
                    item.LETTERID, item.COMPANYID, logId);
                return;
            }

            _logger.LogDebug("TA letter (ID: {LetterId}, CompanyID: {CompanyId}, LogId: {LogId}): retrieved App Deployment config.",
                item.LETTERID, item.COMPANYID, logId);

            var sftpPath = _oracleContext.EMS_APP_DEPLOYMENTS
                .Where(x => x.KEYNAME.ToUpper() == "SECUREFTPPATH")
                .Select(x => x.KEYVALUE)
                .FirstOrDefault();

            if (string.IsNullOrWhiteSpace(sftpPath))
            {
                _logger.LogError("TA letter (ID: {LetterId}, CompanyID: {CompanyId}, LogId: {LogId}) upload error: invalid APP_DEPLOYMENT",
                    item.LETTERID, item.COMPANYID, logId);
                return;
            }

            // Build file name
            string dir = Path.Combine(sftpPath, item.CLIENTCOMPANYID, "TaLetter");
            string name = PathHelper.SanitizeFileName(item.LETTERNAME);
            if (string.IsNullOrEmpty(name) || dir.Length + name.Length > 254) name = logId.ToString();
            string path = Path.Combine(dir, $"{name}.pdf");

            _logger.LogDebug("Uploading TA letter (ID: {LetterId}, CompanyID: {CompanyId}, LogId: {LogId}) to {Path}",
                item.LETTERID, item.COMPANYID, logId, path);

            // Upload file
            try
            {
                if (File.GetCreationTime(path) > item.SYSENTRYDATE)
                {
                    _logger.LogWarning("TA letter (ID: {LetterId}, CompanyID: {CompanyId}, LogId: {LogId}) not uploaded because a newer destination file already exists at {Path}",
                        item.LETTERID, item.COMPANYID, logId, path);
                    return;
                }

                Directory.CreateDirectory(dir);
                File.WriteAllBytes(path, item.DATA);

                _logger.LogDebug("TA letter (ID: {LetterId}, CompanyID: {CompanyId}, LogId: {LogId}) uploaded",
                    item.LETTERID, item.COMPANYID, logId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TA letter (ID: {LetterId}, CompanyID: {CompanyId}, LogId: {LogId}) upload error: {Message}",
                    item.LETTERID, item.COMPANYID, logId, ex.Message);
                throw; // throw so that Hangfire retries
            }
        }
    }
}
