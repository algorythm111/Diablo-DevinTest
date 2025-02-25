using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Awards;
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
    /// Defining the contract for working with Expense Override Updates DB operations
    /// </summary>
    public class ExpenseOverrideRepository : SessionInfoRepository, IExpenseOverrideRepository
    {
        private readonly IFeatureRepository _featureRepository;

        private const string AWARDTYPE_OPTION = "O";
        private const string AWARDTYPE_RESTRICTION = "R";
        private const string InvalidExpenseOverride = "Invalid expense override data.";

        public ExpenseOverrideRepository(IOracleContext databaseContext, IFeatureRepository featureRepository) : base(databaseContext)
        {
            _featureRepository = featureRepository;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetExpenseOverrides"/>
        [Trace]
        public async Task<IList<BulkExpenseOverride>> GetExpenseOverrides(long companyId, List<long> awardIds, List<long> optionIds)
        {
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled((int)companyId);

            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .Where(x => x.COMPANYID == companyId && optionIds.Contains((int)x.GRANTID))
                .SelectMany(a => a.EMS_OPT_EXP_OVR.DefaultIfEmpty(),
                (opt, o) => new
                {
                    Option = opt,
                    Override = o
                })
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new BulkExpenseOverride
                {
                    ExpenseToDate = x.Override.EXPENSETODATE,
                    AsOfDate = x.Override.ASOFDATE,
                    CommonEquivalentExpenseToDate = x.Override.CEEXPENSETODATE,
                    VestedExpense = x.Override.VESTEDEXPENSE,
                    FirstName = x.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = x.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = x.Option.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = x.Option.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantId = (int)x.Option.GRANTID,
                    GrantType = AWARDTYPE_OPTION,
                    GrantNumber = x.Option.GRANTNUMBER,
                    Currency = multicurrencyEnabled ? x.Option.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null
                })
                .ToListAsync();

            var awardEntities = await context.EMS_RS_AWARDS
                .Where(x => x.COMPANYID == companyId && awardIds.Contains((int)x.RSAWARDID))
                .SelectMany(a => a.EMS_RS_EXP_OVR.DefaultIfEmpty(),
                (opt, o) => new
                {
                    Award = opt,
                    Override = o
                })
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new BulkExpenseOverride
                {
                    ExpenseToDate = x.Override.EXPENSETODATE,
                    AsOfDate = x.Override.ASOFDATE,
                    CommonEquivalentExpenseToDate = x.Override.CEEXPENSETODATE,
                    VestedExpense = x.Override.VESTEDEXPENSE,
                    FirstName = x.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = x.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = x.Award.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = x.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantId = (int)x.Award.RSAWARDID,
                    GrantType = AWARDTYPE_RESTRICTION,
                    GrantNumber = x.Award.AWARDNUMBER,
                    Currency = multicurrencyEnabled ? x.Award.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AsOfDate).ToList();
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.AddExpenseOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> AddExpenseOverridesAsync(IList<BulkExpenseOverride> expenseOverrides, long companyId, int userId)
        {
            if (expenseOverrides is null)
                return ResultErrorFactory.GetErrorResult(InvalidExpenseOverride);

            var grantIds = expenseOverrides.Select(e => e.GrantId).ToList();
            var asOfDates = expenseOverrides.Select(e => e.AsOfDate).ToList();

            var expenseOverridesOptions = await context.EMS_OPT_EXP_OVR
                .Where(o => grantIds.Contains((int)o.GRANTID) && asOfDates.Contains(o.ASOFDATE) && o.BS__EMS_OPTION_GRANT.COMPANYID == companyId)
                .AsExpandable().ToListAsync();

            var expenseOverridesAwards = await context.EMS_RS_EXP_OVR
                .Where(o => grantIds.Contains((int)o.RSAWARDID) && asOfDates.Contains(o.ASOFDATE) && o.EMS_RS_AWARD.COMPANYID == companyId)
                .AsExpandable().ToListAsync();

            var newOptionOverrides = new List<EMS_OPT_EXP_OVR>();
            var newRestrictionOverrides = new List<EMS_RS_EXP_OVR>();

            foreach (var newExpenseOverride in expenseOverrides)
            {
                ProcessExpenseOverride(newExpenseOverride, userId, expenseOverridesOptions, expenseOverridesAwards, newOptionOverrides, newRestrictionOverrides);
            }

            context.EMS_OPT_EXP_OVR.AddRange(newOptionOverrides);
            context.EMS_RS_EXP_OVR.AddRange(newRestrictionOverrides);

            var result = new SaveResult();
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.DeleteExpenseOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteExpenseOverridesAsync(IList<BulkExpenseOverrideDelete> deleteExpenseOverrides, long companyId)
        {
            var rsGrantIds = deleteExpenseOverrides.Where(x => x.GrantType == AWARDTYPE_RESTRICTION).Select(x => x.GrantId);
            var rsAsOfDates = deleteExpenseOverrides.Where(x => x.GrantType == AWARDTYPE_RESTRICTION).Select(x => x.AsOfDate);
            var optGrantIds = deleteExpenseOverrides.Where(x => x.GrantType == AWARDTYPE_OPTION).Select(x => x.GrantId);
            var optAsOfDates = deleteExpenseOverrides.Where(x => x.GrantType == AWARDTYPE_OPTION).Select(x => x.AsOfDate);

            if (rsGrantIds.Any())
            {
                var rsExpenses = context.EMS_RS_EXP_OVR
                    .AsExpandable()
                    .Where(x => rsGrantIds.Contains((long)x.RSAWARDID) && rsAsOfDates.Contains(x.ASOFDATE) && x.EMS_RS_AWARD.COMPANYID == companyId);
                context.EMS_RS_EXP_OVR.RemoveRange(rsExpenses);
            }

            if (optGrantIds.Any())
            {
                var optExpenses = context.EMS_OPT_EXP_OVR
                    .AsExpandable()
                    .Where(x => optGrantIds.Contains((long)x.GRANTID) && optAsOfDates.Contains(x.ASOFDATE) && x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);
                context.EMS_OPT_EXP_OVR.RemoveRange(optExpenses);
            }

            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }


        [Trace]
        private void ProcessExpenseOverride(BulkExpenseOverride newExpenseOverride, int userId,
            List<EMS_OPT_EXP_OVR> expenseOverridesOptions, List<EMS_RS_EXP_OVR> expenseOverridesAwards,
            List<EMS_OPT_EXP_OVR> newOptionOverrides, List<EMS_RS_EXP_OVR> newRestrictionOverrides)
        {
            if (newExpenseOverride.GrantType == AWARDTYPE_OPTION)
            {
                ProcessOptionOverride(newExpenseOverride, userId, expenseOverridesOptions, newOptionOverrides);
            }
            else if (newExpenseOverride.GrantType == AWARDTYPE_RESTRICTION)
            {
                ProcessRestrictionOverride(newExpenseOverride, userId, expenseOverridesAwards, newRestrictionOverrides);
            }
        }

        [Trace]
        private void ProcessOptionOverride(BulkExpenseOverride newExpenseOverride, int userId,
            List<EMS_OPT_EXP_OVR> expenseOverridesOptions, List<EMS_OPT_EXP_OVR> newOptionOverrides)
        {
            var existingOverride = expenseOverridesOptions
                .FirstOrDefault(x => x.GRANTID == newExpenseOverride.GrantId && x.ASOFDATE == newExpenseOverride.AsOfDate);

            if (existingOverride == null)
            {
                newOptionOverrides.Add(CreateNewExpenseOverrideOption(newExpenseOverride, userId));
            }
            else
            {
                UpdateExpenseOverrideOption(newExpenseOverride, userId, existingOverride);
            }
        }

        [Trace]
        private void ProcessRestrictionOverride(BulkExpenseOverride newExpenseOverride, int userId,
            List<EMS_RS_EXP_OVR> expenseOverridesAwards, List<EMS_RS_EXP_OVR> newRestrictionOverrides)
        {
            var existingAwardOverride = expenseOverridesAwards
                .FirstOrDefault(x => x.RSAWARDID == newExpenseOverride.GrantId && x.ASOFDATE == newExpenseOverride.AsOfDate);

            if (existingAwardOverride == null)
            {
                newRestrictionOverrides.Add(CreateNewExpenseOverrideAward(newExpenseOverride, userId));
            }
            else
            {
                UpdateExpenseOverrideAward(newExpenseOverride, userId, existingAwardOverride);
            }
        }


        [Trace]
        private void UpdateExpenseOverrideAward(BulkExpenseOverride newExpenseOverride, int userId, EMS_RS_EXP_OVR existingExpenseOverrideAward)
        {
            existingExpenseOverrideAward.ASOFDATE = (DateTime)newExpenseOverride.AsOfDate;
            existingExpenseOverrideAward.CEEXPENSETODATE = newExpenseOverride.CommonEquivalentExpenseToDate;
            existingExpenseOverrideAward.EXPENSETODATE = newExpenseOverride.ExpenseToDate;
            existingExpenseOverrideAward.LASTMODDATETIME = DateTime.Now;
            existingExpenseOverrideAward.LASTMODUSERID = userId;
            existingExpenseOverrideAward.VESTEDEXPENSE = newExpenseOverride.VestedExpense;
        }

        [Trace]
        private EMS_RS_EXP_OVR CreateNewExpenseOverrideAward(BulkExpenseOverride newExpenseOverride, int userId)
        {
            EMS_RS_EXP_OVR awardOverrideEntity = new EMS_RS_EXP_OVR
            {
                ASOFDATE = (DateTime)newExpenseOverride.AsOfDate,
                CEEXPENSETODATE = newExpenseOverride.CommonEquivalentExpenseToDate,
                EXPENSETODATE = newExpenseOverride.ExpenseToDate,
                RSAWARDID = newExpenseOverride.GrantId,
                VESTEDEXPENSE = newExpenseOverride.VestedExpense,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            };
            return awardOverrideEntity;
        }

        [Trace]
        private void UpdateExpenseOverrideOption(BulkExpenseOverride newExpenseOverride, int userId, EMS_OPT_EXP_OVR existingExpenseOverrideOption)
        {
            existingExpenseOverrideOption.ASOFDATE = (DateTime)newExpenseOverride.AsOfDate;
            existingExpenseOverrideOption.CEEXPENSETODATE = newExpenseOverride.CommonEquivalentExpenseToDate;
            existingExpenseOverrideOption.EXPENSETODATE = newExpenseOverride.ExpenseToDate;
            existingExpenseOverrideOption.LASTMODDATETIME = DateTime.Now;
            existingExpenseOverrideOption.LASTMODUSERID = userId;
            existingExpenseOverrideOption.VESTEDEXPENSE = newExpenseOverride.VestedExpense;
        }

        [Trace]
        private EMS_OPT_EXP_OVR CreateNewExpenseOverrideOption(BulkExpenseOverride newExpenseOverride, int userId)
        {
            EMS_OPT_EXP_OVR optionOverrideEntity = new EMS_OPT_EXP_OVR
            {
                ASOFDATE = (DateTime)newExpenseOverride.AsOfDate,
                CEEXPENSETODATE = newExpenseOverride.CommonEquivalentExpenseToDate,
                EXPENSETODATE = newExpenseOverride.ExpenseToDate,
                GRANTID = newExpenseOverride.GrantId,
                VESTEDEXPENSE = newExpenseOverride.VestedExpense,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            };
            return optionOverrideEntity;
        }
    }
}
