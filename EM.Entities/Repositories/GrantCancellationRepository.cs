using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Translators;
using EM.Entities.Helpers;
using EM.Entities.Results;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with grant-cancellation database operation.
    /// </summary>
    public class GrantCancellationRepository : SessionInfoRepository, IGrantCancellationRepository
    {
        private const string TRAN_CANC = "CANC";
        private const string TRAN_CANA = "CANA";
        private const string INVALID_CANCELLATION = "Invalid cancellation.";

        private readonly IFeatureRepository _featureRepository;
        private readonly IAwardEnumTranslator _awardEnumTranslator;

        public GrantCancellationRepository(IOracleContext dbContext, IFeatureRepository featureRepository, IAwardEnumTranslator awardEnumTranslator)
            : base(dbContext)
        {
            _featureRepository = featureRepository;
            _awardEnumTranslator = awardEnumTranslator;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetCancellationExpenseTreatmentAsync."/>
        [Trace]
        public async Task<IList<CancellationExpenseTreatment>> GetCancellationExpenseTreatmentAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                    .Where(x => x.COMPANYID == companyId && optionIds.Contains((long)x.GRANTID))
                    .Join(context.EMS_OPTION_CANCELLATIONS
                    .Where(t => t.TRANSACTIONCODE.ToUpper().Equals(TRAN_CANA) || t.TRANSACTIONCODE.ToUpper().Equals(TRAN_CANC) || t.TRANSACTIONCODE.ToUpper().Equals(AwardEnumTranslator.CANCELLATION_REASON_CANE) || t.TRANSACTIONCODE.ToUpper().Equals(AwardEnumTranslator.CANCELLATION_REASON_TERMINATION)),
                    opt => opt.GRANTID,
                    c => c.GRANTID,
                    (opt, c) => new
                    {
                        Option = opt,
                        cancellation = c
                    })
                    .AsNoTracking()
                    .AsExpandable()
                    .Select(x => new CancellationExpenseTreatment
                    {
                        CancellationId = x.cancellation.TRANSACTIONID,
                        VestDate = x.cancellation.VESTDATE,
                        TransanctionNumber = x.cancellation.CANCTRANSACTIONNUMBER,
                        ClientSequenceNumber = x.cancellation.CLIENTSEQUENCENO,
                        CancellationDate = x.cancellation.TRANSACTIONDATE,
                        SharesCancelled = x.cancellation.SHARESTRANSACTED,
                        TransactionCode = x.cancellation.TRANSACTIONCODE,
                        ExpenseTreatmentCode = x.cancellation.EXPENSETREATMENTCODE,
                        EffectiveDate = x.cancellation.ENTRYDATE,
                        FirstName = x.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                        MiddleName = x.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                        LastName = x.Option.EMS_EQUITYHOLDER.LASTNAME,
                        OwnerName = x.Option.EMS_EQUITYHOLDER.OWNERNAME,
                        EquityHolderCode = x.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        AsOfDate = x.cancellation.VESTASOFDATE,
                        GrantNumber = x.Option.GRANTNUMBER,
                        OptionId = (long)x.Option.GRANTID,

                    }).ToListAsync();

            var awardEntities = await context.EMS_RS_AWARDS
                .Where(x => x.COMPANYID == companyId && awardIds.Contains((long)x.RSAWARDID))
                .Join(context.EMS_RS_AWARD_CANCELLATIONS
                .Where(t => t.CANCELLATIONREASON.ToUpper().Equals(TRAN_CANA) || t.CANCELLATIONREASON.ToUpper().Equals(TRAN_CANC) || t.CANCELLATIONREASON.ToUpper().Equals(AwardEnumTranslator.CANCELLATION_REASON_CANE) || t.CANCELLATIONREASON.ToUpper().Equals(AwardEnumTranslator.CANCELLATION_REASON_TERMINATION)),
                 award => award.RSAWARDID,
                  c => c.RSAWARDID,
                (opt, c) => new
                {
                    Award = opt,
                    cancellation = c
                })
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new CancellationExpenseTreatment
                {
                    CancellationId = x.cancellation.RSCANCELLATIONID,
                    VestDate = x.cancellation.VESTDATE,
                    TransanctionNumber = x.cancellation.CANCTRANSACTIONNUMBER,
                    ClientSequenceNumber = x.cancellation.CLIENTSEQUENCENO,
                    CancellationDate = x.cancellation.CANCELLATIONDATE,
                    SharesCancelled = x.cancellation.SHARESCANCELLED,
                    CancellationReason = x.cancellation.CANCELLATIONREASON,
                    ExpenseTreatmentCode = x.cancellation.EXPENSETREATMENTCODE,
                    EffectiveDate = x.cancellation.ENTRYDATE,
                    IsPerformanceHybridEnabled = isPerformanceHybridEnabled,
                    IsAutoGenerated = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.Award.PERFSCHEDULEID).Max(y => y.AUTOGENERATED),
                    IsHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.Award.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL),
                    DESharesCancelled = x.cancellation.EMS_DEU_CANCELLATION.Any(a => a.SHARESCANCELLED > 0) ? x.cancellation.EMS_DEU_CANCELLATION.Sum(a => a.SHARESCANCELLED) : 0,
                    AwardId = (long)x.Award.RSAWARDID,
                    FirstName = x.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = x.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = x.Award.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = x.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    AsOfDate = x.cancellation.VESTASOFDATE,
                    GrantNumber = x.Award.AWARDNUMBER,
                    RestrictedStockTypeCode = x.Award.RESTRICTEDSTOCKTYPECODE,
                    CancellationComment = x.cancellation.CANCELLATIONCOMMENT
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AsOfDate).ToList();
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.UpdateCancellationExpenseTreatmentAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateCancellationExpenseTreatmentAsync(BulkCancellationExpenseTreatmentToUpdate bulkCancellationExpenseTreatmentToUpdate, long[] cancellationIds, long companyId, int userId)
        {
            if (bulkCancellationExpenseTreatmentToUpdate == null)
                return ResultErrorFactory.GetErrorResult(INVALID_CANCELLATION);

            var expenseTreatment = bulkCancellationExpenseTreatmentToUpdate.ExpenseTreatment;

            var option_cancellations = await context.EMS_OPTION_CANCELLATIONS
                .Where(optionCancellation => optionCancellation.BS__EMS_OPTION_GRANT.COMPANYID == companyId && cancellationIds.Contains((long)optionCancellation.TRANSACTIONID))
                .ToListAsync();
            var systemDateTime = DateTime.Now;

            if (option_cancellations.Any())
            {
                option_cancellations.ForEach(c =>
                {
                    c.TRANSACTIONCODE = GetCancellationCode(c.TRANSACTIONCODE, expenseTreatment);
                    c.EXPENSETREATMENTCODE = GetExpenseTreatmentCode(c.TRANSACTIONCODE, expenseTreatment);
                    c.LASTMODDATETIME = systemDateTime;
                    c.LASTMODUSERID = userId;
                });

            }

            var award_cancellations = await context.EMS_RS_AWARD_CANCELLATIONS
                .Where(awardCancellation => awardCancellation.EMS_RS_AWARD.COMPANYID == companyId && cancellationIds.Contains((long)awardCancellation.RSCANCELLATIONID))
                .ToListAsync();
            if (award_cancellations.Any())
            {
                award_cancellations.ForEach(c =>
                {
                    c.CANCELLATIONREASON = GetCancellationCode(c.CANCELLATIONREASON, expenseTreatment);
                    c.EXPENSETREATMENTCODE = GetExpenseTreatmentCode(c.CANCELLATIONREASON, expenseTreatment);
                    c.LASTMODDATETIME = systemDateTime;
                    c.LASTMODUSERID = userId;
                });
            }

            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }

        [Trace]
        private string GetCancellationCode(string cancellationCode, ExpenseTreatment expenseTreatment)
        {
            var cancellationReason = _awardEnumTranslator.TranslateCancellationReason(cancellationCode);
            return _awardEnumTranslator.TranslateCancellationReason(cancellationReason, expenseTreatment);
        }

        [Trace]
        private string GetExpenseTreatmentCode(string cancellationCode, ExpenseTreatment expenseTreatment)
        {
            var cancellationReason = _awardEnumTranslator.TranslateCancellationReason(cancellationCode);
            return _awardEnumTranslator.TranslateCancellationReasonCode(cancellationReason, expenseTreatment);
        }

    }
}
