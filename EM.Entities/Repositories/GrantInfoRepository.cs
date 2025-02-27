using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.Entities.Awards;
using EM.Entities.Helpers;
using EM.Entities.Results;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class GrantInfoRepository : SessionInfoRepository, IGrantInfoRepository
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        public GrantInfoRepository(IOracleContext dbContext, IFeatureRepository featureRepository , IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository)
            : base(dbContext)
        {
            _featureRepository = featureRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;

        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetGrantInfo"/>
        [Trace]
        public async Task<IList<BulkGrantInfo>> GetGrantInfo(long companyId, List<long> awardIds, List<long> optionIds)
        {
            var optionEntities = await GetOptionEntities(companyId, optionIds);
            var awardEntities = await GetAwardEntities(companyId, awardIds);

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AccountingCreateDate).ToList();
        }

        private async Task<List<BulkGrantInfo>> GetOptionEntities(long companyId, List<long> optionIds)
        {
            return await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .AsExpandable()
                .Where(option => optionIds.Contains((long)option.GRANTID) && option.COMPANYID == companyId)
                .Select(x => new BulkGrantInfo
                {
                    AccountingMethodCode = x.ACCOUNTINGMETHODCODE,
                    ReEligibilityDate = x.RETELIGIBILITYDATE,
                    AccountingCreateDate = x.CREATEDATE,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = x.GRANTNUMBER,
                    OptionId = (long)x.GRANTID,
                    ExpenseStartTypeCode = x.EXPENSINGSTARTDATEFLAG,
                    AmortizationMethodCode = x.POSTADOPTEXPALLOC ?? x.BS__EMS_STOCK_OPTION_PLAN.EXPENSEALLOCATIONMETHOD
                })
                .ToListAsync();
        }

        private async Task<List<BulkGrantInfo>> GetAwardEntities(long companyId, List<long> awardIds)
        {
            return await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                .Where(award => awardIds.Contains((long)award.RSAWARDID) && award.COMPANYID == companyId)
                .Select(x => new BulkGrantInfo
                {
                    AccountingMethodCode = x.ACCOUNTINGMETHODCODE,
                    ReEligibilityDate = x.RETELIGIBILITYDATE,
                    AccountingCreateDate = x.CREATEDATE,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = x.AWARDNUMBER,
                    AwardId = (long)x.RSAWARDID,
                    ExpenseStartTypeCode = x.EXPENSINGSTARTDATEFLAG,
                    AmortizationMethodCode = x.POSTADOPTEXPALLOC ?? x.BS__EMS_STOCK_OPTION_PLAN.EXPENSEALLOCATIONMETHOD
                })
                .ToListAsync();
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.UpdateGrantInfoAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateGrantInfoAsync(int companyId, BulkGrantInfoToUpdate bulkGrantInfoToUpdate, List<long> awardIds, List<long> optionIds,int userId)
        {
            if (bulkGrantInfoToUpdate == null)
            {
                return ResultErrorFactory.GetErrorResult();
            }

            string accountingMethodCode = BulkAccountingEnumTranslator.TranslateAccountingMethod(bulkGrantInfoToUpdate.AccountingMethod);
            string expenseStartTypeCode = BulkAccountingEnumTranslator.TranslateExpenseStartType(bulkGrantInfoToUpdate.ExpenseStartType);
            string amortizationMethodCode = BulkAccountingEnumTranslator.TranslateAmortizationMethod(bulkGrantInfoToUpdate.AmortizationMethod);

            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .Where(option => optionIds.Contains((long)option.GRANTID) && option.COMPANYID == companyId)
                .ToListAsync();

            foreach (var option in optionEntities)
            {
                SetOptionEntities(bulkGrantInfoToUpdate, accountingMethodCode, expenseStartTypeCode, amortizationMethodCode, option, userId);
            }

            var awardEntities = await context.EMS_RS_AWARDS
                .Where(award => awardIds.Contains((long)award.RSAWARDID) && award.COMPANYID == companyId)
                .ToListAsync();

            foreach (var award in awardEntities)
            {
                SetAwardEntities(bulkGrantInfoToUpdate, accountingMethodCode, expenseStartTypeCode, amortizationMethodCode, award, userId);
            }

            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }

        [Trace]
        private static void SetAwardEntities(BulkGrantInfoToUpdate bulkGrantInfoToUpdate, string accountingMethodCode, string expenseStartTypeCode, string amortizationMethodCode, EMS_RS_AWARD award, int userId)
        {
            award.ACCOUNTINGMETHODCODE = accountingMethodCode ?? award.ACCOUNTINGMETHODCODE;
            award.RETELIGIBILITYDATE = bulkGrantInfoToUpdate.ReEligibilityDate ?? award.RETELIGIBILITYDATE;
            award.CREATEDATE = bulkGrantInfoToUpdate.AccountingCreateDate ?? award.CREATEDATE;
            award.EXPENSINGSTARTDATEFLAG = expenseStartTypeCode ?? award.EXPENSINGSTARTDATEFLAG;
            award.POSTADOPTEXPALLOC = amortizationMethodCode ?? award.POSTADOPTEXPALLOC;
            award.LASTMODDATETIME = DateTime.Now;
            award.LASTMODUSERID = userId;
        }

        [Trace]
        private static void SetOptionEntities(BulkGrantInfoToUpdate bulkGrantInfoToUpdate, string accountingMethodCode, string expenseStartTypeCode, string amortizationMethodCode, BS__EMS_OPTION_GRANT option, int userId)
        {
            option.ACCOUNTINGMETHODCODE = accountingMethodCode ?? option.ACCOUNTINGMETHODCODE;
            option.RETELIGIBILITYDATE = bulkGrantInfoToUpdate.ReEligibilityDate ?? option.RETELIGIBILITYDATE;
            option.CREATEDATE = bulkGrantInfoToUpdate.AccountingCreateDate ?? option.CREATEDATE;
            option.EXPENSINGSTARTDATEFLAG = expenseStartTypeCode ?? option.EXPENSINGSTARTDATEFLAG;
            option.POSTADOPTEXPALLOC = amortizationMethodCode ?? option.POSTADOPTEXPALLOC;
            option.LASTMODDATETIME = DateTime.Now;
            option.LASTMODUSERID = userId;
        }
    }
}
