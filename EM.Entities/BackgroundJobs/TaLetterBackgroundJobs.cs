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

            using (_logger.CreateContext(
                x => x.WithProperty("CompanyId", companyId)
                      .WithProperty("LetterId", letterId)
                      .WithProperty("Date", date)))
            {
                try
                {
                    var result = _transactionRepository.RunTaLetter((int)companyId, letterId, date).Result;
                    _logger.LogDebug("TA letter scheduled run completed: {@Result}", result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error running scheduled TA Letter: {Message}", ex.Message);
                }
            }
        }

        [Transaction]
        public void UploadTaLetter(long logId)
        {
            if (logId <= 0) throw new ArgumentException("LogId must be greater than 0.", nameof(logId));

            // Get file and data
            var query = _oracleContext.TA_LETTER_LOG
                .Where(x => x.LOGID == logId)
                .Select(x => new
                {
                    x.TA_LETTER_LOG_DATA.DATA,
                    x.BS__EMS_COMPANY.CLIENTCOMPANYID,
                    x.BS__EMS_COMPANY.COMPANYID,
                    LETTERNAME = x.TA_LETTER.LETTERNAME ?? "",
                    LETTERID = (long?)x.TA_LETTER.LETTERID ?? 0,
                    x.SYSENTRYDATE,
                });

            var item = query.FirstOrDefault();

            if (item == null || item.DATA == null || item.CLIENTCOMPANYID == null)
            {
                _logger.LogError("TA letter upload error: no data; logId: {LogId}, item: {@Item}", logId, item);
                return;
            }

            using (_logger.CreateContext(
                x => x.WithProperty("CompanyId", item.COMPANYID)
                      .WithProperty("LetterId", item.LETTERID)
                      .WithProperty("LetterName", item.LETTERNAME)
                      .WithProperty("LogId", logId)))
            {
                // Get config. TODO cache?
                var ad = _oracleContext.EMS_APP_DEPLOYMENTS.Where(
                    x => x.KEYNAME.ToUpper() == "SECUREFTPPATH"
                      || x.KEYNAME.ToUpper() == "SECUREFTPDOMAIN"
                      || x.KEYNAME.ToUpper() == "SECUREFTPUSER"
                      || x.KEYNAME.ToUpper() == "SECUREFTPPASSWORD")
                    .ToDictionary(x => x.KEYNAME.ToUpper(), x => x.KEYVALUE);

                _logger.LogTrace("TA letter upload: retrieved App Deployment config");

                ad.TryGetValue("SECUREFTPPATH", out string sftpPath);
                ad.TryGetValue("SECUREFTPDOMAIN", out string ftpDomain);
                ad.TryGetValue("SECUREFTPUSER", out string ftpUser);
                ad.TryGetValue("SECUREFTPPASSWORD", out string sftpPassword);

                if (string.IsNullOrWhiteSpace(sftpPath) || string.IsNullOrWhiteSpace(ftpDomain)
                    || string.IsNullOrWhiteSpace(ftpUser) || string.IsNullOrWhiteSpace(sftpPassword))
                {
                    _logger.LogError("TA letter upload error: invalid App Deployment config");
                    return;
                }

                // Build file name
                string dir = Path.Combine(sftpPath, item.CLIENTCOMPANYID, "TaLetter");
                string name = PathHelper.SanitizeFileName(item.LETTERNAME);
                if (string.IsNullOrEmpty(name) || dir.Length + name.Length > 254) name = logId.ToString();
                string path = Path.Combine(dir, $"{name}.pdf");

                _logger.LogDebug("Uploading TA letter to {Path}", path);

                // Upload file
                // TODO ImpersonationContext won't work in Azure cloud.
                ImpersonationContext ic = new ImpersonationContext();
                bool imp = false;
                try
                {
                    imp = ic.ImpersonateValidUser(ftpUser, ftpDomain, sftpPassword);
                    if (!imp) throw new InvalidOperationException("Unable to ImpersonateValidUser");

                    if (File.GetCreationTime(path) > item.SYSENTRYDATE)
                    {
                        _logger.LogWarning("TA letter not uploaded because a newer destination file already exists at {Path}", path);
                        return;
                    }

                    Directory.CreateDirectory(dir);
                    File.WriteAllBytes(path, item.DATA);

                    _logger.LogDebug("TA letter uploaded");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "TA letter upload error: {Message}", ex.Message);
                    throw; // throw so that Hangfire retries
                }
                finally
                {
                    if (imp) ic.UndoImpersonation();
                }
            }
        }
    }
}
