using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.Entities.Awards;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Microsoft.Extensions.Options;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class GrantRepository : SessionInfoRepository, IGrantRepository
    {
        private const string AWARDTYPE_OPTION = "O";
        private const string AWARDTYPE_AWARD = "R";
       
        private readonly IFeatureRepository _featureRepository;
        private readonly Expression<Func<long, decimal, decimal, string, DateTime, long, string, string>> _forfeitureMethod;

        public GrantRepository(IOracleContext dbContext, IFeatureRepository featureRepository, IOracleFunctions oracleFunctions)
            : base(dbContext)
        {
            _featureRepository = featureRepository;
            _forfeitureMethod = oracleFunctions.F_WRAP_GET_FORFEITUREMETHOD;

        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetGrantInfo"/>
        [Trace]
        public async Task<IList<BulkGrantInfo>> GetGrantInfo(long companyId, List<long> awardIds, List<long> optionIds)
        {
            var isPerformanceHybridModelFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            var optionEntities = await GetOptionEntities(companyId, optionIds, isPerformanceHybridModelFeatureEnabled);
            var awardEntities = await GetAwardEntities(companyId, awardIds, isPerformanceHybridModelFeatureEnabled);

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AccountingCreateDate).ToList();
        }
        [Trace]
        public async Task<List<BulkGrantInfo>> GetOptionEntities(long companyId, List<long> optionIds, bool isPerformanceHybridModelFeatureEnabled)
        {
            var asOfDate = DateTime.Now;

            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .AsExpandable()
                .Where(option => optionIds.Contains((long)option.GRANTID) && option.COMPANYID == companyId)
                .Select(option => new
                {
                    option,

                    ExperienceGroupId = option.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                        .Where(lc => lc.EQUITYHOLDERID == option.EMS_EQUITYHOLDER.EQUITYHOLDERID
                                     && lc.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup)
                        .OrderByDescending(lc => lc.ASOFDATE)
                        .Select(lc => (long?)lc.BS__LOOKUP_VALUE.LOOKUPID)
                        .FirstOrDefault() ?? 0,
                    VestingYears = option.BS__EMS_COMPANY.BS__EMS_VESTING_SCHEDULE
                        .Where(vs => vs.VESTINGSCHEDULEID == option.VESTINGSCHEDULEID)
                        .Select(vs => vs.VESTINGYEARS)
                        .FirstOrDefault() ?? 0,
                    ForfeitureMethod = _forfeitureMethod.Invoke(
                    (long)option.COMPANYID,
                    option.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                        .Where(lc => lc.EQUITYHOLDERID == option.EMS_EQUITYHOLDER.EQUITYHOLDERID
                                     && lc.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup)
                        .OrderByDescending(lc => lc.ASOFDATE)
                        .Select(lc => (long?)lc.BS__LOOKUP_VALUE.LOOKUPID)
                        .FirstOrDefault() ?? 0,
                    option.BS__EMS_COMPANY.BS__EMS_VESTING_SCHEDULE
                        .Where(vs => vs.VESTINGSCHEDULEID == option.VESTINGSCHEDULEID)
                        .Select(vs => vs.VESTINGYEARS)
                        .FirstOrDefault() ?? 0,
                    option.OPTIONTYPECODE,
                    asOfDate,
                    (long)option.GRANTID,
                    AWARDTYPE_OPTION)
                })
                .ToListAsync();

            var bulkGrantInfos = optionEntities.Select(x => new BulkGrantInfo
            {
                AccountingMethodCode = x.option.ACCOUNTINGMETHODCODE,
                ReEligibilityDate = x.option.RETELIGIBILITYDATE,
                AccountingCreateDate = x.option.CREATEDATE,
                FirstName = x.option.EMS_EQUITYHOLDER.FIRSTNAME,
                LastName = x.option.EMS_EQUITYHOLDER.LASTNAME,
                MiddleName = x.option.EMS_EQUITYHOLDER.MIDDLENAME,
                OwnerName = x.option.EMS_EQUITYHOLDER.OWNERNAME,
                EquityHolderCode = x.option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                GrantNumber = x.option.GRANTNUMBER,
                OptionId = (long)x.option.GRANTID,
                ExpenseStartTypeCode = x.option.EXPENSINGSTARTDATEFLAG,
                AmortizationMethodCode = x.option.POSTADOPTEXPALLOC ?? x.option.BS__EMS_STOCK_OPTION_PLAN.EXPENSEALLOCATIONMETHOD,
                ForfeitureMethod = isPerformanceHybridModelFeatureEnabled ? x.ForfeitureMethod : null
            }).ToList();

            return bulkGrantInfos;
        }

        [Trace]
        private async Task<List<BulkGrantInfo>> GetAwardEntities(long companyId, List<long> awardIds, bool isPerformanceHybridModelFeatureEnabled)
        {
            var asOfDate = DateTime.Now;

            var awardEntities = await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                .Where(award => awardIds.Contains((long)award.RSAWARDID) && award.COMPANYID == companyId)
                .Select(award => new
                {
                    award,
                    ExperienceGroupId = award.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                        .Where(lc => lc.EQUITYHOLDERID == award.EMS_EQUITYHOLDER.EQUITYHOLDERID
                                     && lc.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup)
                        .OrderByDescending(lc => lc.ASOFDATE)
                        .Select(lc => (long?)lc.BS__LOOKUP_VALUE.LOOKUPID)
                        .FirstOrDefault() ?? 0,
                    VestingYears = award.BS__EMS_COMPANY.BS__EMS_VESTING_SCHEDULE
                        .Where(vs => vs.VESTINGSCHEDULEID == award.VESTINGSCHEDULEID)
                        .Select(vs => vs.VESTINGYEARS)
                        .FirstOrDefault() ?? 0,
                    ForfeitureMethod = _forfeitureMethod.Invoke(
                    (long)award.COMPANYID,
                     award.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                        .Where(lc => lc.EQUITYHOLDERID == award.EMS_EQUITYHOLDER.EQUITYHOLDERID
                                     && lc.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup)
                        .OrderByDescending(lc => lc.ASOFDATE)
                        .Select(lc => (long?)lc.BS__LOOKUP_VALUE.LOOKUPID)
                        .FirstOrDefault() ?? 0,
                     award.BS__EMS_COMPANY.BS__EMS_VESTING_SCHEDULE
                        .Where(vs => vs.VESTINGSCHEDULEID == award.VESTINGSCHEDULEID)
                        .Select(vs => vs.VESTINGYEARS)
                        .FirstOrDefault() ?? 0,
                    award.RESTRICTEDSTOCKTYPECODE,
                    asOfDate,
                    (long)award.RSAWARDID,
                    AWARDTYPE_AWARD)
                })
                .ToListAsync();

            var bulkGrantInfos = awardEntities.Select(x => new BulkGrantInfo
            {
                AccountingMethodCode = x.award.ACCOUNTINGMETHODCODE,
                ReEligibilityDate = x.award.RETELIGIBILITYDATE,
                AccountingCreateDate = x.award.CREATEDATE,
                FirstName = x.award.EMS_EQUITYHOLDER.FIRSTNAME,
                LastName = x.award.EMS_EQUITYHOLDER.LASTNAME,
                MiddleName = x.award.EMS_EQUITYHOLDER.MIDDLENAME,
                OwnerName = x.award.EMS_EQUITYHOLDER.OWNERNAME,
                EquityHolderCode = x.award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                GrantNumber = x.award.AWARDNUMBER,
                AwardId = (long)x.award.RSAWARDID,
                ExpenseStartTypeCode = x.award.EXPENSINGSTARTDATEFLAG,
                AmortizationMethodCode = x.award.POSTADOPTEXPALLOC ?? x.award.BS__EMS_STOCK_OPTION_PLAN.EXPENSEALLOCATIONMETHOD,
                ForfeitureMethod = isPerformanceHybridModelFeatureEnabled ? x.ForfeitureMethod : null

            }).ToList();

            return bulkGrantInfos;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.UpdateGrantInfoAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateGrantInfoAsync(int companyId, BulkGrantInfoToUpdate bulkGrantInfoToUpdate, List<long> awardIds, List<long> optionIds, int userId)
        {
            AccountingEnumTranslator _accountingEnumTranslator = new AccountingEnumTranslator();
            if (bulkGrantInfoToUpdate == null)
            {
                return ResultErrorFactory.GetErrorResult();
            }

            string accountingMethodCode = BulkAccountingEnumTranslator.TranslateAccountingMethod(bulkGrantInfoToUpdate.AccountingMethod);
            string expenseStartTypeCode = BulkAccountingEnumTranslator.TranslateExpenseStartType(bulkGrantInfoToUpdate.ExpenseStartType);
            string amortizationMethodCode = BulkAccountingEnumTranslator.TranslateAmortizationMethod(bulkGrantInfoToUpdate.AmortizationMethod);
            string forfeitureMethod = _accountingEnumTranslator.TranslateForfeitureMethod(bulkGrantInfoToUpdate.ForfeitureMethod) == "Y" ? null : _accountingEnumTranslator.TranslateForfeitureMethod(bulkGrantInfoToUpdate.ForfeitureMethod);


            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .AsExpandable()
                .Where(option => optionIds.Contains((long)option.GRANTID) && option.COMPANYID == companyId)
                .ToListAsync();

            foreach (var option in optionEntities)
            {
                SetOptionEntities(bulkGrantInfoToUpdate, accountingMethodCode, expenseStartTypeCode, amortizationMethodCode, forfeitureMethod, option, userId);
            }

            var awardEntities = await context.EMS_RS_AWARDS
                .AsExpandable()
                .Where(award => awardIds.Contains((long)award.RSAWARDID) && award.COMPANYID == companyId)
                .ToListAsync();

            foreach (var award in awardEntities)
            {
                SetAwardEntities(bulkGrantInfoToUpdate, accountingMethodCode, expenseStartTypeCode, amortizationMethodCode, forfeitureMethod, award, userId);
            }

            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }

        [Trace]
        private static void SetAwardEntities(BulkGrantInfoToUpdate bulkGrantInfoToUpdate, string accountingMethodCode, string expenseStartTypeCode, string amortizationMethodCode, string forfeitureMethod, EMS_RS_AWARD award, int userId)
        {
            award.ACCOUNTINGMETHODCODE = accountingMethodCode ?? award.ACCOUNTINGMETHODCODE;
            award.RETELIGIBILITYDATE = bulkGrantInfoToUpdate.ReEligibilityDate ?? award.RETELIGIBILITYDATE;
            award.CREATEDATE = bulkGrantInfoToUpdate.AccountingCreateDate ?? award.CREATEDATE;
            award.EXPENSINGSTARTDATEFLAG = expenseStartTypeCode ?? award.EXPENSINGSTARTDATEFLAG;
            award.POSTADOPTEXPALLOC = amortizationMethodCode ?? award.POSTADOPTEXPALLOC;
            award.FORFEITUREMETHOD = forfeitureMethod ?? award.FORFEITUREMETHOD;
            award.LASTMODDATETIME = DateTime.Now;
            award.LASTMODUSERID = userId;
        }

        [Trace]
        private static void SetOptionEntities(BulkGrantInfoToUpdate bulkGrantInfoToUpdate, string accountingMethodCode, string expenseStartTypeCode, string amortizationMethodCode, string forfeitureMethod, BS__EMS_OPTION_GRANT option, int userId)
        {
            option.ACCOUNTINGMETHODCODE = accountingMethodCode ?? option.ACCOUNTINGMETHODCODE;
            option.RETELIGIBILITYDATE = bulkGrantInfoToUpdate.ReEligibilityDate ?? option.RETELIGIBILITYDATE;
            option.CREATEDATE = bulkGrantInfoToUpdate.AccountingCreateDate ?? option.CREATEDATE;
            option.EXPENSINGSTARTDATEFLAG = expenseStartTypeCode ?? option.EXPENSINGSTARTDATEFLAG;
            option.POSTADOPTEXPALLOC = amortizationMethodCode ?? option.POSTADOPTEXPALLOC;
            option.FORFEITUREMETHOD = forfeitureMethod ?? option.FORFEITUREMETHOD;
            option.LASTMODDATETIME = DateTime.Now;
            option.LASTMODUSERID = userId;
        }
    }
}
