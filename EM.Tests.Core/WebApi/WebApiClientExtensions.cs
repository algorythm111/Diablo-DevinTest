using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.Entities.Enums;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using Retry;

namespace EM.Tests.Core.WebApi
{
    public static class WebApiClientExtensions
    {
        public static ReportResult RunStandardReport(this WebApiClient apiClient, string reportCode,
            bool isSummary = false)
        {
            var filterGraph = new ReportFilterGraph()
            {
                ReportCode = reportCode,
                IsSummary = isSummary,
            };

            return apiClient.RunStandardReport(filterGraph).CheckSuccess();
        }

        public static DataSet RunStandardReportAsDataSet(this WebApiClient apiClient, ReportFilterGraph reportFilterGraph)
        {
            var report = apiClient.RunStandardReport(reportFilterGraph).CheckSuccess();
            return JsonConvert.DeserializeObject<DataSet>(report.ReportData);
        }

        public static DataTable RunStandardReportAsDataTable(this WebApiClient apiClient, ReportFilterGraph reportFilterGraph)
        {
            return apiClient.RunStandardReportAsDataSet(reportFilterGraph).Tables[0];
        }

        public static BatchReportQueueEntry GetBatchJob(this WebApiClient apiClient, Action action,
            TimeSpan? timeout = null,
            string reportName = null, string requestor = null)
        {
            var waitTimeout = timeout ?? TimeSpan.FromSeconds(10);
            var existingJobIds = apiClient.GetBatchQueue().Select(x => x.JobId).ToArray<int>();

            action();

            var jobs = RetryHelper.Instance
                .Try(() =>
                    apiClient.GetBatchQueue().Where(x =>
                    {
                        if (existingJobIds.Contains(x.JobId))
                        {
                            return false;
                        }

                        if (!string.IsNullOrEmpty(reportName) && x.ReportName != reportName)
                        {
                            return false;
                        }

                        if (!string.IsNullOrEmpty(requestor) &&
                            !x.Requestor.Equals(requestor, StringComparison.OrdinalIgnoreCase))
                        {
                            return false;
                        }

                        return true;
                    }).ToList()
                )
                .WithTimeLimit(waitTimeout)
                .OnTimeout(() => throw new InvalidOperationException("Job not found"))
                .Until(j => j.Any());

            if (jobs.Count > 1)
            {
                throw new InvalidOperationException("More than one job found");
            }

            return jobs.First();
        }

        public static BatchReportQueueEntry WaitBatchJobStatus(this WebApiClient apiClient, BatchReportQueueEntry job,
            string jobStatus, TimeSpan timeout)
        {
            var jobInQueue = RetryHelper.Instance
                .Try(() => apiClient.GetBatchQueue().Single(x => x.JobId == job.JobId))
                .WithTimeLimit(timeout)
                .OnTimeout(j => throw new InvalidOperationException($"Expected JobStatus: {jobStatus}; Actual: {j.JobStatus} [{j.JobStatusDescr}]"))
                .Until(j => j.JobStatus == jobStatus);

            return jobInQueue;
        }

        public static SaveResult DeleteBatchReport(this WebApiClient apiClient, string batchName)
        {
            var batch = apiClient.GetBatchReports().Single(x => x.BatchName == batchName);
            return apiClient.DeleteBatchReport(batch.Id).CheckSuccess();
        }

        public static SaveResult DeleteLookup(this WebApiClient apiClient, int lookupCategoryId, string lookupValue,
            string lookupDescription)
        {
            var lookupValues = apiClient.GetLookupCategory(lookupCategoryId).LookupValues;
            var values = lookupValues.Single(x => x.Value == lookupValue && x.Description == lookupDescription);
            return apiClient.DeleteLookup(values.Id);
        }

        public static SaveResult DeleteTaxItem(this WebApiClient apiClient, string taxName, string taxCode = null)
        {
            var taxItem = apiClient.GetTaxItems().Single(x =>
                (taxCode == null && x.Name == taxName) || (x.Name == taxName && taxCode == x.Code));
            return apiClient.DeleteTaxItem(taxItem.Id);
        }

        public static SaveResult DeleteNotificationMessage(this WebApiClient apiClient, string fromAddress,
            string message, string subject)
        {
            var notificationMessage = apiClient.GetNotificationMessages()
                .Single(x => x.FromAddress == fromAddress && x.Message == message && x.Subject == subject);
            return apiClient.DeleteNotificationMessagee(notificationMessage.Id);
        }

        public static SaveResult DeleteExpectedPerformanceFactor(this WebApiClient apiClient, AwardType awardType,
            DateTime GrantDate, DateTime AsOfDate, string GrantPackageCode = null, decimal? PerformanceFactor = null,
            int? planId = null)
        {
            var expectedPerformanceFactor = apiClient.GetExpectedVestPerformanceFactors().Single(x =>
                (GrantPackageCode == null || x.GrantPackageCode == GrantPackageCode) &&
                x.AwardType == awardType &&
                x.GrantDate == GrantDate &&
                x.AsOfDate == AsOfDate &&
                (PerformanceFactor == null || x.PerformanceFactor == PerformanceFactor) &&
                (planId == null || x.Plan == planId));
            return apiClient.DeleteExpectedPerformanceFactor(expectedPerformanceFactor.Id);
        }

        public static SaveResult DeleteExpectedPerformanceFactorsForPlan(this WebApiClient apiClient, int planId)
        {
            var expectedPerformanceFactor = apiClient.GetExpectedVestPerformanceFactors().Single(x => x.Plan == planId);
            return apiClient.DeleteExpectedPerformanceFactor(expectedPerformanceFactor.Id);
        }

        public static SaveResult DeleteForfeiturePercentage(this WebApiClient apiClient, string ExperienceGroup,
            decimal ForfeitureExperiencePercentage, AwardType? awardType)
        {
            awardType = awardType == AwardType.ALL ? null : awardType;
            var forfeiturePercentage = apiClient.GetForfeiturePercentages().Single(x =>
                x.ForfeitureExperiencePercentage == ForfeitureExperiencePercentage &&
                x.ExperienceGroup == ExperienceGroup && x.AwardType == awardType);
            return apiClient.DeleteForfeiturePercentage(forfeiturePercentage.Id);
        }

        public static SaveResult DeleteFiscalPeriod(this WebApiClient apiClient, string code)
        {
            var fiscalPeriods = apiClient.GetFiscalPeriods().Single(x => x.FiscalPeriodCode == code);
            return apiClient.DeleteFiscalPeriod(fiscalPeriods.Id);
        }

        public static SaveResult DeleteVestingTemplate(this WebApiClient apiClient, string name, string description)
        {
            var vestingTemplate = apiClient.GetVestingTemplates()
                .Single(x => x.ScheduleName == name && x.Description == description);
            return apiClient.DeleteVestingTemplate(vestingTemplate.Id);
        }

        /// <summary>
        /// Consider using <see cref="SecurityFactory.AddMarketPrices(Security,System.DateTime,int,decimal)"/>
        /// </summary>
        /// <param name="securityId"></param>
        /// <param name="dates"></param>
        /// <returns></returns>
        public static int[] CreateMarketPrices(this WebApiClient apiClient, int securityId, params DateTime[] dates)
        {
            const int daysBack = 7;
            const int price = 42;

            return dates
                .SelectMany(d => SecurityFactory.CreateMarketPrices(d, daysBack, price))
                .SelectMany(p => apiClient.CreateMarketPrice(securityId, p).CheckSuccess().CreatedIds)
                .ToArray<int>();
        }

        public static IList<int> ProcessAllRestrictedAwardEvents(this WebApiClient apiClient, TaxEventType eventType,
            string awardNumber)
        {
            var eventsFilters = new ProcessEventsFilters
            {
                GrantNumber = awardNumber,
                TaxEventTypeCode = new TaxEnumTranslator().TranslateRSTaxEventType(eventType)
            };
            var events = apiClient.GetRestrictedAwardEvents(eventsFilters);
            var process = new ProcessInterimSelectedAward
            {
                EventsFilters = new ProcessEventsFilters
                {
                    GrantNumber = awardNumber,
                    TaxEventTypeCode = new TaxEnumTranslator().TranslateRSTaxEventType(eventType)
                },
                Awards = events.Awards.Select(a => new ProcessSelectedRsAward()
                {
                    Id = a.Id,
                    EventDate = a.EventDate.Value
                }).ToList()
            };
            return apiClient.ProcessRestrictedAwardEvents(process).CheckSuccess().CreatedIds;
        }

        public static LookupCategoryValueDomain CreateOrGetStateLookup(this WebApiClient apiClient, string countryCode, string stateCode, string state)
        {
            var countryLookupId = apiClient.GetLookupCategory((int)LookupCategory.Country).LookupValues
                .Single(l => l.Value == countryCode).Id;
            var existingStateLookup = apiClient.GetLookupCategory((int)LookupCategory.State).LookupValues
                .FirstOrDefault(l => l.Value == stateCode && l.ParentLookupValue.Value == countryCode);
            if (existingStateLookup == null)
            {
                var lookup = new LookupCategoryValueDomain
                {
                    Id = (int)LookupCategory.State,
                    Value = stateCode,
                    Description = state,
                    ParentLookupValueId = countryLookupId
                };
                lookup.Id = apiClient.SaveLookup(lookup).CreatedId();
                return lookup;
            }
            else
            {
                return apiClient.GetLookup(existingStateLookup.Id);
            }
        }

        public static void TerminateEquityHolder(this WebApiClient apiClient, int equityHolderId, DateTime date, TermReason termReason)
        {
            var equityHolder = apiClient.GetEquityHolder(equityHolderId);

            equityHolder.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            equityHolder.EquityHolderCompanyInfo.StatusAsOf = date;
            equityHolder.EquityHolderCompanyInfo.TerminationType = termReason.GetDescription();

            apiClient.UpdateEquityHolder(equityHolder);
        }

        public static SaveResult UpdateCompany2(this WebApiClient apiClient, Company company)
        {
            if (string.IsNullOrEmpty(company.FtpProfile.Password))
            {
                // avoiding 500 error when ftp password is not set
                company.FtpProfile.Password = "Password1!";
            }
            return apiClient.UpdateCompany(company);
        }

        public static List<RestrictedStockEvent> GetRestrictedAwardEventsByAwardId(this WebApiClient apiClient, int id)
        {
            var filters = new Dictionary<string, List<string>>() { { "grantId", new List<string> { id.ToString() } } };
            return apiClient.GetRestrictedAwardEvents(filters);
        }

        public static void DeleteAllLongShareLots(this WebApiClient apiClient, IEnumerable<int> longShareLotIds)
        {
            foreach (var id in longShareLotIds)
            {
                apiClient.DeleteLongSharesLot(id);
            }
        }
    }
}