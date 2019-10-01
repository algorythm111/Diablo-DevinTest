using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.Entities.Enums;

namespace EM.Tests.Core.WebApi
{
    public class TemporaryEntities : IDisposable
    {
        private Stack<Action> disposers;
        private WebApiClient apiClient;

        public WebApiClient ApiClient => apiClient;

        public TemporaryEntities(WebApiClient apiClient)
        {
            disposers = new Stack<Action>();
            this.apiClient = apiClient;
        }

        public void QueueDisposal(Action disposalAction)
        {
            disposers.Push(disposalAction);
        }

        public void QueueDisposal(Action<WebApiClient> disposalAction)
        {
            disposers.Push(() => disposalAction(ApiClient));
        }

        public int CreateSecurity(Security security)
        {
            var result = apiClient.CreateSecurity(security);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteSecurity(id));
            return id;
        }

        public int CreateSeedCapital(SeedCapital seedCapital, Action<int> deleter)
        {
            var result = apiClient.CreateSeedCapital(seedCapital);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            // TODO: Delete through the API once it's possible
            QueueDisposal(() => deleter(id));
            return id;
        }

        public int CreateBlackoutPeriod(int securityId, BlackoutPeriod blackoutPeriod)
        {
            var result = apiClient.CreateBlackout(securityId, blackoutPeriod);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteBlackout(securityId, id));
            return id;
        }

        public int CreatePlan(StockIncentivePlan plan)
        {
            var result = apiClient.CreatePlan(plan);
            result.CheckSuccess();
            var id = result.CreatedPlanId;
            QueueDisposal(() => apiClient.DeletePlan(id));
            return id;
        }

        public int CreatePerformanceCycleParameter(PerformanceCycleParameter performanceCycle)
        {
            var result = apiClient.CreatePerformanceCycleParameter(performanceCycle);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeletePerformanceCycleParameter(id));
            return id;
        }

        public int CreateEquityHolder(EquityHolder equityHolder)
        {
            var result = apiClient.CreateEquityHolder(equityHolder);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteEquityHolder(id));
            return id;
        }

        public int CreateAwardWithAutoNumber(IAward award)
        {
            var result = apiClient.CreateAwardWithAutoNumber(award);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            var awardType = award.AwardType;
            QueueDisposal(() => apiClient.DeleteAward(awardType, id));
            return id;
        }

        public EntityType CreateAndGetAward<EntityType>(EntityType award, bool activate = false)
            where EntityType : IAward
        {
            var result = apiClient.CreateAndGetAward(award, activate);
            var id = result.Id;
            var awardType = result.AwardType;
            QueueDisposal(() => apiClient.DeleteAward(awardType, id));
            return result;
        }

        public int CreateSecurityTransactions(SecurityTransaction securityTransaction)
        {
            var result = apiClient.CreateSecurityTransaction(securityTransaction);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteSecurityTransactions(id));
            return id;
        }

        public int CreateWarrant(Warrant warrant)
        {
            var result = apiClient.CreateWarrant(warrant);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteWarrant(id));
            return id;
        }

        public int CreateExercise(ExerciseSubmission exerciseSubmission)
        {
            var result = apiClient.SubmitNewExercise(exerciseSubmission);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteExercise(id));
            return id;
        }

        public int CreateOfferingPeriod(ESPPOfferingPeriod model)
        {
            var result = apiClient.CreateOfferingPeriod(model);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteOfferingPeriod(id));
            return id;
        }

        public int CreateEnrollmentPeriod(int offeringPeriodId, ESPPEnrollmentPeriod model)
        {
            var result = apiClient.CreateEnrollmentPeriod(offeringPeriodId, model);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteEnrollmentPeriod(offeringPeriodId, id));
            return id;
        }

        public int CreateEligibility(ESPPEligibility model)
        {
            var result = apiClient.CreateEligibility(model);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteEligibility(id));
            return id;
        }

        public int CreateEnrollment(int offeringPeriodId, ESPPEnrollment esppEnrollment)
        {
            var result = apiClient.CreateEnrollment(offeringPeriodId, esppEnrollment);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteEnrollment(offeringPeriodId, id));
            return id;
        }


        public int CreateEsppPlan(ESPPPlan plan)
        {
            var result = apiClient.CreateEsppPlan(plan);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteEsppPlan(id));
            return id;
        }

        public int CreateContribution(int offeringPeriodId, int purchasePeriodId, ESPPContribution model)
        {
            var result = apiClient.CreateContribution(offeringPeriodId, purchasePeriodId, model);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteContribution(offeringPeriodId, purchasePeriodId, id));
            return id;
        }

        public List<ESPPPurchase> CreatePurchase(int planId, int offeringPeriodId, int purchasePeriodId, DateTime purchaseDate, decimal purchasePrice, bool isTrial, DateTime? settlementDate = null)
        {
            var existingIds = apiClient.GetPurchasePeriodPurchases(offeringPeriodId, purchasePeriodId, 0).Select(x => x.Id).ToList();
            var result = apiClient.CreatePurchasePeriodPurchases(planId, offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, isTrial, settlementDate);
            result.CheckSuccess(); // TODO does not populate CreatedIds, bug?
            var purchases = apiClient.GetPurchasePeriodPurchases(offeringPeriodId, purchasePeriodId, 0).Where(x => !existingIds.Contains(x.Id)).ToList();
            QueueDisposal(() => purchases.ForEach(x => apiClient.DeletePurchase(offeringPeriodId, purchasePeriodId, x.Id)));
            return purchases;
        }

        public int CreateEsppPayrollData(ESPPEquityholderPayrollData model)
        {
            var result = apiClient.CreateEspPayrollData(model);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteEsppPayrollData(id));
            return id;
        }

        public int CreateEsppDisposition(ESPPDisposition model)
        {
            var result = apiClient.CreateEsppDisposition(model);
            result.CheckSuccess();
            var id = result.CreatedIds.Distinct().Single(); // TODO returns two ids. Bug?
            QueueDisposal(() => apiClient.DeleteEsppDisposition(id));
            return id;
        }

        public int CreateEsppForfeiturePercentage(ESPPForfeitureExpPercent model)
        {
            var result = apiClient.CreateEsppForfeiturePercentage(model);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteEsppforfeiturePercentage(id));
            return id;
        }

        public int CreateTaxItem(TaxItem taxItem)
        {
            var result = apiClient.CreateTaxItem(taxItem);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteTaxItem(id));
            return id;
        }

        public int CreateFiscalPeriod(FiscalPeriod fiscalPeriod)
        {
            var result = apiClient.CreateFiscalPeriod(fiscalPeriod);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteFiscalPeriod(id));
            return id;
        }

        public int CreateTaxEntity(TaxEntity taxEntity)
        {
            var result = apiClient.CreateTaxEntity(taxEntity);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteTaxEntity(id));
            return id;
        }

        public int CreateLookup(LookupCategoryValueDomain lookup)
        {
            var result = apiClient.SaveLookup(lookup);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteLookup(id));
            return id;
        }

        public int CreateVestingTemplate(VestingTemplate vestingTemplate)
        {
            var result = apiClient.SaveVestingTemplate(vestingTemplate, false);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteVestingTemplate(id));
            return id;
        }

        public int CreateLookup(LookupCategory category, string value, string description)
        {
            var lookup = new LookupCategoryValueDomain
            {
                Id = (int)category,
                Value = value,
                Description = description
            };
            return CreateLookup(lookup);
        }

        public int CreateDividendEquivalent(DEU deu)
        {
            var result = apiClient.CreateDividendEquivalent(deu);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteDividendEquivalent(id));
            return id;
        }

        public int CreateDividendEquivalentForAward(int awardId, string identifier, DateTime date, DividendEquivalentType dividendEquivalentType, decimal amount, decimal fmv)
        {
            var deu = new DEU
            {
                Identifier = identifier,
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent,
                FmvForRecordDate = fmv,
                PaymentAmountPerUnit = amount,
                RecordDate = date,
                PaymentDate = date,
                PaymentMethod = dividendEquivalentType,
                GrantType = AwardType.ALL,
            };
            deu.Transactions = ApiClient.GetDividendEquivalentPreview(deu).Where(x => x.AwardId == awardId).ToList();
            return CreateDividendEquivalent(deu);
        }

        public int CreateDividend(Dividend dividend)
        {
            apiClient.CreateDividend(dividend).CheckSuccess();
            var id = ApiClient.GetDividendsAndDeus().Single(d => d.Identifier == dividend.Identifier).Id;
            QueueDisposal(() => apiClient.DeleteDividend(id));
            return id;
        }

        public int CreateDocument(Document document, string filePath, string contentType)
        {
            var result = apiClient.CreateDocument(document, filePath, contentType);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteDocument(id));
            return id;
        }

        public int CreateVolatilityRate(VolatilityRate volatilityRate)
        {
            var result = apiClient.CreateVolatilityRate(volatilityRate);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteVolatilityRate(id));
            return id;
        }

        public PeerGroupVolatility CreateAndGetPeerGroupVolatility(PeerGroupVolatility peerGroupVolatility)
        {
            var existingIds = apiClient.GetPeerGroupVolatilityRates().Select(x => x.Id);

            var result = apiClient.CreatePeerGroupVolatility(peerGroupVolatility);
            result.CheckSuccess();

            // does not return any ids. Bug?
            // var id = result.CreatedIds.Single();

            var updatedItems = apiClient.GetPeerGroupVolatilityRates();
            var matchingItems = updatedItems.Where(x =>
                    !existingIds.Contains(x.Id) &&
                    x.Frequency == peerGroupVolatility.Frequency &&
                    /*x.CalculationEndDate == peerGroupVolatility.CalculationEndDate &&*/
                    x.DurationYears == peerGroupVolatility.DurationYears
                );
            var addedItem = matchingItems.Single();
            var id = addedItem.Id;

            QueueDisposal(() => apiClient.DeletePeerGroupVolatility(id));
            return addedItem;
        }

        public int CreateBatchReport(BatchReport batchReport)
        {
            var id = ApiClient.SaveBatchReport(0, batchReport).CreatedId();
            QueueDisposal(c => c.DeleteBatchReport(id));
            return id;
        }

        public BatchReportQueueEntry SubmitBatch(int batchReportId, SubmitBatch submitBatch)
        {
            var existingJobIds = apiClient.GetBatchQueue().Select(x => x.JobId).ToArray();
            ApiClient.SubmitBatch(batchReportId, submitBatch).CheckSuccess();
            var job = apiClient.GetBatchQueue().Single(x => !existingJobIds.Contains(x.JobId));
            QueueDisposal(c => c.DeleteBatchReportJob(job.JobId));
            return job;
        }

        public void UpdateCategorizationOptions(string reportCode, ReportOptions reportOptions, ReportOptions backupReportOptions)
        {
            var result = apiClient.UpdateCategorizationOptions(reportCode, reportOptions);
            result.CheckSuccess();
            QueueDisposal(c => c.UpdateCategorizationOptions(reportCode, backupReportOptions));
        }

        public int CreateEvfPerformanceFactor(EVFPerformanceFactor evfPerformanceFactor)
        {
            var existingIds = apiClient.GetEvfPerformanceFactors().Select(x => x.Id);
            var result = apiClient.CreateEvfPerformanceFactor(evfPerformanceFactor);
            result.CheckSuccess();
            var id = apiClient.GetEvfPerformanceFactors().Single(
                x => !existingIds.Contains(x.Id) &&
                evfPerformanceFactor.AwardType == x.AwardType &&
                evfPerformanceFactor.ExpectedVestFactor == x.ExpectedVestFactor).Id;
            QueueDisposal(() => apiClient.DeleteEvfPerformanceFactor(id));
            return id;
        }

        public int CreateSeedCapitalIssuance(SeedCapitalIssuance issuance)
        {
            var result = apiClient.CreateSeedCapitalTransaction(issuance);
            result.CheckSuccess();
            var id = result.CreatedIds.Single();
            QueueDisposal(() => apiClient.DeleteSeedCapitalTransaction(id));
            return id;
        }

        public void QueueDividendEquivalentDeletion(string identifier)
        {
            QueueDisposal(() => ApiClient.DeleteDividendEquivalent(ApiClient.GetDividendsAndDeus().Single(deu => deu.Identifier == identifier).Id));
        }

        public void QueueDividendDeletion(string identifier)
        {
            QueueDisposal(() => ApiClient.DeleteDividend(ApiClient.GetDividendsAndDeus().Single(div => div.Identifier == identifier).Id));
        }

        public void Dispose()
        {
            var exceptions = new List<Exception>();
            while (disposers.Count > 0)
            {
                try
                {
                    disposers.Pop()();
                }
                catch (Exception exception)
                {
                    exceptions.Add(exception);
                }
            }
            if (exceptions.Any())
                throw new AggregateException(exceptions);
        }
    }
}
