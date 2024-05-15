using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Certent.EM.Logging;
using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities.Helpers;
using Hangfire;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using Serilog;

namespace EM.Entities.BackgroundJobs
{
    public class TaLetterBackgroundJobs : ITaLetterBackgroundJobs
    {
        private readonly IOracleContext _oracleContext;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<TaLetterBackgroundJobs> _logger;

        public TaLetterBackgroundJobs(
            IOracleContext oracleContext,
            ITransactionRepository transactionRepository,
            ILogger<TaLetterBackgroundJobs> logger)
        {
            _oracleContext = oracleContext;
            _transactionRepository = transactionRepository;
            _logger = logger;
        }

        [Transaction]
        public void EnqueueTaLetters(TimeZoneInfo timeZoneInfo)
        {
            DateTime now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZoneInfo);
            DateTime date = now.Date;
            int hour = now.Hour;
            var codes = new[] { "T17", "T19", "T22" }.Where(x => int.TryParse(x.Substring(1), out int h) && h <= hour);

            _logger.LogInformation("Enqueueing TA letters {Codes} as of {Date}...", codes, date);

            // Query TA letter entities
            var entitiesToProcess = _oracleContext.TA_LETTERS.Where(x => codes.Contains(x.SCHEDULE)).AsEnumerable();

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

        // TODO Upgrade Hangfire to version 1.6+ and make this method async.
        [Transaction]
        public void RunTaLetter(decimal companyId, long letterId, DateTime date)
        {
            try
            {
                _transactionRepository.RunTaLetter((int)companyId, letterId, date).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running scheduled TA Letter {LetterId}, company {CompanyId}", letterId, companyId);
            }
        }

        [Transaction]
        public void UploadTaLetter(long logId)
        {
            // Get file and data
            var item = _oracleContext.TA_LETTER_LOG
                .Where(x => x.LOGID == logId)
                .Select(x => new
                {
                    x.TA_LETTER_LOG_DATA.DATA,
                    x.BS__EMS_COMPANY.CLIENTCOMPANYID,
                    x.TA_LETTER.LETTERNAME,
                    x.SYSENTRYDATE,
                })
                .FirstOrDefault();

            if (item == null || item.DATA == null || item.CLIENTCOMPANYID == null)
            {
                _logger.LogError("TA letter (logId: {LogId}) upload error: no data", logId);
                return;
            }

            // Get config. TODO cache?
            var ad = _oracleContext.EMS_APP_DEPLOYMENTS.Where(
                x => x.KEYNAME.ToUpper() == "SECUREFTPPATH"
                  || x.KEYNAME.ToUpper() == "SECUREFTPDOMAIN"
                  || x.KEYNAME.ToUpper() == "SECUREFTPUSER"
                  || x.KEYNAME.ToUpper() == "SECUREFTPPASSWORD")
                .ToDictionary(x => x.KEYNAME.ToUpper(), x => x.KEYVALUE);

            _logger.LogDebug("TA letter (logId: {LogId}): retrieved App Deployment config.", logId);

            ad.TryGetValue("SECUREFTPPATH", out string sftpPath);
            ad.TryGetValue("SECUREFTPDOMAIN", out string ftpDomain);
            ad.TryGetValue("SECUREFTPUSER", out string ftpUser);
            ad.TryGetValue("SECUREFTPPASSWORD", out string sftpPassword);

            if (string.IsNullOrWhiteSpace(sftpPath) || string.IsNullOrWhiteSpace(ftpDomain)
                || string.IsNullOrWhiteSpace(ftpUser) || string.IsNullOrWhiteSpace(sftpPassword))
            {
                _logger.LogError("TA letter (logId: {LogId}) upload error: invalid APP_DEPLOYMENT", logId);
                using (_logger.CreateContext(c => c.WithPii()))
                {
                    _logger.LogError("TA letter (logId: {LogId}) upload error: invalid APP_DEPLOYMENT: {@AppDeployment}", logId, ad);
                }
                return;
            }

            // build file name
            string dir = Path.Combine(sftpPath, item.CLIENTCOMPANYID, "TaLetter");
            string name = PathHelper.SanitizeFileName(item.LETTERNAME);
            if (string.IsNullOrEmpty(name) || dir.Length + name.Length > 254) name = logId.ToString();
            string path = Path.Combine(dir, $"{name}.pdf");

            _logger.LogDebug("Uploading TA letter (logId: {LogId}) to {Path}", logId, path);

            // Upload file
            ImpersonationContext ic = new ImpersonationContext();
            bool imp = false;
            try
            {
                imp = ic.ImpersonateValidUser(ftpUser, ftpDomain, sftpPassword);
                if (!imp) throw new InvalidOperationException("Unable to ImpersonateValidUser");

                if (File.GetCreationTime(path) > item.SYSENTRYDATE)
                {
                    _logger.LogWarning("TA letter (logId: {LogId}) not uploaded because a newer destination file already exists at {Path}", logId, path);
                    return;
                }

                Directory.CreateDirectory(dir);
                File.WriteAllBytes(path, item.DATA);

                _logger.LogDebug("TA letter (logId: {LogId}) uploaded", logId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "TA letter (logId: {LogId}) upload error", logId);
                throw; // throw so that Hangfire reties
            }
            finally
            {
                if (imp) ic.UndoImpersonation();
            }
        }
    }
}
