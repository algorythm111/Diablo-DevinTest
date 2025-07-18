using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.Entities.ESPP;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class ESPPPlansRepository : SessionInfoRepository, IESPPPlansRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ESPPPlansRepository>();
        public ESPPPlansRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Trace]
        public List<ESPPPlan> GetEsppPlans(int companyId)
        {
            var predicate = PredicateBuilder.True<ESPP_PLAN>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            return QueryEsppPlans_1(predicate);
        }

        [Trace]
        public List<ESPPPlan> GetEsppPlansbySecurity(int companyId, int securityId)
        {
            var predicate = PredicateBuilder.True<ESPP_PLAN>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (securityId > 0)
            {
                predicate = predicate.And(x => x.SECURITYID == securityId);
            }
            return QueryEsppPlans(predicate);
        }

        [Trace]
        public List<ESPPPlanShallow> GetEsppPlansByEquityHolderCode(int companyId, string equityHolderCode)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (string.IsNullOrWhiteSpace(equityHolderCode))
            {
                throw new ArgumentException("Argument is null or white space.", nameof(equityHolderCode));
            }
            var plansRaw = context.Database.SqlQuery<ESPPPlanRaw>(
                @"begin pkg_espp_plan.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholdercode => :EQUITYHOLDERCODE, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERCODE", equityHolderCode),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var plans = MapRawToBusinessObject(plansRaw);
            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {PlanCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, plans.Count);
            return plans;
        }

        [Trace]
        public List<ESPPPlan> GetEsppPlansByEquityHolderId(int companyId, int equityHolderId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            HashSet<decimal> offeringPeriodIds = new HashSet<decimal>(
                context.ESPP_EMPLOYEE_ENROLLMENTS.Where(x => x.EQUITYHOLDERID == equityHolderId).Select(x => x.OFFERINGPERIODID));
            if (offeringPeriodIds.Count <= 0)
            {
                return new List<ESPPPlan>();
            }
            HashSet<decimal> planIds = new HashSet<decimal>(
                context.ESPP_OFFERING_PERIODS.Where(x => x.ESPPPLANID.HasValue && offeringPeriodIds.Contains(x.OFFERINGPERIODID))
                .Select(x => x.ESPPPLANID.Value));
            if (planIds.Count <= 0)
            {
                return new List<ESPPPlan>();
            }
            var predicate = PredicateBuilder.True<ESPP_PLAN>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            predicate = predicate.And(x => planIds.Contains(x.ESPPPLANID));
            return QueryEsppPlans(predicate);
        }

        [Trace]
        public List<ESPPPlanShallow> GetEsppPlansByEquityHolderIdShallow(int companyId, int equityHolderId)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            var plansRaw = context.Database.SqlQuery<ESPPPlanRaw>(
                @"begin pkg_espp_plan.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var plans = MapRawToBusinessObject(plansRaw);
            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {PlanCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, plans.Count);
            return plans;
        }

        [Trace]
        private List<ESPPPlanShallow> MapRawToBusinessObject(List<ESPPPlanRaw> raw)
        {
            var plans = new List<ESPPPlanShallow>();
            ESPPPlanShallow plan;
            var translator = new ESPPEnumTranslator();
            int midCycleChngAllowedTimes;
            int midCycleDecreaseAllowedTimes;
            int midCycleIncreaseAllowedTimes;
            foreach (var record in raw)
            {
                plan = new ESPPPlanShallow();
                if ("S".Equals(record.ACCOUNTINGCHOICE?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    plan.AccountingChoice = translator.TranslatePlanAccounting(record.STRAIGHTLINEMETHOD);
                }
                else
                {
                    plan.AccountingChoice = translator.TranslatePlanAccounting(record.ACCOUNTINGCHOICE);
                }
                plan.AllowAmountContrib = string.IsNullOrWhiteSpace(record.ALLOW_AMOUNT_CONTRIB) ? (bool?)null : record.ALLOW_AMOUNT_CONTRIB.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.AllowPercentContrib = string.IsNullOrWhiteSpace(record.ALLOW_PERCENT_CONTRIB) ? (bool?)null : record.ALLOW_PERCENT_CONTRIB.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.AllowReset = string.IsNullOrWhiteSpace(record.ALLOWRESET) ? false : record.ALLOWRESET.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.AllowWithdrawals = string.IsNullOrWhiteSpace(record.WITHDRAWALSALLOWED) ? false : record.WITHDRAWALSALLOWED.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.AmountContribMax = record.AMOUNT_CONTRIB_MAX;
                plan.AmountContribMin = record.AMOUNT_CONTRIB_MIN;
                plan.AnnualCashContributionLimit = record.ANNUALCASHCONTRIBUTIONLIMIT;
                plan.AnnualSharesLimit = record.ANNUALSHARESLIMIT?.ToInt();
                plan.ApplyMidcycleChangeTo = translator.TranslateESPPApplyMidCycleChangeTo(record.APPLYMIDCYCLECHANGETO);
                plan.BlackScholesCalcType = translator.TranslatePlanBlackScholesCalType(record.BLACKSCHOLESCALCTYPE ?? string.Empty);
                if (!string.IsNullOrWhiteSpace(record.CALENDARFISCALYEAR))
                {
                    plan.CalendarFiscalYear = translator.TranslateESPPCalendarFiscalYear(record.CALENDARFISCALYEAR);
                }
                plan.ClientPlanID = record.CLIENTESPPPLANID;
                plan.CompanyLimitPerPurchase = record.COMPANYLIMITPERPURCHASE?.ToInt();
                plan.DiscountRate = record.DISCOUNTRATE;
                plan.EffectiveDate = record.EFFECTIVEDATE;
                plan.EnrollmentsRollForward = string.IsNullOrWhiteSpace(record.ROLL_FORWARD_TO_NEW_OFFERING) ? "N" : record.ROLL_FORWARD_TO_NEW_OFFERING;
                plan.ESPPPlanGrantDateDefiniton = translator.TranslatePlanGrantDateDefinition(record.GRANTDATEDEF.HasValue ? record.GRANTDATEDEF.Value.ToString() : string.Empty);
                plan.EsppPurchasePriceBasis = translator.TranslatePlanPurchasePriceBasis(record.PRICEBASISCODE ?? string.Empty);
                plan.ExpirationDate = record.EXPIRATIONDATE;
                plan.FractionRefund = translator.TranslatePlanPostPurchaseResidualHandling(record.FRACTIONREFUND ?? string.Empty);
                plan.HyperbolicForfeitureRate = string.IsNullOrWhiteSpace(record.HYPERBOLICFORFEITURERATE) ? false : record.HYPERBOLICFORFEITURERATE.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.Id = record.ESPPPLANID.ToInt();
                plan.InclSuspendInDecrease = string.IsNullOrWhiteSpace(record.INCL_SUSPEND_IN_DECREASE) ? false : record.INCL_SUSPEND_IN_DECREASE.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.IncludeIntExpense = string.IsNullOrWhiteSpace(record.INCLUDEINTEXPENSE) ? false : record.INCLUDEINTEXPENSE.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.LockoutPeriodAllowWithdraw = string.IsNullOrWhiteSpace(record.LOCKOUTPERIOD_ALLOWWITHDRAW) ? false : record.LOCKOUTPERIOD_ALLOWWITHDRAW.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.LockoutPeriodText = record.LOCKOUT_PERIOD_TEXT;
                plan.LockoutPriortoPP = record.LOCKOUT_PRIOR_TO_PP_DAYS?.ToInt();
                midCycleChngAllowedTimes = record.MID_CYCLE_CHNG_ALLOWED_TIMES.ToInt();
                if (midCycleChngAllowedTimes > 0)
                {
                    plan.MidcycleChngAllowedTimes = midCycleChngAllowedTimes;
                }
                if (record.MID_CYCLE_CHANGES_ALLOWED != null &&
                    (record.MID_CYCLE_CHANGES_ALLOWED.Equals("Y", StringComparison.InvariantCultureIgnoreCase) || record.MID_CYCLE_CHANGES_ALLOWED.Equals("N", StringComparison.InvariantCultureIgnoreCase)))
                {
                    plan.MidcycleChangesAllowed = translator.TranslatePlanMidCycleChange(record.MID_CYCLE_CHANGES_ALLOWED, midCycleChngAllowedTimes);
                }
                midCycleDecreaseAllowedTimes = record.MID_CYCLE_DEC_ALLOWED_TIMES.ToInt();
                if (midCycleDecreaseAllowedTimes > 0)
                {
                    plan.MidcycleDecAlllowedTimes = midCycleDecreaseAllowedTimes;
                }
                if (record.MID_CYCLE_DECREASE_ALLOWED != null &&
                    (record.MID_CYCLE_DECREASE_ALLOWED.Equals("Y", StringComparison.InvariantCultureIgnoreCase) || record.MID_CYCLE_DECREASE_ALLOWED.Equals("N", StringComparison.InvariantCultureIgnoreCase)))
                {
                    plan.MidcycleDecreases = translator.TranslatePlanMidCycleDecrease(record.MID_CYCLE_DECREASE_ALLOWED, midCycleDecreaseAllowedTimes);
                }
                midCycleIncreaseAllowedTimes = record.MID_CYCLE_INC_ALLOWED_TIMES.ToInt();
                if (midCycleIncreaseAllowedTimes > 0)
                {
                    plan.MidcycleIncAllowedTimes = midCycleIncreaseAllowedTimes;
                }
                if (record.MID_CYCLE_INCREASE_ALLOWED != null &&
                    (record.MID_CYCLE_INCREASE_ALLOWED.Equals("Y", StringComparison.InvariantCultureIgnoreCase) || record.MID_CYCLE_INCREASE_ALLOWED.Equals("N", StringComparison.InvariantCultureIgnoreCase)))
                {
                    plan.MidcycleIncreases = translator.TranslatePlanMidCycleIncrease(record.MID_CYCLE_INCREASE_ALLOWED, midCycleIncreaseAllowedTimes);
                }
                plan.OfferingPeriodDurationMonths = record.OFFERINGDURATION?.ToInt();
                plan.OfferingPeriodUnits = translator.TranslateESPPOfferingUnits(record.OFFERINGUNITS);
                plan.OfferingShareLimit = record.OFFERINGSHARELIMIT?.ToInt();
                plan.OverlimitRefund = translator.TranslatePlanPostPurchaseResidualHandling(record.OVERLIMITREFUND ?? string.Empty);
                plan.ParticipantSuspedText = string.Empty;
                plan.ParticipantWdText = string.Empty;
                if (record.CEASE_PARTICIPATE_SEL_GROUP.HasValue)
                {
                    plan.ParticipantWdContribSuspendOption = translator.TranslatePlanParticpantWdSuspendRefund(record.CEASE_PARTICIPATE_SEL_GROUP.Value.ToString());
                    if (plan.ParticipantWdContribSuspendOption == ESPPPlanParticpantWdSuspendRefund.Withdraw)
                    {
                        plan.ParticipantWdText = record.SEL_GROUP1_TEXT;
                    }
                    if (plan.ParticipantWdContribSuspendOption == ESPPPlanParticpantWdSuspendRefund.withdrawsuspend)
                    {
                        plan.ParticipantWdText = record.SEL_GROUP2_TEXT;
                    }
                    if (plan.ParticipantWdContribSuspendOption == ESPPPlanParticpantWdSuspendRefund.Suspend)
                    {
                        plan.ParticipantSuspedText = record.SEL_GROUP3_SUSPEND_TEXT;
                        plan.ParticipantWdText = record.SEL_GROUP3_WITHDRAW_TEXT;
                    }
                    if (plan.ParticipantWdContribSuspendOption == ESPPPlanParticpantWdSuspendRefund.withdrawBeforeXDays)
                    {
                        plan.WithdrawBeforeXDays = record.SEL_GROUP4_WITHDRAW_DAYS.ToInt();
                    }
                }
                plan.PayrollDeductionsText = record.PAYROLL_DEDUCT_ELEC_TEXT;
                plan.PercentContribMax = record.PERCENT_CONTRIB_MAX;
                plan.PercentContribMin = record.PERCENT_CONTRIB_MIN;
                plan.PlanName = record.ESPPPLANNAME;
                plan.PlanNumber = record.ESPPPLANNUM?.ToInt();
                plan.PurchaseDurationMonths = record.PURCHASEDURATION?.ToInt();
                plan.PurchasesShareLimit = record.PURCHASESHARELIMIT?.ToInt();
                plan.Qualified423Plan = string.IsNullOrWhiteSpace(record.QUALIFIED423PLAN) ? false : record.QUALIFIED423PLAN.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.RestrictToSingleOfferingPeriod = string.IsNullOrWhiteSpace(record.RESTRICTTOSINGLEOFFERINGPERIOD) ? false : record.RESTRICTTOSINGLEOFFERINGPERIOD.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plan.RollForwardOn = translator.TranslateESPPRollForwardOn(record.ROLLFORWARDON);
                plan.SecurityId = record.SECURITYID?.ToInt();
                plan.SingleContributionLimit = record.SINGLECONTRIBUTIONLIMIT?.ToInt();
                plan.TerminationContribType = translator.TranslateTerminationContributionTreatment(record.TERM_CONTRIB_TREATMENT ?? string.Empty);
                plan.TotalCashContributionLimit = record.TOTALCASHCONTRIBUTIONLIMIT;
                plan.UseCertentforEligibility = string.IsNullOrWhiteSpace(record.USEEASIFORELIGIBILITY) ? false : record.USEEASIFORELIGIBILITY.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                plans.Add(plan);
            }
            return plans;
        }

        [Trace]
        public ESPPPlan GetEsppPlan(int planId)
        {
            return QueryEsppPlan(planId);
        }

        [Trace]
        public List<ESPPPlanReserve> GetEsppPlanReserves(int planId)
        {
            return QueryPlanReserves(planId);
        }

        [Trace]
        public List<ESPPPlanFMVDefinition> GetEsppPlansFmvDefiniton(int planId)
        {
            return QueryPlanFmvDefinition(planId);
        }

        [Trace]
        private List<ESPPPlan> QueryEsppPlans(Expression<Func<ESPP_PLAN, bool>> predicate)
        {
            var translator = new ESPPEnumTranslator();
            var entities = context.ESPP_PLANS.AsExpandable().Where(predicate).Select(x => new
            {
                ESPPPLANID = x.ESPPPLANID,
                ESPPPLANNAME = x.ESPPPLANNAME,
                ESPPPLANNUM = x.ESPPPLANNUM,
                CLIENTESPPPLANID = x.CLIENTESPPPLANID,
                EFFECTIVEDATE = x.EFFECTIVEDATE,
                EXPIRATIONDATE = x.EXPIRATIONDATE,
                SecurityId = x.SECURITYID,
                SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                Qualified423Plan = x.QUALIFIED423PLAN,
                UseCertentforEligibility = x.USEEASIFORELIGIBILITY == "Y",
                AllowReset = x.ALLOWRESET == "Y",
                OfferingDuration = x.OFFERINGDURATION,
                RollForwardEnrollments = x.ROLL_FORWARD_TO_NEW_OFFERING,
                DiscountRate = x.DISCOUNTRATE,
                PurchaseDuration = x.PURCHASEDURATION,
                PurchasePriceBasis = x.PRICEBASISCODE,
                GrantDateDefinition = x.GRANTDATEDEF,
                FractionalShares = x.FRACTIONREFUND,
                SharesPurchasePrecision = x.ESPP_RNDG_AND_PRCSN.FirstOrDefault().PRECISION,
                OverlimitAmount = x.OVERLIMITREFUND,
                TreatmentofContribTerm = x.TERM_CONTRIB_TREATMENT,
                OfferingShareLimit = x.OFFERINGSHARELIMIT,
                PurchaseShareLimit = x.PURCHASESHARELIMIT,
                TotalCashContribLimit = x.TOTALCASHCONTRIBUTIONLIMIT,
                SingleCashContribLimit = x.SINGLECONTRIBUTIONLIMIT,
                AnnualSharesLimit = x.ANNUALSHARESLIMIT,
                AnnualCashContributionLimit = x.ANNUALCASHCONTRIBUTIONLIMIT,
                CalendarFiscalYear = x.CALENDARFISCALYEAR,
                OfferingAggShareLimit = x.COMPANYLIMITPERPURCHASE,
                BlackScholesCalcType = x.BLACKSCHOLESCALCTYPE,
                AccountingChoice = x.ACCOUNTINGCHOICE,
                HyperbolicForfeitureRate = x.HYPERBOLICFORFEITURERATE == "Y",
                IncludeIntExpense = x.INCLUDEINTEXPENSE == "Y",
                AllowPercentContrib = x.ALLOW_PERCENT_CONTRIB == "Y",
                AllowAmountContrib = x.ALLOW_AMOUNT_CONTRIB == "Y",
                PercentContribMin = x.PERCENT_CONTRIB_MIN,
                PercentContribMax = x.PERCENT_CONTRIB_MAX,
                AmountContribMin = x.AMOUNT_CONTRIB_MIN,
                AmountContribMax = x.AMOUNT_CONTRIB_MAX,
                PayrollElectionText = x.PAYROLL_DEDUCT_ELEC_TEXT,
                LockoutPrior = x.LOCKOUT_PRIOR_TO_PP_DAYS > 0,
                LockoutPriorDays = x.LOCKOUT_PRIOR_TO_PP_DAYS,
                LockoutText = x.LOCKOUT_PERIOD_TEXT,
                MidCycleIncreasesallowed = x.MID_CYCLE_INCREASE_ALLOWED,
                MidCycleDecreasesallowed = x.MID_CYCLE_DECREASE_ALLOWED,
                MidCycleChangesallowed = x.MID_CYCLE_CHANGES_ALLOWED,
                MidCycleInctimes = x.MID_CYCLE_INC_ALLOWED_TIMES,
                MidCycleDecTimes = x.MID_CYCLE_DEC_ALLOWED_TIMES,
                MidCycleChangeTimes = x.MID_CYCLE_CHNG_ALLOWED_TIMES,
                AllowWithdrawals = x.WITHDRAWALSALLOWED == "Y",
                AllowLockoutPeriodWithdrawal = x.LOCKOUTPERIOD_ALLOWWITHDRAW == "Y",
                IncSuspendAsDecrease = x.INCL_SUSPEND_IN_DECREASE == "Y",
                Participantwdcontribsuspendoption = x.CEASE_PARTICIPATE_SEL_GROUP,
                Option1text = x.SEL_GROUP1_TEXT,
                Option2text = x.SEL_GROUP2_TEXT,
                Option3Suspendtext = x.SEL_GROUP3_SUSPEND_TEXT,
                Option3Withdrawtext = x.SEL_GROUP3_WITHDRAW_TEXT,
                OfferingUnits = x.OFFERINGUNITS,
                WithdrawBeforeXDays = x.SEL_GROUP4_WITHDRAW_DAYS,
                RollForwardOn = x.ROLLFORWARDON,
                ApplyMidcycleChangeTo = x.APPLYMIDCYCLECHANGETO,
                RestrictToSingleOfferingPeriod = x.RESTRICTTOSINGLEOFFERINGPERIOD == "Y",    
                StraightLineMethod = x.STRAIGHTLINEMETHOD,
                PlanSecurityCurrency = x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY
            }).ToList();

            var plans = new List<ESPPPlan>();
            foreach (var entity in entities)
            {
                var plan = new ESPPPlan();
                plan.Id = entity.ESPPPLANID.ToInt();
                plan.PlanId = entity.ESPPPLANID.ToInt();
                plan.PlanName = entity.ESPPPLANNAME;
                plan.PlanNumber = entity.ESPPPLANNUM.ToInt();
                plan.ClientPlanID = entity.CLIENTESPPPLANID;
                plan.EffectiveDate = entity.EFFECTIVEDATE;
                plan.ExpirationDate = entity.EXPIRATIONDATE;
                plan.Security = new Security { Id = entity.SecurityId.ToInt(), SecurityName = entity.SecurityName };
                plan.Qualified423Plan = entity.Qualified423Plan[0];
                plan.UseCertentforEligibility = entity.UseCertentforEligibility;
                plan.AllowReset = entity.AllowReset;
                plan.OfferingPeriodDurationMonths = entity.OfferingDuration.ToInt();
                plan.OfferingPeriodUnits = entity.OfferingUnits;
                plan.EnrollmentsRollForward = entity.RollForwardEnrollments;
                plan.RollForwardOn = entity.RollForwardOn;
                plan.DiscountRate = entity.DiscountRate.ToInt();
                plan.PurchaseDurationMonths = entity.PurchaseDuration.ToInt();
                plan.EsppPurchasePriceBasis = translator.TranslatePlanPurchasePriceBasis(entity.PurchasePriceBasis);
                plan.ESPPPlanGrantDateDefiniton = translator.TranslatePlanGrantDateDefinition(entity.GrantDateDefinition.ToString());
                plan.FractionRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.FractionalShares);
                plan.RoundingPrecision = entity.SharesPurchasePrecision.ToInt();
                plan.OverlimitRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.OverlimitAmount);
                plan.TerminationContribType = translator.TranslateTerminationContributionTreatment(entity.TreatmentofContribTerm);
                plan.Security.StockExchangeCurrency = entity.PlanSecurityCurrency;
                if (entity.OfferingShareLimit != null)
                {
                    plan.OfferingShareLimit = entity.OfferingShareLimit.ToInt();
                }
                if (entity.PurchaseShareLimit != null)
                {
                    plan.PurchasesShareLimit = entity.PurchaseShareLimit.ToInt();

                }
                if (entity.TotalCashContribLimit != null)
                {
                    plan.TotalCashContributionLimit = entity.TotalCashContribLimit.ToInt();
                }
                if (entity.SingleCashContribLimit != null)
                {
                    plan.SingleContributionLimit = entity.SingleCashContribLimit.ToInt();
                }
                if (entity.AnnualCashContributionLimit != null)
                {
                    plan.AnnualCashContributionLimit = entity.AnnualCashContributionLimit;
                }
                if (entity.AnnualSharesLimit != null)
                {
                    plan.AnnualSharesLimit = entity.AnnualSharesLimit.ToInt();
                }
                if (entity.OfferingAggShareLimit != null)
                {
                    plan.CompanyLimitPerPurchase = entity.OfferingAggShareLimit.ToInt();
                }
                plan.CalendarFiscalYear = entity.CalendarFiscalYear;
                plan.RollForwardOn = entity.RollForwardOn;
                //Accounting
                plan.BlackScholesCalcType = translator.TranslatePlanBlackScholesCalType(entity.BlackScholesCalcType);

                if (entity.AccountingChoice == "S")
                {
                    plan.AccountingChoice = translator.TranslatePlanAccounting(entity.StraightLineMethod);
                }
                else
                {
                    plan.AccountingChoice = translator.TranslatePlanAccounting(entity.AccountingChoice);
                }
                
                plan.HyperbolicForfeitureRate = entity.HyperbolicForfeitureRate;
                plan.IncludeIntExpense = entity.IncludeIntExpense;
                //Election Settings
                plan.AllowPercentContrib = entity.AllowPercentContrib;
                plan.AllowAmountContrib = entity.AllowAmountContrib;
                if (entity.PercentContribMin != null)
                {
                    plan.PercentContribMin = entity.PercentContribMin.ToInt();
                }
                if (entity.PercentContribMax != null)
                {
                    plan.PercentContribMax = entity.PercentContribMax.ToInt();
                }
                if (entity.AmountContribMin != null)
                {
                    plan.AmountContribMin = entity.AmountContribMin;
                }
                if (entity.AmountContribMax != null)
                {
                    plan.AmountContribMax = entity.AmountContribMax;
                }
                plan.PayrollDeductionsText = entity.PayrollElectionText;
                plan.LockoutPriortoPP = entity.LockoutPriorDays.ToInt();
                plan.LockoutPeriodText = entity.LockoutText;
                if (entity.MidCycleIncreasesallowed == "Y" || entity.MidCycleIncreasesallowed == "N")
                {
                    plan.ShowIncAndDec = "Y";
                    plan.MidcycleIncreases = translator.TranslatePlanMidCycleIncrease(entity.MidCycleIncreasesallowed, entity.MidCycleInctimes.ToInt());
                }
                if (entity.MidCycleDecreasesallowed == "Y" || entity.MidCycleDecreasesallowed == "N")
                {
                    plan.ShowIncAndDec = "Y";
                    plan.MidcycleDecreases = translator.TranslatePlanMidCycleDecrease(entity.MidCycleDecreasesallowed, entity.MidCycleDecTimes.ToInt());
                }
                if (entity.MidCycleChangesallowed == "Y" || entity.MidCycleChangesallowed == "N")
                {
                    plan.ShowIncAndDec = "N";
                    plan.MidcycleChanges = translator.TranslatePlanMidCycleChange(entity.MidCycleChangesallowed, entity.MidCycleChangeTimes.ToInt());
                }
                if (entity.MidCycleDecTimes.ToInt() > 0)
                {
                    plan.MidcycleDecAlllowedTimes = entity.MidCycleDecTimes.ToInt();
                }
                if (entity.MidCycleInctimes.ToInt() > 0)
                {
                    plan.MidcycleIncAllowedTimes = entity.MidCycleInctimes.ToInt();
                }
                if (entity.MidCycleChangeTimes.ToInt() > 0)
                {
                    plan.MidcycleChangeAllowedTimes = entity.MidCycleChangeTimes.ToInt();
                }
                plan.AllowWithdrawals = entity.AllowWithdrawals;
                plan.AllowLockoutWithdrawal = entity.AllowLockoutPeriodWithdrawal;
                plan.IncSuspendAsDecrease = entity.IncSuspendAsDecrease;
                if (entity.Participantwdcontribsuspendoption != null)
                {
                    plan.ParticipantWdContribSuspendOption = translator.TranslatePlanParticpantWdSuspendRefund(entity.Participantwdcontribsuspendoption.ToString());
                }
                plan.ParticipantSuspedText = "";
                plan.ParticipantWdText = "";
                if (entity.Participantwdcontribsuspendoption == 1)
                {
                    plan.ParticipantWdText = entity.Option1text;
                }
                if (entity.Participantwdcontribsuspendoption == 2)
                {
                    plan.ParticipantWdText = entity.Option2text;
                }
                if (entity.Participantwdcontribsuspendoption == 3)
                {
                    plan.ParticipantSuspedText = entity.Option3Suspendtext;
                    plan.ParticipantWdText = entity.Option3Withdrawtext;
                }

                if (entity.Participantwdcontribsuspendoption == 4)
                {
                    plan.WithdrawBeforeXDays = entity.WithdrawBeforeXDays;
                }
                plan.ApplyMidcycleChangeTo = entity.ApplyMidcycleChangeTo;
                plan.RestrictToSingleOfferingPeriod = entity.RestrictToSingleOfferingPeriod;

                plans.Add(plan);
            }
            return plans;
        }

        [Trace]
        private List<ESPPPlan> QueryEsppPlans_1(Expression<Func<ESPP_PLAN, bool>> predicate)
        {
            var entities = context.ESPP_PLANS.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.ESPPPLANID,
                planName = x.ESPPPLANNAME,
                x.ESPPCLIENTPLANNAME,
                planNumber = x.ESPPPLANNUM,
                effectiveDate = x.EFFECTIVEDATE,
                expirationDate = x.EXPIRATIONDATE,
                offeringDuration = x.OFFERINGDURATION,
                offeringUnits = x.OFFERINGUNITS,
                reserveShares = x.ESPP_PLAN_RESERVE_SHARES,
                fractionRefund = x.FRACTIONREFUND,
                overlimitRefund = x.OVERLIMITREFUND
            }).ToList();

            var translator = new ESPPEnumTranslator();
            var plans = new List<ESPPPlan>();
            foreach (var entity in entities)
            {
                var p = new ESPPPlan();
                p.Id = entity.Id.ToInt();
                p.PlanId = entity.Id.ToInt();
                p.PlanNumber = entity.planNumber.ToInt();
                p.PlanName = entity.planName;
                p.ClientPlanName = entity.ESPPCLIENTPLANNAME;
                p.EffectiveDate = entity.effectiveDate?.Date ?? new DateTime();
                p.ExpirationDate = entity.expirationDate?.Date ?? new DateTime();
                p.OfferingPeriodDurationMonths = entity.offeringDuration.ToInt();
                p.OfferingPeriodUnits = entity.offeringUnits;
                p.FractionRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.fractionRefund);
                p.OverlimitRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.overlimitRefund);

                // oracle function call
                var reserveShares =
                    entity.reserveShares.Where(
                            x =>
                                x.RESERVEDATE ==
                                entity.reserveShares.Where(y => y.RESERVEDATE <= DateTime.Now)
                                    .OrderByDescending(y => y.RESERVEDATE).Select(y => y.RESERVEDATE)
                                    .FirstOrDefault())
                        .Select(x => x.RESERVESHARES)
                        .FirstOrDefault();
                p.ReserveShares = reserveShares.ToDecimal();

                plans.Add(p);
            }

            return plans;
        }

        [Trace]
        private ESPPPlan QueryEsppPlan(int planId)
        {
            ESPPPlan plan = new ESPPPlan();
            var translator = new ESPPEnumTranslator();

            var entity = context.ESPP_PLANS.Where(x => x.ESPPPLANID == planId).Select(x => new
            {
                ESPPPLANID = x.ESPPPLANID,
                ESPPPLANNAME = x.ESPPPLANNAME,
                x.ESPPCLIENTPLANNAME,
                ESPPPLANNUM = x.ESPPPLANNUM,
                CLIENTESPPPLANID = x.CLIENTESPPPLANID,
                EFFECTIVEDATE = x.EFFECTIVEDATE,
                EXPIRATIONDATE = x.EXPIRATIONDATE,
                SecurityId = x.SECURITYID,
                SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                Qualified423Plan = x.QUALIFIED423PLAN,
                UseShareWithholding = x.USESHAREWITHHOLDING == "Y",
                Allow25KLimitForNotApprovedPlan = x.ALLOW25KFORNOTAPPROVEDPLAN == "Y",
                ExportOpenEnrollmentElections = x.EXPORTOPENENROLLMENTELECTIONS == "Y",
                UseCertentforEligibility = x.USEEASIFORELIGIBILITY == "Y",
                AllowReset = x.ALLOWRESET == "Y",
                OfferingDuration = x.OFFERINGDURATION,
                RollForwardEnrollments = x.ROLL_FORWARD_TO_NEW_OFFERING,
                DiscountRate = x.DISCOUNTRATE,
                PurchaseDuration = x.PURCHASEDURATION,
                PurchasePriceBasis = x.PRICEBASISCODE,
                GrantDateDefinition = x.GRANTDATEDEF,
                OfferingUnits = x.OFFERINGUNITS,

                FractionalShares = x.FRACTIONREFUND,
                SharesPurchasePrecision = x.ESPP_RNDG_AND_PRCSN.FirstOrDefault().PRECISION,
                OverlimitAmount = x.OVERLIMITREFUND,
                TreatmentofContribTerm = x.TERM_CONTRIB_TREATMENT,

                OfferingShareLimit = x.OFFERINGSHARELIMIT,
                PurchaseShareLimit = x.PURCHASESHARELIMIT,
                TotalCashContribLimit = x.TOTALCASHCONTRIBUTIONLIMIT,
                SingleCashContribLimit = x.SINGLECONTRIBUTIONLIMIT,
                OfferingAggShareLimit = x.COMPANYLIMITPERPURCHASE,
                AnnualSharesLimit = x.ANNUALSHARESLIMIT,
                AnnualCashContributionLimit = x.ANNUALCASHCONTRIBUTIONLIMIT,
                CalendarFiscalYear = x.CALENDARFISCALYEAR,
                RollForwardOn = x.ROLLFORWARDON,
                BlackScholesCalcType = x.BLACKSCHOLESCALCTYPE,
                AccountingChoice = x.ACCOUNTINGCHOICE,
                HyperbolicForfeitureRate = x.HYPERBOLICFORFEITURERATE == "Y",
                IncludeIntExpense = x.INCLUDEINTEXPENSE == "Y",

                AllowPercentContrib = x.ALLOW_PERCENT_CONTRIB == "Y",
                AllowAmountContrib = x.ALLOW_AMOUNT_CONTRIB == "Y",
                PercentContribMin = x.PERCENT_CONTRIB_MIN,
                PercentContribMax = x.PERCENT_CONTRIB_MAX,
                AmountContribMin = x.AMOUNT_CONTRIB_MIN,
                AmountContribMax = x.AMOUNT_CONTRIB_MAX,
                PayrollElectionText = x.PAYROLL_DEDUCT_ELEC_TEXT,

                LockoutPrior = x.LOCKOUT_PRIOR_TO_PP_DAYS > 0,
                LockoutPriorDays = x.LOCKOUT_PRIOR_TO_PP_DAYS,
                LockoutText = x.LOCKOUT_PERIOD_TEXT,
                MidCycleIncreasesallowed = x.MID_CYCLE_INCREASE_ALLOWED,
                MidCycleDecreasesallowed = x.MID_CYCLE_DECREASE_ALLOWED,
                MidCycleInctimes = x.MID_CYCLE_INC_ALLOWED_TIMES,
                MidCycleDecTimes = x.MID_CYCLE_DEC_ALLOWED_TIMES,
                MidCycleChangesallowed = x.MID_CYCLE_CHANGES_ALLOWED,
                MidCycleChangetimes = x.MID_CYCLE_CHNG_ALLOWED_TIMES,
                AllowWithdrawals = x.WITHDRAWALSALLOWED == "Y",
                AllowLockoutPeriodWithdrawal = x.LOCKOUTPERIOD_ALLOWWITHDRAW == "Y",
                IncSuspendAsDecrease = x.INCL_SUSPEND_IN_DECREASE == "Y",
                Participantwdcontribsuspendoption = x.CEASE_PARTICIPATE_SEL_GROUP,
                Option1text = x.SEL_GROUP1_TEXT,
                Option2text = x.SEL_GROUP2_TEXT,
                Option3Suspendtext = x.SEL_GROUP3_SUSPEND_TEXT,
                Option3Withdrawtext = x.SEL_GROUP3_WITHDRAW_TEXT,
                WithdrawBeforeXDays = x.SEL_GROUP4_WITHDRAW_DAYS,
                companyId = x.BS__EMS_SECURITIES.COMPANYID,
                ApplyMidcycleChangeTo = x.APPLYMIDCYCLECHANGETO,
                RestrictToSingleOfferingPeriod = x.RESTRICTTOSINGLEOFFERINGPERIOD == "Y"
                ,allowfractionalPenny = x.ALLOW_FRACTIONAL_PENNY_TRANS == "Y",
                straightLineMethod = x.STRAIGHTLINEMETHOD,
                PlanCurrency = x.PLANCURRENCY,
                StockExchangeCurrency = x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY
            }).FirstOrDefault();
            plan.Id = entity.ESPPPLANID.ToInt();
            plan.PlanId = entity.ESPPPLANID.ToInt();
            plan.PlanName = entity.ESPPPLANNAME;
            plan.ClientPlanName = entity.ESPPCLIENTPLANNAME;
            plan.PlanNumber = entity.ESPPPLANNUM.ToInt();
            plan.ClientPlanID = entity.CLIENTESPPPLANID;
            plan.EffectiveDate = entity.EFFECTIVEDATE;
            plan.ExpirationDate = entity.EXPIRATIONDATE;
            plan.Security = new Security { Id = entity.SecurityId.ToInt(), SecurityName = entity.SecurityName };
            plan.Qualified423Plan = entity.Qualified423Plan[0];
            plan.UseShareWithholding = entity.UseShareWithholding;
            plan.Allow25KforNotApprovedPlan = entity.Allow25KLimitForNotApprovedPlan;
            plan.ExportOpenEnrollmentElections = entity.ExportOpenEnrollmentElections;
            plan.UseCertentforEligibility = entity.UseCertentforEligibility;
            plan.AllowFractionalPenny = entity.allowfractionalPenny;
            plan.AllowReset = entity.AllowReset;
            plan.OfferingPeriodDurationMonths = entity.OfferingDuration.ToInt();
            plan.OfferingPeriodUnits = entity.OfferingUnits;
            plan.EnrollmentsRollForward = entity.RollForwardEnrollments;

            plan.DiscountRate = entity.DiscountRate.ToInt();
            plan.PurchaseDurationMonths = entity.PurchaseDuration.ToInt();
            plan.EsppPurchasePriceBasis = translator.TranslatePlanPurchasePriceBasis(entity.PurchasePriceBasis);
            plan.ESPPPlanGrantDateDefiniton =
                translator.TranslatePlanGrantDateDefinition(entity.GrantDateDefinition.ToString());

            plan.FractionRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.FractionalShares);
            plan.RoundingPrecision = entity.SharesPurchasePrecision.ToInt();
            plan.OverlimitRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.OverlimitAmount);
            plan.TerminationContribType =
                translator.TranslateTerminationContributionTreatment(entity.TreatmentofContribTerm);
            plan.PlanCurrency = entity.PlanCurrency;
            plan.Security.StockExchangeCurrency = entity.StockExchangeCurrency;

            if (entity.OfferingShareLimit != null)
            {
                plan.OfferingShareLimit = entity.OfferingShareLimit.ToInt();
            }
            if (entity.PurchaseShareLimit != null)
            {
                plan.PurchasesShareLimit = entity.PurchaseShareLimit.ToInt();

            }
            if (entity.TotalCashContribLimit != null)
            {
                plan.TotalCashContributionLimit = entity.TotalCashContribLimit.ToInt();
            }
            if (entity.SingleCashContribLimit != null)
            {
                plan.SingleContributionLimit = entity.SingleCashContribLimit.ToInt();
            }
            if (entity.OfferingAggShareLimit != null)
            {
                plan.CompanyLimitPerPurchase = entity.OfferingAggShareLimit.ToInt();
            }
            if (entity.AnnualCashContributionLimit != null)
            {
                plan.AnnualCashContributionLimit = entity.AnnualCashContributionLimit;
            }

            plan.CalendarFiscalYear = entity.CalendarFiscalYear;
            plan.RollForwardOn = entity.RollForwardOn;


            if (entity.AnnualSharesLimit != null)
            {
                plan.AnnualSharesLimit = entity.AnnualSharesLimit.ToInt();
            }

            //Accounting
            plan.BlackScholesCalcType = translator.TranslatePlanBlackScholesCalType(entity.BlackScholesCalcType);
            if (entity.AccountingChoice == "S")
            {
                plan.AccountingChoice = translator.TranslatePlanAccounting(entity.straightLineMethod);
            }
            else
            {
                plan.AccountingChoice = translator.TranslatePlanAccounting(entity.AccountingChoice);
            }
            plan.HyperbolicForfeitureRate = entity.HyperbolicForfeitureRate;
            plan.IncludeIntExpense = entity.IncludeIntExpense;

            //Election Settings
            plan.AllowPercentContrib = entity.AllowPercentContrib;
            plan.AllowAmountContrib = entity.AllowAmountContrib;
            if (entity.PercentContribMin != null)
            {
                plan.PercentContribMin = entity.PercentContribMin.ToInt();
            }
            if (entity.PercentContribMax != null)
            {
                plan.PercentContribMax = entity.PercentContribMax.ToInt();
            }
            if (entity.AmountContribMin != null)
            {
                plan.AmountContribMin = entity.AmountContribMin;
            }
            if (entity.AmountContribMax != null)
            {
                plan.AmountContribMax = entity.AmountContribMax;
            }

            plan.PayrollDeductionsText = entity.PayrollElectionText;

            plan.LockoutPriortoPP = entity.LockoutPriorDays.ToInt();
            plan.LockoutPeriodText = entity.LockoutText;

            if (entity.MidCycleIncreasesallowed == "Y" || entity.MidCycleIncreasesallowed == "N")
            {
                plan.MidcycleIncreases = translator.TranslatePlanMidCycleIncrease(entity.MidCycleIncreasesallowed, entity.MidCycleInctimes.ToInt());
                plan.ShowIncAndDec = "Y";
            }
            if (entity.MidCycleDecreasesallowed == "Y" || entity.MidCycleDecreasesallowed == "N")
            {
                plan.MidcycleDecreases = translator.TranslatePlanMidCycleDecrease(entity.MidCycleDecreasesallowed, entity.MidCycleDecTimes.ToInt());
            }
            if (entity.MidCycleChangesallowed == "Y" || entity.MidCycleChangesallowed == "N")
            {
                plan.ShowIncAndDec = "N";
                plan.MidcycleChanges = translator.TranslatePlanMidCycleChange(entity.MidCycleChangesallowed, entity.MidCycleChangetimes.ToInt());
            }
            if (entity.MidCycleChangetimes.ToInt() > 0)
            {
                plan.MidcycleChangeAllowedTimes = entity.MidCycleChangetimes.ToInt();
            }
            if (entity.MidCycleDecTimes.ToInt() > 0)
            {
                plan.MidcycleDecAlllowedTimes = entity.MidCycleDecTimes.ToInt();
            }
            if (entity.MidCycleInctimes.ToInt() > 0)
            {
                plan.MidcycleIncAllowedTimes = entity.MidCycleInctimes.ToInt();
            }
            plan.AllowWithdrawals = entity.AllowWithdrawals;
            plan.AllowLockoutWithdrawal = entity.AllowLockoutPeriodWithdrawal;
            plan.IncSuspendAsDecrease = entity.IncSuspendAsDecrease;
            plan.ApplyMidcycleChangeTo = entity.ApplyMidcycleChangeTo;
            plan.RestrictToSingleOfferingPeriod = entity.RestrictToSingleOfferingPeriod;

            if (entity.Participantwdcontribsuspendoption != null)
            {
                plan.ParticipantWdContribSuspendOption = translator.TranslatePlanParticpantWdSuspendRefund(entity.Participantwdcontribsuspendoption.ToString());
                plan.ParticipantSuspedText = "";
                plan.ParticipantWdText = "";
                if (entity.Participantwdcontribsuspendoption == 1)
                {
                    plan.ParticipantWdText = entity.Option1text;
                }
                if (entity.Participantwdcontribsuspendoption == 2)
                {
                    plan.ParticipantWdText = entity.Option2text;
                }
                if (entity.Participantwdcontribsuspendoption == 3)
                {
                    plan.ParticipantSuspedText = entity.Option3Suspendtext;
                    plan.ParticipantWdText = entity.Option3Withdrawtext;
                }

                if (entity.Participantwdcontribsuspendoption == 4)
                {
                    plan.WithdrawBeforeXDays = entity.WithdrawBeforeXDays;
                }
            }

            plan.PlanFMVDefinitions = QueryPlanFmvDefinition(planId);
            plan.PlanReserves = QueryPlanReserves(planId);
            return plan;
        }

        [Trace]
        private List<ESPPPlanFMVDefinition> QueryPlanFmvDefinition(int planId)
        {
            var planFmvDefinitions = new List<ESPPPlanFMVDefinition>();
            var entities = context.ESPP_PLAN_FMV_DEFINITIONS.Where(x => x.ESPPPLANID == planId).Select(x => new
            {
                PlanId = x.ESPPPLANID,
                FMVType = x.FMVTYPE,
                FMVBasis = x.FMVBASIS,
                FMVDayRule = x.FMVDAYRULE,
                FMVClosedMarketRule = x.FMVCLOSEDMARKETRULE
            });
            var translator = new ESPPEnumTranslator();
            foreach (var fmvDef in entities)
            {
                var planFmvDef = new ESPPPlanFMVDefinition();
                planFmvDef.PlanId = fmvDef.PlanId.ToInt();
                planFmvDef.FMVType = translator.TranslatePlanFMVDefinition(fmvDef.FMVType);
                planFmvDef.FMVBasis = translator.TranslatePlanFMVBasis(fmvDef.FMVBasis);
                planFmvDef.FMVDayRule = translator.TranslatePlanFMVDayRule(fmvDef.FMVDayRule);
                planFmvDef.FMVClosedMarketRule = translator.TranslatePlanFMVClosedMarketRule(fmvDef.FMVClosedMarketRule);
                planFmvDefinitions.Add(planFmvDef);
            }
            return planFmvDefinitions;
        }

        [Trace]
        private List<ESPPPlanReserve> QueryPlanReserves(int planId)
        {
            var planReserves = new List<ESPPPlanReserve>();
            var entities = context.ESPP_PLAN_RESERVE_SHARES.Where(x => x.ESPPPLANID == planId).Select(x => new
            {
                PlanId = x.ESPPPLANID,
                ReserveDate = x.RESERVEDATE,
                ReserveShares = x.RESERVESHARES ?? 0
            });
            foreach (var i in entities)
            {
                var planReserve = new ESPPPlanReserve();
                planReserve.PlanId = i.PlanId.ToInt();
                planReserve.ReserveDate = i.ReserveDate;
                planReserve.ReserveShares = i.ReserveShares.ToInt();
                planReserves.Add(planReserve);
            }
            return planReserves;
        }

        [Trace]
        public ISaveResult SaveEsppPlan(int userId, ESPPPlan plan)
        {
            return PersistEsppPlan(userId, plan, plan.Id == 0);
        }

        [Trace]
        public ISaveResult DeleteEsppPlan(int esppPlanId)
        {
            var result = new SaveResult();
            var plan =
                context.ESPP_PLANS.FirstOrDefault(x => x.ESPPPLANID == esppPlanId);
            if (plan == null)
            {
                result.Errors.Add("Could not find the Plan to delete.");
                return result;
            }
            try
            {
                context.ESPP_PLANS.Remove(plan);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting ESPP Plan with id {EsppPlanId}", esppPlanId);
                result.Errors.Add("There was an error deleting ESPP Plan.");
                return result;
            }
            return result;
        }

        [Trace]
        public ISaveResult PersistEsppPlan(int userId, ESPPPlan plan, bool createNew)
        {
            var result = new SavePlanResult();
            using (var trans = context.Database.BeginTransaction())
            {
                Entities.ESPP.ESPP_PLAN entity;
                var translator = new ESPPEnumTranslator();
                if (createNew)
                {
                    entity = new Entities.ESPP.ESPP_PLAN();
                    context.ESPP_PLANS.Add(entity);
                    var key = context.Database.SqlQuery<int>("SELECT SEQ_ESPP_PLAN.nextval FROM DUAL").FirstOrDefault();
                    entity.ESPPPLANID = key;
                    plan.Id = key;
                    result.CreatedIds.Add(key);
                }
                else
                {
                    entity =
                        context.ESPP_PLANS.FirstOrDefault(x => x.ESPPPLANID == plan.Id);
                }

                if (entity == null)
                {
                    result.Errors.Add("Unable to find the ESPP Plan to update");
                    return result;
                }
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

                entity.ESPPPLANNAME = plan.PlanName;
                entity.ESPPCLIENTPLANNAME = plan.ClientPlanName;
                entity.ESPPPLANNUM = plan.PlanNumber;
                entity.CLIENTESPPPLANID = plan.ClientPlanID;
                entity.EFFECTIVEDATE = plan.EffectiveDate;
                entity.EXPIRATIONDATE = plan.ExpirationDate;
                entity.SECURITYID = plan.Security.Id;

                //entity.QUALIFIED423PLAN = plan.Qualified423Plan.ToBool() ? "Y" : "N";
                entity.QUALIFIED423PLAN = plan.Qualified423Plan.ToString();
                if (plan.Qualified423Plan != 'N')
                {
                    entity.USESHAREWITHHOLDING = "N";
                }
                else
                {
                    entity.USESHAREWITHHOLDING = plan.UseShareWithholding ? "Y" : "N";
                }
                entity.ALLOW25KFORNOTAPPROVEDPLAN = plan.Allow25KforNotApprovedPlan.ToBool() ? "Y" : "N";
                entity.EXPORTOPENENROLLMENTELECTIONS = plan.ExportOpenEnrollmentElections.ToBool() ? "Y" : "N";
                entity.USEEASIFORELIGIBILITY = plan.UseCertentforEligibility.ToBool() ? "Y" : "N";

                entity.ALLOW_FRACTIONAL_PENNY_TRANS = plan.AllowFractionalPenny.ToBool() ? "Y" : "N";
                entity.ALLOWRESET = plan.AllowReset.ToBool() ? "Y" : "N";
                entity.OFFERINGDURATION = plan.OfferingPeriodDurationMonths;
                entity.OFFERINGUNITS = plan.OfferingPeriodUnits;
                entity.ROLL_FORWARD_TO_NEW_OFFERING = plan.EnrollmentsRollForward;

                entity.DISCOUNTRATE = plan.DiscountRate;
                entity.PURCHASEDURATION = plan.PurchaseDurationMonths;
                entity.PRICEBASISCODE = translator.TranslatePlanPurchasePriceBasis(plan.EsppPurchasePriceBasis);
                entity.GRANTDATEDEF =
                    translator.TranslatePlanGrantDateDefinition(plan.ESPPPlanGrantDateDefiniton).ToInt();

                entity.FRACTIONREFUND = translator.TranslatePlanPostPurchaseResidualHandling(plan.FractionRefund);
                //rounding precision
                //entity. = 0;
                entity.OVERLIMITREFUND = translator.TranslatePlanPostPurchaseResidualHandling(plan.OverlimitRefund);
                entity.TERM_CONTRIB_TREATMENT =
                    translator.TranslateTerminationContributionTreatment(plan.TerminationContribType);

                entity.OFFERINGSHARELIMIT = plan.OfferingShareLimit == 0 ? null : plan.OfferingShareLimit;
                entity.PURCHASESHARELIMIT = plan.PurchasesShareLimit == 0 ? null : plan.PurchasesShareLimit;
                entity.TOTALCASHCONTRIBUTIONLIMIT = plan.TotalCashContributionLimit == 0 ? null : plan.TotalCashContributionLimit;
                entity.SINGLECONTRIBUTIONLIMIT = plan.SingleContributionLimit == 0 ? null : plan.SingleContributionLimit;
                entity.COMPANYLIMITPERPURCHASE = plan.CompanyLimitPerPurchase == 0 ? null : plan.CompanyLimitPerPurchase;
                entity.ANNUALCASHCONTRIBUTIONLIMIT = plan.AnnualCashContributionLimit == 0 ? null : plan.AnnualCashContributionLimit;
                entity.ANNUALSHARESLIMIT = plan.AnnualSharesLimit == 0 ? null : plan.AnnualSharesLimit;
                entity.CALENDARFISCALYEAR = plan.CalendarFiscalYear == null ? null : plan.CalendarFiscalYear;
                entity.ROLLFORWARDON = plan.RollForwardOn;
                entity.BLACKSCHOLESCALCTYPE = translator.TranslatePlanBlackScholesCalType(plan.BlackScholesCalcType);
                entity.PLANCURRENCY = plan.PlanCurrency;
                if (translator.TranslatePlanAccounting(plan.AccountingChoice) == "G")
                {
                    entity.ACCOUNTINGCHOICE = translator.TranslatePlanAccounting(plan.AccountingChoice);
                    entity.STRAIGHTLINEMETHOD = "MSL";
                }
                else if (translator.TranslatePlanAccounting(plan.AccountingChoice) == "PSL")
                {
                    entity.ACCOUNTINGCHOICE = "S";
                    entity.STRAIGHTLINEMETHOD = "PSL";
                }
                else
                {
                    entity.ACCOUNTINGCHOICE = "S";
                    entity.STRAIGHTLINEMETHOD = "MSL";
                }
                //entity.ACCOUNTINGCHOICE = translator.TranslatePlanAccounting(plan.AccountingChoice);
                entity.HYPERBOLICFORFEITURERATE = plan.HyperbolicForfeitureRate.ToBool() ? "Y" : "N";
                entity.INCLUDEINTEXPENSE = plan.IncludeIntExpense.ToBool() ? "Y" : "N";

                entity.ALLOW_AMOUNT_CONTRIB = plan.AllowAmountContrib.ToBool() ? "Y" : "N";
                entity.ALLOW_PERCENT_CONTRIB = plan.AllowPercentContrib.ToBool() ? "Y" : "N";
                entity.PERCENT_CONTRIB_MIN = plan.PercentContribMin;
                entity.PERCENT_CONTRIB_MAX = plan.PercentContribMax;
                entity.AMOUNT_CONTRIB_MAX = plan.AmountContribMax;
                entity.AMOUNT_CONTRIB_MIN = plan.AmountContribMin;
                entity.PAYROLL_DEDUCT_ELEC_TEXT = plan.PayrollDeductionsText;

                entity.LOCKOUT_PRIOR_TO_PP_DAYS = plan.LockoutPriortoPP;
                entity.LOCKOUT_PERIOD_TEXT = plan.LockoutPeriodText;
                entity.APPLYMIDCYCLECHANGETO = plan.ApplyMidcycleChangeTo;
                entity.RESTRICTTOSINGLEOFFERINGPERIOD = plan.RestrictToSingleOfferingPeriod.ToBool() ? "Y" : "N";
                if (plan.ShowIncAndDec == "Y")
                {
                    entity.MID_CYCLE_CHANGES_ALLOWED = null;
                    entity.MID_CYCLE_CHNG_ALLOWED_TIMES = null;
                    entity.MID_CYCLE_DECREASE_ALLOWED = translator.TranslatePlanMidCycleDecrease(plan.MidcycleDecreases);
                    entity.MID_CYCLE_INCREASE_ALLOWED = translator.TranslatePlanMidCycleIncrease(plan.MidcycleIncreases);

                    if (plan.MidcycleDecAlllowedTimes > 0)
                    {
                        entity.MID_CYCLE_DEC_ALLOWED_TIMES = plan.MidcycleDecAlllowedTimes;
                    }
                    else
                    {
                        entity.MID_CYCLE_DEC_ALLOWED_TIMES = null;
                    }

                    if (plan.MidcycleIncAllowedTimes > 0)
                    {
                        entity.MID_CYCLE_INC_ALLOWED_TIMES = plan.MidcycleIncAllowedTimes;
                    }
                    else
                    {
                        entity.MID_CYCLE_INC_ALLOWED_TIMES = null;
                    }
                }
                else
                {
                    entity.MID_CYCLE_DECREASE_ALLOWED = null;
                    entity.MID_CYCLE_INCREASE_ALLOWED = null;
                    entity.MID_CYCLE_DEC_ALLOWED_TIMES = null;
                    entity.MID_CYCLE_INC_ALLOWED_TIMES = null;

                    entity.MID_CYCLE_CHANGES_ALLOWED = translator.TranslatePlanMidCycleChange(plan.MidcycleChanges);
                    if (plan.MidcycleChangeAllowedTimes > 0)
                    {
                        entity.MID_CYCLE_CHNG_ALLOWED_TIMES = plan.MidcycleChangeAllowedTimes;
                    }
                    else
                    {
                        entity.MID_CYCLE_CHNG_ALLOWED_TIMES = null;
                    }
                }


                entity.WITHDRAWALSALLOWED = plan.AllowWithdrawals.ToBool() ? "Y" : "N";
                entity.LOCKOUTPERIOD_ALLOWWITHDRAW = plan.AllowLockoutWithdrawal.ToBool() ? "Y" : "N";
                entity.INCL_SUSPEND_IN_DECREASE = plan.IncSuspendAsDecrease.ToBool() ? "Y" : "N";
                entity.CEASE_PARTICIPATE_SEL_GROUP = translator.TranslatePlanParticpantWdSuspendRefund(plan.ParticipantWdContribSuspendOption).ToInt();
                if (entity.CEASE_PARTICIPATE_SEL_GROUP == 1)
                {
                    entity.SEL_GROUP1_TEXT = plan.ParticipantWdText;
                    entity.SEL_GROUP2_TEXT = null;
                    entity.SEL_GROUP3_SUSPEND_TEXT = null;
                    entity.SEL_GROUP3_WITHDRAW_TEXT = null;
                    entity.SEL_GROUP4_WITHDRAW_DAYS = null;
                }
                else if (entity.CEASE_PARTICIPATE_SEL_GROUP == 2)
                {
                    entity.SEL_GROUP1_TEXT = null;
                    entity.SEL_GROUP2_TEXT = plan.ParticipantWdText;
                    entity.SEL_GROUP3_SUSPEND_TEXT = null;
                    entity.SEL_GROUP3_WITHDRAW_TEXT = null;
                    entity.SEL_GROUP4_WITHDRAW_DAYS = null;
                }
                else if (entity.CEASE_PARTICIPATE_SEL_GROUP == 3)
                {
                    entity.SEL_GROUP1_TEXT = null;
                    entity.SEL_GROUP2_TEXT = null;
                    entity.SEL_GROUP3_WITHDRAW_TEXT = plan.ParticipantWdText;
                    entity.SEL_GROUP3_SUSPEND_TEXT = plan.ParticipantSuspedText;
                    entity.SEL_GROUP4_WITHDRAW_DAYS = null;
                }
                else if (entity.CEASE_PARTICIPATE_SEL_GROUP == 4)
                {
                    entity.SEL_GROUP1_TEXT = null;
                    entity.SEL_GROUP2_TEXT = null;
                    entity.SEL_GROUP3_WITHDRAW_TEXT = null;
                    entity.SEL_GROUP3_SUSPEND_TEXT = null;
                    entity.SEL_GROUP4_WITHDRAW_DAYS = plan.WithdrawBeforeXDays;
                }
                else if (entity.CEASE_PARTICIPATE_SEL_GROUP == 5)
                {
                    entity.SEL_GROUP1_TEXT = null;
                    entity.SEL_GROUP2_TEXT = null;
                    entity.SEL_GROUP3_WITHDRAW_TEXT = null;
                    entity.SEL_GROUP3_SUSPEND_TEXT = null;
                    entity.SEL_GROUP4_WITHDRAW_DAYS = null;
                }

                if (createNew)
                {
                    try
                    {
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        result.Errors.Add("There was an issue saving the ESPP Plan.");
                        Log.Error(ex, "There was an error saving the ESPP Plan");
                        return result;
                    }
                }


                try
                {
                    UpdateSharePrecision(plan.Id, plan.RoundingPrecision.ToInt());
                    UpdateReserveShares(plan.PlanReserves, plan.Id, userId);
                    UpdatePlanFmvDefinitions(plan.PlanFMVDefinitions, plan.Id, userId);
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedPlanId = entity.ESPPPLANID.ToInt();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("Database error while saving Plan related records.");
                    Log.Error(ex, "There was an error saving the ESPP Plan related records");
                    return result;
                }
                return result;
            }
        }

        [Trace]
        private void UpdateSharePrecision(int planId, int precision)
        {
            var entity = context.ESPP_RNDG_AND_PRCSN.FirstOrDefault(x => x.PURPOSEID == 1 && x.ESPPPLANID == planId);
            if (entity == null)
            {
                entity = new ESPP_RNDG_AND_PRCSN();
                entity.ESPPPLANID = planId;
                entity.PURPOSEID = 1;
                context.ESPP_RNDG_AND_PRCSN.Add(entity);
            }
            entity.PRECISION = precision;
        }

        [Trace]
        private void UpdateReserveShares(List<ESPPPlanReserve> planReserves, int planId, int userId)
        {
            var reserveDates = new List<DateTime>();
            foreach (var reserve in planReserves)
            {
                var entity = context.ESPP_PLAN_RESERVE_SHARES.FirstOrDefault(x => x.RESERVEDATE == reserve.ReserveDate && x.ESPPPLANID == planId);
                if (entity == null)
                {
                    entity = new ESPP_PLAN_RESERVE_SHARES();
                    entity.ESPPPLANID = planId;
                    entity.RESERVEDATE = reserve.ReserveDate.ToDateTime();
                    context.ESPP_PLAN_RESERVE_SHARES.Add(entity);
                }
                entity.RESERVESHARES = reserve.ReserveShares;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                reserveDates.Add(entity.RESERVEDATE);
            }
            context.ESPP_PLAN_RESERVE_SHARES.RemoveRange(
                context.ESPP_PLAN_RESERVE_SHARES.Where(
                    x => x.ESPPPLANID == planId && !reserveDates.Contains(x.RESERVEDATE)));
        }

        [Trace]
        private void UpdatePlanFmvDefinitions(List<ESPPPlanFMVDefinition> fmvDefinitions, int planId, int userId)
        {
            var fmvTypes = new List<string>();
            var translator = new ESPPEnumTranslator();
            foreach (var fmvDef in fmvDefinitions)
            {
                fmvTypes.Add(fmvDef.FMVType.ToString());

                var entity = context.ESPP_PLAN_FMV_DEFINITIONS.FirstOrDefault(x => x.ESPPPLANID == planId && x.FMVTYPE == fmvDef.FMVType.ToString());
                if (entity == null)
                {
                    entity = new ESPP_PLAN_FMV_DEFINITION();
                    entity.ESPPPLANID = planId;
                    entity.FMVTYPE = fmvDef.FMVType.ToString();
                    context.ESPP_PLAN_FMV_DEFINITIONS.Add(entity);
                }
                entity.FMVTYPE = translator.TranslatePlanFMVDefinition(fmvDef.FMVType);
                entity.FMVBASIS = translator.TranslatePlanFMVBasis(fmvDef.FMVBasis);
                entity.FMVCLOSEDMARKETRULE = translator.TranslatePlanFMVClosedMarketRule(fmvDef.FMVClosedMarketRule);
                entity.FMVDAYRULE = translator.TranslatePlanFMVDayRule(fmvDef.FMVDayRule);

            }
            context.ESPP_PLAN_FMV_DEFINITIONS.RemoveRange(
                context.ESPP_PLAN_FMV_DEFINITIONS.Where(x => x.ESPPPLANID == planId && !fmvTypes.Contains(x.FMVTYPE))
            );
        }
    }
}
