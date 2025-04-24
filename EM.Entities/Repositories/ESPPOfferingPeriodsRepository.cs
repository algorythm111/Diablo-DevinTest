using Certent.EM.Logging;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Users;
using EM.Entities.ESPP;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.XmlEntities;
using EM.Utilities.Extensions;
using LinqKit;
using Datadog.Trace.Annotations;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using EM.Entities.Equityholders;
using System.Data.Entity;
using EM.BusinessLogic.Enums;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class ESPPOfferingPeriodsRepository : SessionInfoRepository, IESPPOfferingPeriodsRepository, IFieldLevelRestrictionFilter
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ESPPOfferingPeriodsRepository>();
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly IAwardRepository _awardRepository;
        private readonly IESPPPlansRepository _esppPlanRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IFeatureRepository _featureRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        public ESPPOfferingPeriodsRepository(IOracleContext dbContext, IEquityHolderRepository equityHolderRepository, IAwardRepository awardRepository, IESPPPlansRepository esppPlansRepository,
            ICompanyRepository companyRepository, IFeatureRepository featureRepository, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository) : base(dbContext)
        {
            _equityHolderRepository = equityHolderRepository ?? throw new ArgumentNullException(nameof(equityHolderRepository));
            _awardRepository = awardRepository ?? throw new ArgumentNullException(nameof(awardRepository));
            _esppPlanRepository = esppPlansRepository ?? throw new ArgumentNullException(nameof(esppPlansRepository));
            _companyRepository = companyRepository ?? throw new ArgumentNullException(nameof(companyRepository));
            _featureRepository = featureRepository ?? throw new ArgumentNullException(nameof(featureRepository));
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }

        [Trace]
        public List<ESPPOfferingPeriod> GetEsppOfferingPeriodsList(int companyId)
        {
            var predicate = PredicateBuilder.True<ESPP_OFFERING_PERIOD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            return QueryEsppOfferingPeriods(predicate);
        }

        [Trace]
        public string GetCompensationCountryCurrency(int equityHolderId, int companyId)
        {
            var compensationCurrencyCode = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId).OrderByDescending(x => x.ASOFDATE).Select(x => x.COMPENSATIONSOURCECOUNTRYCODE).FirstOrDefault();
            var isoCurrencyCode = context.BS__LOOKUP_VALUES
            .Where(co => co.COMPANYID == companyId && co.LOOKUPCATEGORYID == 6 && co.LOOKUPID == compensationCurrencyCode)
            .Join(
             context.BS__LOOKUP_VALUES
              .Where(curr => curr.COMPANYID == companyId && curr.LOOKUPCATEGORYID == 21),
            co => new { co.COMPANYID, Value = co.VALUE },
            curr => new { curr.COMPANYID, Value = curr.VALUE },
            (co, curr) => curr.DESCRIPTION
            )
           .FirstOrDefault();
            isoCurrencyCode = !string.IsNullOrEmpty(isoCurrencyCode) ? isoCurrencyCode.Split('|')[1] : "";
            return isoCurrencyCode;
        }
        [Trace]
        public ESPPOfferingPeriod GetEsppOfferingPeriod(int companyId, int offeringPeriodId)
        {
            var predicate = PredicateBuilder.True<ESPP_OFFERING_PERIOD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId);
            return QueryEsppOfferingPeriods_1(predicate, companyId).FirstOrDefault();
        }

        [Trace]
        public ESPPOfferingPeriod GetEsppOfferingPeriod(int companyId, string offeringPeriodNumber)
        {
            var predicate = PredicateBuilder.True<ESPP_OFFERING_PERIOD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.OFFERINGPERIODNUM == offeringPeriodNumber);
            return QueryEsppOfferingPeriods_1(predicate, companyId).FirstOrDefault();
        }

        [Trace]
        public List<ESPPOfferingPeriod> GetEsppOfferingPeriodsListbyPlanId(int companyId, int planId)
        {
            var predicate = PredicateBuilder.True<ESPP_OFFERING_PERIOD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.ESPPPLANID == planId);
            return QueryEsppOfferingPeriods_1(predicate, companyId);
        }

        [Trace]
        public List<ESPPOfferingPeriod> GetEsppOfferingPeriodsListByEquityHolderId(int companyId, int equityHolderId)
        {
            HashSet<decimal> offeringPeriodIds = new HashSet<decimal>(
                context.ESPP_EMPLOYEE_ENROLLMENTS.Where(x => x.EQUITYHOLDERID == equityHolderId).Select(x => x.OFFERINGPERIODID));
            var predicate = PredicateBuilder.True<ESPP_OFFERING_PERIOD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => offeringPeriodIds.Contains(x.OFFERINGPERIODID));
            return QueryEsppOfferingPeriods_1(predicate, companyId);
        }

        [Trace]
        public List<ESPPOfferingPeriodShallow> GetEsppOfferingPeriodsListByEquityHolderIdShallow(int companyId, int equityHolderId, bool includeResetOfferingPeriods)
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
            var offeringPeriodsRaw = context.Database.SqlQuery<ESPPOfferingPeriodRaw>(
                @"begin pkg_espp_offeringperiods.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, in_includeResetOfferingPeriods => :INCLUDERESETOFFERINGPERIODS, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("INCLUDERESETOFFERINGPERIODS", OracleDbType.Char).Value = includeResetOfferingPeriods ? "Y" : "N",
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var offeringPeriods = MapRawToBusinessObject(offeringPeriodsRaw);
            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {OfferingPeriodCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, offeringPeriods.Count);
            return offeringPeriods;
        }

        [Trace]
        public List<ESPPOfferingPeriodShallow> GetEsppOfferingPeriodsListByEquityHolderCode(int companyId, string equityHolderCode, bool includeResetOfferingPeriods)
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
            var offeringPeriodsRaw = context.Database.SqlQuery<ESPPOfferingPeriodRaw>(
                @"begin pkg_espp_offeringperiods.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholdercode => :EQUITYHOLDERCODE, in_includeResetOfferingPeriods => :INCLUDERESETOFFERINGPERIODS, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERCODE", equityHolderCode),
                    new OracleParameter("INCLUDERESETOFFERINGPERIODS", OracleDbType.Char).Value = includeResetOfferingPeriods ? "Y" : "N",
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var offeringPeriods = MapRawToBusinessObject(offeringPeriodsRaw);
            #region without EF translation
            //using (var command = context.Database.Connection.CreateCommand() as OracleCommand)
            //{
            //    command.BindByName = true;
            //    command.CommandText = "pkg_espp_offeringperiods.sp_get_by_equityholder";
            //    command.CommandType = CommandType.StoredProcedure;
            //    command.Parameters.Clear();
            //    command.Parameters.Add("in_companyid", OracleDbType.Int32).Value = companyId;
            //    command.Parameters.Add("in_equityholdercode", OracleDbType.Varchar2).Value = equityHolderCode;
            //    command.Parameters.Add("out_recordset", OracleDbType.RefCursor, ParameterDirection.Output);
            //    bool connectionOpenedLocally = false;
            //    if (command.Connection.State == ConnectionState.Closed)
            //    {
            //        connectionOpenedLocally = true;
            //        command.Connection.Open();
            //    }
            //    var dataReader = command.ExecuteReader();
            //    if (dataReader != null && dataReader.HasRows)
            //    {
            //        int ordinalAllowAmountContrib = dataReader.GetOrdinal("allow_amount_contrib");
            //        int ordinalAllowPercentContrib = dataReader.GetOrdinal("allow_percent_contrib");
            //        int ordinalAmountContribMax = dataReader.GetOrdinal("amount_contrib_max");
            //        int ordinalAmountContribMin = dataReader.GetOrdinal("amount_contrib_min");
            //        int ordinalCeaseParticipateSelGroup = dataReader.GetOrdinal("cease_participate_sel_group");
            //        int ordinalCompanyLimitPerPurchase = dataReader.GetOrdinal("companylimitperpurchase");
            //        int ordinalDiscountRate = dataReader.GetOrdinal("discountrate");
            //        int ordinalEsppPlanId = dataReader.GetOrdinal("esppplanid");
            //        int ordinalFairMarketValueAtGrantDate = dataReader.GetOrdinal("fairmarketvalueatgrantdate");
            //        int ordinalGrantPackageCodeId = dataReader.GetOrdinal("grantpackagecodeid");
            //        int ordinalLockoutPeriodText = dataReader.GetOrdinal("lockout_period_text");
            //        int ordinalLockoutPriorToPpDays = dataReader.GetOrdinal("lockout_prior_to_pp_days");
            //        int ordinalMidCycleDecreaseAllowed = dataReader.GetOrdinal("mid_cycle_decrease_allowed");
            //        int ordinalMidCycleDecAllowedTimes = dataReader.GetOrdinal("mid_cycle_dec_allowed_times");
            //        int ordinalMidCycleIncreaseAllowed = dataReader.GetOrdinal("mid_cycle_increase_allowed");
            //        int ordinalMidCycleIncAllowedTimes = dataReader.GetOrdinal("mid_cycle_inc_allowed_times");
            //        int ordinalOfferingBeginDate = dataReader.GetOrdinal("offeringbegindate");
            //        int ordinalOfferingDuration = dataReader.GetOrdinal("offeringduration");
            //        int ordinalOfferingEndDate = dataReader.GetOrdinal("offeringenddate");
            //        int ordinalOfferingPeriodId = dataReader.GetOrdinal("offeringperiodid");
            //        int ordinalOfferingPeriodNum = dataReader.GetOrdinal("offeringperiodnum");
            //        int ordinalOfferingShareLimit = dataReader.GetOrdinal("offeringsharelimit");
            //        int ordinalPayrollDeductElecText = dataReader.GetOrdinal("payroll_deduct_elec_text");
            //        int ordinalPercentContribMax = dataReader.GetOrdinal("percent_contrib_max");
            //        int ordinalPercentContribMin = dataReader.GetOrdinal("percent_contrib_min");
            //        int ordinalPurchaseDuration = dataReader.GetOrdinal("purchaseduration");
            //        int ordinalPurchaseShareLimit = dataReader.GetOrdinal("purchasesharelimit");
            //        int ordinalRollForwardToNewOffering = dataReader.GetOrdinal("roll_forward_to_new_offering");
            //        int ordinalSelGroup1Text = dataReader.GetOrdinal("sel_group1_text");
            //        int ordinalSelGroup2Text = dataReader.GetOrdinal("sel_group2_text");
            //        int ordinalSelGroup3SuspendText = dataReader.GetOrdinal("sel_group3_suspend_text");
            //        int ordinalSelGroup3WithdrawText = dataReader.GetOrdinal("sel_group3_withdraw_text");
            //        int ordinalSingleContributionLimit = dataReader.GetOrdinal("singlecontributionlimit");
            //        int ordinalTermContribTreatment = dataReader.GetOrdinal("term_contrib_treatment");
            //        int ordinalTotalCashContributionLimit = dataReader.GetOrdinal("totalcashcontributionlimit");
            //        int ordinalUseEasiForEligibility = dataReader.GetOrdinal("useeasiforeligibility");
            //        int ordinalUserCode1 = dataReader.GetOrdinal("usercode1");
            //        int ordinalUserCode2 = dataReader.GetOrdinal("usercode2");
            //        int ordinalWithdrawalsAllowed = dataReader.GetOrdinal("withdrawalsallowed");
            //        while (dataReader.Read())
            //        {
            //            offeringPeriod = new ESPPOfferingPeriodShallow();
            //            offeringPeriod.AggregateShareLimit = dataReader.IsDBNull(ordinalCompanyLimitPerPurchase) ? (decimal?)null : dataReader.GetDecimal(ordinalCompanyLimitPerPurchase);
            //            offeringPeriod.AllowAmountBasedContributions = dataReader.IsDBNull(ordinalAllowAmountContrib) ? false : dataReader.GetString(ordinalAllowAmountContrib).Equals("Y", StringComparison.InvariantCultureIgnoreCase);
            //            offeringPeriod.AllowPercentBasedContributions = dataReader.IsDBNull(ordinalAllowPercentContrib) ? false : dataReader.GetString(ordinalAllowPercentContrib).Equals("Y", StringComparison.InvariantCultureIgnoreCase);
            //            offeringPeriod.AllowWithdrawals = dataReader.IsDBNull(ordinalWithdrawalsAllowed) ? false : dataReader.GetString(ordinalWithdrawalsAllowed).Equals("Y", StringComparison.InvariantCultureIgnoreCase);
            //            offeringPeriod.BeginDate = dataReader.IsDBNull(ordinalOfferingBeginDate) ? (DateTime?)null : dataReader.GetDateTime(ordinalOfferingBeginDate);
            //            offeringPeriod.DiscountRate = dataReader.IsDBNull(ordinalDiscountRate) ? (decimal?)null : dataReader.GetDecimal(ordinalDiscountRate);
            //            offeringPeriod.EnablePeriodLockout = dataReader.IsDBNull(ordinalLockoutPriorToPpDays) ? false : true;
            //            offeringPeriod.EndDate = dataReader.IsDBNull(ordinalOfferingEndDate) ? (DateTime?)null : dataReader.GetDateTime(ordinalOfferingEndDate);
            //            offeringPeriod.EsppPlanId = dataReader.IsDBNull(ordinalEsppPlanId) ? 0 : dataReader.GetInt32(ordinalEsppPlanId);
            //            offeringPeriod.FairMarketValueAtGrant = dataReader.IsDBNull(ordinalFairMarketValueAtGrantDate) ? (decimal?)null : dataReader.GetDecimal(ordinalFairMarketValueAtGrantDate);
            //            offeringPeriod.GrantPackageCodeId = dataReader.IsDBNull(ordinalGrantPackageCodeId) ? (int?)null : dataReader.GetInt32(ordinalGrantPackageCodeId);
            //            offeringPeriod.Id = dataReader.GetInt32(ordinalOfferingPeriodId);
            //            offeringPeriod.LockoutPortalInstructions = dataReader.IsDBNull(ordinalLockoutPeriodText) ? null : dataReader.GetString(ordinalLockoutPeriodText);
            //            offeringPeriod.MaximumAmountBasedContribution = dataReader.IsDBNull(ordinalAmountContribMax) ? (decimal?)null : dataReader.GetDecimal(ordinalAmountContribMax);
            //            offeringPeriod.MaximumPercentBasedContribution = dataReader.IsDBNull(ordinalPercentContribMax) ? (decimal?)null : dataReader.GetDecimal(ordinalPercentContribMax);
            //            offeringPeriod.TotalDecreasesAllowed = dataReader.IsDBNull(ordinalMidCycleDecAllowedTimes) ? (int?)null : dataReader.GetInt32(ordinalMidCycleDecAllowedTimes);
            //            offeringPeriod.TotalIncreasesAllowed = dataReader.IsDBNull(ordinalMidCycleIncAllowedTimes) ? (int?)null : dataReader.GetInt32(ordinalMidCycleIncAllowedTimes);
            //            if (!dataReader.IsDBNull(ordinalMidCycleDecreaseAllowed))
            //            {
            //                offeringPeriod.MidcycleDecreases = translator.TranslatePlanMidCycleDecrease(dataReader.GetString(ordinalMidCycleDecreaseAllowed), offeringPeriod.TotalDecreasesAllowed ?? 0);
            //            }
            //            if (!dataReader.IsDBNull(ordinalMidCycleIncreaseAllowed))
            //            {
            //                offeringPeriod.MidcycleIncreases = translator.TranslatePlanMidCycleIncrease(dataReader.GetString(ordinalMidCycleIncreaseAllowed), offeringPeriod.TotalIncreasesAllowed ?? 0);
            //            }
            //            offeringPeriod.MinimumAmountBasedContribution = dataReader.IsDBNull(ordinalAmountContribMin) ? (decimal?)null : dataReader.GetDecimal(ordinalAmountContribMin);
            //            offeringPeriod.MinimumPercentBasedContribution = dataReader.IsDBNull(ordinalPercentContribMin) ? (decimal?)null : dataReader.GetDecimal(ordinalPercentContribMin);
            //            offeringPeriod.OfferingPeriodDuration = dataReader.IsDBNull(ordinalOfferingDuration) ? (decimal?)null : dataReader.GetDecimal(ordinalOfferingDuration);
            //            offeringPeriod.OfferingPeriodNumber = dataReader.IsDBNull(ordinalOfferingPeriodNum) ? null : dataReader.GetString(ordinalOfferingPeriodNum);
            //            offeringPeriod.OfferingPeriodUserCode1 = dataReader.IsDBNull(ordinalUserCode1) ? null : dataReader.GetString(ordinalUserCode1);
            //            offeringPeriod.OfferingPeriodUserCode2 = dataReader.IsDBNull(ordinalUserCode2) ? null : dataReader.GetString(ordinalUserCode2);
            //            offeringPeriod.OfferingShareLimit = dataReader.IsDBNull(ordinalOfferingShareLimit) ? (decimal?)null : dataReader.GetDecimal(ordinalOfferingShareLimit);
            //            if (!dataReader.IsDBNull(ordinalCeaseParticipateSelGroup))
            //            {
            //                ceaseParticipantSelGroup = dataReader.GetInt32(ordinalCeaseParticipateSelGroup);
            //                offeringPeriod.ParticipantWdContribSuspendOption = translator.TranslatePlanParticpantWdSuspendRefund(ceaseParticipantSelGroup.ToString());
            //                offeringPeriod.SuspensionPortalInstruction = string.Empty;
            //                offeringPeriod.WithdrawalPortalInstructions = string.Empty;
            //                if (ceaseParticipantSelGroup == 1)
            //                {
            //                    offeringPeriod.WithdrawalPortalInstructions = dataReader.IsDBNull(ordinalSelGroup1Text) ? null : dataReader.GetString(ordinalSelGroup1Text);
            //                }
            //                if (ceaseParticipantSelGroup == 2)
            //                {
            //                    offeringPeriod.WithdrawalPortalInstructions = dataReader.IsDBNull(ordinalSelGroup2Text) ? null : dataReader.GetString(ordinalSelGroup2Text);
            //                }
            //                if (ceaseParticipantSelGroup == 3)
            //                {
            //                    offeringPeriod.SuspensionPortalInstruction = dataReader.IsDBNull(ordinalSelGroup3SuspendText) ? null : dataReader.GetString(ordinalSelGroup3SuspendText);
            //                    offeringPeriod.WithdrawalPortalInstructions = dataReader.IsDBNull(ordinalSelGroup3WithdrawText) ? null : dataReader.GetString(ordinalSelGroup3WithdrawText);
            //                }
            //            }
            //            offeringPeriod.PayrollDeductionsPortalInstuctions = dataReader.IsDBNull(ordinalPayrollDeductElecText) ? null : dataReader.GetString(ordinalPayrollDeductElecText);
            //            offeringPeriod.PurchasePeriodDuration = dataReader.IsDBNull(ordinalPurchaseDuration) ? (decimal?)null : dataReader.GetDecimal(ordinalPurchaseDuration);
            //            offeringPeriod.PurchasePeriodLockoutDays = dataReader.IsDBNull(ordinalLockoutPriorToPpDays) ? (decimal?)null : dataReader.GetDecimal(ordinalLockoutPriorToPpDays);
            //            offeringPeriod.PurchaseShareLimit = dataReader.IsDBNull(ordinalPurchaseShareLimit) ? (decimal?)null : dataReader.GetDecimal(ordinalPurchaseShareLimit);
            //            offeringPeriod.PurchaseTotalCashLimit = dataReader.IsDBNull(ordinalTotalCashContributionLimit) ? (decimal?)null : dataReader.GetDecimal(ordinalTotalCashContributionLimit);
            //            offeringPeriod.RollForwardEnrollments = dataReader.IsDBNull(ordinalRollForwardToNewOffering) ? false : dataReader.GetString(ordinalRollForwardToNewOffering).Equals("Y", StringComparison.InvariantCultureIgnoreCase);
            //            offeringPeriod.SingleCashContributionLimit = dataReader.IsDBNull(ordinalSingleContributionLimit) ? (decimal?)null : dataReader.GetDecimal(ordinalSingleContributionLimit);
            //            if (offeringPeriod.EndDate.HasValue && offeringPeriod.EndDate.Value < DateTime.Now.Date)
            //            {
            //                offeringPeriod.Status = ESPPOfferingPeriodStatus.Ended;
            //            }
            //            offeringPeriod.TerminationContributionTreatment = translator.TranslateTerminationContributionTreatment(dataReader.IsDBNull(ordinalTermContribTreatment) ? null : dataReader.GetString(ordinalTermContribTreatment));
            //            offeringPeriod.UseCertentForEligibility = dataReader.IsDBNull(ordinalUseEasiForEligibility) ? false : dataReader.GetString(ordinalUseEasiForEligibility).Equals("Y", StringComparison.InvariantCultureIgnoreCase);
            //            offeringPeriods.Add(offeringPeriod);
            //        }
            //    }
            //    if (connectionOpenedLocally)
            //    {
            //        command.Connection.Close();
            //    }
            //}
            #endregion

            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {OfferingPeriodCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, offeringPeriods.Count);
            return offeringPeriods;
        }

        [Trace]
        private List<ESPPOfferingPeriodShallow> MapRawToBusinessObject(List<ESPPOfferingPeriodRaw> raw)
        {
            var offeringPeriods = new List<ESPPOfferingPeriodShallow>();
            ESPPOfferingPeriodShallow offeringPeriod;
            var translator = new ESPPEnumTranslator();
            int ceaseParticipantSelGroup;
            foreach (var record in raw)
            {
                offeringPeriod = new ESPPOfferingPeriodShallow();
                offeringPeriod.AggregateShareLimit = record.COMPANYLIMITPERPURCHASE;
                offeringPeriod.AllowAmountBasedContributions = (record.ALLOW_AMOUNT_CONTRIB ?? "") == "Y";
                offeringPeriod.AllowLockoutWithdrawal = (record.LOCKOUTPERIOD_ALLOWWITHDRAW ?? "") == "Y";
                offeringPeriod.AllowPercentBasedContributions = (record.ALLOW_PERCENT_CONTRIB ?? "") == "Y";
                offeringPeriod.AllowWithdrawals = (record.WITHDRAWALSALLOWED ?? "") == "Y";
                offeringPeriod.AnnualCashContributionLimit = record.ANNUALCASHCONTRIBUTIONLIMIT;
                offeringPeriod.AnnualSharesLimit = record.ANNUALSHARESLIMIT?.ToInt();
                offeringPeriod.ApplyMidcycleChangeTo = translator.TranslateESPPApplyMidCycleChangeTo(record.APPLYMIDCYCLECHANGETO);
                if (!string.IsNullOrWhiteSpace(record.CALENDARFISCALYEAR))
                {
                    offeringPeriod.CalendarFiscalYear = translator.TranslateESPPCalendarFiscalYear(record.CALENDARFISCALYEAR);
                }
                offeringPeriod.BeginDate = record.OFFERINGBEGINDATE;
                offeringPeriod.Description = record.DESCRIPTION;
                offeringPeriod.DiscountRate = record.DISCOUNTRATE;
                offeringPeriod.EnablePeriodLockout = record.LOCKOUT_PRIOR_TO_PP_DAYS != null;
                offeringPeriod.EndDate = record.OFFERINGENDDATE;
                offeringPeriod.EsppPlanId = record.ESPPPLANID.ToInt();
                offeringPeriod.FairMarketValueAtGrant = record.FAIRMARKETVALUEATGRANTDATE;
                offeringPeriod.GrantPackageCodeId = record.GRANTPACKAGECODEID?.ToInt();
                offeringPeriod.Id = record.OFFERINGPERIODID.ToInt();
                offeringPeriod.IncSuspendAsDecrease = (record.INCL_SUSPEND_IN_DECREASE ?? "") == "Y";
                offeringPeriod.LockoutPortalInstructions = record.LOCKOUT_PERIOD_TEXT;
                offeringPeriod.MaximumAmountBasedContribution = record.AMOUNT_CONTRIB_MAX;
                offeringPeriod.MaximumPercentBasedContribution = record.PERCENT_CONTRIB_MAX;
                offeringPeriod.TotalChangesAllowed = record.MID_CYCLE_CHNG_ALLOWED_TIMES?.ToInt();
                offeringPeriod.TotalDecreasesAllowed = record.MID_CYCLE_DEC_ALLOWED_TIMES?.ToInt();
                offeringPeriod.TotalIncreasesAllowed = record.MID_CYCLE_INC_ALLOWED_TIMES?.ToInt();
                if (record.MID_CYCLE_CHANGES_ALLOWED != null && (record.MID_CYCLE_CHANGES_ALLOWED == "Y" || record.MID_CYCLE_CHANGES_ALLOWED == "N"))
                {
                    offeringPeriod.EnableDecreaseAndIncreaseLimits = false;
                    offeringPeriod.MidcycleChanges = translator.TranslatePlanMidCycleChange(record.MID_CYCLE_CHANGES_ALLOWED, offeringPeriod.TotalChangesAllowed ?? 0);
                }
                if (record.MID_CYCLE_DECREASE_ALLOWED != null && (record.MID_CYCLE_DECREASE_ALLOWED == "Y" || record.MID_CYCLE_DECREASE_ALLOWED == "N"))
                {
                    offeringPeriod.EnableDecreaseAndIncreaseLimits = true;
                    offeringPeriod.MidcycleDecreases = translator.TranslatePlanMidCycleDecrease(record.MID_CYCLE_DECREASE_ALLOWED, offeringPeriod.TotalDecreasesAllowed ?? 0);
                }
                if (record.MID_CYCLE_INCREASE_ALLOWED != null && (record.MID_CYCLE_INCREASE_ALLOWED == "Y" || record.MID_CYCLE_INCREASE_ALLOWED == "N"))
                {
                    offeringPeriod.EnableDecreaseAndIncreaseLimits = true;
                    offeringPeriod.MidcycleIncreases = translator.TranslatePlanMidCycleIncrease(record.MID_CYCLE_INCREASE_ALLOWED, offeringPeriod.TotalIncreasesAllowed ?? 0);
                }
                offeringPeriod.MinimumAmountBasedContribution = record.AMOUNT_CONTRIB_MIN;
                offeringPeriod.MinimumPercentBasedContribution = record.PERCENT_CONTRIB_MIN;
                offeringPeriod.OfferingPeriodDuration = record.OFFERINGDURATION;
                offeringPeriod.OfferingPeriodUnits = translator.TranslateESPPOfferingUnits(record.OFFERINGUNITS);
                offeringPeriod.OfferingPeriodNumber = record.OFFERINGPERIODNUM;
                offeringPeriod.OfferingPeriodUserCode1 = record.USERCODE1;
                offeringPeriod.OfferingPeriodUserCode2 = record.USERCODE2;
                offeringPeriod.OfferingShareLimit = record.OFFERINGSHARELIMIT;
                if (record.CEASE_PARTICIPATE_SEL_GROUP != null)
                {
                    ceaseParticipantSelGroup = record.CEASE_PARTICIPATE_SEL_GROUP.ToInt();
                    offeringPeriod.ParticipantWdContribSuspendOption = translator.TranslatePlanParticpantWdSuspendRefund(ceaseParticipantSelGroup.ToString());
                    offeringPeriod.SuspensionPortalInstruction = "";
                    offeringPeriod.WithdrawalPortalInstructions = "";
                    if (ceaseParticipantSelGroup == 1)
                    {
                        offeringPeriod.WithdrawalPortalInstructions = record.SEL_GROUP1_TEXT;
                    }
                    if (ceaseParticipantSelGroup == 2)
                    {
                        offeringPeriod.WithdrawalPortalInstructions = record.SEL_GROUP2_TEXT;
                    }
                    if (ceaseParticipantSelGroup == 3)
                    {
                        offeringPeriod.SuspensionPortalInstruction = record.SEL_GROUP3_SUSPEND_TEXT;
                        offeringPeriod.WithdrawalPortalInstructions = record.SEL_GROUP3_WITHDRAW_TEXT;
                    }
                    if (ceaseParticipantSelGroup == 4)
                    {
                        offeringPeriod.WithdrawBeforeXDays = record.SEL_GROUP4_WITHDRAW_DAYS.ToInt();
                    }
                }
                offeringPeriod.PayrollDeductionsPortalInstuctions = record.PAYROLL_DEDUCT_ELEC_TEXT;
                offeringPeriod.PurchasePeriodDuration = record.PURCHASEDURATION;
                offeringPeriod.PurchasePeriodLockoutDays = record.LOCKOUT_PRIOR_TO_PP_DAYS?.ToInt();
                offeringPeriod.PurchaseShareLimit = record.PURCHASESHARELIMIT;
                offeringPeriod.PurchaseTotalCashLimit = record.TOTALCASHCONTRIBUTIONLIMIT;
                offeringPeriod.ResetDate = record.RESETDATE;
                offeringPeriod.RollForwardEnrollments = record.ROLL_FORWARD_TO_NEW_OFFERING;
                offeringPeriod.RollForwardOn = translator.TranslateESPPRollForwardOn(record.ROLLFORWARDON);
                offeringPeriod.RollForwardToOfferingPeriodId = record.ROLLFWDTOOP?.ToInt();
                offeringPeriod.SingleCashContributionLimit = record.SINGLECONTRIBUTIONLIMIT;
                if (record.OFFERINGENDDATE < DateTime.Now.Date)
                {
                    offeringPeriod.Status = ESPPOfferingPeriodStatus.Ended;
                }
                offeringPeriod.TerminationContributionTreatment = translator.TranslateTerminationContributionTreatment(record.TERM_CONTRIB_TREATMENT);
                offeringPeriod.UseCertentForEligibility = record.USEEASIFORELIGIBILITY == "Y";
                offeringPeriods.Add(offeringPeriod);
            }
            return offeringPeriods;
        }

        [Trace]
        public List<ESPPPurchasePeriod> GetPurchasePeriods(int companyId, int offeringPeriodId)
        {
            return QueryPurchasePeriods(companyId, offeringPeriodId);
        }

        [Trace]
        public ESPPPurchasePeriod GetPurchasePeriod(int companyId, int offeringPeriodId, int purchasePeriodId)
        {
            return QueryPurchasePeriods(companyId, offeringPeriodId, purchasePeriodId).FirstOrDefault();
        }

        [Trace]
        public List<ESPPEnrollmentPeriod> GetEnrollmentPeriods(int companyId, int offeringPeriodId)
        {
            return QueryEnrollmentPeriods(companyId, offeringPeriodId);
        }

        [Trace]
        public List<ESPPEnrollment> GetOfferingPeriodEnrollments(int companyId, int offeringPeriodId, int? enrollmentId)
        {
            return QueryOfferingPeriodEnrollments(companyId, offeringPeriodId, enrollmentId);
        }

        [Trace]
        public void SetRestrictionPredicate(int userId, int companyId)
        {
            if (restrictionPredicate == null)
            {
                restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            }
        }

        [Trace]
        public async Task<bool> ValidateFilter(Dictionary<string, int> ids, int userId, int companyId, EquityHolderFilterLevel level)
        {
            var id = 0;
            if (ids.ContainsKey("id"))
            {
                id = ids["id"];
            }
            int? enrollmentId = null;
            if (ids.ContainsKey("enrollmentId"))
            {
                enrollmentId = ids["enrollmentId"];
            }
            restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            switch (level)
            {
                case EquityHolderFilterLevel.Enrollments:
                    var predicateEnrollments = PredicateBuilder.True<ESPP_EMPLOYEE_ENROLLMENT>();
                    predicateEnrollments = predicateEnrollments.And(x => x.OFFERINGPERIODID == id);
                    if (enrollmentId.HasValue)
                    {
                        predicateEnrollments = predicateEnrollments.And(x => x.ENROLLMENTID == enrollmentId.Value);
                    }
                    if (restrictionPredicate != null)
                    {
                        predicateEnrollments = predicateEnrollments.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                    }
                    return await context.ESPP_EMPLOYEE_ENROLLMENTS.AsExpandable().AnyAsync(predicateEnrollments);
            }
            return true;
        }

        [Trace]
        public ESPPEnrollment GetEnrollment(int companyId, int offeringPeriodId, int enrollmentId)
        {
            return QueryOfferingPeriodEnrollments(companyId, offeringPeriodId, enrollmentId).FirstOrDefault();
        }

        [Trace]
        public List<ESPPEligibility> GetOfferingPeriodEligibilities(int companyId, int offeringPeriodId)
        {
            return QueryOfferingPeriodEligibilities(companyId, offeringPeriodId, null);
        }

        [Trace]
        public ESPPEligibility GetEligibilityDetails(int companyId, int eligibilityId)
        {
            return QueryOfferingPeriodEligibilities(companyId, null, eligibilityId).FirstOrDefault();
        }

        [Trace]
        public ISaveResult SaveOfferingPeriod(int companyId, ESPPOfferingPeriod period)
        {
            return PersistOfferingPeriod(companyId, period, period.Id == 0);
        }

        [Trace]
        public ISaveResult DeleteOfferingPeriod(int companyId, int offeringPeriodId)
        {
            var result = new SaveResult();
            var offeringPeriod =
                context.ESPP_OFFERING_PERIODS.FirstOrDefault(x => x.OFFERINGPERIODID == offeringPeriodId && x.COMPANYID == companyId);
            if (offeringPeriod == null)
            {
                result.Errors.Add("Could not find the offering period to delete.");
                return result;
            }

            var activation =
                context.ESPP_ACTIVATION.FirstOrDefault(x => x.FROMOPID == offeringPeriodId);
            if (activation != null)
            {
                result.Errors.Add("Cannot delete roll forwarded offering period.");
                return result;
            }
            var reset =
                context.ESPP_ACTIVATION.FirstOrDefault(x => x.TOOPID == offeringPeriodId);
            if (reset != null)
            {
                result.Errors.Add("One or more offering periods have rolled into this offering period.");
                return result;
            }
            //var transactionsToDelete =
            //    context.ESPP_EMPLOYEE_TRANSACTIONS.Where(
            //        x =>
            //            x.TRANSACTIONTYPECODE == "BALDEBIT" &&
            //            context.ESPP_EMPLOYEE_ENROLLMENTS.Where(
            //                y => y.ROLLFWDTOOP != null && y.ROLLFWDTOOP == offeringPeriodId)
            //                .Select(y => y.PURCHASEPERIODID)
            //                .Contains(x.PURCHASEPERIODID));

            //context.ESPP_EMPLOYEE_TRANSACTIONS.RemoveRange(transactionsToDelete);

            //var eligibilitiesToDelete =
            //    context.ESPP_ELIGIBILITIES.Where(
            //        x => x.OFFERINGPERIODID == offeringPeriodId);
            ////x =>
            ////    x.COMPANYID == companyId &&
            ////    context.ESPP_ENROLLMENT_PERIODS.Where(y => y.OFFERINGPERIODID == offeringPeriodId)
            ////        .Select(y => y.ENROLLMENTNUMBER)
            ////        .Contains(x.ENROLLMENTNUMBER.Value));
            //context.ESPP_ELIGIBILITIES.RemoveRange(eligibilitiesToDelete);

            //var electionsToDelete =
            //    context.ESPP_PAYROLL_ELECTIONS.Where(
            //        x => context.ESPP_EMPLOYEE_ENROLLMENTS.Where(y => y.OFFERINGPERIODID == offeringPeriodId)
            //            .Select(y => y.ENROLLMENTID)
            //            .Contains(x.ENROLLMENTID));
            //context.ESPP_PAYROLL_ELECTIONS.RemoveRange(electionsToDelete);

            //var updateRollForwardEnrollments =
            //    context.ESPP_EMPLOYEE_ENROLLMENTS.Where(x => x.OFFERINGPERIODID == offeringPeriodId);
            //foreach (var enrollment in updateRollForwardEnrollments)
            //{
            //    enrollment.ROLLFWDTOOP = null;
            //}
            //try
            //{
            //    context.SaveChanges();
            //    context.ESPP_OFFERING_PERIODS.Remove(offeringPeriod);
            //    result.RecordsChanged += context.SaveChanges();
            //}
            var companyIdParam = new OracleParameter("InCompanyId", OracleDbType.Int32);
            companyIdParam.Value = companyId;
            var offeringPeriodIdParam = new OracleParameter("InOfferingPeriodId", OracleDbType.Int32);
            offeringPeriodIdParam.Value = offeringPeriodId;

            var parameters = new object[] { companyIdParam, offeringPeriodIdParam };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN pkg_espp_offeringPeriods.sp_espp_delete_offering_period(" +
                                                   "InCompanyId => :InCompanyId, " +
                                                   "InOfferingPeriodId => :InOfferingPeriodId);" +
                                                   "END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting the offering period or making one of the relative changes.");
                result.Errors.Add("There was an error deleting offering periods.");
                return result;
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteEnrollmentPeriod(int companyId, int offeringPeriodId, int enrollmentPeriodId)
        {
            var result = new SaveResult();
            var enrollmentsCount =
                context.ESPP_EMPLOYEE_ENROLLMENTS.Where(x => x.ENROLLMENTPERIODID == enrollmentPeriodId).ToList().Count;
            if (enrollmentsCount > 0)
            {
                result.Errors.Add("Enrollment period with enrollments attached cannot be deleted.");
                return result;
            }
            var entity =
                context.ESPP_ENROLLMENT_PERIODS.FirstOrDefault(x => x.COMPANYID == companyId && x.OFFERINGPERIODID == offeringPeriodId &&
                        x.ENROLLMENTPERIODID == enrollmentPeriodId);
            if (entity == null)
            {
                result.Errors.Add("Unable to find the enrollment period to delete.");
                Log.Error("Unable to find enrollment period to delete.");
                return result;
            }
            context.ESPP_ENROLLMENT_PERIODS.Remove(entity);
            try
            {
                context.ESPP_ENROLLMENT_PERIODS.Remove(entity);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting enrollment period with id {EnrollmentPeriodId}", enrollmentPeriodId);
                result.Errors.Add("There was an error deleting enrollment period.");
                return result;
            }
            return result;
        }

        [Trace]
        public ISaveResult SavePurchasePeriod(int companyId, int offeringPeriodId, ESPPPurchasePeriod purchasePeriod)
        {
            var result = new SaveResult();
            var entity =
                context.ESPP_PURCHASE_PERIODS.FirstOrDefault(
                    x => x.PURCHASEPERIODID == purchasePeriod.Id && x.OFFERINGPERIODID == offeringPeriodId);
            if (entity == null)
            {
                result.Errors.Add("Could not find the purchase period to delete.");
                return result;
            }

            entity.PERIODBEGINDATE = purchasePeriod.BeginDate;
            entity.PERIODENDDATE = purchasePeriod.EndDate;
            entity.FAIRMARKETVALUEATGRANTDATE = purchasePeriod.FairMarketValueAtGrant;
            entity.PURCHASEDATE = purchasePeriod.PurchaseDate;
            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error saving purchase period.");
                result.Errors.Add("There was a problem saving the purchase period.");
                return result;
            }
            return result;
        }
        private bool IsMulticurrencyEnabled(int companyId)
        {
            return _featureRepository.IsMulticurrencyEnabled(companyId);
        }
        // create enrollment~
        [Trace]
        public ISaveResult CreateEnrollment(int companyId, int offeringPeriodId, ESPPEnrollment enrollment, int userId, int sessionId)
        {
            var offeringPeriod = GetEsppOfferingPeriod(companyId, enrollment.OfferingPeriodId);
            var newEnrollmentId =
                context.Database.SqlQuery<int>("SELECT SEQ_ESPP_ENROLLMENTID.NEXTVAL FROM DUAL").FirstOrDefault();
            enrollment.Id = newEnrollmentId;
            var election = enrollment.PayrollElections.First();// we should only have one election when creating enrollment
            if (election.ElectionContributionMethod == ElectionContributionMethod.Percentage)
                election.EnrollmentCurrency = null;
            else
            {
                bool ismultiCurrencyEnabled = IsMulticurrencyEnabled(companyId);
                if (!ismultiCurrencyEnabled)
                    election.EnrollmentCurrency = null;
            }

            election.RefundTransactionId = 0;

            // set grant date and FMV
            var ppId = context.Database.SqlQuery<decimal>("select pkg_espp_utilities.F_GET_PPID_CLOSEST_TO(:inDate,:inofferingperiodid) from dual", enrollment.AsOfDate, offeringPeriodId).FirstOrDefault();
            enrollment.GrantDate = context.Database.SqlQuery<DateTime>("select pkg_espp_utilities.F_GET_GRANT_DATE(:InPurchasePeriodID, :InEquityholderID, :InProposedEnrollDate) from dual", ppId, enrollment.Equityholder.EquityHolderId, enrollment.AsOfDate).FirstOrDefault();
            enrollment.FairMarketValueAtGrant = _awardRepository.GetMarketPrice(enrollment.PlanId, enrollment.AsOfDate, "EGRANTPRICE");

            if (!offeringPeriod.UseCertentForEligibility)
            {
                try
                {
                    //using (var conn = context.Database.Connection as OracleConnection)
                    using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
                    {

                        if (conn.State != ConnectionState.Open) conn.Open();
                        var enrollmentResult = MakeEnrollmentFromParticipant(enrollment, userId, sessionId, conn);
                        if (enrollmentResult.Successful)
                        {
                            var electionResult = MakeNewElection(enrollment, election, userId, sessionId, conn);
                            electionResult.CreatedIds.Add(newEnrollmentId);
                            return electionResult;
                        }
                        return enrollmentResult;
                    }
                }
                catch (Exception ex)
                {

                    var errResult = new SaveResult();
                    errResult.Errors.Add("There was an error creating enrollment");
                    Log.Error(ex, "There was an error creating enrollment");
                    return errResult;
                }
            }
            try
            {
                //using (var conn = context.Database.Connection as OracleConnection)
                using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
                {
                    // bump / code sync
                    if (conn.State != ConnectionState.Open) conn.Open();
                    string equityHolderCode = enrollment?.Equityholder?.EquityHolderCode;
                    if (string.IsNullOrWhiteSpace(equityHolderCode))
                    {
                        var errResult = new SaveResult();
                        errResult.Errors.Add("There was an error creating enrollment - Equity holder code is null or white space");
                        Log.Error("There was an error creating enrollment  - Equity holder code is null or white space");
                        return errResult;
                    }
                    int? enrollmentPeriodId = enrollment?.EnrollmentPeriodId;
                    if (!enrollmentPeriodId.HasValue || enrollmentPeriodId.Value <= 0)
                    {
                        var errResult = new SaveResult();
                        errResult.Errors.Add("There was an error creating enrollment - Invalid enrollment period ID");
                        Log.Error("There was an error creating enrollment  - Invalid enrollment period ID");
                        return errResult;
                    }
                    var eliglist = QueryOfferingPeriodEligibilities(companyId, offeringPeriodId, null, null, equityHolderCode: equityHolderCode, enrollmentPeriodId: enrollmentPeriodId);
                    //var eliglist = this.GetOfferingPeriodEligibilities(companyId, offeringPeriodId).Where(x => x.Equityholdercode == enrollment.Equityholder.EquityHolderCode && x.EnrollmentPeriodId == enrollment.EnrollmentPeriodId ).ToList();
                    //var eliglist = QueryOfferingPeriodEligibilities(companyId, offeringPeriodId, null, enrollment.Equityholder.Id);
                    if (eliglist.Count > 0)
                    {
                        enrollment.EligibilityId = eliglist[0].Id;
                        var result = MakeEquityholderFromEligbilityId(enrollment, election, companyId, userId, sessionId, conn);
                        if (result.Successful && result.CreatedIds.Count == 0)
                            result.CreatedIds.Add(newEnrollmentId);
                        return result;
                    }
                    else
                    {

                        var errResult = new SaveResult();
                        errResult.Errors.Add("There was an error creating enrollment - No Eligibility exists");
                        Log.Error("There was an error creating enrollment  - No Eligibility exists");
                        return errResult;
                        //    // Hopefully this isn't called anymore
                        //    // Uses EquityholderId incorrectly or technical debt. 
                        //    var result = MakeEquityholderFromEligbility(enrollment, election, companyId, userId, sessionId, conn);
                        //    if (result.Successful)
                        //        result.CreatedIds.Add(newEnrollmentId);
                        //    return result;
                    }
                }

            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating enrollment");
                Log.Error(ex, "There was an error creating enrollment");
                return errResult;
            }
        }

        [Trace]
        private ISaveResult MakeEnrollmentFromParticipant(ESPPEnrollment enrollment, int userId, int sessionId, OracleConnection conn)
        {
            var equityholderIdParam = new OracleParameter("InEquityholderID", OracleDbType.Int32).Value = enrollment.Equityholder.Id;
            var offeringIdParam = new OracleParameter("InOfferingPeriodID", OracleDbType.Int32).Value = enrollment.OfferingPeriodId;
            var enrollmentDateParam =
                new OracleParameter("InEnrollmentDate", OracleDbType.Date).Value = enrollment.AsOfDate;
            var modificationParam = new OracleParameter("InModification", OracleDbType.Varchar2).Value = "N";
            var withdrawParam = new OracleParameter("InWithdraw", OracleDbType.Varchar2).Value = "N";
            var sourceParam = new OracleParameter("InSysEntrySource", OracleDbType.Int32).Value = "UI";
            var lastModUserParam = new OracleParameter("InLastModUserID", OracleDbType.Int32).Value = userId;
            var sessionParam = new OracleParameter("InSessionID", OracleDbType.Int64).Value = sessionId;
            var fmvParam = new OracleParameter("InFMVatGrant", OracleDbType.Decimal).Value = enrollment.FairMarketValueAtGrant;
            var grantDateParam = new OracleParameter("InGrantDate", OracleDbType.Date).Value = enrollment.GrantDate;
            var enrollmentIdParam = new OracleParameter("InEnrollmentID", OracleDbType.Int32).Value = enrollment.Id;
            var enrollmentPeriodIdParam = new OracleParameter("InEnrollmentPeriodID", OracleDbType.Int32).Value = enrollment.EnrollmentPeriodId;
            var result = new SaveResult();
            var parameters = new object[]
            {
                equityholderIdParam, offeringIdParam, enrollmentDateParam, modificationParam, withdrawParam, sourceParam,
                lastModUserParam, sessionParam, fmvParam, grantDateParam, enrollmentIdParam, enrollmentPeriodIdParam
            };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN PKG_ESPP_ELECTIONS.SP_ESPP_ADDSINGLEENROLLMENT(" +
                                                    "InEquityholderID => :InEquityholderID, " +
                                                    "InOfferingPeriodID => :InOfferingPeriodID, " +
                                                    "InEnrollmentDate => :InEnrollmentDate, " +
                                                    "InModification => :InModification, " +
                                                    "InWithdraw => :InWithdraw, " +
                                                    "InSysEntrySource => :InSysEntrySource, " +
                                                    "InLastModUserID => :InLastModUserID, " +
                                                    "InSessionID => :InSessionID, " +
                                                    "InFMVatGrant => :InFMVatGrant, " +
                                                    "InGrantDate => :InGrantDate, " +
                                                    "InEnrollmentID => :InEnrollmentID, " +
                                                    "InEnrollmentPeriodID => :InEnrollmentPeriodID);" +
                                                    "END;", parameters);
                var cmd =
                    "SELECT ERROR_DESC FROM EMS_ENROLL_ERROR WHERE SESSIONID = :SESSIONID AND LASTMODUSERID = :USERID";
                using (var command = new OracleCommand(cmd, conn))
                {
                    command.Parameters.Add("SESSIONID", OracleDbType.Int64).Value = sessionId;
                    command.Parameters.Add("USERID", OracleDbType.Int32).Value = userId;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            if (!string.IsNullOrEmpty(reader["ERROR_DESC"].ToString()))
                            {
                                result.Errors.Add(reader["ERROR_DESC"]?.ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add("There was an error creating enrollment.");
                Log.Error(ex, "There was an error creating enrollment");
                return result;
            }
            return result;

        }

        [Trace]
        private ISaveResult MakeNewElection(ESPPEnrollment enrollment, ESPPElection election, int userId, int sessionId, OracleConnection conn, bool midCyle = false)
        {
            var translator = new ESPPEnumTranslator();
            var suspend = "N";
            var withdraw = "N";
            var refund = "N";
            var modification = "N";
            if (midCyle)
            {
                suspend = election.EsppContributionStatus == ESPPElectionStatus.SuspendPayrollContributions ? "Y" : "N";
                refund = election.RefundContribution ? "Y" : "N";
                withdraw = election.EsppContributionStatus == ESPPElectionStatus.WithdrawFromOfferingPeriod ? "Y" : "N";
                modification = null;
            }
            if (election.ElectionContributionMethod == ElectionContributionMethod.Percentage)
            {
                election.EnrollmentCurrency = null;
            }
            // Converted to new param instantiation style
            var contributionMethod = translator.TranslateElectionContributionMethod(election.ElectionContributionMethod);
            var equityholderIdParam = new OracleParameter() { ParameterName = "InEquityholderID", Value = enrollment.Equityholder.Id };
            var esppPlanIdParam = new OracleParameter() { ParameterName = "InEsppPlanID", Value = enrollment.PlanId };
            var electionDateParam = new OracleParameter() { ParameterName = "InElectionDate", Value = election.ElectionDate };
            var modificationParam = new OracleParameter() { ParameterName = "InModification", Value = modification };
            var suspendParam = new OracleParameter() { ParameterName = "InSuspend", Value = suspend };
            var refundParam = new OracleParameter() { ParameterName = "InRefund", Value = refund };
            var withdrawParam = new OracleParameter() { ParameterName = "InWithdraw", Value = withdraw };
            var contributionTypeParam = new OracleParameter() { ParameterName = "InPercentDollarOrLumpSum", Value = contributionMethod };
            var electionAmtParam = new OracleParameter() { ParameterName = "InElectionAmt", Value = election.ElectionAmount };
            var enrollmentCurrencyParam = new OracleParameter() { ParameterName = "InEnrollmentCurrency", Value = election.EnrollmentCurrency };
            var sourceParam = new OracleParameter() { ParameterName = "InSysEntrySource", Value = "UI" };
            var lastModUserParam = new OracleParameter() { ParameterName = "InLastModUserID", Value = userId };
            var refundTxnParam = new OracleParameter() { ParameterName = "InRefundTxnID", Value = election.RefundTransactionId == 0 ? (object)DBNull.Value : election.RefundTransactionId };
            var enrollmentIdParam = new OracleParameter() { ParameterName = "InEnrollmentID", Value = enrollment.Id };
            var originalElectionDateParam = new OracleParameter() { ParameterName = "InOriginalElectionDate", Value = DBNull.Value };
            var correlationIdParam = new OracleParameter() { ParameterName = "InCorrelationId", Value = election.CorrelationId.HasValue ? (int)election.CorrelationId : 0 };
            var enrollmentPeriodIdParam = new OracleParameter() { ParameterName = "InEnrollmentPeriodID" };
            var enrollmentcurrency = new OracleParameter() { ParameterName = "InEnrollmentCurrency", Value = !string.IsNullOrEmpty(election.EnrollmentCurrency) ? election.EnrollmentCurrency : (object)DBNull.Value };
            //for midcycle changes,  there will be no enrollment period id,  so passing null.  midcycle election will be tied to purchase period id
            if (election.PurchasePeriodId == 0)
            {
                enrollmentPeriodIdParam.Value = election.EnrollmentPeriodId == 0 ? (object)DBNull.Value : election.EnrollmentPeriodId;
            }
            else
            {
                enrollmentPeriodIdParam.Value = DBNull.Value;
            }



            var result = new SaveResult();
            var parameters = new object[]
            {
                equityholderIdParam, esppPlanIdParam, electionDateParam, modificationParam, suspendParam, refundParam, withdrawParam,
                contributionTypeParam, electionAmtParam, sourceParam, lastModUserParam, refundTxnParam, enrollmentIdParam,
                originalElectionDateParam, correlationIdParam, enrollmentPeriodIdParam,enrollmentCurrencyParam
            };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN PKG_ESPP_ELECTIONS.SP_ESPP_ADDSINGLEELECTION(" +
                                                "InEquityholderID => :InEquityholderID, " +
                                                "InEsppPlanID => :InEsppPlanID, " +
                                                "InElectionDate => :InElectionDate, " +
                                                "InModification => :InModification, " +
                                                "InSuspend => :InSuspend, " +
                                                "InRefund => :InRefund, " +
                                                "InWithdraw => :InWithdraw, " +
                                                "InPercentDollarOrLumpSum => :InPercentDollarOrLumpSum, " +
                                                "InElectionAmt => :InElectionAmt, " +
                                                "InSysEntrySource => :InSysEntrySource, " +
                                                "InLastModUserID => :InLastModUserID, " +
                                                "InRefundTxnID => :InRefundTxnID, " +
                                                "InEnrollmentID => :InEnrollmentID, " +
                                                "InOriginalElectionDate => :InOriginalElectionDate, " +
                                                "InCorrelationId => :InCorrelationId, " +
                                                "InEnrollmentPeriodID => :InEnrollmentPeriodID," +
                                                "InEnrollmentCurrency => :InEnrollmentCurrency); " +
                                                "END;", parameters);
                var cmd =
                    "SELECT ERROR_DESC FROM EMS_ENROLL_ERROR WHERE SESSIONID = :SESSIONID AND LASTMODUSERID = :USERID";
                using (var command = new OracleCommand(cmd, conn))
                {
                    command.Parameters.Add("SESSIONID", OracleDbType.Int64).Value = sessionId;
                    command.Parameters.Add("USERID", OracleDbType.Int32).Value = userId;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            if (!string.IsNullOrEmpty(reader["ERROR_DESC"].ToString()))
                            {
                                result.Errors.Add(reader["ERROR_DESC"]?.ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add("There was an error creating enrollment.");
                Log.Error(ex, "There was an error creating enrollment");
                return result;
            }
            return result;
        }

        [Trace]
        private ISaveResult MakeEquityholderFromEligbility(ESPPEnrollment enrollment, ESPPElection election, int companyId, int userId, int sessionId, OracleConnection conn)
        {
            var translator = new ESPPEnumTranslator();
            var contributionMethod = translator.TranslateElectionContributionMethod(election.ElectionContributionMethod);
            var eligibilityIdParam = new OracleParameter("InEligibilityID", OracleDbType.Int32).Value = enrollment.Equityholder.Id; // LEGACY DOES THIS... :(
                                                                                                                                    // This is a bug. It doesn't work
            var companyIdParam = new OracleParameter("InCompanyID", OracleDbType.Int32).Value = companyId;
            var userIdParam = new OracleParameter("InUserId", OracleDbType.Int32).Value = userId;
            var enrollmentDateParam =
                new OracleParameter("InEnrollmentDate", OracleDbType.Date).Value = enrollment.AsOfDate;
            var sessionIdParam = new OracleParameter("InSessionID", OracleDbType.Int32).Value = sessionId;
            var withdrawParam = new OracleParameter("InWithdraw", OracleDbType.Varchar2).Value = "N";
            var modificationParam = new OracleParameter("InModification", OracleDbType.Varchar2).Value = "N";
            var electionDateParam =
                new OracleParameter("InElectionDate", OracleDbType.Date).Value = election.ElectionDate;
            var suspendParam = new OracleParameter("InSuspend", OracleDbType.Varchar2).Value = "N";
            var refundParam = new OracleParameter("InRefund", OracleDbType.Varchar2).Value = "N";
            var contributionTypeParam =
                new OracleParameter("InPercentOrDollar", OracleDbType.Varchar2).Value = contributionMethod;

            var electionAmtParam = new OracleParameter("InElectionAmt", OracleDbType.Int32).Value = election.ElectionAmount;
            var result = new SaveResult();
            var parameters = new object[]
            {
                eligibilityIdParam, companyIdParam, userIdParam, enrollmentDateParam, sessionIdParam, withdrawParam, modificationParam,
                electionDateParam, suspendParam, refundParam, contributionTypeParam, electionAmtParam
            };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN SP_ESPP_ADD_NEW_ENROLLEE(" +
                                                "InEligibilityID => :InEligibilityID, " +
                                                "InCompanyID => :InCompanyID, " +
                                                "InUserID => :InUserID, " +
                                                "InEnrollmentDate => :InEnrollmentDate, " +
                                                "InSessionID => :InSessionID, " +
                                                "InWithdraw => :InWithdraw, " +
                                                "InModification => :InModification, " +
                                                "InElectionDate => :InElectionDate, " +
                                                "InSuspend => :InSuspend, " +
                                                "InRefund => :InRefund, " +
                                                "InPercentOrDollar => :InPercentOrDollar, " +
                                                "InElectionAmt => :InElectionAmt); " +
                                                "END;", parameters);
                var cmd =
                    "SELECT ERROR_DESC FROM EMS_ENROLL_ERROR WHERE SESSIONID = :SESSIONID AND LASTMODUSERID = :USERID";
                using (var command = new OracleCommand(cmd, conn))
                {
                    command.Parameters.Add("SESSIONID", OracleDbType.Int64).Value = sessionId;
                    command.Parameters.Add("USERID", OracleDbType.Int32).Value = userId;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            if (!string.IsNullOrEmpty(reader["ERROR_DESC"].ToString()))
                            {
                                result.Errors.Add(reader["ERROR_DESC"]?.ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add("There was an error creating enrollment.");
                Log.Error(ex, "There was an error creating enrollment");
                return result;
            }
            return result;
        }

        [Trace]
        private ISaveResult MakeEquityholderFromEligbilityId(ESPPEnrollment enrollment, ESPPElection election, int companyId, int userId, int sessionId, OracleConnection conn)
        {
            var translator = new ESPPEnumTranslator();
            var contributionMethod = translator.TranslateElectionContributionMethod(election.ElectionContributionMethod);
            var eligibilityIdParam = new OracleParameter("InEligibilityID", OracleDbType.Int32).Value = enrollment.EligibilityId;
            var companyIdParam = new OracleParameter("InCompanyID", OracleDbType.Int32).Value = companyId;
            var userIdParam = new OracleParameter("InUserId", OracleDbType.Int32).Value = userId;
            var enrollmentDateParam =
                new OracleParameter("InEnrollmentDate", OracleDbType.Date).Value = enrollment.AsOfDate;
            var sessionIdParam = new OracleParameter("InSessionID", OracleDbType.Int32).Value = sessionId;
            var withdrawParam = new OracleParameter("InWithdraw", OracleDbType.Varchar2).Value = "N";
            var modificationParam = new OracleParameter("InModification", OracleDbType.Varchar2).Value = "N";
            var electionDateParam =
                new OracleParameter("InElectionDate", OracleDbType.Date).Value = election.ElectionDate;
            var suspendParam = new OracleParameter("InSuspend", OracleDbType.Varchar2).Value = "N";
            var refundParam = new OracleParameter("InRefund", OracleDbType.Varchar2).Value = "N";
            var contributionTypeParam =
                new OracleParameter("InPercentOrDollar", OracleDbType.Varchar2).Value = contributionMethod;

            var electionAmtParam = new OracleParameter("InElectionAmt", OracleDbType.Decimal).Value = election.ElectionAmount;
            var newEnrollmentSourceParam = new OracleParameter("InSysEntrySource", OracleDbType.Varchar2).Value = "UI";
            var newEnrollmentIdParam = new OracleParameter("InNewEnrollmentId", OracleDbType.Int32).Value = enrollment.Id;
            var newCorrelationIdParam = new OracleParameter("InCorrelationId", OracleDbType.Int32).Value = election.CorrelationId.HasValue ? (int)election.CorrelationId : 0;

            var result = new SaveResult();
            var parameters = new object[]
            {
                eligibilityIdParam, companyIdParam, userIdParam, enrollmentDateParam, sessionIdParam,
                withdrawParam, modificationParam, electionDateParam, suspendParam, refundParam, contributionTypeParam,
                electionAmtParam, newEnrollmentSourceParam, newEnrollmentIdParam, newCorrelationIdParam
            };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN SP_ESPP_ADD_NEW_ENROLLEE_EXT(" +
                                                "InEligibilityID => :InEligibilityID, " +
                                                "InCompanyID => :InCompanyID, " +
                                                "InUserID => :InUserID, " +
                                                "InEnrollmentDate => :InEnrollmentDate, " +
                                                "InSessionID => :InSessionID, " +
                                                "InWithdraw => :InWithdraw, " +
                                                "InModification => :InModification, " +
                                                "InElectionDate => :InElectionDate, " +
                                                "InSuspend => :InSuspend, " +
                                                "InRefund => :InRefund, " +
                                                "InPercentOrDollar => :InPercentOrDollar, " +
                                                "InElectionAmt => :InElectionAmt, " +
                                                "InSysEntrySource  => :InSysEntrySource, " + // default UI param
                                                "InNewEnrollmentId => :InNewEnrollmentId, " +
                                                "InCorrelationId => :InCorrelationId); " +
                                                "END;", parameters);

                var cmd1 = "SELECT ERROR_DESC FROM EMS_ENROLL_ERROR WHERE SESSIONID = :SESSIONID AND LASTMODUSERID = :USERID";
                using (var command = new OracleCommand(cmd1, conn))
                {
                    command.Parameters.Add("SESSIONID", OracleDbType.Int64).Value = sessionId;
                    command.Parameters.Add("USERID", OracleDbType.Int32).Value = userId;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            if (!string.IsNullOrEmpty(reader["ERROR_DESC"].ToString()))
                            {
                                result.Errors.Add(reader["ERROR_DESC"]?.ToString());
                            }
                        }
                    }
                }

                if (result.Errors.Count == 0 && election.CorrelationId.HasValue)
                {
                    var cmd2 = "SELECT EnrollmentId FROM espp_employee_enrollment WHERE CorrelationId = :CorrelationId";
                    using (var command = new OracleCommand(cmd2, conn))
                    {
                        command.Parameters.Add("CorrelationId", OracleDbType.Int64).Value = (int)election.CorrelationId;
                        int id = command.ExecuteScalar().ToInt();
                        result.CreatedIds.Add(id);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add("There was an error creating enrollment.");
                Log.Error(ex, "There was an error creating enrollment");
                return result;
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteEnrollment(int companyId, int enrollmentId)
        {
            var enrollmentIdParam = new OracleParameter("InEnrollmentID", OracleDbType.Int32);
            enrollmentIdParam.Value = enrollmentId;
            var errors = new OracleParameter("OutResults", OracleDbType.Varchar2, ParameterDirection.Output);
            errors.Size = 1000;
            var result = new SaveResult();
            var parameters = new object[] { enrollmentIdParam, errors };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN pkg_espp_utilities.sp_del_enrollment(" +
                                                   "InEnrollmentID => :InEnrollmentID, " +
                                                   "OutResults => :OutResults);" +
                                                   "END;", parameters);
                if (errors.Value.ToString().Length > 0 && errors.Value.ToString() != "null")
                {
                    result.Errors.Add(errors.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error deleting Enrollment");
                Log.Error(ex, "There was an error deleting Enrollment");
                return errResult;
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteEnrollmentBatch(int companyId, int[] enrollmentIds, SessionValues session)
        {
            var result = new SaveResult();


            using (var conn = context.Database.Connection)
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {

                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {

                            var sql = @"declare xx clob; begin dbms_lob.createtemporary(xx, false, 0); :tempclob := xx; end;";
                            var p1 = new OracleParameter { ParameterName = "tempclob", OracleDbType = OracleDbType.Clob, Direction = ParameterDirection.Output };
                            cmd.CommandText = sql;
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add(p1);
                            cmd.ExecuteNonQuery();


                            var tempClob = (OracleClob)p1.Value;

                            //xml stuff
                            var xmlParameters = enrollmentIds.Select(a => new XmlParameter<int> { KeyValue = a }).ToList();
                            var xmlSerializer = new XmlSerializer(xmlParameters.GetType(), new XmlRootAttribute("table"));
                            var xmlWriterSettings =
                                new XmlWriterSettings
                                {
                                    Encoding = new UnicodeEncoding(!BitConverter.IsLittleEndian, false),
                                    Indent = false,
                                    NewLineHandling = NewLineHandling.None,
                                    OmitXmlDeclaration = true
                                };

                            using (var memoryStream = new MemoryStream())
                            {
                                using (var xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings))
                                {
                                    xmlSerializer.Serialize(xmlWriter, xmlParameters);
                                    var byteArray = memoryStream.ToArray();
                                    tempClob.Write(byteArray, 0, byteArray.Length);
                                }
                            }


                            sql = @"pkg_espp_utilities.sp_del_enrollments";

                            p1 = new OracleParameter { ParameterName = "inenrollmentids", Value = tempClob, OracleDbType = OracleDbType.Clob };
                            var p2 = new OracleParameter
                            {
                                ParameterName = "outresults",
                                Direction = ParameterDirection.Output,
                                OracleDbType = OracleDbType.Clob
                            };
                            var p3 = new OracleParameter
                            {
                                ParameterName = "deletecount",
                                OracleDbType = OracleDbType.Int32,
                                Direction = ParameterDirection.Output
                            };

                            var parameters = new object[] { p1, p2, p3 };
                            cmd.CommandText = sql;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddRange(parameters);
                            cmd.ExecuteNonQuery();

                            if (((OracleClob)p2.Value)?.Value != null)
                            {
                                if (!((OracleClob)p2.Value).Value.Equals("success")) result.Warnings.Add(((OracleClob)p2.Value).Value);
                            }
                            result.RecordsChanged = (p3.Value ?? 0).ToInt();

                            trans.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        Log.Error(ex, "Unable to delete enrollments");
                        result.AddError("Unable to delete enrollments");
                        return result;
                    }

                }
            }
            return result;
        }

        [Trace]
        public ISaveResult AddMidCyleElection(int companyId, int offeringPeriodId, int enrollmentId, ESPPElection election, int userId, int sessionId, bool isDateChanged, string type)
        {
            //var eligibilities = GetOfferingPeriodEligibilities(companyId, offeringPeriodId).Where(x => x.Equityholdercode = election.EquityHolderId)
            var eligibilities = QueryOfferingPeriodEligibilities(companyId, offeringPeriodId, election.EquityHolderId);
            var enrollment = GetEnrollment(companyId, offeringPeriodId, enrollmentId);
            var electionType = type;

            if (enrollment == null)
            {
                Log.Error("Couldn't add the election because enrollment not found.");
                var errResult = new SaveResult();
                errResult.Errors.Add("Couldn't add the election because enrollment not found.");
                return errResult;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(electionType))
                {
                    if (enrollment.EnrollmentPeriodEndDate >= DateTime.Now.Date
                        && enrollment.EnrollmentPeriodBeginDate <= DateTime.Now.Date)
                    {
                        electionType = "enrollment";
                    }
                    else
                    {
                        electionType = "midcycle";
                    }
                }
            }

            if (eligibilities.Count > 0)
                enrollment.EligibilityId = eligibilities[0].EligibilityId;

            //if (electionType == "midcycle")
            //{
            //    // validate whether election is duplicated, only do this when a date is changed.
            //    if (isDateChanged)
            //    {
            //        var isDuplicatedElection = context.ESPP_PAYROLL_ELECTIONS
            //            .Any(
            //                x =>
            //                    x.EQUITYHOLDERID == enrollment.Equityholder.Id && x.ENROLLMENTID == enrollment.Id &&
            //                    x.ASOFDATE == election.ElectionDate);
            //        if (isDuplicatedElection)
            //        {
            //            Log.Error("Duplicated election.");
            //            var errResult = new SaveResult();
            //            errResult.Errors.Add("Duplicated election.");
            //            return errResult;
            //        }
            //    }
            //}
            var withdrawsetting = context.Database.SqlQuery<int?>("select CEASE_PARTICIPATE_SEL_GROUP FROM ESPP_OFFERING_PERIOD where OFFERINGPERIODID = " + offeringPeriodId).FirstOrDefault();
            if (election.RefundContribution || (withdrawsetting == 4 && election.EsppContributionStatus == ESPPElectionStatus.WithdrawFromOfferingPeriod))
            {
                try
                {
                    //var refundTransactionId = CreateRefund(enrollment, election, userId);
                    //election.RefundTransactionId = refundTransactionId;
                    var results = CreateRefund(1, enrollment, election, userId);
                    var createdResult = results["CreatedOK"];
                    var refundAmount = results["RefundAmount"];
                    var refundTaxnId = results["RefundTaxnId"];
                    election.RefundTransactionId = refundTaxnId.ToInt();

                    if (refundAmount > 0)
                    {
                        election.ElectionAmount = refundAmount;
                    }
                    if ((refundAmount > 0) && (withdrawsetting == 4))
                        election.RefundContribution = true;


                    if (createdResult == 0)
                    {
                        Log.Error("Couldn't add the election because the refund creation failed");
                        var errResult = new SaveResult();
                        errResult.Errors.Add("Couldn't add the election because the refund creation failed");
                        return errResult;
                    }

                    if (election.ElectionAmount > refundAmount)
                    {
                        Log.Error("ERROR:  Election Amount is larger than Available funds {RefundAmount}", refundAmount);
                        var errResult = new SaveResult();
                        errResult.Errors.Add("ERROR:  Election Amount is larger than Available funds " + refundAmount);
                        return errResult;
                    }

                    results = CreateRefund(0, enrollment, election, userId);
                    createdResult = results["CreatedOK"];
                    refundAmount = results["RefundAmount"];
                    refundTaxnId = results["RefundTaxnId"];
                    election.RefundTransactionId = refundTaxnId.ToInt();

                    if (refundAmount > 0)
                    {
                        election.ElectionAmount = refundAmount;
                    }
                    if (createdResult == 0)
                    {
                        Log.Error("Couldn't add the election because the refund creation failed");
                        var errResult = new SaveResult();
                        errResult.Errors.Add("Couldn't add the election because the refund creation failed");
                        return errResult;
                    }

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Couldn't add the election because the refund creation failed");
                    var errResult = new SaveResult();
                    errResult.Errors.Add("Couldn't add the election because the refund creation failed");
                    return errResult;
                }
            }

            //using (var conn = context.Database.Connection as OracleConnection)
            using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                var result = MakeNewElection(enrollment, election, userId, sessionId, conn, true);
                return result;
            }
        }

        [Trace]
        private Dictionary<string, decimal> CreateRefund(int trialOnly, ESPPEnrollment enrollment, ESPPElection election, int userId)
        {

            var enrollmentDateParam = new OracleParameter("inenrollmentid", enrollment.Id);
            var electionDateParam = new OracleParameter("inelectiondate", election.ElectionDate);
            var userIdParam = new OracleParameter("inlastmoduserid", userId);
            var trialOnlyParam = new OracleParameter("intrialonly", trialOnly);
            var refundAmountOutputParam = new OracleParameter("outrefundamt", OracleDbType.Decimal, ParameterDirection.Output);
            var refundTransactionIdOutputParam = new OracleParameter("outrefundtxnid", OracleDbType.Int32, ParameterDirection.Output);
            var trialResultOutputParam = new OracleParameter("outtrialresults", OracleDbType.Clob, ParameterDirection.Output);
            var createOkParam = new OracleParameter("outcreatedok", OracleDbType.Int32, ParameterDirection.Output);
            var refundAmountParam = new OracleParameter("inrefundamt", election.ElectionAmount);

            var parameters = new object[]
            {
                enrollmentDateParam, electionDateParam, userIdParam, trialOnlyParam,
                refundAmountOutputParam, refundTransactionIdOutputParam,
                trialResultOutputParam, createOkParam, refundAmountParam
            };

            var sql = @"
                        begin
                          -- Call the procedure
                          sp_espp_create_refund(inenrollmentid => :inenrollmentid,
                                                inelectiondate => :inelectiondate,
                                                inlastmoduserid => :inlastmoduserid,
                                                intrialonly => :intrialonly,
                                                outrefundamt => :outrefundamt,
                                                outrefundtxnid => :outrefundtxnid,
                                                outtrialresults => :outtrialresults,
                                                outcreatedok => :outcreatedok,
                                                inrefundamt => :inrefundamt);
                        end;";



            context.Database.ExecuteSqlCommand(sql, parameters);

            var results = new Dictionary<string, decimal>();
            results.Add("CreatedOK", createOkParam.Value.ToInt());
            results.Add("RefundAmount", refundAmountOutputParam.Value.ToDecimal());
            results.Add("RefundTaxnId", refundTransactionIdOutputParam.Value.ToInt());
            return results;
        }

        [Trace]
        public ISaveResult DeleteElection(int enrollmentId, DateTime electionDate, char electionType)
        {


            var enrollmentIDParam = new OracleParameter("InEnrollmentID", OracleDbType.Int32);
            enrollmentIDParam.Value = enrollmentId;

            var electionDateIdParam = new OracleParameter("InElectionDate", OracleDbType.Date);
            electionDateIdParam.Value = electionDate.Date;

            var electionTypeParam = new OracleParameter("InElectionType", OracleDbType.Char);
            electionTypeParam.Value = electionType;

            var errors = new OracleParameter("OutResults", OracleDbType.Varchar2, ParameterDirection.Output);
            errors.Size = 1000;

            var result = new SaveResult();
            var parameters = new object[] { enrollmentIDParam, electionDateIdParam, electionTypeParam, errors };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN pkg_espp_offeringPeriods.sp_espp_delete_election(" +
                                                   "InEnrollmentID => :enrollmentID, " +
                                                   "InElectionDate => :electionDate, " +
                                                   "InElectionType => :electionType," +
                                                   "OutResults => :OutResults);" +
                                                   "END;", parameters);

                if (errors.Value.ToString().Length > 0 && errors.Value.ToString() != "null")
                {
                    result.Errors.Add(errors.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error deleting Election");
                Log.Error(ex, "There was an error deleting Election");
                return errResult;
            }
            return result;

        }

        [Trace]
        public ISaveResult DeleteMidCycleElection(int enrollmentId, DateTime electionDate)
        {
            var result = new SaveResult();
            var election =
                context.ESPP_PAYROLL_ELECTIONS
                    .FirstOrDefault(x => x.ENROLLMENTID == enrollmentId && x.ASOFDATE == electionDate.Date);
            if (election == null)
            {
                result.Errors.Add("Unable to find the election to delete");
                Log.Error("Unable to find the election to delete");
                return result;
            }
            var electionEntity =
                context.ESPP_PAYROLL_ELECTIONS.Where(x => x.ENROLLMENTID == enrollmentId && x.ASOFDATE == electionDate.Date);

            if (election.REFUNDTXNID > 0)
            {
                var refundTransaction =
                    context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.EMPLOYEETRANSACTIONID == election.REFUNDTXNID.Value);
                context.ESPP_EMPLOYEE_TRANSACTIONS.RemoveRange(refundTransaction);
            }

            if (election.WITHDRAW == "Y")
            {
                var enrollment =
                    context.ESPP_EMPLOYEE_ENROLLMENTS.Where(
                        x => x.ENROLLMENTID == enrollmentId && x.ENROLLMENTSTATUS == "N");
                context.ESPP_EMPLOYEE_ENROLLMENTS.RemoveRange(enrollment);

                var currentEnrollment =
                    context.ESPP_EMPLOYEE_ENROLLMENTS.FirstOrDefault(
                        x => x.ENROLLMENTID == enrollmentId && x.ENROLLMENTSTATUS == "Y");
                if (currentEnrollment != null) currentEnrollment.WITHDRAWDATE = null;
            }
            context.ESPP_PAYROLL_ELECTIONS.RemoveRange(electionEntity);

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("There was an error deleting election.");
                Log.Error(ex, "There was an error deleting election.");
                return result;
            }
            return result;
        }

        [Trace]
        public ISaveResult AddMidCyleElection(int offeringPeriodId, int enrollmentPeriodId, int enrollmentId, ESPPElection election)
        {
            throw new NotImplementedException();
        }

        [Trace]
        public ESPPEligibilityOptions GetEsppEligibilityOptions(int companyId)
        {
            var esppEligibilityOptions = new ESPPEligibilityOptions();
            var DistrictList = new List<Dictionary<int, string>>();
            var DistrictEntities = context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 22);
            foreach (var district in DistrictEntities.ToList())
            {
                var item = new Dictionary<int, string> { { district.LOOKUPID.ToInt(), district.VALUE } };
                DistrictList.Add(item);
            }
            esppEligibilityOptions.District = DistrictList;

            var StateList = new List<Dictionary<int, string>>();
            var StateEntities = context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 1);
            foreach (var state in StateEntities.ToList())
            {
                var item = new Dictionary<int, string> { { state.LOOKUPID.ToInt(), state.VALUE } };
                StateList.Add(item);
            }
            esppEligibilityOptions.State = StateList;

            var CountryList = new List<Dictionary<int, string>>();
            var CountryEntities = context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 6);
            foreach (var country in CountryEntities.ToList())
            {
                var item = new Dictionary<int, string> { { country.LOOKUPID.ToInt(), country.VALUE } };
                CountryList.Add(item);
            }
            esppEligibilityOptions.Country = CountryList;

            var UserAuthenticationList = new List<Dictionary<int, string>>();
            var UserAuthenticationEntities = context.EMS_COMPANY_AUTH.Where(x => x.COMPANYID == companyId);
            if (!UserAuthenticationEntities.Any())
            {
                var item = new Dictionary<int, string> { { 1, null } };
                UserAuthenticationList.Add(item);
                item = new Dictionary<int, string> { { 2, null } };
                UserAuthenticationList.Add(item);
                item = new Dictionary<int, string> { { 3, null } };
                UserAuthenticationList.Add(item);
                item = new Dictionary<int, string> { { 4, null } };
                UserAuthenticationList.Add(item);
            }
            else
            {
                var entity = UserAuthenticationEntities.FirstOrDefault();
                if (entity != null)
                {
                    if (entity.AUTH1LABEL != null)
                    {
                        var item = new Dictionary<int, string> { { 1, entity.AUTH1DATATYPE.ToLower() == "date" ? entity.AUTH1LABEL + "(" + entity.AUTH1DATAFORMAT + ")" : entity.AUTH1LABEL } };
                        UserAuthenticationList.Add(item);
                    }
                    if (entity.AUTH2LABEL != null)
                    {
                        var item = new Dictionary<int, string> { { 2, entity.AUTH2DATATYPE.ToLower() == "date" ? entity.AUTH2LABEL + "(" + entity.AUTH2DATAFORMAT + ")" : entity.AUTH2LABEL } };
                        UserAuthenticationList.Add(item);
                    }
                    if (entity.AUTH3LABEL != null)
                    {
                        var item = new Dictionary<int, string> { { 3, entity.AUTH3DATATYPE.ToLower() == "date" ? entity.AUTH3LABEL + "(" + entity.AUTH3DATAFORMAT + ")" : entity.AUTH3LABEL } };
                        UserAuthenticationList.Add(item);
                    }
                    if (entity.AUTH4LABEL != null)
                    {
                        var item = new Dictionary<int, string> { { 4, entity.AUTH4DATATYPE != null && entity.AUTH4DATATYPE.ToLower() == "date" ? entity.AUTH4LABEL + "(" + entity.AUTH4DATAFORMAT + ")" : entity.AUTH4LABEL } };
                        UserAuthenticationList.Add(item);
                    }
                }
            }
            esppEligibilityOptions.UserAuthenticationFields = UserAuthenticationList;

            return esppEligibilityOptions;
        }

        /// <summary>
        /// add a new espp eligibility
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="eligibility"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult AddEligibility(int companyId, int userId, ESPPEligibility eligibility)
        {
            return PersistEligbility(companyId, userId, eligibility, true);
        }


        /// <summary>
        /// update espp eligibility
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="eligibility"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult UpdateEligibilty(int companyId, int userId, ESPPEligibility eligibility)
        {
            return PersistEligbility(companyId, userId, eligibility, false);
        }

        /// <summary>
        /// delete espp eligibility
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="eligibilityId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteEligibilty(int companyId, int eligibilityId)
        {

            var companyIdParam = new OracleParameter("InCompanyId", OracleDbType.Int32);
            companyIdParam.Value = companyId;
            var eligibilityIdParam = new OracleParameter("InEligibilityId", OracleDbType.Int32);
            eligibilityIdParam.Value = eligibilityId;

            var result = new SaveResult();
            var parameters = new object[] { companyIdParam, eligibilityIdParam };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN pkg_espp_eligibility.sp_espp_delete_eligibilities(" +
                                                   "InCompanyId => :InCompanyId, " +
                                                   "InEligibilityId => :InEligibilityId);" +
                                                   "END;", parameters);
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error deleting Eligibilty");
                Log.Error(ex, "There was an error deleting Eligibilty");
                return errResult;
            }
            return result;

        }
        /// <summary>
        /// delete espp eligibility
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="eligibilityId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteEligibiltyOld(int companyId, int eligibilityId)
        {
            var result = new SaveResult();

            var entity =
                context.ESPP_ELIGIBILITIES.FirstOrDefault(x =>
                    x.COMPANYID == companyId && x.ELIGIBILITYID == eligibilityId);

            if (entity == null)
            {
                result.Errors.Add("Unable to find the the espp eligibility to delete.");
                Log.Error("Unable to find the the espp eligibility to delete.");
                return result;
            }
            context.ESPP_ELIGIBILITIES.Remove(entity);
            try
            {
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting espp eligibility with id {EligibilityId}", eligibilityId);
                result.Errors.Add("There was an error deleting espp eligibility.");
            }
            return result;
        }

        [Trace]
        public int CountContributions(int companyId, int purchasePeriodId, Dictionary<string, List<string>> filters = null)
        {
            var goodContributionTypes = new List<string>()
            {
                "CONTRIB",
                "EECONTRIB",
                "BALCREDIT",
                "FRCTNRESID",
                "LIMITRESID"
            };
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();
            predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.COMPANYID == companyId &&
                                           x.PURCHASEPERIODID == purchasePeriodId &&
                                           goodContributionTypes.Contains(x.TRANSACTIONTYPECODE));

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.ESPP_EMPLOYEE_TRANSACTIONS.AsExpandable().Where(predicate).Count();
            return count;

        }

        [Trace]
        private Expression<Func<ESPP_EMPLOYEE_TRANSACTION, bool>> BuildFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();
            if (filters != null)
            {
                foreach (var i in filters)
                {
                    var searchItem = i.Value.FirstOrDefault();
                    switch (i.Key)
                    {
                        case "displayName":
                            predicate = predicate.And(x =>
                                x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem) ||
                                x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem));
                            break;
                        case "equityHolderCode":
                            predicate = predicate.And(x =>
                                x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem.ToLower()));
                            break;
                        case "amount":
                            var searchItem1 = searchItem.ToDecimal();
                            predicate = predicate.And(x => x.TRANSACTIONAMOUNTUS == searchItem1);
                            break;
                        case "transactionType":
                            var searchItems = filters["transactionType"].ToList();
                            var translator = new ESPPEnumTranslator();
                            var codes = new List<string>();
                            if (searchItems.Count > 0)
                            {
                                foreach (var item in searchItems)
                                {
                                    var code = translator.TranslatESPPEmployeeTransactionType(
                                        item.GetValueFromDescription<ESPPEmployeeTransactionType>());
                                    codes.Add(code);
                                }
                                predicate = predicate.And(x => codes.Contains(x.TRANSACTIONTYPECODE));
                            }
                            break;
                        case "contributionDate":
                            if (filters["contributionDate"][0] != null)
                            {
                                var startDate = filters["contributionDate"][0].ToDateTime();
                                predicate = predicate.And(x => x.TRANSACTIONDATE >= startDate);
                            }
                            if (filters["contributionDate"][1] != null)
                            {
                                var endDate = filters["contributionDate"][1].ToDateTime();
                                predicate = predicate.And(x => x.TRANSACTIONDATE <= endDate);
                            }
                            break;
                    }
                }


            }
            return predicate;
        }

        [Trace]
        public List<ESPPContribution> GetPurchasePeriodContributions(int companyId, int purchasePeriodId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var goodContributionTypes = new List<string>()
            {
                "CONTRIB",
                "EECONTRIB",
                "BALCREDIT",
                "FRCTNRESID",
                "LIMITRESID"//,"TOREFUND"
            };
            var contributions = new List<ESPPContribution>();
            var translator = new ESPPEnumTranslator();

            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();
            predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.COMPANYID == companyId &&
                                      x.PURCHASEPERIODID == purchasePeriodId &&
                                      goodContributionTypes.Contains(x.TRANSACTIONTYPECODE));
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
                if (filters.ContainsKey("payrollSiteId") && filters["payrollSiteId"].Count > 0)
                {
                    var searchItem = filters["payrollSiteId"].FirstOrDefault();
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PAYROLL_SITE_ID(x.EMS_EQUITYHOLDER.BS__EMS_COMPANY.COMPANYID, x.EMS_EQUITYHOLDER.EQUITYHOLDERID).Contains(searchItem));
                }
            }

            bool isMultiCurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);

            var entities =
                context.ESPP_EMPLOYEE_TRANSACTIONS.AsExpandable().Where(predicate).Select(x => new
                {
                    Id = x.EMPLOYEETRANSACTIONID,
                    TransactionAmount = x.TRANSACTIONAMOUNTUS,
                    TransactionDate = x.TRANSACTIONDATE,
                    ContributionType = x.CONTRIBUTIONTYPE,
                    TransactionTypeCode = x.TRANSACTIONTYPECODE,
                    PurchasePeriodId = x.PURCHASEPERIODID,
                    EquityHolderId = x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    LastModifiedDate = x.LASTMODDATETIME,
                    PayrollSiteId = OracleFunctions.F_WRAP_PAYROLL_SITE_ID(x.EMS_EQUITYHOLDER.BS__EMS_COMPANY.COMPANYID, x.EMS_EQUITYHOLDER.EQUITYHOLDERID),
                    ContributionAmountInput = isMultiCurrencyEnabled ? (x.FOREIGNCONTRIBUTIONAMOUNT ?? 0) : 0,
                    CurrencyExchangeRate = isMultiCurrencyEnabled ? (x.EXCHANGERATE ?? 0) : 0,
                    ContributionCurrency = isMultiCurrencyEnabled ? x.FOREIGNCONTRIBUTIONCURRENCY : null
                }).Sort(GetSort(sortColumn), sortDescending);
            var materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            foreach (var entity in materialized)
            {
                var contribution = new ESPPContribution();
                contribution.Id = entity.Id.ToInt();
                contribution.Amount = entity.TransactionAmount;
                contribution.ContributionDate = entity.TransactionDate;
                if (entity.TransactionTypeCode == "EECONTRIB" && entity.ContributionType != null)
                {
                    contribution.EsppContributionType = translator.TranslateESPPContributionType(entity.ContributionType);
                }
                contribution.TransactionType = translator.TranslatESPPEmployeeTransactionType(entity.TransactionTypeCode);
                contribution.PurchasePeriodId = entity.PurchasePeriodId.ToInt();
                contribution.DisplayName = !String.IsNullOrEmpty(entity.OwnerName) ? entity.OwnerName : entity.LastName + "," + entity.FirstName;
                contribution.EquityHolderCode = entity.EquityHolderCode;
                contribution.PayrollSiteId = entity.PayrollSiteId;
                contribution.LastModifiedDate = entity.LastModifiedDate;
                contribution.ContributionAmountInput = entity.ContributionAmountInput;
                contribution.CurrencyExchangeRate = entity.CurrencyExchangeRate;
                contribution.ContributionCurrency = entity.ContributionCurrency;

                contributions.Add(contribution);
            }
            return contributions;


        }

        [Trace]
        private string GetSort(string sortCol)
        {
            if (sortCol == "equityHolder.equityHolderCode") return "LastName";
            if (sortCol == "contributionDate") return "TransactionDate";
            if (sortCol == "esppContributionType") return "ContributionType";
            if (sortCol == "amount") return "TransactionAmount";
            if (sortCol == "payrollSiteId") return "PayrollSiteId";
            return "LastName";
        }

        [Trace]
        public ISaveResult SavePurchasePeriodContribution(int companyId, ESPPContribution contribution, int userId)
        {
            return PersistContribution(companyId, contribution, contribution.Id == 0, userId);
        }

        [Trace]
        public ISaveResult DeletePurchasePeriodContribution(int companyId, int transactionId)
        {
            using (Log.CreateContext(cb => cb.WithProperty("TransactionId", transactionId)))
            {
                var result = new SaveResult();
                var goodTransactionCode = new List<string> { "PURCHASE", "TOREFUND", "TOREFUNDF", "TOREFUNDL", "LIMITRESID" };

                var entity = context.ESPP_EMPLOYEE_TRANSACTIONS.FirstOrDefault(x =>
                    x.EMPLOYEETRANSACTIONID == transactionId &&
                    x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.COMPANYID == companyId);

                if (entity == null)
                {
                    Log.Debug("Could not find the record to delete.");
                    result.Errors.Add("Could not find the record to delete.");
                    return result;
                }

                var nextOfferingPeriod = context.ESPP_OFFERING_PERIODS
                    .Where(op => op.COMPANYID == companyId && op.OFFERINGPERIODID > entity.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID)
                    .OrderBy(op => op.OFFERINGPERIODID)
                    .FirstOrDefault();

                if (nextOfferingPeriod == null)
                {
                    Log.Debug("No next offering period found.");
                    result.Errors.Add("No next offering period found.");
                    return result;
                }

                bool isResidualUsedInNextPeriod = context.ESPP_EMPLOYEE_TRANSACTIONS
                    .Any(eet => eet.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID == nextOfferingPeriod.OFFERINGPERIODID &&
                                eet.TRANSACTIONTYPECODE == "FRCTNRESID" &&
                                eet.PURCHASEID.HasValue);

                bool isCarryforwardUsedInNextPeriod = context.ESPP_EMPLOYEE_TRANSACTIONS
                    .Any(eet => eet.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID == nextOfferingPeriod.OFFERINGPERIODID &&
                                eet.TRANSACTIONTYPECODE == "BALCREDIT" &&
                                eet.PURCHASEID.HasValue);

                if ((entity.TRANSACTIONTYPECODE == "FRCTNRESID" && isResidualUsedInNextPeriod) ||
                    (entity.TRANSACTIONTYPECODE == "BALCREDIT" && isCarryforwardUsedInNextPeriod))
                {
                    Log.Debug("Cannot delete residual or carryforward that has been used in the next offering period.");
                    result.Errors.Add("Cannot delete residual or carryforward that has been used in the next offering period.");
                    return result;
                }

                var maxEmployeeTransactionId = context.ESPP_EMPLOYEE_TRANSACTIONS
                    .Where(eet => eet.EQUITYHOLDERID == entity.EQUITYHOLDERID &&
                                   eet.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID == entity.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID &&
                                   eet.PURCHASEID.HasValue &&
                                   goodTransactionCode.Contains(eet.TRANSACTIONTYPECODE))
                    .Max(x => (int?)x.EMPLOYEETRANSACTIONID);

                var isEditable = (maxEmployeeTransactionId == null || transactionId > maxEmployeeTransactionId);

                if (!isEditable)
                {
                    Log.Debug("Cannot delete contributions that have already been used in a purchase. Delete the purchase and then delete the contributions.");
                    result.Errors.Add("Cannot delete contributions that have already been used in a purchase. Delete the purchase and then delete the contributions.");
                    return result;
                }

                try
                {
                    context.ESPP_EMPLOYEE_TRANSACTIONS.Remove(entity);
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"There was an error deleting contribution.");
                    result.Errors.Add("There was an error deleting contribution.");
                }

                return result;
            }
        }

        [Trace]
        private string GetSortforPurchases(string sortCol)
        {
            if (sortCol == "equityHolder.displayName") return "LastName";
            if (sortCol == "purchaseDate") return "PurchaseDate";
            if (sortCol == "totalContributionsCollected") return "TotalContributions";
            if (sortCol == "transactionShares") return "TransactionShares";
            if (sortCol == "purchasePrice") return "PurchasePrice";
            if (sortCol == "grantDate") return "GrantDate";
            if (sortCol == "grantDateFairMarketValue") return "GrantDateFairMarketValue";
            if (sortCol == "purchaseDateFmv") return "PurchaseDateFmv";
            if (sortCol == "purchaseTotal") return "Amount";
            if (sortCol == "valueAsOfGrantDate") return "ValueAsOfGrantDate";
            if (sortCol == "limitResidual") return "LimitResidual";
            if (sortCol == "fractionResidual") return "FractionResidual";
            return "LastName";
        }

        [Trace]
        private Expression<Func<ESPP_EMPLOYEE_TRANSACTION, bool>> BuildFilterPredicateForPurchases(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();
            if (filters != null)
            {
                if (filters.ContainsKey("equityHolder.displayName"))
                {
                    var searchItem = filters["equityHolder.displayName"].FirstOrDefault();
                    predicate =
                        predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem) || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem));
                }

                if (filters.ContainsKey("purchaseDate") && filters["purchaseDate"].Count == 2)
                {
                    if (filters["purchaseDate"][0] != "")
                    {
                        var startDate = filters["purchaseDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.TRANSACTIONDATE >= startDate);
                    }
                    if (filters["purchaseDate"][1] != "")
                    {
                        var endDate = filters["purchaseDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.TRANSACTIONDATE <= endDate);
                    }
                }
            }
            return predicate;
        }

        [Trace]
        public List<ESPPPurchase> GetPurchasePeriodPurchases(int companyId, int purchasePeriodId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "approved", bool sortDescending = true)
        {
            var purchases = new List<ESPPPurchase>();
            var typeCodes = new[] { "EECONTRIB", "BALCREDIT" };

            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();
            predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.COMPANYID == companyId && x.TRANSACTIONTYPECODE == "PURCHASE" && x.PURCHASEPERIODID == purchasePeriodId);
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicateForPurchases(filters);
                predicate = predicate.And(filterPredicate);
            }

            var entities =
                context.ESPP_EMPLOYEE_TRANSACTIONS.AsExpandable().Where(predicate).Select(x => new
                {
                    Id = x.EMPLOYEETRANSACTIONID,
                    EmployeeTransactionId = x.EMPLOYEETRANSACTIONID,
                    PurchasePeriodId = x.PURCHASEPERIODID,
                    OfferingPeriodId = x.ESPP_PURCHASE_PERIOD.OFFERINGPERIODID,
                    PlanId = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPPPLANID,
                    PurchaseId = x.PURCHASEID,
                    TransactionShares = x.TRANSACTIONSHARES,
                    PurchasePrice = x.PURCHASEPRICE,
                    PurchaseDate = x.TRANSACTIONDATE,
                    Amount = x.TRANSACTIONAMOUNTUS,
                    PurchaseDateFmv = x.ESPP_PURCHASE.FMVONPURCHDATE,
                    EquityHolderId = x.EQUITYHOLDERID,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    TotalContributions = (decimal?)context.ESPP_EMPLOYEE_TRANSACTIONS.Where(y => y.PURCHASEPERIODID == x.PURCHASEPERIODID && y.EQUITYHOLDERID == x.EQUITYHOLDERID && typeCodes.Contains(y.TRANSACTIONTYPECODE)).Sum(y => y.TRANSACTIONAMOUNTUS),
                    Enrollments = context.ESPP_EMPLOYEE_ENROLLMENTS.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.PURCHASEPERIODID == purchasePeriodId),
                    LimitResidual = (decimal?)context.ESPP_EMPLOYEE_TRANSACTIONS.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.PURCHASEPERIODID == purchasePeriodId && y.PURCHASEID == x.PURCHASEID && y.TRANSACTIONTYPECODE == "LIMITRESID").Sum(y => y.TRANSACTIONAMOUNTUS),
                    FractionResidual = (decimal?)context.ESPP_EMPLOYEE_TRANSACTIONS.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.PURCHASEPERIODID == purchasePeriodId && y.PURCHASEID == x.PURCHASEID && y.TRANSACTIONTYPECODE == "FRCTNRESID").Sum(y => y.TRANSACTIONAMOUNTUS),
                }).Sort(GetSortforPurchases(sortColumn), sortDescending);

            var materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            foreach (var entity in materialized)
            {
                var purchase = new ESPPPurchase();
                purchase.Id = entity.Id.ToInt();
                purchase.PurchaseId = entity.PurchaseId.ToInt();
                purchase.PurchasePeriodId = entity.PurchasePeriodId.ToInt();
                purchase.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                purchase.PlanId = entity.PlanId.ToInt();
                purchase.EquityHolder = new EquityHolder()
                {
                    Id = entity.EquityHolderId.ToInt(),
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    MiddleName = entity.MiddleName,
                    OwnerName = entity.OwnerName
                };
                purchase.PurchaseTotal = entity.Amount;
                purchase.PurchaseDate = entity.PurchaseDate;
                purchase.TransactionShares = entity.TransactionShares;
                purchase.PurchaseDateFmv = entity.PurchaseDateFmv;
                purchase.TotalContributionsCollected = entity.TotalContributions;
                purchase.PurchasePrice = entity.PurchasePrice;
                purchase.LimitResidual = entity.LimitResidual;
                purchase.FractionResidual = entity.FractionResidual;

                var esppEmployeeEnrollment = entity.Enrollments.ToList().OrderByDescending(y => y.ASOFDATE).FirstOrDefault();
                if (esppEmployeeEnrollment != null)
                {
                    purchase.GrantDate = esppEmployeeEnrollment.GRANTDATE;
                    purchase.GrantDateFairMarketValue = esppEmployeeEnrollment.FMVATGRANT;
                    purchase.ValueAsOfGrantDate = (decimal?)Math.Round(purchase.TransactionShares.ToDouble() * purchase.GrantDateFairMarketValue.ToDouble(), 2);
                }

                purchases.Add(purchase);
            }
            return purchases;
        }

        [Trace]
        public List<ESPPPurchase> GetPurchasePeriodMasterPurchases(int companyId)
        {
            var purchases = new List<ESPPPurchase>();

            var entities = (from et in context.ESPP_EMPLOYEE_TRANSACTIONS
                            join pp in context.ESPP_PURCHASE_PERIODS on et.PURCHASEPERIODID equals pp.PURCHASEPERIODID
                            join ee in context.ESPP_EMPLOYEE_ENROLLMENTS on et.EQUITYHOLDERID equals ee.EQUITYHOLDERID
                            join op in context.ESPP_OFFERING_PERIODS on ee.OFFERINGPERIODID equals op.OFFERINGPERIODID
                            join p in context.ESPP_PURCHASES on et.PURCHASEID equals p.PURCHASEID
                            join equ in context.EMS_EQUITYHOLDERS on et.EQUITYHOLDERID equals equ.EQUITYHOLDERID
                            where equ.COMPANYID == companyId && et.TRANSACTIONTYPECODE == "PURCHASE"
                            orderby p.MASTERPURCHASEID descending
                            select new { et.PURCHASEPERIODID, p }).Distinct().ToList();


            foreach (var entity in entities)
            {
                var purchase = new ESPPPurchase();
                purchase.PurchasePeriodId = entity.PURCHASEPERIODID.ToInt();
                purchase.PurchaseId = entity.p.PURCHASEID.ToInt();
                purchase.PurchaseDate = entity.p.PURCHASEDATE;
                purchase.MasterPurchaseId = entity.p.MASTERPURCHASEID.ToInt();
                purchases.Add(purchase);
            }
            return purchases;
        }

        [Trace]
        public Tuple<int, List<ESPPPurchase>> GetPurchasePeriodPurchasesWithSprocNew(int companyId, int userId, int purchasePeriodId, int includetemptable, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var purchases = new List<ESPPPurchase>();
            var count = 0;

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                BuildFilterPredicateForPurchasesListSp(filters, companyId, userId);
                count = GetPurchasesCountUsingProc(companyId, purchasePeriodId, includetemptable);

                var sort = ParsePurchasesSortColumn(sortColumn);
                purchases = GetPurchasesUsingProc(companyId, purchasePeriodId, page, pageSize, sort, sortDescending, includetemptable);
                var totalcontribs = context.Database.SqlQuery<decimal?>("SELECT sum(p.netcontrib) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();
                var adjcontrib = context.Database.SqlQuery<decimal?>("SELECT sum(p.adjcontrib) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();
                var adjshares = context.Database.SqlQuery<decimal?>("SELECT sum(p.adjshares) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();
                var limitres = context.Database.SqlQuery<decimal?>("SELECT sum(p.limitresid) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();
                var fracres = context.Database.SqlQuery<decimal?>("SELECT sum(p.fracresid) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();

                if (page == 1 && includetemptable == 1)
                {
                    ESPPPurchase p = new ESPPPurchase();
                    p.Approved = "Total";
                    p.LimitResidual = limitres;
                    p.Id = 0;
                    if (adjcontrib != null)
                        p.PurchaseTotal = (decimal)adjcontrib;
                    else
                        p.PurchaseTotal = 0;
                    p.TransactionShares = adjshares;
                    p.TotalContributionsCollected = totalcontribs;
                    p.FractionResidual = fracres;

                    purchases.Insert(0, p);

                }
            }
            var tuple = Tuple.Create(count, purchases);
            return tuple;
        }
        /// <summary>
        /// build filter predicate for SP
        /// </summary>
        [Trace]
        private void BuildFilterPredicateForPurchasesListSp(Dictionary<string, List<string>> filters, int companyId, int userId)
        {
            var filterGraph = new ReportFilterGraph
            {
                Filters = new List<ReportFilter>()
            };
            if (filters != null)
            {
                foreach (var i in filters)
                {
                    var searchItem = i.Value.FirstOrDefault();
                    var searchitem1 = searchItem.ToDecimal();
                    switch (i.Key)
                    {
                        case "approved":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "APPROVED",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "equityholderCode":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "EQUITYHOLDERCODE",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "displayName":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "DISPLAYNAME",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "payrollSiteId":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PAYROLLSITEID",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "purchaseDate":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "PURCHASEDATE", FilterType = FilterType.DateRange };
                                if (filters["purchaseDate"][0] != null && filters["purchaseDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["purchaseDate"][0].ToDateTime().ToString("d") });
                                if (filters["purchaseDate"][1] != null && filters["purchaseDate"][1] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["purchaseDate"][1].ToDateTime().ToString("d") });
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "totalContributionsCollected":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "CONTRIBUTIONS",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "transactionShares":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "TRANSACTIONSHARES",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "purchasePrice":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PURCHASEPRICE",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "grantDate":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "GRANTDATE", FilterType = FilterType.DateRange };
                                if (filters["grantDate"][0] != null && filters["grantDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["grantDate"][0].ToDateTime().ToString("d") });
                                if (filters["grantDate"][1] != null && filters["grantDate"][1] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["grantDate"][1].ToDateTime().ToString("d") });
                                filterGraph.Filters.Add(r);
                                break;
                            }
                        case "grantDateFairMarketValue":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "GRANTDATEFMV",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "purchaseDateFmv":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PURCHASEDATEFMV",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "purchaseTotal":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PURCHASETOTAL",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "valueAsOfGrantDate":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "VALUEASOFGRANTDATE",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "limitResidual":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "LIMITRESIDUAL",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "fractionResidual":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "FRACTIONRESIDUAL",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "carryForwardResidual":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "CARRYFORWARDRESIDUAL",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "settlementDate":
                            {
                                ReportFilter r = new ReportFilter
                                {
                                    FilterName = "SETTLEMENTDATE",
                                    FilterType = FilterType.DateRange
                                };
                                if (filters["settlementDate"][0] != null && filters["settlementDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem
                                    {
                                        Id = string.Empty,
                                        Value = filters["settlementDate"][0].ToDateTime().ToString("d")
                                    });
                                if (filters["settlementDate"][1] != null && filters["settlementDate"][1] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem
                                    {
                                        Id = string.Empty,
                                        Value = filters["settlementDate"][1].ToDateTime().ToString("d")
                                    });
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "masterPurchaseId":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "MASTERPURCHASEID",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "qualified423Plan":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "QUALIFIED423PLAN",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "payrollLocation":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PAYROLLLOCATION",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "prevCarryForward":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PREVCARRYFORWARD",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "currentContribUsed":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "CURRENTCONTRIBUSED",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                    }
                }
            }

            filterGraph.Filters.Add(new ReportFilter
            {
                FilterName = "USERID",
                FilterType = FilterType.Text,
                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = userId.ToString() } }
            });

            var restrictionFilter = context.EMS_EQUITYHOLDER_FILTERS
               .Include(x => x.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES)
               .Include(x => x.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES)
               .FirstOrDefault(x =>
                   x.COMPANYID == companyId &&
                   x.ISDELETED.ToUpper().Equals("N") &&
                   x.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS.Any(y => y.USERID == userId)
                   );

            if (restrictionFilter != null && restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES != null && restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Count > 0)
            {
                var staticFields = context.EMS_EQUITYHOLDER_FILTER_FIELDS
                    .Where(x => x.ISDELETED == "N")
                    .Select(x => new { ID = x.ID, FIELDTYPE = x.FIELDTYPE, FIELDSOURCEID = x.FIELDSOURCEID, FIELDNAME = x.FIELDNAME }).ToList();

                var staticFieldValues = restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES
                    .GroupBy(x => x.FIELDID)
                    .Select(g => new
                    {
                        Key = g.Key,
                        Value = g.Select(v => v.FIELDVALUEID).ToList(),
                        Field = staticFields.First(x => x.ID == g.Key)
                    });

                var countries = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId)
                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE, Description = a.DESCRIPTION }).ToList();

                foreach (var fieldValue in staticFieldValues)
                {
                    var field = staticFields.FirstOrDefault(x => x.ID == fieldValue.Key && x.FIELDSOURCEID == 6);
                    if (field is null)
                    {
                        var filterName = fieldValue.Field.FIELDNAME.ToUpper();
                        if (filterName == "BRANCH/LOCATION")
                        {
                            filterName = "BRANCH";
                        }
                        else if (filterName == "EXPERIENCE GROUP")
                        {
                            filterName = "EXPERIENCEGROUP";
                        }
                        else if (filterName == "TAX ENTITY CODE")
                        {
                            filterName = "TAXENTITYID";
                        }

                        switch (fieldValue.Field.FIELDTYPE)
                        {
                            case "LKU":
                                var categories = context.BS__LOOKUP_VALUES.Where(a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == fieldValue.Field.FIELDSOURCEID && fieldValue.Value.Any(z => z == a.LOOKUPID))
                                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE }).ToList();

                                categories.ForEach(category =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = filterName,
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = category.Value } }
                                    });
                                });
                                break;
                            case "TCE":
                                var taxEntityCodes = context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(a => fieldValue.Value.Any(z => z == a.TAXENTITYID))
                                    .Select(a => new { Value = a.TAXENTITYID }).ToList();

                                taxEntityCodes.ForEach(taxEntityCode =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = filterName,
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = taxEntityCode.Value.ToString() } }
                                    });
                                });
                                break;
                        }
                    }
                    else
                    {
                        var selectCountries = countries.Where(c => fieldValue.Value.Exists(v => v == c.Key)).Select(x => new { x.Description, x.Value }).ToList();
                        var countryCodes = selectCountries.Select(c => c.Value).ToList();

                        switch (field.FIELDNAME)
                        {
                            case "Home Country":
                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "HOMECOUNTRYLOOKUPID",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Host Country":
                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "HOSTCOUNTRYLOOKUPID",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Work":
                                var locations = context.EMS_EQUITYHOLDER_LOCATIONS.Where(a => a.EMS_EQUITYHOLDER.COMPANYID == companyId && countryCodes.Contains(a.COUNTRYCODE) && a.LOCATIONTYPECODE == "W")
                                    .Select(a => a.COUNTRYCODE).ToList();
                                selectCountries = countries.Where(c => locations.Exists(v => v == c.Value)).Select(x => new { x.Description, x.Value }).ToList();

                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "WORK",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Residence":
                                locations = context.EMS_EQUITYHOLDER_LOCATIONS.Where(a => a.EMS_EQUITYHOLDER.COMPANYID == companyId && countryCodes.Contains(a.COUNTRYCODE) && a.LOCATIONTYPECODE == "R")
                                    .Select(a => a.COUNTRYCODE).ToList();
                                selectCountries = countries.Where(c => locations.Exists(v => v == c.Value)).Select(x => new { x.Description, x.Value }).ToList();

                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "RESIDENCE",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                        }
                    }
                }
            }
            SaveReportParameters(filterGraph);
        }

        [Trace]
        private string ParsePurchasesSortColumn(string sortCol)
        {
            switch (sortCol)
            {
                case "approved": return "APPROVED";
                case "displayName": return "DISPLAYNAME";
                case "purchaseDate": return "PURCHASEDATE";
                case "totalContributionsCollected": return "CONTRIBUTIONS";
                case "transactionShares": return "TRANSACTIONSHARES";
                case "purchasePrice": return "PURCHASEPRICE";
                case "grantDate": return "GRANTDATE";
                case "grantDateFairMarketValue": return "GRANTDATEFMV";
                case "purchaseDateFmv": return "PURCHASEDATEFMV";
                case "purchaseTotal": return "PURCHASETOTAL";
                case "valueAsOfGrantDate": return "VALUEASOFGRANTDATE";
                case "limitResidual": return "LIMITRESIDUAL";
                case "fractionResidual": return "FRACTIONRESIDUAL";
                case "carryForwardResidual": return "CARRYFORWARDRESIDUAL";
                case "equityholderCode": return "EQUITYHOLDERCODE";
                case "settlementDate": return "SETTLEMENTDATE";
                case "masterPurchaseId": return "MASTERPURCHASEID";
                case "qualified423Plan": return "QUALIFIED423PLAN";
                case "payrollSiteId": return "PAYROLLSITEID";
                case "payrollLocation": return "PAYROLLLOCATION";
                case "prevCarryForward": return "PREVCARRYFORWARD";
                case "currentContribUsed": return "CURRENTCONTRIBUSED";
                default: return "APPROVED";
            }
        }

        [Trace]
        private int GetPurchasesCountUsingProc(int companyId, int purchasePeriodId, int includetemptable)
        {

            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inpurchaseperiodid", purchasePeriodId);
            var p3 = new OracleParameter("inincludetemptable", includetemptable);
            var p4 = new OracleParameter("outcount", OracleDbType.Int32, ParameterDirection.Output);

            var parameters = new object[] { p1, p2, p3, p4 };
            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.sp_espp_get_purchases_count(incompanyid => :incompanyid,
                                             inpurchaseperiodid => :inpurchaseperiodid,
                                             inincludetemptable => :inincludetemptable,
                                             outcount => :outcount);
                        END;";
            var result = 0;
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                result = p4.Value.ToInt();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get the total number of purchases");
            }
            return result;
        }

        [Trace]
        private List<ESPPPurchase> GetPurchasesUsingProc(int companyId, int purchasePeriodId, int page, int pageSize, string sort, bool sortDescending, int includetemptable)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inpurchaseperiodid", purchasePeriodId);
            var p3 = new OracleParameter("insortcol", sort);
            var p4 = new OracleParameter("insortdir", sortDescending ? "desc" : "asc");
            var p5 = new OracleParameter("inpage", page);
            var p6 = new OracleParameter("inpagesize", pageSize);
            var p7 = new OracleParameter("inincludetemptable", includetemptable);
            var p8 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8 };
            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.sp_espp_get_purchases_list(incompanyid => :incompanyid,
                                             inpurchaseperiodid => :inpurchaseperiodid,
                                             insortcol => :insortcol,
                                             insortdir => :insortdir,
                                             inpage => :inpage,
                                             inpagesize => :inpagesize,
                                             inincludetemptable => :inincludetemptable,
                                             or_cur => :or_cur);
                        END;";
            var result = new List<ESPPPurchase>();
            try
            {
                result = context.Database.SqlQuery<ESPPPurchase>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
            }
            return result;
        }

        [Trace]
        public ISaveResult SavePurchase(int companyId, int planId, int offeringPeriodId, int purchasePeriodId, DateTime purchaseDate, decimal purchasePrice, int userId, int isTrial, DateTime? settlementDate, int[] equityholderIds)
        {
            var result = new SaveResult();
            var selectedPurchase = 0;

            using (var conn = context.Database.Connection)
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {

                            var sql1 = @"declare xx clob; begin dbms_lob.createtemporary(xx, false, 0); :tempclob := xx; end;";
                            var pp1 = new OracleParameter { ParameterName = "tempclob", OracleDbType = OracleDbType.Clob, Direction = ParameterDirection.Output };
                            cmd.CommandText = sql1;
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add(pp1);
                            cmd.ExecuteNonQuery();
                            var tempClob = (OracleClob)pp1.Value;


                            if (equityholderIds != null && equityholderIds.Length > 0)
                            {
                                selectedPurchase = 1;
                                // xml stuff
                                var xmlParameters = equityholderIds.Select(a => new XmlParameter<int> { KeyValue = a }).ToList();
                                var xmlSerializer = new XmlSerializer(xmlParameters.GetType(), new XmlRootAttribute("table"));
                                var xmlWriterSettings =
                                    new XmlWriterSettings
                                    {
                                        Encoding = new UnicodeEncoding(!BitConverter.IsLittleEndian, false),
                                        Indent = false,
                                        NewLineHandling = NewLineHandling.None,
                                        OmitXmlDeclaration = true
                                    };

                                using (var memoryStream = new MemoryStream())
                                {
                                    using (var xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings))
                                    {
                                        xmlSerializer.Serialize(xmlWriter, xmlParameters);
                                        var byteArray = memoryStream.ToArray();
                                        tempClob.Write(byteArray, 0, byteArray.Length);
                                    }
                                }
                            }

                            if (purchasePrice == null || purchasePrice == 0)
                            {
                                purchasePrice = 0;
                            }
                            var p0 = new OracleParameter("inplanid", planId);
                            var p1 = new OracleParameter();
                            if (purchasePrice == 0)
                            {
                                p1 = new OracleParameter("inshareprice", DBNull.Value);
                            }
                            else
                            {
                                p1 = new OracleParameter("inshareprice", purchasePrice);
                            }
                            var p2 = new OracleParameter("inofferingperiodid", offeringPeriodId);
                            var p3 = new OracleParameter("inpurchaseperiodid", purchasePeriodId);
                            var p4 = new OracleParameter("inpurchasedate", purchaseDate);
                            var p5 = new OracleParameter("inlastmoduserid", userId);
                            var p6 = new OracleParameter("inistrial", isTrial);
                            var p7 = new OracleParameter("insettlementdate", settlementDate);
                            var p8 = new OracleParameter("inselectiveprocess", selectedPurchase);
                            var p9 = new OracleParameter { ParameterName = "inequityholderids", Value = tempClob, OracleDbType = OracleDbType.Clob };
                            var p10 = new OracleParameter("outtrialresults", OracleDbType.Clob);
                            var p11 = new OracleParameter("outpricecnt", OracleDbType.Int32);
                            var p12 = new OracleParameter("outsingleprice", OracleDbType.Decimal);
                            var p13 = new OracleParameter("OutResult", OracleDbType.Varchar2, ParameterDirection.Output);
                            p13.Size = 1000;

                            var parameters = new object[] { p0, p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13 };
                            var sql = @"begin sp_ems_espp_gen_purchase(inplanid => :inplanid,
                                       inshareprice => :inshareprice,
                                       inofferingperiodid => :inofferingperiodid,
                                       inpurchaseperiodid => :inpurchaseperiodid,
                                       inpurchasedate => :inpurchasedate,
                                       inlastmoduserid => :inlastmoduserid,
                                       inistrial => :inistrial,
                                       insettlementdate => :insettlementdate,
                                       inselectiveprocess => :inselectiveprocess,
                                       inequityholderids => :inequityholderids,
                                       outtrialresults => :outtrialresults,
                                       outpricecnt => :outpricecnt,
                                       outsingleprice => :outsingleprice,
                                       outresult => :outresult);
                                        end; ";
                            try
                            {
                                sql1 = @"truncate table ESPP_PURCHASE_WT";
                                cmd.CommandText = sql1;
                                cmd.CommandType = CommandType.Text;
                                cmd.ExecuteNonQuery();

                                //context.Database.Truncate("ESPP_PURCHASE_WT");
                                cmd.CommandText = sql;
                                cmd.CommandType = CommandType.Text;
                                cmd.Parameters.Clear();
                                cmd.Parameters.Add(p0);
                                cmd.Parameters.Add(p1);
                                cmd.Parameters.Add(p2);
                                cmd.Parameters.Add(p3);
                                cmd.Parameters.Add(p4);
                                cmd.Parameters.Add(p5);

                                cmd.Parameters.Add(p6);
                                cmd.Parameters.Add(p7);
                                cmd.Parameters.Add(p8);
                                cmd.Parameters.Add(p9);
                                cmd.Parameters.Add(p10);

                                cmd.Parameters.Add(p11);
                                cmd.Parameters.Add(p12);
                                cmd.Parameters.Add(p13);

                                cmd.ExecuteNonQuery();
                                //context.Database.ExecuteSqlCommand(sql, parameters);
                                if (p13.Value.ToString().Length > 0 && p13.Value.ToString() != "null")
                                {
                                    result.Messages.Add(p13.Value.ToString());
                                    Log.Information("{MethodName}: {Msg}", nameof(SavePurchase), p13.Value.ToString());
                                }
                                result.RecordsChanged = p11.Value.ToInt();
                                Log.Information("{MethodName}: {PurchaseCount} purchases saved in purchase period {PurchasePeriodId}", nameof(SavePurchase), result.RecordsChanged, purchasePeriodId);
                            }
                            catch (Exception ex)
                            {
                                var errResult = new SaveResult();
                                errResult.Errors.Add("There was an error creating a purchase");
                                Log.Error(ex, "There was an error creating a purchase");
                                return errResult;
                            }
                            trans.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        Log.Error(ex, "There was an error creating a purchase");
                        result.AddError("There was an error creating a purchase");
                        return result;
                    }

                }
            }

            return result;
        }

        [Trace]
        public Tuple<int, List<ESPPPurchase>> PreviewPurchase(int companyId, int planId, int offeringPeriodId, int purchasePeriodId, DateTime purchaseDate, decimal purchasePrice,
            int userId, int isTrial, DateTime? settlementDate, DateTime? availableForSaleDate, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            if (purchasePrice == null || purchasePrice == 0)
            {
                purchasePrice = 0;
            }

            ISaveResult result = new SaveResult();
            var purchases = new List<ESPPPurchase>();
            var count = 0;
            var inselectiveprocess = 0;
            Tuple<int, List<ESPPPurchase>> tuple;
            using (var ctx = context.Database.Connection)
            {
                ctx.Open();

                var p0 = new OracleParameter("inplanid", planId);
                var p1 = new OracleParameter();
                if (purchasePrice == 0)
                {
                    p1 = new OracleParameter("inshareprice", DBNull.Value);
                }
                else
                {
                    p1 = new OracleParameter("inshareprice", purchasePrice);
                }
                var p2 = new OracleParameter("inofferingperiodid", offeringPeriodId);
                var p3 = new OracleParameter("inpurchaseperiodid", purchasePeriodId);
                var p4 = new OracleParameter("inpurchasedate", purchaseDate);
                var p5 = new OracleParameter("inlastmoduserid", userId);
                var p6 = new OracleParameter("inistrial", isTrial);
                var p7 = new OracleParameter("insettlementDate", settlementDate);
                var p8 = new OracleParameter("inavailableforsaleDate", availableForSaleDate);
                var p9 = new OracleParameter("inselectiveprocess", inselectiveprocess);
                var p10 = new OracleParameter("inequityholderids", OracleDbType.Clob);
                var p11 = new OracleParameter("outtrialresults", OracleDbType.Clob);
                var p12 = new OracleParameter("outpricecnt", OracleDbType.Int32);
                var p13 = new OracleParameter("outsingleprice", OracleDbType.Int32);
                var p14 = new OracleParameter("OutResult", OracleDbType.Varchar2, ParameterDirection.Output);
                p14.Size = 1000;



                var parameters = new object[] { p0, p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14 };
                var sql = @"begin sp_ems_espp_gen_purchase(
                        inplanid => :inplanid,
                        inshareprice => :inshareprice,
                        inofferingperiodid => :inofferingperiodid,
                        inpurchaseperiodid => :inpurchaseperiodid,
                        inpurchasedate => :inpurchasedate,
                        inlastmoduserid => :inlastmoduserid,
                        inistrial => :inistrial,
                        insettlementdate => :insettlementDate,
                        inavailableforsaleDate => :inavailableforsaleDate,
                        inselectiveprocess => :inselectiveprocess,
                        inequityholderids => :inequityholderids,
                        outtrialresults => :outtrialresults,
                        outpricecnt => :outpricecnt,
                        outsingleprice => :outsingleprice,
                        OutResult => :OutResult);
                    end; ";

                context.Database.Truncate("ESPP_PURCHASE_WT");
                context.Database.ExecuteSqlCommand(sql, parameters);
                //tuple = GetPurchasePeriodPurchasesWithSprocNew(companyId, purchasePeriodId, pageSize, page,filters, sortColumn, sortDescending);
                BuildFilterPredicateForPurchasesListSp(filters, companyId, userId);
                count = GetPurchasesCountUsingProc(companyId, purchasePeriodId, 1);

                var sort = ParsePurchasesSortColumn(sortColumn);
                purchases = GetPurchasesUsingProc(companyId, purchasePeriodId, page, pageSize, sort, sortDescending, 1);
                string s = ((Oracle.ManagedDataAccess.Types.OracleClob)p11.Value).Value;
                var totalcontribs = context.Database.SqlQuery<decimal?>("SELECT sum(p.netcontrib) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();
                var adjcontrib = context.Database.SqlQuery<decimal?>("SELECT sum(p.adjcontrib) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();
                var adjshares = context.Database.SqlQuery<decimal?>("SELECT sum(p.adjshares) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();
                var limitres = context.Database.SqlQuery<decimal?>("SELECT sum(p.limitresid) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();
                var fracres = context.Database.SqlQuery<decimal?>("SELECT sum(p.fracresid) FROM EMS_TempPurchasePreview p where  purchaseperiodid = " + purchasePeriodId).FirstOrDefault();

                if (page == 1)
                {
                    ESPPPurchase p = new ESPPPurchase();
                    p.Approved = "Total";
                    p.LimitResidual = limitres;
                    p.OfferingPeriodId = offeringPeriodId;
                    p.Id = 0;
                    if (adjcontrib != null)
                        p.PurchaseTotal = (decimal)adjcontrib;
                    else
                        p.PurchaseTotal = 0;
                    p.TransactionShares = adjshares;
                    p.TotalContributionsCollected = totalcontribs;
                    p.FractionResidual = fracres;

                    purchases.Insert(0, p);

                }
                context.Database.Truncate("ESPP_PURCHASE_WT");
                tuple = Tuple.Create(count, purchases);
            }

            Log.Information("{MethodName}: {PurchaseCount} purchases generated in purchase period {PurchasePeriodId}", nameof(PreviewPurchase), tuple.Item1, purchasePeriodId);
            return tuple;

        }

        [Trace]
        private string GetFieldValue(string xmlString, string fieldName)
        {
            XDocument xdoc = XDocument.Parse(xmlString);
            return (string)(
                from el in xdoc.Descendants("Field")
                where (string)el.Element("Name") == fieldName
                select el.Element("Value")).FirstOrDefault();
        }

        [Trace]
        public ISaveResult UndoActivateOfferingPeriod(int companyId, int offeringPeriodId)
        {
            var p0 = new OracleParameter("inopid", offeringPeriodId);

            var result = new SaveResult();
            var parameters = new object[] { p0 };

            var sql = @"begin  sp_espp_undo_activate_op(inopid => :inopid); end; ";
            try
            {
                var entity = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.ESPP_PURCHASE_PERIOD.OFFERINGPERIODID == offeringPeriodId && x.TRANSACTIONTYPECODE == "PURCHASE").FirstOrDefault();
                if (entity != null)
                {
                    var errResult = new SaveResult();
                    errResult.Errors.Add("Cannot undo activation for an Offering period for which Purchases have occurred");
                    Log.Error("Cannot undo activation for an Offering period for which Purchases have occurred");
                    return errResult;
                }
                else
                {

                    context.Database.ExecuteSqlCommand(sql, parameters);
                }
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error in the Undo Activation process");
                Log.Error(ex, "There was an error in the Undo Activation process");
                return errResult;
            }
            return result;
        }

        [Trace]
        private ISaveResult UndoAutomaticActivation(int inActivationID, int? inEquityHolderId)
        {
            var p0 = new OracleParameter("InActivationID", inActivationID);
            var p1 = new OracleParameter("InEquityHolderID", inEquityHolderId);

            var result = new SaveResult();
            var parameters = new object[] { p0, p1 };

            var sql = @"begin  SP_ESPP_UNDO_AUTO_ACTIVATE(InActivationID => :inActivationID, InEquityHolderID => :inEquityHolderID); end; ";
            try
            {

                context.Database.ExecuteSqlCommand(sql, parameters);

            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error in the Automatic Undo Activation process");
                Log.Error(ex, "There was an error in the Automatic Undo Activation process");
                return errResult;
            }
            return result;
        }

        [Trace]
        public ISaveResult setGrantDateMVForEnrollments(int inOfferingPeriodId)
        {
            var result = new SaveResult();

            var p0 = new OracleParameter("InOfferingPeriodID", inOfferingPeriodId);
            var parameters = new object[] { p0 };
            var sql = @"begin  pkg_espp_offeringPeriods.sp_set_grantDate_FMV(InOfferingPeriodID => :InOfferingPeriodID);  end; ";
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error when setting the grant date and grant date FMV for enrollments");
                Log.Error(ex, "There was an error when setting the grant date and grant date FMV for enrollments");
                return errResult;
            }

            return result;

        }

        [Trace]
        public ISaveResult updateResidualSettingToPlan(int inOfferingPeriodId)
        {
            var result = new SaveResult();

            var p0 = new OracleParameter("InOfferingPeriodID", inOfferingPeriodId);
            var parameters = new object[] { p0 };
            var sql = @"begin  pkg_espp_offeringPeriods.sp_update_residual_ToPlan(InOfferingPeriodID => :InOfferingPeriodID);  end; ";
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error when setting the residual setting for enrollments");
                Log.Error(ex, "There was an error when setting the residual setting for enrollments");
                return errResult;
            }

            return result;

        }


        [Trace]
        private void truncateEsppXmlParams()
        {
            context.Database.ExecuteSqlCommand("DELETE FROM ESPP_XML_PARAMS");
        }

        [Trace]
        private void InsertEsppXmlParams(int eqhId)
        {
            var sql = new StringBuilder();
            sql.AppendLine("insert into ESPP_XML_PARAMS (paramcode, paramid) values ('grantee',:PARAMID) ");
            var paramId = new OracleParameter("PARAMID", OracleDbType.Decimal, ParameterDirection.Input) { Value = eqhId };
            context.Database.ExecuteSqlCommand(sql.ToString(), paramId);
        }

        [Trace]
        private SaveResult ActivateOfferingPeriod(int inFromOpId, int inActivateOpId, string inRollFwdType, string inTrialOnly, int inInclude, int inWithdraw, int userId, List<EquityHolder> equityholders = null)
        {
            var result = new SaveResult();

            var entity = context.ESPP_ACTIVATEOP_WT.Where(x => x.ACTIVATEOPID == inActivateOpId);
            if (entity != null)
            {
                context.ESPP_ACTIVATEOP_WT.RemoveRange(entity);
                context.SaveChanges();
            }

            var p0 = new OracleParameter("infromopid", inFromOpId);
            var p1 = new OracleParameter("inactivateopid", inActivateOpId);
            var p2 = new OracleParameter("inrollfwd_type", inRollFwdType); //'FMV' = Grant Dates & FMVs, 'RO' = Residuals Only, 'ER' = Enrollments & Residuals
            var p3 = new OracleParameter("intrialonly", "T"); // T - for Trial
            var p4 = new OracleParameter("ininclude", inInclude); //1 = Include ALL Participants, 2 = Exclude PPTs that are in ESPP_XML_PARAMS, 3 = Include PPTs that are in ESPP_XML_PARAMS
            var p5 = new OracleParameter("inwithdraw", inWithdraw);
            var p6 = new OracleParameter("inlastmoduserid", userId);
            var p7 = new OracleParameter("outcntnew", OracleDbType.Int32);
            var parameters = new object[] { p0, p1, p2, p3, p4, p5, p6, p7 };

            var sql = @"begin  sp_espp_activate_op(infromopid => :infromopid,
                                                inactivateopid => :inactivateopid,
                                                inrollfwd_type => :inrollfwd_type,
                                                intrialonly => :intrialonly,
                                                ininclude => :ininclude,
                                                inwithdraw => :inwithdraw,
                                                inlastmoduserid => :inlastmoduserid,
                                                outcntnew => :outcntnew);
                                                    end; ";
            try
            {
                truncateEsppXmlParams();
                if (equityholders != null)
                {
                    foreach (var eqh in equityholders)
                    {
                        InsertEsppXmlParams(eqh.EquityHolderId);
                    }
                }
                context.Database.ExecuteSqlCommand(sql, parameters);

                if (inTrialOnly != "T")
                {
                    p3.Value = "N";
                    context.Database.ExecuteSqlCommand(sql, parameters);
                }
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error in the Activation process");
                Log.Error(ex, "There was an error in the Activation process");
                return errResult;
            }

            return result;
        }

        [Trace]
        public ISaveResult SaveActivateOfferingPeriod(int inFromOpId, int inActivateOpId, string inRollFwdType, int inInclude, int inWithdraw, int userId, List<EquityHolder> equityholders = null)
        {
            var result = new SaveResult();
            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                result = ActivateOfferingPeriod(inFromOpId, inActivateOpId, inRollFwdType, "N", inInclude, inWithdraw, userId, equityholders);
                ctx.Close();
            }
            return result;
        }

        [Trace]
        public Tuple<int, List<ESPPActivationResult>> PreviewActivationResult(int inFromOpId, int inActivateOpId, string inRollFwdType, int inInclude, int inWithdraw, int userId, int pageSize, int page, List<EquityHolder> equityholders = null)
        {
            Tuple<int, List<ESPPActivationResult>> tuple;

            var result = new SaveResult();
            var act = new List<ESPPActivationResult>();

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                result = ActivateOfferingPeriod(inFromOpId, inActivateOpId, inRollFwdType, "T", inInclude, inWithdraw, userId, equityholders);
                var predicate = PredicateBuilder.True<ESPP_ACTIVATEOP_WT>();

                predicate = predicate.And(x => x.ACTIVATEOPID == inActivateOpId);

                if (inRollFwdType == "RO")
                {
                    var entities = context.ESPP_ACTIVATEOP_WT.AsExpandable().Where(predicate).GroupBy(x => x.INFO.Substring(x.INFO.IndexOf("RO, "))).Select(x => new
                    {
                        info = x.Key,
                        cnt = x.Count()
                    }).OrderBy(x => x.info);
                    result.RecordsChanged = entities.Count();

                    var materialized = entities.ToList();
                    if (pageSize != 0)
                    {
                        materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
                    }

                    foreach (var entity in materialized)
                    {
                        if (!entity.info.Contains("New") && !entity.info.Contains("Update"))
                        {
                            var actresult = new ESPPActivationResult();
                            actresult.Cnt = entity.cnt;
                            actresult.Desc = entity.info.Replace("RO,", "").Replace("ER ,", "").Replace("Enrollment", "").Replace("FMV, ", "");
                            act.Add(actresult);
                        }
                    }
                }
                else if (inRollFwdType == "FMV")
                {
                    var entities = context.ESPP_ACTIVATEOP_WT.AsExpandable().Where(predicate).GroupBy(x => x.INFO.Substring(x.INFO.IndexOf("FMV:"))).Select(x => new
                    {
                        info = x.Key,
                        cnt = x.Count()
                    }).OrderBy(x => x.info);
                    result.RecordsChanged = entities.Count();
                    var materialized = entities.ToList();
                    if (pageSize != 0)
                    {
                        materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
                    }
                    foreach (var entity in materialized)
                    {
                        if (!entity.info.Contains("New") && !entity.info.Contains("Update"))
                        {
                            var actresult = new ESPPActivationResult();
                            actresult.Cnt = entity.cnt;
                            actresult.Desc = entity.info.Replace("RO,", "").Replace("ER ,", "").Replace("Enrollment", "").Replace("FMV, ", "");
                            act.Add(actresult);
                        }
                    }
                }
                else
                {
                    var entities = context.ESPP_ACTIVATEOP_WT.AsExpandable().Where(predicate).GroupBy(x => x.INFO.Substring(0, x.INFO.IndexOf(", EnrollmentNr:") >= 0 ? x.INFO.IndexOf(", EnrollmentNr:") : x.INFO.Length)).Select(x => new
                    {
                        info = x.Key,
                        cnt = x.Count()
                    }).OrderBy(x => x.info);
                    result.RecordsChanged = entities.Count();
                    var materialized = entities.ToList();
                    if (pageSize != 0)
                    {
                        materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
                    }
                    foreach (var entity in materialized)
                    {
                        var actresult = new ESPPActivationResult();
                        actresult.Cnt = entity.cnt;
                        actresult.Desc = entity.info.Replace("ER , ", "").Replace("Enrollment", "").Replace("FMV, ", "");
                        act.Add(actresult);
                    }
                }

                var delentity = context.ESPP_ACTIVATEOP_WT.Where(x => x.ACTIVATEOPID == inActivateOpId);
                if (delentity != null)
                {
                    context.ESPP_ACTIVATEOP_WT.RemoveRange(delentity);
                    context.SaveChanges();
                }
                ctx.Close();
            }
            tuple = Tuple.Create(result.RecordsChanged, act);

            return tuple;
        }

        [Trace]
        public Tuple<int, List<ESPPActivationRefund>> PreviewActivationRefund(int inFromOpId, int inActivateOpId, string inRollFwdType, int inInclude, int inWithdraw, int userId, int pageSize, int page, List<EquityHolder> equityholders = null)
        {
            Tuple<int, List<ESPPActivationRefund>> tuple;

            var result = new SaveResult();
            var act = new List<ESPPActivationRefund>();

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                result = ActivateOfferingPeriod(inFromOpId, inActivateOpId, inRollFwdType, "T", inInclude, inWithdraw, userId, equityholders);

                var predicate = PredicateBuilder.True<ESPP_ACTIVATEOP_WT>();
                predicate = predicate.And(x => x.ACTIVATEOPID == inActivateOpId && x.TRANSACTIONTYPE == "TOREFUND");

                result.RecordsChanged = context.ESPP_ACTIVATEOP_WT.AsExpandable().Where(predicate).Count();

                var entities = context.ESPP_ACTIVATEOP_WT.AsExpandable().Where(predicate).Select(x => new
                {
                    opid = x.ACTIVATEOPID,
                    transtype = x.TRANSACTIONTYPE,
                    name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                    eqhcode = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID).Select(y => y.EQUITYHOLDERCODE).FirstOrDefault(),
                    residualamt = x.AMOUNT
                }).OrderBy(x => x.name);
                var materialized = entities.ToList();
                if (pageSize != 0)
                {
                    materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
                }
                foreach (var entity in materialized)
                {
                    var actrefund = new ESPPActivationRefund();

                    actrefund.Name = entity.name;
                    actrefund.EquityholderCode = entity.eqhcode;
                    actrefund.ResidualAmt = entity.residualamt;
                    act.Add(actrefund);
                }
                var delentity = context.ESPP_ACTIVATEOP_WT.Where(x => x.ACTIVATEOPID == inActivateOpId);
                if (delentity != null)
                {
                    context.ESPP_ACTIVATEOP_WT.RemoveRange(delentity);
                    context.SaveChanges();
                }
                ctx.Close();
            }
            tuple = Tuple.Create(result.RecordsChanged, act);
            return tuple;
        }

        [Trace]
        public List<ESPPOfferingPeriod> GetOfferingPeriodsListForActivation(int offeringPeriodId)
        {
            var offeringperiod = context.ESPP_OFFERING_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId).FirstOrDefault();
            var OPs = new List<ESPPOfferingPeriod>();
            if (offeringperiod != null)
            {
                var entities = context.ESPP_OFFERING_PERIODS.Where(x => x.ESPPPLANID == offeringperiod.ESPPPLANID
                                                                   && x.OFFERINGBEGINDATE < offeringperiod.OFFERINGBEGINDATE).OrderByDescending(x => x.OFFERINGBEGINDATE);
                foreach (var entity in entities)
                {
                    var op = new ESPPOfferingPeriod();
                    op.OfferingPeriodID = entity.OFFERINGPERIODID.ToInt();
                    op.OfferingPeriodNumber = context.Database.SqlQuery<string>("select pkg_espp_utilities.f_get_op_from_to_dates_str(:inofferingperiodid,'DA') from dual", entity.OFFERINGPERIODID.ToInt()).FirstOrDefault();
                    OPs.Add(op);
                }
            }

            return OPs;
        }

        [Trace]
        public int GetAvailableShares(int planId, DateTime purchaseDate)
        {
            var p0 = new OracleParameter("InPlanID", planId);
            var p1 = new OracleParameter("InPurchaseDate", purchaseDate);
            var parameters = new object[] { p0, p1 };
            int shares = context.Database.SqlQuery<int>("select  F_ESPP_GET_AVAIL_SHARES(:InPlanID, :InPurchaseDate) from dual", parameters).FirstOrDefault();
            return shares;
        }

        [Trace]
        public bool AreResidualsUsedInNextPurchase(int purchasePeriodId)
        {
            var p0 = new OracleParameter("InPurchasePeriodID", purchasePeriodId);
            var parameters = new object[] { p0 };
            string areResidualsUsed = context.Database.SqlQuery<string>("select PKG_ESPP_OFFERINGPERIODS.F_ESPP_HAS_RESID_USEDNEXTPP(:InPurchasePeriodID) from dual", parameters).FirstOrDefault();
            if (areResidualsUsed == "Y") return true;
            return false;
        }

        [Trace]
        public DateTime? GetFiscalCalendarYear(int offeringPeriodId, DateTime purchaseDate)
        {
            var p0 = new OracleParameter("InOfferingPeriodId", offeringPeriodId);
            var p1 = new OracleParameter("InPurchaseDate", purchaseDate);
            var p2 = new OracleParameter("OutStartDate", OracleDbType.Date, ParameterDirection.Output);
            var p3 = new OracleParameter("OutEndDate", OracleDbType.Date, ParameterDirection.Output);

            var parameters = new object[] { p0, p1, p2, p3 };
            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.get_AnnualLimitDates(InOfferingPeriodId => :InOfferingPeriodId, InPurchaseDate => :InPurchaseDate,
                                             OutStartDate => :OutStartDate, OutEndDate => :OutEndDate);
                        END;";
            DateTime? result = null;


            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                result = p2.Value.ToDateTime();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get the fiscal / calendar year for purchase");
            }

            return result;
        }

        [Trace]
        public ISaveResult SaveIndividualPurchase(int companyId, ESPPPurchase purchase, int userId)
        {
            var p0 = new OracleParameter("intxnid", purchase.Id);
            var p1 = new OracleParameter("inequityholderid", purchase.EquityHolder.Id);
            var p2 = new OracleParameter("inppid", purchase.PurchasePeriodId);
            var p3 = new OracleParameter("intxndate", purchase.PurchaseDate);
            var p4 = new OracleParameter("intxnamt", purchase.PurchaseTotal);
            var p5 = new OracleParameter("inshares", purchase.TransactionShares);
            var p6 = new OracleParameter("inpurchaseprice", purchase.PurchasePrice);
            var p7 = new OracleParameter("inavailcash", purchase.TotalContributionsCollected);
            var p8 = new OracleParameter("inlastmoduserid", userId);

            var result = new SaveResult();
            var parameters = new object[] { p0, p1, p2, p3, p4, p5, p6, p7, p8 };
            var sql = @"begin pkg_espp_utilities.sp_espp_add_update_purchtxn(intxnid => :intxnid,
                                                 inequityholderid => :inequityholderid,
                                                 inppid => :inppid,
                                                 intxndate => :intxndate,
                                                 intxnamt => :intxnamt,
                                                 inshares => :inshares,
                                                 inpurchaseprice => :inpurchaseprice,
                                                 inavailcash => :inavailcash,
                                                 inlastmoduserid => :inlastmoduserid);end; ";
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating a purchase");
                Log.Error(ex, "There was an error creating a purchase");
                return errResult;
            }
            return result;
        }

        /*This method is not used anymore when deleting selected purchase transactions from Diablo UI.  But leaving this method here,  just in case it is called from somewhere else.*/
        [Trace]
        public ISaveResult DeletePurchase(int companyId, int transactionId, int userId)
        {

            var result = new SaveResult();

            var p0 = new OracleParameter("InTransactionId", transactionId);
            var p1 = new OracleParameter("InUserId", userId);
            var p2 = new OracleParameter("outError", OracleDbType.Varchar2, ParameterDirection.Output);
            p2.Size = 1000;
            var parameters = new object[] { p0, p1, p2 };

            var sql = @"begin  SP_ESPP_UNDO_PURCHASE_ACTIVATE(InTransactionId => :InTransactionId,
                                                InUserId => :InUserId,
                                                outError => :outError);
                                                    end; ";
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                if (p2.Value.ToString().Length > 0 && p2.Value.ToString() != "null")
                {
                    result.Warnings.Add(p2.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error in the delete purchase process");
                Log.Error(ex, "There was an error in the delete purchase process");
                return errResult;
            }

            return result;
        }

        /* This method is called when few purchase transactions are chosen for deletion in Diablo UI in the purchases list page.
         */
        [Trace]
        public ISaveResult DeletePurchaseBatch(int[] purchaseTransactionIds, int userId)
        {
            var result = new SaveResult();

            using (var conn = context.Database.Connection)
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {

                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {

                            var sql = @"declare xx clob; begin dbms_lob.createtemporary(xx, false, 0); :tempclob := xx; end;";
                            var p0 = new OracleParameter { ParameterName = "tempclob", OracleDbType = OracleDbType.Clob, Direction = ParameterDirection.Output };
                            cmd.CommandText = sql;
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add(p0);
                            cmd.ExecuteNonQuery();


                            var tempClob = (OracleClob)p0.Value;

                            //xml stuff
                            var xmlParameters = purchaseTransactionIds.Select(a => new XmlParameter<int> { KeyValue = a }).ToList();
                            var xmlSerializer = new XmlSerializer(xmlParameters.GetType(), new XmlRootAttribute("table"));
                            var xmlWriterSettings =
                                new XmlWriterSettings
                                {
                                    Encoding = new UnicodeEncoding(!BitConverter.IsLittleEndian, false),
                                    Indent = false,
                                    NewLineHandling = NewLineHandling.None,
                                    OmitXmlDeclaration = true
                                };

                            using (var memoryStream = new MemoryStream())
                            {
                                using (var xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings))
                                {
                                    xmlSerializer.Serialize(xmlWriter, xmlParameters);
                                    var byteArray = memoryStream.ToArray();
                                    tempClob.Write(byteArray, 0, byteArray.Length);
                                }
                            }


                            sql = @"pkg_espp_offeringPeriods.sp_del_purchaseTransactions";

                            p0 = new OracleParameter { ParameterName = "inPurchaseTransactionIds", Value = tempClob, OracleDbType = OracleDbType.Clob };
                            var p1 = new OracleParameter("inUserId", userId);
                            var p2 = new OracleParameter
                            {
                                ParameterName = "outresults",
                                Direction = ParameterDirection.Output,
                                OracleDbType = OracleDbType.Clob
                            };
                            var p3 = new OracleParameter
                            {
                                ParameterName = "deletecount",
                                OracleDbType = OracleDbType.Int32,
                                Direction = ParameterDirection.Output
                            };

                            var parameters = new object[] { p0, p1, p2, p3 };
                            cmd.CommandText = sql;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddRange(parameters);
                            cmd.ExecuteNonQuery();

                            if (((OracleClob)p2.Value)?.Value != null)
                            {
                                if (!((OracleClob)p2.Value).Value.Equals("success")) result.Warnings.Add(((OracleClob)p2.Value).Value);
                            }
                            result.RecordsChanged = (p3.Value ?? 0).ToInt();

                            trans.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        Log.Error(ex, "Unable to delete purchase transactions");
                        result.AddError("Unable to delete purchase transactions");
                        return result;
                    }

                }
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteEntirePurchase(int companyId, int purchasePeriodId, int userId)
        {
            var result = new SaveResult();

            var p0 = new OracleParameter("InPurchasePeriodId", purchasePeriodId);
            var p1 = new OracleParameter("InUserId", userId);
            var p2 = new OracleParameter("outError", OracleDbType.Varchar2, ParameterDirection.Output);
            p2.Size = 1000;
            var parameters = new object[] { p0, p1, p2 };

            var sql = @"begin  SP_ESPP_UNDO_PURCHASE_ACTIVATE(InPurchasePeriodId => :InPurchasePeriodId,                                               
                                                InUserId => :InUserId,
                                                outError => :outError);
                                                    end; ";
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                if (p2.Value.ToString().Length > 0 && p2.Value.ToString() != "null")
                {
                    result.Errors.Add(p2.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error in the delete purchase process");
                Log.Error(ex, "There was an error in the delete purchase process");
                return errResult;
            }


            return result;
        }


        //Reverting back to old code for checkin.  The below method should be made private and should be called if OK to delete.

        [Trace]
        private ISaveResult DeletePurchase_old(int companyId, int transactionId, int userId)
        {
            var result = new SaveResult();

            var resultStr = OkToDeletePurchase(transactionId);
            var typeCodes = new[] { "PURCHASE", "FRCTNRESID", "LIMITRESID" };
            if (resultStr == "OK")
            {
                using (var trans = context.Database.BeginTransaction())
                {
                    // update the purcahse total
                    var purchaseId =
                    context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.EMPLOYEETRANSACTIONID == transactionId)
                        .Select(x => x.PURCHASEID).FirstOrDefault();

                    var purchSum = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(
                        x => x.PURCHASEID == purchaseId && x.EMPLOYEETRANSACTIONID == transactionId &&
                             typeCodes.Contains(x.TRANSACTIONTYPECODE)).Select(x => new
                             {
                                 x.TRANSACTIONAMOUNTUS
                             }).Sum(x => x.TRANSACTIONAMOUNTUS);

                    var entity =
                        context.ESPP_PURCHASES.FirstOrDefault(x => x.PURCHASEID == purchaseId);
                    if (entity != null)
                    {
                        entity.TOTALCASHCONTRIBUTION = entity.TOTALCASHCONTRIBUTION - purchSum;
                    }
                    else
                    {
                        var errResult = new SaveResult();
                        errResult.Warnings.Add("Cannot Delete this Purchase transaction. No purchase found.");
                        Log.Error("Cannot Delete this Purchase transaction. No purchase found");
                        return errResult;
                    }

                    typeCodes = new[] { "FRCTNRESID", "LIMITRESID", "TOREFUNDF", "TOREFUNDL" };

                    // delete purchase residuals
                    purchaseId = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.EMPLOYEETRANSACTIONID == transactionId && x.TRANSACTIONTYPECODE == "PURCHASE").Select(x => x.PURCHASEID).FirstOrDefault();
                    var equityholderId = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.EMPLOYEETRANSACTIONID == transactionId && x.TRANSACTIONTYPECODE == "PURCHASE").Select(x => x.EQUITYHOLDERID).FirstOrDefault();
                    var deleteEntity = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(
                        x => x.EQUITYHOLDERID == equityholderId &&
                            x.PURCHASEID == purchaseId &&
                            typeCodes.Contains(x.TRANSACTIONTYPECODE));
                    context.ESPP_EMPLOYEE_TRANSACTIONS.RemoveRange(deleteEntity);

                    // delete key
                    var p0 = new OracleParameter("intablename", "ESPP_EMPLOYEE_TRANSACTION");
                    var p1 = new OracleParameter("inrefcolname", "EMPLOYEETRANSACTIONID");
                    var p2 = new OracleParameter("InKeyValue", transactionId.ToString());
                    var p3 = new OracleParameter("InUserID", userId);

                    var parameters = new object[] { p0, p1, p2, p3 };
                    var sql = @"begin pkg_ems_delete_by_key.main(intablename => :intablename,
                             inrefcolname => :inrefcolname,
                             inkeyvalue => :inkeyvalue,
                             inuserid => :inuserid);end; ";
                    try
                    {
                        context.Database.ExecuteSqlCommand(sql, parameters);
                        context.SaveChanges();
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        var errResult = new SaveResult();
                        errResult.Warnings.Add("There was an error deleting a transaction");
                        Log.Error(ex, "There was an error deleting a transaction");
                        return errResult;
                    }
                }

            }
            else
            {
                var errResult = new SaveResult();
                errResult.Warnings.Add(resultStr);
                Log.Error("Cannot Delete this Purchase transaction. There is an issue with {ResultStr}", resultStr);
                return errResult;
            }

            return result;
        }

        [Trace]
        private string OkToDeleteContributions(int purchasePeriodId)
        {
            var returnstr = "OK";
            //Check if there are any transactions with "PURCHASE', 'REFUND', "FRCTNRESID" for the purchaseperiod
            var goodTransactionCode = new List<string> { "PURCHASE", "REFUND", "FRCTNRESID", "BALCREDIT" };
            var transactions = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x =>
                x.PURCHASEPERIODID == purchasePeriodId && goodTransactionCode.Contains(x.TRANSACTIONTYPECODE)).ToList();


            if (transactions.Any())
            {
                returnstr = "Cannot delete contributions that has already been used in a purchase. Delete the purchase and then delete the contributions.";
            }

            return returnstr;
        }

        [Trace]
        public ISaveResult DeleteAllContributions(int purchasePeriodId)
        {
            var result = new SaveResult();

            var resultStr = OkToDeleteContributions(purchasePeriodId);
            if (resultStr == "OK")
            {
                var PPIDParam = new OracleParameter("in_PPID", OracleDbType.Int32);
                PPIDParam.Value = purchasePeriodId;
                var parameters = new object[] { PPIDParam };
                try
                {
                    context.Database.ExecuteSqlCommand("BEGIN pkg_espp_purchaseperiod.sp_delete_contributions(" +
                                                       "in_PPID => :in_PPID);" +
                                                       "END;", parameters);
                }
                catch (Exception ex)
                {
                    var errResult = new SaveResult();
                    errResult.Errors.Add("There was an error deleting all contributions");
                    Log.Error(ex, "There was an error deleting all contributions");
                    return errResult;
                }
            }
            else
            {
                result.Errors.Add(resultStr);
                Log.Error("Deleting contributions not allowed: {ResultStr}", resultStr);
            }

            return result;
        }

        [Trace]
        private ISaveResult DeleteEntirePurchase_old(int companyId, int purchasePeriodId)
        {
            var result = new SaveResult();
            var resultStr = OkToDeleteEntirePurchase(purchasePeriodId);
            if (resultStr == "OK")
            {
                var deleteEntity = context.ESPP_PURCHASES.Where(x =>
                context.ESPP_EMPLOYEE_TRANSACTIONS.Where(y => y.PURCHASEPERIODID == purchasePeriodId).Select(y => y.PURCHASEID).Distinct().Contains(x.PURCHASEID)
                );
                context.ESPP_PURCHASES.RemoveRange(deleteEntity);
                context.SaveChanges();
            }
            else
            {
                result.Errors.Add(resultStr);
                Log.Error("Cannot Delete this Purchase transaction. {ResultStr}", resultStr);
            }
            return result;
        }

        [Trace]
        private string OkToDeleteEntirePurchase(int purchasePeriodId)
        {
            var returnstr = "";
            //   First, Select any Sales Dispositions that have this Purchase Lot, AND (1.19.2009)
            //   if there has been a BALDEBIT from this Purchase Period that came AFTER the Purchase, ie. the BALDEBIT consists of 
            //   the Residual from the Purchase.
            var entity_1 = (from pl in context.ESPP_SALE_DISP_PURCH_LOTS
                            from tr in context.ESPP_EMPLOYEE_TRANSACTIONS
                            from d in context.ESPP_DISPOSITIONS
                            where tr.PURCHASEPERIODID == purchasePeriodId && tr.PURCHASEID != null &&
                                  tr.EMPLOYEETRANSACTIONID == pl.EMPLOYEETRANSACTIONID &&
                                  pl.DISPOSITIONID == d.DISPOSITIONID
                            select new
                            {
                                dispositionNumber = d.DISPOSITIONNUMBER
                            }).ToList();
            var strDisp = "";
            var cnt = 1;
            foreach (var en in entity_1)
            {
                cnt++;
                if (cnt > 10)
                {
                    strDisp = strDisp + " ...... $";
                    break;
                }
                strDisp = strDisp + en.dispositionNumber + ",";
            }
            if (strDisp != "")
            {
                strDisp = "Cannot Delete, Shares from this Purchase are associated with a Sales Disposition:" + strDisp.Substring(0, strDisp.Length - 1) + "; ";
                returnstr = returnstr + strDisp;

            }

            var strBalDebit = "";
            cnt = 1;
            var entity = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.PURCHASEPERIODID == purchasePeriodId && x.TRANSACTIONTYPECODE == "PURCHASE").
                            Select(x => new { ppid = x.PURCHASEPERIODID, eqhid = x.EQUITYHOLDERID, eqhcode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE }).ToList();
            foreach (var en in entity)
            {
                var entity_2 = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.EQUITYHOLDERID == en.eqhid && x.TRANSACTIONTYPECODE == "BALDEBIT" && x.PURCHASEPERIODID == en.ppid)
                                .Select(x => x.TRANSACTIONDATE).ToList();
                if (entity_2.Any())
                {
                    cnt++;
                    if (cnt > 10)
                    {
                        strBalDebit = strBalDebit + "...... $";
                        break;
                    }
                    DateTime dt = entity_2.First().ToDateTime();
                    strBalDebit = strBalDebit + en.eqhcode + "(" + dt.ToString("MM/dd/yyyy") + ") ,";
                }
            }
            if (strBalDebit != "")
            {
                strBalDebit = "Cannot Delete, Monies from this Purchase were Rolled Forward on date:" + strBalDebit.Substring(0, strBalDebit.Length - 2) + "; ";
                returnstr = returnstr + strBalDebit;
            }
            if (returnstr == "")
                returnstr = "OK";
            return returnstr;
        }

        [Trace]
        private string OkToDeletePurchase(int transactionId)
        {
            var returnstr = "OK";
            //   First, Select any Sales Dispositions that have this Purchase Lot, AND (1.19.2009)
            //   if there has been a BALDEBIT from this Purchase Period that came AFTER the Purchase, ie. the BALDEBIT consists of 
            //   the Residual from the Purchase.
            var entity_1 = (from pl in context.ESPP_SALE_DISP_PURCH_LOTS
                            from tr in context.ESPP_EMPLOYEE_TRANSACTIONS
                            from d in context.ESPP_DISPOSITIONS
                            where tr.TRANSACTIONTYPECODE == "PURCHASE" &&
                                  tr.EMPLOYEETRANSACTIONID == transactionId &&
                                  tr.EMPLOYEETRANSACTIONID == pl.EMPLOYEETRANSACTIONID &&
                                  pl.DISPOSITIONID == d.DISPOSITIONID
                            select new
                            {
                                dispositionNumber = d.DISPOSITIONNUMBER
                            }).ToList();


            if (entity_1.Any())
            {
                returnstr = "SD:" + entity_1.FirstOrDefault().dispositionNumber;
            }
            else
            {
                var entity =
                    context.ESPP_EMPLOYEE_TRANSACTIONS.FirstOrDefault(x => x.EMPLOYEETRANSACTIONID == transactionId && x.TRANSACTIONTYPECODE == "PURCHASE");
                if (entity != null)
                {
                    var entity_2 = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.EQUITYHOLDERID == entity.EQUITYHOLDERID
                                                                                 && x.TRANSACTIONDATE >= entity.TRANSACTIONDATE && x.TRANSACTIONTYPECODE == "BALDEBIT"
                                                                                 && x.PURCHASEPERIODID == entity.PURCHASEPERIODID).Select(x => x.TRANSACTIONDATE).ToList();
                    if (entity_2.Any())
                    {
                        DateTime dt = entity_2.First().ToDateTime();
                        returnstr = "RF:" + dt.ToString("MM/dd/yyyy");
                    }

                }

            }

            return returnstr;
        }

        [Trace]
        public ISaveResult SaveEnrollmentPeriod(int companyId, int offeringPeriod, ESPPEnrollmentPeriod enrollmentPeriod)
        {
            return PersistEnrollmentPeriod(companyId, offeringPeriod, enrollmentPeriod);
        }

        [Trace]
        private List<ESPPOfferingPeriod> QueryEsppOfferingPeriods(Expression<Func<ESPP_OFFERING_PERIOD, bool>> predicate)
        {
            var offeringPeriods = new List<ESPPOfferingPeriod>();

            var currentDate = DateTime.Now.Date;
            var entities = context.ESPP_OFFERING_PERIODS.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.OFFERINGPERIODID,
                OfferingPeriodNumber = x.OFFERINGPERIODNUM,
                BeginDate = x.OFFERINGBEGINDATE,
                EndDate = x.OFFERINGENDDATE,
                Enrolled = x.ESPP_EMPLOYEE_ENROLLMENT.Count,
                ActiveEnrollmentPeriod = x.ESPP_ENROLLMENT_PERIOD.Any(y => y.ENROLLMENTBEGINDATE <= currentDate && y.ENROLLMENTENDDATE >= currentDate),
                ActivePurchasePeriod = x.ESPP_PURCHASE_PERIOD.Any(y => y.PERIODBEGINDATE <= currentDate && y.PERIODENDDATE >= currentDate),
                PlanName = x.ESPP_PLAN.ESPPPLANNAME,
                PlanId = x.ESPP_PLAN.ESPPPLANID
                ,
                ResetDate = x.RESETDATE

            });
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                var offeringPeriod = new ESPPOfferingPeriod();
                offeringPeriod.Id = entity.Id.ToInt();
                offeringPeriod.OfferingPeriodID = offeringPeriod.Id;
                offeringPeriod.OfferingPeriodNumber = entity.OfferingPeriodNumber;
                offeringPeriod.BeginDate = entity.BeginDate;
                offeringPeriod.EndDate = entity.EndDate;
                offeringPeriod.EnrolledCount = entity.Enrolled;

                if (entity.ResetDate == null)
                {
                    offeringPeriod.ActivePurchasePeriod = entity.ActivePurchasePeriod ? "Yes" : "No";
                    offeringPeriod.ActiveEnrollmentPeriod = entity.ActiveEnrollmentPeriod ? "Yes" : "No";
                }
                else
                {
                    offeringPeriod.ActiveEnrollmentPeriod = "No";
                    offeringPeriod.ActivePurchasePeriod = "No";
                }


                offeringPeriod.Plan = new ESPPSimplePlan();
                offeringPeriod.Plan.Id = entity.PlanId.ToInt();
                offeringPeriod.Plan.PlanName = entity.PlanName;
                offeringPeriod.ResetDate = entity.ResetDate;
                var result = context.Database.SqlQuery<int>("select toopid from espp_activation where activationtype = 'RESET' and  fromopid = " + offeringPeriod.Id).FirstOrDefault();
                if (result != 0)
                    offeringPeriod.ResetToOPNumber = context.Database.SqlQuery<string>("SELECT offeringperiodnum FROM espp_offering_period where offeringperiodid  =" + result).FirstOrDefault();
                if (offeringPeriod.EndDate < currentDate)
                {
                    offeringPeriod.Status = ESPPOfferingPeriodStatus.Ended;
                }
                if (entity.ResetDate != null)
                {
                    offeringPeriod.Status = ESPPOfferingPeriodStatus.Reset;
                }
                offeringPeriods.Add(offeringPeriod);
            }
            return offeringPeriods;
        }

        [Trace]
        private List<ESPPOfferingPeriod> QueryEsppOfferingPeriods_1(Expression<Func<ESPP_OFFERING_PERIOD, bool>> predicate, int companyId)
        {
            var offeringPeriods = new List<ESPPOfferingPeriod>();
            var currentDate = DateTime.Now.Date;
            bool isMultiCurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            var entities = context.ESPP_OFFERING_PERIODS.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.OFFERINGPERIODID,
                OfferingPeriodNumber = x.OFFERINGPERIODNUM,
                BeginDate = x.OFFERINGBEGINDATE,
                EndDate = x.OFFERINGENDDATE,
                Enrolled = x.ESPP_EMPLOYEE_ENROLLMENT.Count,
                ActiveEnrollmentPeriod = x.ESPP_ENROLLMENT_PERIOD.Any(y => y.ENROLLMENTBEGINDATE <= currentDate && y.ENROLLMENTENDDATE >= currentDate),
                ActivePurchasePeriod = x.ESPP_PURCHASE_PERIOD.Any(y => y.PERIODBEGINDATE <= currentDate && y.PERIODENDDATE >= currentDate),
                PlanId = x.ESPP_PLAN.ESPPPLANID, //Missnamed in Query
                EsppPlanId = x.ESPP_PLAN.ESPPPLANID, // Or misnamed everywhere else 
                FMVAtGrantDate = x.FAIRMARKETVALUEATGRANTDATE,
                DiscountRate = x.DISCOUNTRATE,
                UserCode1 = x.USERCODE1,
                UserCode2 = x.USERCODE2,
                OfferingDuration = x.OFFERINGDURATION,
                OfferingUnits = x.OFFERINGUNITS,
                PurchasePeriodDuration = x.PURCHASEDURATION,
                OfferingShareLimit = x.OFFERINGSHARELIMIT,
                PurchaseShareLimit = x.PURCHASESHARELIMIT,
                SingleContributionLimit = x.SINGLECONTRIBUTIONLIMIT,
                AggregateLimit = x.COMPANYLIMITPERPURCHASE,
                TotalCashContribLimit = x.TOTALCASHCONTRIBUTIONLIMIT,
                AnnualSharesLimit = x.ANNUALSHARESLIMIT,
                AnnualCashContributionLimit = x.ANNUALCASHCONTRIBUTIONLIMIT,
                CalendarFiscalYear = x.CALENDARFISCALYEAR,
                UseCertentForEligibility = x.USEEASIFORELIGIBILITY,
                RollForwardToNewOffering = x.ROLL_FORWARD_TO_NEW_OFFERING,
                TerminationContributionTreatment = x.TERM_CONTRIB_TREATMENT,
                GrantPackageCodeId = x.GRANTPACKAGECODEID,
                EffectiveDate = x.ESPP_PLAN.EFFECTIVEDATE,
                CeaseParticipationSelectionGroup = x.CEASE_PARTICIPATE_SEL_GROUP,
                SelectionGroup1Text = x.SEL_GROUP1_TEXT,
                SelectionGroup2Text = x.SEL_GROUP2_TEXT,
                SuspendInstructions = x.SEL_GROUP3_SUSPEND_TEXT,
                WithdrawInstructions = x.SEL_GROUP3_WITHDRAW_TEXT,
                AllowPercentContribution = x.ALLOW_PERCENT_CONTRIB,
                AllowAmountContribution = x.ALLOW_AMOUNT_CONTRIB,
                PercentContributionMin = x.PERCENT_CONTRIB_MIN,
                PercentContributionMax = x.PERCENT_CONTRIB_MAX,
                AmountContributionMin = x.AMOUNT_CONTRIB_MIN,
                AmountContributionMax = x.AMOUNT_CONTRIB_MAX,
                PayrollDeductionInstructions = x.PAYROLL_DEDUCT_ELEC_TEXT,
                LockoutDays = x.LOCKOUT_PRIOR_TO_PP_DAYS,
                LockoutPeriodInstructions = x.LOCKOUT_PERIOD_TEXT,
                AllowMidCycleIncreases = x.MID_CYCLE_INCREASE_ALLOWED,
                AllowMidCycleDecreases = x.MID_CYCLE_DECREASE_ALLOWED,
                AllowedMidCycleIncreasesCount = x.MID_CYCLE_INC_ALLOWED_TIMES,
                AllowedMidCycleDecreasesCount = x.MID_CYCLE_DEC_ALLOWED_TIMES,
                AllowedMidCycleChanges = x.MID_CYCLE_CHANGES_ALLOWED,
                AllowedMidCycleChangeCount = x.MID_CYCLE_CHNG_ALLOWED_TIMES,
                AllowWithdawls = x.WITHDRAWALSALLOWED,
                AllowLockoutWithdrawal = x.LOCKOUTPERIOD_ALLOWWITHDRAW,
                IncludeSuspendAsDecrease = x.INCL_SUSPEND_IN_DECREASE,
                WithdrawDays = x.SEL_GROUP4_WITHDRAW_DAYS,
                ResetDate = x.RESETDATE,
                RollforwardOn = x.ROLLFORWARDON,
                ApplyMidcycleChangeTo = x.APPLYMIDCYCLECHANGETO
                ,
                allowfractionalPenny = x.ALLOW_FRACTIONAL_PENNY_TRANS,
                ESPPSaleRestrictionEnabled = x.ESPP_SALE_RESTRICTION_ENABLED,
                ESPPSaleRestrictionTerminationEnabled = x.ESPP_RESTRICTION_TERM_ENABLED,
                ESPPSaleRestrictionDays = x.ESPP_SALE_RESTRICTION_DAYS,
                ESPPSaleRestrictionMonths = x.ESPP_SALE_RESTRICTION_MONTHS,
                ESPPSaleRestrictionYears = x.ESPP_SALE_RESTRICTION_YEARS,
                PlanSecurityCurrency = isMultiCurrencyEnabled ? x.ESPP_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null

            });
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                var offeringPeriod = new ESPPOfferingPeriod();
                offeringPeriod.Id = entity.Id.ToInt();
                offeringPeriod.OfferingPeriodID = offeringPeriod.Id;
                offeringPeriod.OfferingPeriodNumber = entity.OfferingPeriodNumber;
                offeringPeriod.BeginDate = entity.BeginDate;
                offeringPeriod.EndDate = entity.EndDate;
                offeringPeriod.ResetDate = entity.ResetDate;
                offeringPeriod.EnrolledCount = entity.Enrolled;
                offeringPeriod.ActiveEnrollmentPeriod = entity.ActiveEnrollmentPeriod ? "Yes" : "No";
                offeringPeriod.ActivePurchasePeriod = entity.ActivePurchasePeriod ? "Yes" : "No";
                offeringPeriod.FairMarketValueAtGrant = entity.FMVAtGrantDate;
                offeringPeriod.OfferingPeriodUserCode1 = entity.UserCode1;
                offeringPeriod.OfferingPeriodUserCode2 = entity.UserCode2;
                offeringPeriod.OfferingPeriodDuration = entity.OfferingDuration;
                offeringPeriod.OfferingPeriodUnits = entity.OfferingUnits;
                offeringPeriod.PurchasePeriodDuration = entity.PurchasePeriodDuration;
                offeringPeriod.RollForwardOn = entity.RollforwardOn;
                offeringPeriod.GrantPackeCodeId = entity.GrantPackageCodeId?.ToInt();
                offeringPeriod.PurchasesAndContributions = new ESPPOfferingPeriodPurchaseContributions
                {
                    DiscountRate = entity.DiscountRate,
                    TerminationContributionTreatment =
                        translator.TranslateTerminationContributionTreatment(entity.TerminationContributionTreatment),
                    OfferingShareLimit = entity.OfferingShareLimit,
                    PurchaseShareLimit = entity.PurchaseShareLimit,
                    PurchaseTotalCashLimit = entity.TotalCashContribLimit,
                    SingleCashContributionLimit = entity.SingleContributionLimit,
                    AggregateShareLimit = entity.AggregateLimit,
                    AnnualCashContributionLimit = entity.AnnualCashContributionLimit,
                    AnnualSharesLimit = entity.AnnualSharesLimit.ToInt(),
                    CalendarFiscalYear = entity.CalendarFiscalYear
                };
                offeringPeriod.ElectionSettings = new ElectionSettings
                {
                    AllowPercentBasedContributions = entity.AllowPercentContribution == "Y",
                    AllowAmountBasedContributions = entity.AllowAmountContribution == "Y",
                    MinimumPercentBasedContribution = entity.PercentContributionMin,
                    MaximumPercentBasedContribution = entity.PercentContributionMax,
                    MinimumAmountBasedContribution = entity.AmountContributionMin,
                    MaximumAmountBasedContribution = entity.AmountContributionMax,
                    PayrollDeductionsPortalInstuctions = entity.PayrollDeductionInstructions,
                    PurchasePeriodLockoutDays = entity.LockoutDays,
                    TotalIncreasesAllowed = (int?)entity.AllowedMidCycleIncreasesCount,
                    TotalDecreasesAllowed = (int?)entity.AllowedMidCycleDecreasesCount,
                    TotalChangesAllowed = (int?)entity.AllowedMidCycleChangeCount,
                    AllowWithdrawals = entity.AllowWithdawls == "Y",
                    AllowLockoutWithdrawal = entity.AllowLockoutWithdrawal == "Y",
                    IncSuspendAsDecrease = entity.IncludeSuspendAsDecrease == "Y",
                    LockoutPortalInstructions = entity.LockoutPeriodInstructions,
                    ApplyMidcycleChangeTo = entity.ApplyMidcycleChangeTo
                };
                offeringPeriod.ESPPSaleRestriction = new ESPPSaleRestriction()
                {
                    Enabled = entity.ESPPSaleRestrictionEnabled.ToBoolean(),
                    TerminationEnabled = entity.ESPPSaleRestrictionTerminationEnabled.ToBoolean(),
                    Days = entity.ESPPSaleRestrictionDays,
                    Months = entity.ESPPSaleRestrictionMonths,
                    Years = entity.ESPPSaleRestrictionYears
                };

                if (entity.AllowMidCycleIncreases != null && (entity.AllowMidCycleIncreases == "Y" || entity.AllowMidCycleIncreases == "N"))
                {
                    offeringPeriod.ElectionSettings.ShowIncAndDec = "Y";
                    offeringPeriod.ElectionSettings.MidcycleIncreases = translator.TranslatePlanMidCycleIncrease(entity.AllowMidCycleIncreases, entity.AllowedMidCycleIncreasesCount.ToInt());
                }

                if (entity.AllowMidCycleDecreases != null && (entity.AllowMidCycleDecreases == "Y" || entity.AllowMidCycleDecreases == "N"))
                {
                    offeringPeriod.ElectionSettings.ShowIncAndDec = "Y";
                    offeringPeriod.ElectionSettings.MidcycleDecreases = translator.TranslatePlanMidCycleDecrease(entity.AllowMidCycleDecreases, entity.AllowedMidCycleDecreasesCount.ToInt());
                }

                if (entity.AllowedMidCycleChanges != null && (entity.AllowedMidCycleChanges == "Y" || entity.AllowedMidCycleChanges == "N"))
                {
                    offeringPeriod.ElectionSettings.ShowIncAndDec = "N";
                    offeringPeriod.ElectionSettings.MidcycleChanges = translator.TranslatePlanMidCycleChange(entity.AllowedMidCycleChanges, entity.AllowedMidCycleChangeCount.ToInt());
                }

                if (entity.LockoutDays != null)
                {
                    offeringPeriod.ElectionSettings.EnablePeriodLockout = true;
                }
                else
                {
                    offeringPeriod.ElectionSettings.EnablePeriodLockout = false;
                }

                if (entity.CeaseParticipationSelectionGroup != null)
                {
                    offeringPeriod.ElectionSettings.ParticipantWdContribSuspendOption = translator.TranslatePlanParticpantWdSuspendRefund(entity.CeaseParticipationSelectionGroup.ToString());
                    offeringPeriod.ElectionSettings.SuspensionPortalInstruction = "";
                    offeringPeriod.ElectionSettings.WithdrawalPortalInstructions = "";
                    if (entity.CeaseParticipationSelectionGroup == 1)
                    {
                        offeringPeriod.ElectionSettings.WithdrawalPortalInstructions = entity.SelectionGroup1Text;
                    }
                    if (entity.CeaseParticipationSelectionGroup == 2)
                    {
                        offeringPeriod.ElectionSettings.WithdrawalPortalInstructions = entity.SelectionGroup2Text;
                    }
                    if (entity.CeaseParticipationSelectionGroup == 3)
                    {
                        offeringPeriod.ElectionSettings.SuspensionPortalInstruction = entity.SuspendInstructions;
                        offeringPeriod.ElectionSettings.WithdrawalPortalInstructions = entity.WithdrawInstructions;
                    }

                    if (entity.CeaseParticipationSelectionGroup == 4)
                    {
                        offeringPeriod.ElectionSettings.WithdrawBeforeXDays = entity.WithdrawDays;
                    }
                }

                offeringPeriod.UseCertentForEligibility = entity.UseCertentForEligibility == "Y";
                offeringPeriod.AllowFractionalPenny = entity.allowfractionalPenny == "Y";
                offeringPeriod.RollForwardEnrollments = entity.RollForwardToNewOffering;
                offeringPeriod.Plan = new ESPPSimplePlan();
                var plan = _esppPlanRepository.GetEsppPlan(entity.PlanId.ToInt());
                offeringPeriod.Plan.Id = plan.Id;
                offeringPeriod.Plan.PlanId = plan.Id;
                offeringPeriod.Plan.PlanName = plan.PlanName;
                offeringPeriod.Plan.PlanNumber = plan.PlanNumber;
                offeringPeriod.Plan.EffectiveDate = plan.EffectiveDate;
                offeringPeriod.Plan.ExpirationDate = plan.ExpirationDate;
                offeringPeriod.Plan.OfferingPeriodDurationMonths = plan.OfferingPeriodDurationMonths;
                offeringPeriod.Plan.OfferingPeriodUnits = plan.OfferingPeriodUnits;
                offeringPeriod.Plan.EsppPurchasePriceBasis = plan.EsppPurchasePriceBasis;
                offeringPeriod.Plan.FractionRefund = plan.FractionRefund;
                offeringPeriod.Plan.OverlimitRefund = plan.OverlimitRefund;
                offeringPeriod.PlanSecurityCurrency = entity.PlanSecurityCurrency;

                if (offeringPeriod.EndDate < currentDate)
                {
                    offeringPeriod.Status = ESPPOfferingPeriodStatus.Ended;
                }
                var enrollmentscount = context.ESPP_EMPLOYEE_ENROLLMENTS.Where(x => x.ROLLFWDTOOP == entity.Id).Count();
                var OpenEnrollmentCount = context.ESPP_EMPLOYEE_ENROLLMENTS.Where(x => x.OFFERINGPERIODID == entity.Id && x.SYSENTRYSOURCE == "OE").Count();
                var balcredicount = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.TRANSACTIONTYPECODE == "BALCREDIT" && x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID == entity.Id).Count();
                if (enrollmentscount > 0 || balcredicount > 0 || OpenEnrollmentCount > 0)
                {
                    offeringPeriod.IsActivated = "Y";
                }
                else
                {
                    offeringPeriod.IsActivated = "N";
                }
                offeringPeriods.Add(offeringPeriod);
            }
            return offeringPeriods;
        }

        [Trace]
        public decimal GetMarketPriceForESPP(DateTime asOfDate, int esppPlanId, string priceType, int companyId)
        {
            decimal marketPrice = 0;
            var translator = new SecurityEnumTranslator();
            var priceTransactionType = translator.TranslateMarketPriceTransactionType(priceType);
            var marketPriceTransType = translator.TranslateMarketPriceTransactionType(priceTransactionType);
            string[] forESPPMarketPriceTransType = { "EGRANTPRICE", "PURCHASEDATE", "BEGINOFPERIODS" };
            var isPublicCompany = _companyRepository.IsPublicCompany(companyId);
            var isSetFMVWithDBJobEnabled = _companyRepository.IsSetFMVWithDBJobEnabled(companyId);
            var isInforNonESPP = isPublicCompany && isSetFMVWithDBJobEnabled && forESPPMarketPriceTransType.Contains(marketPriceTransType);
            var parameters = new[]
            {

                new OracleParameter("InAsofDate", OracleDbType.Date).Value = asOfDate.Date,
                new OracleParameter("InStockOptionPlanId", OracleDbType.Decimal).Value = esppPlanId,
                new OracleParameter("InFMVType", OracleDbType.Varchar2).Value = marketPriceTransType,
                new OracleParameter("Inforespp", OracleDbType.Decimal).Value = isInforNonESPP ?  0 : 1
            };

            try
            {
                marketPrice =
                    context.Database.SqlQuery<decimal>(
                        "select pkg_ems_securities.f_get_market_price(InAsofDate => :InAsofDate, InStockOptionPlanId => :InStockOptionPlanId, " +
                        " InFMVType => :InFMVType, Inforespp => :Inforespp)FROM DUAL", parameters).FirstOrDefault();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error Getting Market Price");
            }
            return marketPrice;
        }

        [Trace]
        private List<ESPPPurchasePeriod> QueryPurchasePeriods(int companyId, int offeringPeriodId, int purchasePeriodId = 0)
        {
            var purchasePeriods = new List<ESPPPurchasePeriod>();
            var predicate = PredicateBuilder.True<ESPP_PURCHASE_PERIOD>();
            predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId);

            if (purchasePeriodId > 0)
            {
                predicate = predicate.And(x => x.PURCHASEPERIODID == purchasePeriodId);
            }

            var companyIdIsCorrect =
                context.ESPP_OFFERING_PERIODS.Where(
                    x => x.COMPANYID == companyId && x.OFFERINGPERIODID == offeringPeriodId).ToList().Count != 0;
            if (!companyIdIsCorrect)
            {
                return purchasePeriods;
            }
            var entities =
                context.ESPP_PURCHASE_PERIODS.AsExpandable().Where(predicate).Select(x => new
                {
                    Id = x.PURCHASEPERIODID,
                    PurchasePeriodNum = x.PURCHASEPERIODNUM,
                    OfferingPeriodId = x.OFFERINGPERIODID,
                    PlanId = x.ESPP_OFFERING_PERIOD.ESPPPLANID,
                    BeginDate = x.PERIODBEGINDATE,
                    EndDate = x.PERIODENDDATE,
                    PurchaseDate = x.PURCHASEDATE,
                    FMVAtBeginning = x.FMVONBEGINDATE,
                    FMVAtGrant = x.FAIRMARKETVALUEATGRANTDATE,
                    CompanyShareLimit = x.COMPANYSHARELIMIT,
                    PurchaseShareLimit = x.PURCHASESHARELIMIT,
                    SharesPurchased = x.ESPP_EMPLOYEE_TRANSACTION.Where(y => y.TRANSACTIONSHARES != null).Sum(y => y.TRANSACTIONSHARES),
                    PurchasePrice = x.ESPP_EMPLOYEE_TRANSACTION.Max(y => y.PURCHASEPRICE),
                    ResetDate = x.RESETDATE,
                });
            foreach (var entity in entities)
            {
                var purchasePeriod = new ESPPPurchasePeriod();
                purchasePeriod.Id = entity.Id.ToInt();
                purchasePeriod.PurchasePeriodId = purchasePeriod.Id;
                purchasePeriod.PlanId = entity.PlanId.ToInt();
                purchasePeriod.PurchasePeriodNum = entity.PurchasePeriodNum?.ToInt();
                purchasePeriod.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                purchasePeriod.BeginDate = entity.BeginDate;
                purchasePeriod.EndDate = entity.EndDate;
                purchasePeriod.PurchaseDate = entity.PurchaseDate;
                purchasePeriod.FMVAtBeginning = entity.FMVAtBeginning;
                purchasePeriod.FairMarketValueAtGrant = entity.FMVAtGrant;
                purchasePeriod.SharesPurchased = entity.SharesPurchased;
                //purchasePeriod.PurchaseTotal = entity.PurchaseTotal; // entity.SharesPurchased * entity.PurchasePrice;
                purchasePeriod.PurchasePrice = entity.PurchasePrice;
                purchasePeriod.PurchaseDateFMV = entity.PurchaseDate.ToDateTime() > DateTime.Now ? 0 : GetMarketPriceForESPP(entity.PurchaseDate.ToDateTime(), entity.PlanId.ToInt(), "PURCHASEDATE", companyId);

                purchasePeriod.PurchaseTotal = 0;
                var PurchasesTotal = context.Database.SqlQuery<decimal?>("select sum(transactionamountus) from espp_employee_transaction where transactiontypecode = 'PURCHASE' and purchaseperiodid = " + entity.Id.ToInt()).FirstOrDefault();
                if (PurchasesTotal != 0)
                    purchasePeriod.PurchaseTotal = PurchasesTotal;
                purchasePeriod.ResetDate = entity.ResetDate;
                if (entity.ResetDate != null)
                {
                    var result = context.Database.SqlQuery<int>("select toopid from espp_activation where activationtype = 'RESET' and fromOpid = " + entity.OfferingPeriodId.ToInt()).FirstOrDefault();
                    if (result != 0)
                        purchasePeriod.ResetToOPNumber = context.Database.SqlQuery<string>("SELECT offeringperiodnum FROM espp_offering_period where offeringperiodid  =" + result).FirstOrDefault();
                }
                if (purchasePeriodId > 0)
                {
                    var offeringEntity = context.ESPP_OFFERING_PERIODS.Where(x => x.OFFERINGPERIODID == purchasePeriod.OfferingPeriodId).Join(context.ESPP_PLANS, o => o.ESPPPLANID,
                        p => p.ESPPPLANID, (o, p) => new { PlanName = p.ESPPPLANNAME, BeginDate = o.OFFERINGBEGINDATE, EndDate = o.OFFERINGENDDATE, OfferingNum = o.OFFERINGPERIODNUM, CompanyShareLimit = o.COMPANYLIMITPERPURCHASE ?? p.COMPANYLIMITPERPURCHASE, PurchaseShareLimit = o.PURCHASESHARELIMIT ?? p.PURCHASESHARELIMIT }).FirstOrDefault();
                    if (offeringEntity != null)
                    {
                        var dateformatentity = context.BS__LOOKUP_VALUES.Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == 25 && lv.VALUE == "DATE").Max(lv => lv.DESCRIPTION);
                        if (dateformatentity != null)
                        {
                            DateFormatEnum DateFormat = DateFormatTranslator.TranslateDateFormat(dateformatentity);
                            purchasePeriod.OfferingPeriodRange = offeringEntity.OfferingNum + " (" +
                                 offeringEntity.BeginDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) +
                             " - " + offeringEntity.EndDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + ") ";
                        }
                        else
                        {
                            purchasePeriod.OfferingPeriodRange = offeringEntity.OfferingNum + " (" +
                                                                 offeringEntity.BeginDate.Value.Date.ToShortDateString() + " - " + offeringEntity.EndDate.Value.Date.ToShortDateString() + ") ";
                        }

                        purchasePeriod.PlanName = offeringEntity.PlanName;
                        purchasePeriod.CompanyShareLimit = offeringEntity.CompanyShareLimit;
                        purchasePeriod.PurchaseShareLimit = offeringEntity.PurchaseShareLimit;
                    }
                }
                purchasePeriods.Add(purchasePeriod);
            }
            return purchasePeriods;
        }

        [Trace]
        private List<ESPPEnrollmentPeriod> QueryEnrollmentPeriods(int companyId, int offeringPeriodId)
        {
            var enrollmentPeriods = new List<ESPPEnrollmentPeriod>();

            var predicate = PredicateBuilder.True<ESPP_ENROLLMENT_PERIOD>();
            predicate = predicate.And(x => x.COMPANYID == companyId && x.OFFERINGPERIODID == offeringPeriodId);

            ReadyState();

            // 11/28/2017 no ideas why this logic is needed
            var companyIdIsCorrect = context.ESPP_OFFERING_PERIODS.Where(x => x.COMPANYID == companyId && x.OFFERINGPERIODID == offeringPeriodId).ToList().Count != 0;
            if (!companyIdIsCorrect)
            {
                return enrollmentPeriods;
            }

            var entities =
                context.ESPP_ENROLLMENT_PERIODS.AsExpandable().Where(predicate).Select(x => new
                {
                    Id = x.ENROLLMENTPERIODID,
                    Prefix = x.PREFIX,
                    Description = x.DESCRIPTION,
                    EnrollmentBeginDate = x.ENROLLMENTBEGINDATE,
                    EnrollmentEndDate = x.ENROLLMENTENDDATE,
                    EnrollmentNumber = x.ENROLLMENTNUMBER,
                    CloseDayCutOffTime = x.LASTDAYTIME,
                    PurchasePeriodId = x.PURCHASEPERIODID,
                    OfferingPeriodId = x.OFFERINGPERIODID,
                    DateFormat = context.BS__LOOKUP_VALUES.Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == 25 && lv.VALUE == "DATE").Max(lv => lv.DESCRIPTION)
                }).OrderByDescending(x => x.EnrollmentEndDate).ToList();


            foreach (var entity in entities)
            {
                var period = new ESPPEnrollmentPeriod();
                period.Id = entity.Id.ToInt();
                period.Prefix = entity.Prefix;
                period.Description = entity.Description;
                period.BeginDate = entity.EnrollmentBeginDate;
                period.EndDate = entity.EnrollmentEndDate.Date;
                period.EnrollmentNumber = entity.EnrollmentNumber.ToDecimal();
                period.CloseDayCutOffTime = entity.CloseDayCutOffTime;
                DateFormatEnum DateFormat = DateFormatTranslator.TranslateDateFormat(entity.DateFormat);
                if (entity.PurchasePeriodId != null)
                {
                    var purchasePeriodEntity = context.ESPP_PURCHASE_PERIODS.Where(y => y.PURCHASEPERIODID == entity.PurchasePeriodId).Select(z => new
                    {
                        ppNumber = z.PURCHASEPERIODNUM,
                        BeginDate = z.PERIODBEGINDATE,
                        EndDate = z.PERIODENDDATE
                    }).FirstOrDefault();
                    if (purchasePeriodEntity != null)
                    {
                        period.AppliesToPurchasePeriod = purchasePeriodEntity.ppNumber + " (" +
                            purchasePeriodEntity.BeginDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + " - " +
                            purchasePeriodEntity.EndDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + ")";
                    }

                    period.PurchasePeriodId = entity.PurchasePeriodId?.ToInt();
                }
                else
                {
                    period.AppliesToPurchasePeriod = "Entire Offering Period";
                }

                period.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                enrollmentPeriods.Add(period);
            }
            return enrollmentPeriods;
        }

        [Trace]
        private ESPPEnrollmentPeriod QueryEnrollmentPeriodById(int companyId, int enrollmentPeriodId)
        {
            var predicate = PredicateBuilder.True<ESPP_ENROLLMENT_PERIOD>();
            predicate = predicate.And(x => x.ENROLLMENTPERIODID == enrollmentPeriodId);

            ReadyState();
            var period = new ESPPEnrollmentPeriod();
            var entities =
                context.ESPP_ENROLLMENT_PERIODS.AsExpandable().Where(predicate).Select(x => new
                {
                    Id = x.ENROLLMENTPERIODID,
                    Prefix = x.PREFIX,
                    Description = x.DESCRIPTION,
                    EnrollmentBeginDate = x.ENROLLMENTBEGINDATE,
                    EnrollmentEndDate = x.ENROLLMENTENDDATE,
                    EnrollmentNumber = x.ENROLLMENTNUMBER,
                    CloseDayCutOffTime = x.LASTDAYTIME,
                    PurchasePeriodId = x.PURCHASEPERIODID,
                    OfferingPeriodId = x.OFFERINGPERIODID,
                    DateFormat = context.BS__LOOKUP_VALUES.Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == 25 && lv.VALUE == "DATE").Max(lv => lv.DESCRIPTION)
                });

            foreach (var entity in entities)
            {

                period.Id = entity.Id.ToInt();
                period.Prefix = entity.Prefix;
                period.Description = entity.Description;
                period.BeginDate = entity.EnrollmentBeginDate;
                period.EndDate = entity.EnrollmentEndDate.Date;
                period.EnrollmentNumber = entity.EnrollmentNumber.ToDecimal();
                period.CloseDayCutOffTime = entity.CloseDayCutOffTime;
                DateFormatEnum DateFormat = DateFormatTranslator.TranslateDateFormat(entity.DateFormat);
                if (entity.PurchasePeriodId != null)
                {
                    var purchasePeriodEntity = context.ESPP_PURCHASE_PERIODS.Where(y => y.PURCHASEPERIODID == entity.PurchasePeriodId).Select(z => new
                    {
                        ppNumber = z.PURCHASEPERIODNUM,
                        BeginDate = z.PERIODBEGINDATE,
                        EndDate = z.PERIODENDDATE
                    }).FirstOrDefault();
                    if (purchasePeriodEntity != null)
                    {
                        period.AppliesToPurchasePeriod = purchasePeriodEntity.ppNumber + " (" +
                            purchasePeriodEntity.BeginDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + " - " +
                            purchasePeriodEntity.EndDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + ")";
                    }

                    period.PurchasePeriodId = entity.PurchasePeriodId?.ToInt();
                }
                else
                {
                    period.AppliesToPurchasePeriod = "Entire Offering Period";
                }

                period.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
            }
            return period;
        }

        [Trace]
        public List<ESPPElection> GetOfferingPeriodEnrollmentHistory(int companyId, int offeringPeriodId, int enrollmentId, int pageSize, int pageNum, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var elections = new List<ESPPElection>();
            var predicate = PredicateBuilder.True<ESPP_PAYROLL_ELECTION_HISTORY>();
            predicate = predicate.And(x => x.ENROLLMENTID == enrollmentId);
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var entities = context.ESPP_PAYROLL_ELECTION_HISTORY.AsExpandable().Where(predicate).Select(
                x => new
                {
                    electionDate = x.ASOFDATE
                    ,
                    amount = x.ELECTIONAMT
                    ,
                    percentordollar = x.PERCENTORDOLLAR
                    ,
                    enrollmenttype = x.ENROLLMENTTYPE
                    ,
                    entrysource = x.SYSENTRYSOURCE
                    ,
                    suspend = x.SUSPEND
                    ,
                    withdraw = x.WITHDRAW
                    ,
                    refund = x.REFUND
                    ,
                    lastmoddatetime = x.LASTMODDATETIME
                    ,
                    rolloveramt = x.ROLLOVERAMT
                    ,
                    rolloverpercentordollar = x.ROLLOVERPERCENTORDOLLAR
                    ,
                    enrollmentPeriodId = x.ENROLLMENTPERIODID
                    ,
                    deleted = x.ISDELETED
                    ,
                    asOfDate = x.ASOFDATE
                    ,
                    refundTXNId = x.REFUNDTXNID
                    ,
                    enrollmentCurrency = x.ENROLLMENTCURRENCY
                }

                ).OrderBy(x => x.asOfDate).ThenBy(x => x.lastmoddatetime);
            var translator = new ESPPEnumTranslator();
            bool isMulticurrencyEnabled = IsMulticurrencyEnabled(companyId);
            var materialized = entities.Skip(pageSize * (pageNum - 1)).Take(pageSize).ToList();
            foreach (var electionEntity in materialized)
            {
                var election = new ESPPElection();
                election.ElectionDate = electionEntity.electionDate;
                election.RolloverAmount = electionEntity.rolloveramt;
                election.RolloverContributionMethod = translator.TranslateElectionContributionMethod(electionEntity.rolloverpercentordollar);
                election.ElectionAmount = electionEntity.amount;
                election.EnrollmentType = electionEntity.enrollmenttype;
                election.ElectionContributionMethod = translator.TranslateElectionContributionMethod(electionEntity.percentordollar);
                election.ElectionTypes = GetElectionTypes(election.ElectionContributionMethod,
                        electionEntity.suspend == "Y", electionEntity.refund == "Y",
                        electionEntity.withdraw == "Y");
                election.ElectionSource = translator.TranslateElectionSource(electionEntity.entrysource);
                election.LastModDateTime = electionEntity.lastmoddatetime;
                election.EnrollmentPeriodId = electionEntity.enrollmentPeriodId;
                election.historyDeleted = electionEntity.deleted;
                if (election.ElectionContributionMethod != ElectionContributionMethod.Percentage)
                {
                    election.EnrollmentCurrency = isMulticurrencyEnabled ? electionEntity.enrollmentCurrency : default;
                }

                if (electionEntity.refundTXNId != null && electionEntity.deleted == "Y")
                {
                    election.ElectionAmount = null;
                }
                if (electionEntity.refundTXNId != null && electionEntity.deleted == "N")
                    election.RefundAmount = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.EMPLOYEETRANSACTIONID == electionEntity.refundTXNId).Max(y => y.TRANSACTIONAMOUNTUS);
                if (election.EnrollmentPeriodId != null)
                {
                    election.EnrollmentNumber = context.ESPP_ENROLLMENT_PERIODS.Where(x => x.ENROLLMENTPERIODID == election.EnrollmentPeriodId).Select(y => y.ENROLLMENTNUMBER).FirstOrDefault();
                    election.EnrollmentType = "Enrollment period change";
                    election.PurchasePeriodId = context.ESPP_ENROLLMENT_PERIODS.Where(y => y.ENROLLMENTPERIODID == election.EnrollmentPeriodId).Select(y => y.PURCHASEPERIODID).FirstOrDefault().ToInt();
                    if (election.PurchasePeriodId != 0)
                    {
                        election.PurchasePeriodNumber = context.ESPP_PURCHASE_PERIODS.Where(x => x.PURCHASEPERIODID == election.PurchasePeriodId).Select(x => x.PURCHASEPERIODNUM).FirstOrDefault().ToString();
                    }

                }
                else
                {
                    election.EnrollmentNumber = null;
                    //populate purchase period
                    election.PurchasePeriodId = context.ESPP_PURCHASE_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId && (x.PERIODBEGINDATE <= election.ElectionDate && election.ElectionDate <= x.PERIODENDDATE)).Select(x => x.PURCHASEPERIODID).FirstOrDefault().ToInt();
                    if (election.PurchasePeriodId != 0)
                    {
                        election.PurchasePeriodNumber = context.ESPP_PURCHASE_PERIODS.Where(x => x.PURCHASEPERIODID == election.PurchasePeriodId).Select(x => x.PURCHASEPERIODNUM).FirstOrDefault().ToString();
                    }
                    election.EnrollmentType = "Mid-cycle change";
                }
                elections.Add(election);
            }

            return elections;
        }

        [Trace]
        public int CountOfferingPeriodEnrollmentHistory(int companyId, int offeringPeriodId, int enrollmentId, Dictionary<string, List<string>> filters = null)
        {
            var elections = new List<ESPPElection>();
            var predicate = PredicateBuilder.True<ESPP_PAYROLL_ELECTION_HISTORY>();
            predicate = predicate.And(x => x.ENROLLMENTID == enrollmentId && x.SYSENTRYSOURCE != "OE");
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            var count = context.ESPP_PAYROLL_ELECTION_HISTORY.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        private List<ESPPEnrollment> QueryOfferingPeriodEnrollments(int companyId, int offeringPeriodId, int? enrollmentId)
        {
            var enrollments = new List<ESPPEnrollment>();
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_ENROLLMENT>();
            var payrollElectionPredicate = PredicateBuilder.True<ESPP_PAYROLL_ELECTION>();
            predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId);
            predicate = predicate.And(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId);
            if (enrollmentId.HasValue)
            {
                predicate = predicate.And(x => x.ENROLLMENTID == enrollmentId.Value);
            }

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                payrollElectionPredicate = payrollElectionPredicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var predicate1 = PredicateBuilder.True<ESPP_PAYROLL_ELECTION>();
            if (enrollmentId.HasValue)
            {
                predicate1 = predicate1.And(x => x.ENROLLMENTID == enrollmentId.Value);
            }
            bool isMulticurrencyEnabled = IsMulticurrencyEnabled(companyId);
            var initialElection = context.ESPP_PAYROLL_ELECTIONS.AsExpandable().Where(predicate1)
                                 .Select(x => new
                                 {
                                     electionamt = x.ELECTIONAMT,
                                     percentordollar = x.PERCENTORDOLLAR,
                                     asofdate = x.ASOFDATE,
                                     enrollmentCurrency = isMulticurrencyEnabled ? x.ENROLLMENTCURRENCY : null,
                                 })
               .OrderBy(z => z.asofdate).ToList();
            var entities =
                context.ESPP_EMPLOYEE_ENROLLMENTS.AsExpandable().Where(predicate)
                    .Select(x => new
                    {
                        Id = x.ENROLLMENTID,
                        rollforwardtonewoffering = x.ESPP_OFFERING_PERIOD.ROLL_FORWARD_TO_NEW_OFFERING,
                        OfferingPeriodId = x.OFFERINGPERIODID,
                        EnrollmentPeriodId = x.ENROLLMENTPERIODID,
                        AsOfDate = x.ASOFDATE,
                        GrantDate = x.GRANTDATE,
                        WithdrawDate = x.WITHDRAWDATE,
                        FairMarketValueAtGrant = x.FMVATGRANT,
                        Status = x.ENROLLMENTSTATUS,
                        //PayrollHistInitElection = context.ESPP_PAYROLL_ELECTION_HISTORY.Where(p => p.ENROLLMENTID == x.ENROLLMENTID && p.ASOFDATE >= x.ESPP_OFFERING_PERIO)
                        PayrollElections = context.ESPP_PAYROLL_ELECTIONS.AsExpandable().Where(y => y.ENROLLMENTID == x.ENROLLMENTID).Where(payrollElectionPredicate).OrderBy(z => z.ASOFDATE).ThenBy(z => z.LASTMODDATETIME),
                        EquityholderId = x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                        PlanId = x.ESPP_OFFERING_PERIOD.ESPPPLANID,
                        EquityholderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                        LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                        MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                        OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                        EquityholderData = x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA,
                        IsoCurrencyCode = isMulticurrencyEnabled && x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Count > 0 ? context.BS__LOOKUP_VALUES
                            .Where(co => co.COMPANYID == companyId && co.LOOKUPCATEGORYID == 6 && co.LOOKUPID == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA
                            .Where(y => y.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(z => z.ASOFDATE))
                            .Select(y => y.COMPENSATIONSOURCECOUNTRYCODE)
                            .FirstOrDefault())
                            .Join(
                                context.BS__LOOKUP_VALUES
                                    .Where(curr => curr.COMPANYID == companyId && curr.LOOKUPCATEGORYID == 21),
                                co => new { co.COMPANYID, Value = co.VALUE },
                                curr => new { curr.COMPANYID, Value = curr.VALUE },
                                (co, curr) => curr.DESCRIPTION
                            )
                            .FirstOrDefault() : null,
                        fmvgrantdate = x.FMVATGRANT,
                        rolledfrom = x.ROLLFWDFROMOP,
                        rolledto = x.ROLLFWDTOOP,
                        sysentrysource = x.SYSENTRYSOURCE,
                        FractionRefund = x.FRACTIONREFUND,
                        OverlimitRefund = x.OVERLIMITREFUND,
                        TermContribTreatment = x.TERMCONTRIBTREATMENT == null ? x.ESPP_OFFERING_PERIOD.TERM_CONTRIB_TREATMENT : x.TERMCONTRIBTREATMENT,
                        withdrawsuspendoption = x.ESPP_OFFERING_PERIOD.CEASE_PARTICIPATE_SEL_GROUP,
                        withdrawdays = x.ESPP_OFFERING_PERIOD.SEL_GROUP4_WITHDRAW_DAYS,
                        DateFormat = context.BS__LOOKUP_VALUES.Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == 25 && lv.VALUE == "DATE").Max(lv => lv.DESCRIPTION)
                    }).ToList();

            var translator = new ESPPEnumTranslator();
            var equityHolderTranslator = new EquityHolderEnumTranslator();
            foreach (var entity in entities)
            {
                var enrollment = new ESPPEnrollment();
                var payrollElections = new List<ESPPElection>();
                enrollment.Id = entity.Id.ToInt();
                enrollment.OfferingPeriodId = entity.OfferingPeriodId.ToInt();

                enrollment.EnrollmentPeriodId = entity.EnrollmentPeriodId.ToInt();

                enrollment.AsOfDate = entity.AsOfDate;
                enrollment.WithdrawDate = entity.WithdrawDate;
                enrollment.FairMarketValueAtGrant = entity.FairMarketValueAtGrant;
                enrollment.Status = translator.TranslateEsppEnrollmentStatus(entity.Status);
                enrollment.PlanId = entity.PlanId.ToInt();
                enrollment.OfferingPeriodWithdrawSuspendOption = entity.withdrawsuspendoption.ToInt();
                enrollment.withdrawdays = entity.withdrawdays;
                enrollment.FractionRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.FractionRefund == null ? "N" : entity.FractionRefund);
                enrollment.OverlimitRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.OverlimitRefund == null ? "N" : entity.OverlimitRefund);
                enrollment.TerminationContributionTreatment = translator.TranslateTerminationContributionTreatment(entity.TermContribTreatment);
                DateFormatEnum DateFormat = DateFormatTranslator.TranslateDateFormat(entity.DateFormat);

                var rolledFromCount = context.Database.SqlQuery<int>("select count(*) from espp_activation a, espp_offering_period op where a.fromopid = op.offeringperiodid and op.roll_forward_to_new_offering in ('Y', 'O')" +
                                                                                        "  and a.toopid = " + entity.OfferingPeriodId.ToInt()).FirstOrDefault();

                if (entity.rolledfrom != null && rolledFromCount <= 1 && entity.rollforwardtonewoffering != "O")
                {
                    var offeringEntity = context.ESPP_OFFERING_PERIODS.Where(
                       y => y.COMPANYID == companyId && y.OFFERINGPERIODID == entity.rolledfrom).Select(z => new
                       {
                           OfferingBeginDate = z.OFFERINGBEGINDATE,
                           OfferingEndDate = z.OFFERINGENDDATE,
                           OfferingPeriodNum = z.OFFERINGPERIODNUM
                       }).FirstOrDefault();
                    if (offeringEntity != null)
                    {
                        enrollment.RolledFrom = offeringEntity.OfferingPeriodNum + " (" +
                            offeringEntity.OfferingBeginDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + " - " +
                                     offeringEntity.OfferingEndDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + ")";
                    }
                }
                else if (rolledFromCount > 1 && entity.rollforwardtonewoffering != "O")
                {
                    var offeringEntity = context.ESPP_OFFERING_PERIODS.Where(
                      y => y.COMPANYID == companyId && y.OFFERINGPERIODID == entity.rolledfrom).Select(z => new
                      {
                          OfferingBeginDate = z.OFFERINGBEGINDATE,
                          OfferingEndDate = z.OFFERINGENDDATE,
                          OfferingPeriodNum = z.OFFERINGPERIODNUM
                      }).FirstOrDefault();
                    if (offeringEntity != null)
                    {
                        enrollment.RolledFrom = "Multiple OPs";
                    }
                }
                if (entity.rolledto != null && entity.rollforwardtonewoffering != "O")
                {
                    var offeringEntity = context.ESPP_OFFERING_PERIODS.Where(
                       y => y.COMPANYID == companyId && y.OFFERINGPERIODID == entity.rolledto).Select(z => new
                       {
                           OfferingBeginDate = z.OFFERINGBEGINDATE,
                           OfferingEndDate = z.OFFERINGENDDATE,
                           OfferingPeriodNum = z.OFFERINGPERIODNUM
                       }).FirstOrDefault();
                    if (offeringEntity != null)
                    {
                        enrollment.RolledTo = offeringEntity.OfferingPeriodNum + " (" +
                                     offeringEntity.OfferingBeginDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + " - " +
                                     offeringEntity.OfferingEndDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + ")";
                    }
                }
                if (enrollmentId.HasValue) // for detail, need to do these here as Orcale 11 does not support cross join
                {
                    var offeringEntity = context.ESPP_OFFERING_PERIODS.Where(
                        y => y.COMPANYID == companyId && y.OFFERINGPERIODID == enrollment.OfferingPeriodId).Select(z => new
                        {
                            OfferingBeginDate = z.OFFERINGBEGINDATE,
                            OfferingEndDate = z.OFFERINGENDDATE,
                            OfferingPeriodNum = z.OFFERINGPERIODNUM
                        }).FirstOrDefault();
                    if (offeringEntity != null)
                    {
                        enrollment.OfferingPeriodRange = offeringEntity.OfferingPeriodNum + " (" +
                                     offeringEntity.OfferingBeginDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + " - " +
                                     offeringEntity.OfferingEndDate.Value.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + ")";

                    }

                    var enrollmentPeriodEntity =
                        context.ESPP_ENROLLMENT_PERIODS.Where(
                            y => y.COMPANYID == companyId && y.ENROLLMENTPERIODID == enrollment.EnrollmentPeriodId)
                            .Select(z => new
                            {
                                EnrollmentPeriodNumber = z.ENROLLMENTNUMBER,
                                EnrollmentBeginDate = z.ENROLLMENTBEGINDATE,
                                EnrollmentEndDate = z.ENROLLMENTENDDATE
                            }).FirstOrDefault();

                    if (enrollmentPeriodEntity != null)
                    {
                        enrollment.EnrollmentPeriodBeginDate = enrollmentPeriodEntity.EnrollmentBeginDate;
                        enrollment.EnrollmentPeriodEndDate = enrollmentPeriodEntity.EnrollmentEndDate.Date;
                        enrollment.EnrollmentPeriodRange = enrollmentPeriodEntity.EnrollmentPeriodNumber + " (" +
                              enrollmentPeriodEntity.EnrollmentBeginDate.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + " - " +
                              enrollmentPeriodEntity.EnrollmentEndDate.Date.ToString(DateFormat.GetDescription().ToLower().Replace("mm", "MM")) + ") ";
                    }

                    var planEntity = context.ESPP_PLANS.Where(y => y.ESPPPLANID == enrollment.PlanId).Select(z => new
                    {
                        EsppPlanName = z.ESPPPLANNAME
                    }).FirstOrDefault();

                    if (planEntity != null)
                    {
                        enrollment.EsppPlanName = planEntity.EsppPlanName;
                    }

                }

                enrollment.Equityholder = new EquityHolder()
                {
                    Id = entity.EquityholderId.ToInt(),
                    EquityHolderCode = entity.EquityholderCode,
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    MiddleName = entity.MiddleName,
                    OwnerName = entity.OwnerName,
                    EquityHolderCompanyInfo = new EquityHolderCompanyInfo()
                    {
                        Status = equityHolderTranslator.TranslateEquityHolderStatus(entity.EquityholderData.Where(x =>
                                        x.ASOFDATE == entity.EquityholderData.Max(y => y.ASOFDATE)).Max(x => x.STATUSCODE))
                    }
                };
                enrollment.CompensationCurrencyIsoCode = entity.IsoCurrencyCode;
                var enrollmentPeriod = new ESPPEnrollmentPeriod();
                enrollmentPeriod = QueryEnrollmentPeriodById(companyId, entity.EnrollmentPeriodId.ToInt());
                foreach (var electionEntity in entity.PayrollElections)
                {
                    var election = new ESPPElection();
                    if (electionEntity.ELECTIONTYPE == "E")
                    {
                        var intialElectionCount = context.Database.SqlQuery<int>(
                                "select count(*) from espp_payroll_election_history h " +
                                "where h.electiontype = 'E' " +
                                "and h.isdeleted = 'N' " +
                                "and h.enrollmentid = :enrollmentId",
                                entity.Id.ToInt())
                            .FirstOrDefault();

                        // An initial election can only be deleted when there is another historical election to replace it
                        election.canDelete = intialElectionCount > 1;
                    }
                    else
                    {
                        // Mid-cycle elections are always deletable
                        election.canDelete = true;
                    }

                    election.ElectionDate = electionEntity.ASOFDATE;
                    election.ElectionAmount = electionEntity.ELECTIONAMT;
                    election.ElectionContributionMethod =
                        translator.TranslateElectionContributionMethod(electionEntity.PERCENTORDOLLAR);
                    election.ElectionTypes = GetElectionTypes(election.ElectionContributionMethod,
                        electionEntity.SUSPEND == "Y", electionEntity.REFUND == "Y",
                        electionEntity.WITHDRAW == "Y");
                    if (electionEntity.SUSPEND == "Y")
                    {
                        election.EsppContributionStatus = ESPPElectionStatus.SuspendPayrollContributions;
                    }
                    else if (electionEntity.WITHDRAW == "Y")
                    {
                        election.EsppContributionStatus = ESPPElectionStatus.WithdrawFromOfferingPeriod;
                    }
                    else
                    {
                        election.EsppContributionStatus = ESPPElectionStatus.None;
                    }
                    if (electionEntity.REFUNDTXNID != null)
                        election.RefundAmount = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.EMPLOYEETRANSACTIONID == electionEntity.REFUNDTXNID).Max(y => y.TRANSACTIONAMOUNTUS);
                    election.ElectionSource = translator.TranslateElectionSource(electionEntity.SYSENTRYSOURCE);
                    election.EsppPlanId = enrollment.PlanId;
                    election.EnrollmentPeriodId = electionEntity.ENROLLMENTPERIODID;
                    election.LastModDateTime = electionEntity.LASTMODDATETIME;
                    if (election.EnrollmentPeriodId != null)
                    {
                        election.EnrollmentNumber = context.ESPP_ENROLLMENT_PERIODS.Where(x => x.ENROLLMENTPERIODID == election.EnrollmentPeriodId).Select(y => y.ENROLLMENTNUMBER).FirstOrDefault();
                        election.EnrollmentType = "Enrollment period change";
                        election.PurchasePeriodId = context.ESPP_ENROLLMENT_PERIODS.Where(y => y.ENROLLMENTPERIODID == election.EnrollmentPeriodId).Select(y => y.PURCHASEPERIODID).FirstOrDefault().ToInt();
                        if (election.PurchasePeriodId != 0)
                        {
                            election.PurchasePeriodNumber = context.ESPP_PURCHASE_PERIODS.Where(x => x.PURCHASEPERIODID == election.PurchasePeriodId).Select(x => x.PURCHASEPERIODNUM).FirstOrDefault().ToString();
                        }

                    }
                    else
                    {
                        election.EnrollmentNumber = null;
                        //populate purchase period
                        election.PurchasePeriodId = context.ESPP_PURCHASE_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId && (x.PERIODBEGINDATE <= election.ElectionDate && election.ElectionDate <= x.PERIODENDDATE)).Select(x => x.PURCHASEPERIODID).FirstOrDefault().ToInt();
                        if (election.PurchasePeriodId != 0)
                        {
                            election.PurchasePeriodNumber = context.ESPP_PURCHASE_PERIODS.Where(x => x.PURCHASEPERIODID == election.PurchasePeriodId).Select(x => x.PURCHASEPERIODNUM).FirstOrDefault().ToString();
                        }
                        election.EnrollmentType = "Mid-cycle change";
                    }
                    election.EquityHolderId = electionEntity.EQUITYHOLDERID.ToInt();
                    election.ElectionId = electionEntity.PAYROLLELECTIONID.ToInt();
                    if (election.ElectionContributionMethod != ElectionContributionMethod.Percentage)
                    {
                        election.EnrollmentCurrency = isMulticurrencyEnabled ? electionEntity.ENROLLMENTCURRENCY : default;
                    }

                    payrollElections.Add(election);
                }
                enrollment.PayrollElections = payrollElections;

                enrollment.InitialElection = "";

                if (initialElection != null && initialElection.Any())
                {
                    var InitElec = initialElection[0];
                    if (InitElec.percentordollar == "%")
                    {
                        enrollment.InitialElection = InitElec.electionamt + InitElec.percentordollar;
                    }
                    else if (InitElec.percentordollar == "$")
                    {
                        enrollment.InitialElection = InitElec.percentordollar + InitElec.electionamt;
                        enrollment.EnrollmentCurrency = IsMulticurrencyEnabled(companyId) ? InitElec.enrollmentCurrency ?? string.Empty : null;
                    }

                }
                enrollments.Add(enrollment);
            }
            return enrollments;
        }
        /// <summary>
        /// Get Equityholders with procedure
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="offeringPeriodId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="asOfDate"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        public Tuple<int, List<TempEnrollments>> GetEnrollmentsWithSprocNew(int companyId, int userId, int offeringPeriodId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var count = 0;
            var enrollments = new List<TempEnrollments>();

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                BuildFilterPredicateForProc(filters, companyId, userId);
                count = GetEnrollmentsCountUsingProc(companyId, offeringPeriodId);

                var sort = ParseEnrollmentsSortColumn(sortColumn);
                enrollments = GetEnrollmentsUsingProc(companyId, offeringPeriodId, page, pageSize, sort, sortDescending);
            }

            var tuple = Tuple.Create(count, enrollments);
            return tuple;
        }
        /// <summary>
        /// build filter predicate for SP
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="asOfDate"></param>
        /// <param name="companyId"></param>
        [Trace]
        private void BuildFilterPredicateForProc(Dictionary<string, List<string>> filters, int companyId, int userId)
        {
            var filterGraph = new ReportFilterGraph
            {
                Filters = new List<ReportFilter>()
            };
            if (filters != null)
            {
                foreach (var i in filters)
                {
                    var searchItem = i.Value.FirstOrDefault();
                    var searchitem1 = searchItem.ToDecimal();
                    switch (i.Key)
                    {
                        case "id":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "ENROLLMENTID",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "payrollSiteId":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PAYROLLSITEID",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "equityholderCode":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "EQUITYHOLDERCODE",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "displayname":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "DISPLAYNAME",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "asofDate":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "ENROLLMENTDATE", FilterType = FilterType.DateRange };
                                if (filters["asofDate"][0] != null && filters["asofDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["asofDate"][0].ToDateTime().ToString("d") });
                                if (filters["asofDate"][1] != null && filters["asofDate"][1] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["asofDate"][1].ToDateTime().ToString("d") });
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "enrollmentElectionDate":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "ENROLLMENTELECTIONDATE", FilterType = FilterType.DateRange };
                                if (filters["enrollmentElectionDate"][0] != null && filters["enrollmentElectionDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["enrollmentElectionDate"][0].ToDateTime().ToString("d") });
                                if (filters["enrollmentElectionDate"][1] != null && filters["enrollmentElectionDate"][1] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["enrollmentElectionDate"][1].ToDateTime().ToString("d") });
                                filterGraph.Filters.Add(r);
                                break;
                            }
                        case "enrollmentPayrollElection":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "ENROLLMENTPAYROLLELECTION",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "lastElectionDate":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "LATESTELECTIONDATE", FilterType = FilterType.DateRange };
                                if (filters["lastElectionDate"][0] != null && filters["lastElectionDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["lastElectionDate"][0].ToDateTime().ToString("d") });
                                if (filters["lastElectionDate"][1] != null && filters["lastElectionDate"][1] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["lastElectionDate"][1].ToDateTime().ToString("d") });
                                filterGraph.Filters.Add(r);
                                break;
                            }
                        case "lastPayrollElection":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "CURRENTPAYROLLELECTION",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "status":
                            if (filters["status"].Count > 0)
                            {
                                var searchItems = filters["status"].ToList();
                                List<string> acceptableItems = filters["status"].ToList();
                                acceptableItems.ForEach(si =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "ENROLLMENTSTATUS",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = si } }
                                    });
                                });
                            }
                            break;
                        case "contributionStatus":
                            if (filters["status"].Count > 0)
                            {
                                var searchItems = filters["contributionStatus"].ToList();
                                List<string> acceptableItems = filters["contributionStatus"].ToList();
                                acceptableItems.ForEach(si =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "CONTRIBUTIONSTATUS",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = si } }
                                    });
                                });
                            }
                            break;
                    }
                }

            }
            filterGraph.Filters.Add(new ReportFilter
            {
                FilterName = "USERID",
                FilterType = FilterType.Text,
                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = userId.ToString() } }
            });

            var restrictionFilter = context.EMS_EQUITYHOLDER_FILTERS
               .Include(x => x.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES)
               .Include(x => x.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES)
               .FirstOrDefault(x =>
                   x.COMPANYID == companyId &&
                   x.ISDELETED.ToUpper().Equals("N") &&
                   x.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS.Any(y => y.USERID == userId)
                   );

            if (restrictionFilter != null && restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES != null && restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Count > 0)
            {
                var staticFields = context.EMS_EQUITYHOLDER_FILTER_FIELDS
                    .Where(x => x.ISDELETED == "N")
                    .Select(x => new { ID = x.ID, FIELDTYPE = x.FIELDTYPE, FIELDSOURCEID = x.FIELDSOURCEID, FIELDNAME = x.FIELDNAME }).ToList();

                var staticFieldValues = restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES
                    .GroupBy(x => x.FIELDID)
                    .Select(g => new
                    {
                        Key = g.Key,
                        Value = g.Select(v => v.FIELDVALUEID).ToList(),
                        Field = staticFields.First(x => x.ID == g.Key)
                    });

                var countries = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId)
                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE, Description = a.DESCRIPTION }).ToList();

                foreach (var fieldValue in staticFieldValues)
                {
                    var field = staticFields.FirstOrDefault(x => x.ID == fieldValue.Key && x.FIELDSOURCEID == 6);
                    if (field is null)
                    {
                        var filterName = fieldValue.Field.FIELDNAME.ToUpper();
                        if (filterName == "BRANCH/LOCATION")
                        {
                            filterName = "BRANCH";
                        }
                        else if (filterName == "EXPERIENCE GROUP")
                        {
                            filterName = "EXPERIENCEGROUP";
                        }
                        else if (filterName == "TAX ENTITY CODE")
                        {
                            filterName = "TAXENTITYID";
                        }

                        switch (fieldValue.Field.FIELDTYPE)
                        {
                            case "LKU":
                                var categories = context.BS__LOOKUP_VALUES.Where(a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == fieldValue.Field.FIELDSOURCEID && fieldValue.Value.Any(z => z == a.LOOKUPID))
                                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE }).ToList();

                                categories.ForEach(category =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = filterName,
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = category.Value } }
                                    });
                                });
                                break;
                            case "TCE":
                                var taxEntityCodes = context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(a => fieldValue.Value.Any(z => z == a.TAXENTITYID))
                                    .Select(a => new { Value = a.TAXENTITYID }).ToList();

                                taxEntityCodes.ForEach(taxEntityCode =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = filterName,
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = taxEntityCode.Value.ToString() } }
                                    });
                                });
                                break;
                        }
                    }
                    else
                    {
                        var selectCountries = countries.Where(c => fieldValue.Value.Exists(v => v == c.Key)).Select(x => new { x.Description, x.Value }).ToList();
                        var countryCodes = selectCountries.Select(c => c.Value).ToList();

                        switch (field.FIELDNAME)
                        {
                            case "Home Country":
                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "HOMECOUNTRYLOOKUPID",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Host Country":
                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "HOSTCOUNTRYLOOKUPID",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Work":
                                var locations = context.EMS_EQUITYHOLDER_LOCATIONS.Where(a => a.EMS_EQUITYHOLDER.COMPANYID == companyId && countryCodes.Contains(a.COUNTRYCODE) && a.LOCATIONTYPECODE == "W")
                                    .Select(a => a.COUNTRYCODE).ToList();
                                selectCountries = countries.Where(c => locations.Exists(v => v == c.Value)).Select(x => new { x.Description, x.Value }).ToList();

                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "WORK",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Residence":
                                locations = context.EMS_EQUITYHOLDER_LOCATIONS.Where(a => a.EMS_EQUITYHOLDER.COMPANYID == companyId && countryCodes.Contains(a.COUNTRYCODE) && a.LOCATIONTYPECODE == "R")
                                    .Select(a => a.COUNTRYCODE).ToList();
                                selectCountries = countries.Where(c => locations.Exists(v => v == c.Value)).Select(x => new { x.Description, x.Value }).ToList();

                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "RESIDENCE",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                        }
                    }
                }
            }
            SaveReportParameters(filterGraph);
        }
        /// <summary>
        /// save report parameters
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <param name="trucateTempTables"></param>
        [Trace]
        private void SaveReportParameters(ReportFilterGraph filterGraph, bool trucateTempTables = true)
        {
            //open a transaction
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    //truncate temporary tables
                    if (trucateTempTables) TruncateTemporaryTables();

                    if (filterGraph.Filters.Any())
                    {
                        // get report Parameters
                        var reportParameters = GetReportParameters(filterGraph);

                        //iterate through repot parameters list and insert int the filter tables (global temporary tables)
                        foreach (var reportParameter in reportParameters)
                        {
                            InsertXmlParams(reportParameter.ParamCode, reportParameter.ParamId,
                                reportParameter.ParamValue, reportParameter.ParamFromDate,
                                reportParameter.ParamToDate);
                        }
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to Save Filters within a transaction");
                    trans.Rollback();
                }
            }
        }
        /// <summary>
        /// insert data into the xml parameter table
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        [Trace]
        private void InsertXmlParams(string code, float? id, string value, DateTime? fromDate = null, DateTime? toDate = null)
        {
            //sql
            var sql = new StringBuilder();
            sql.AppendLine(
                "insert into EMS_REPORT_XML_Params(PARAMCODE, PARAMID, PARAMVALUE, PARAMFROMDATE, PARAMTODATE) ");
            sql.AppendLine("Values(:PARAMCODE, :PARAMID, :PARAMVALUE, :PARAMFROMDATE, :PARAMTODATE)");

            //parameters
            var paramCode = new OracleParameter("PARAMCODE", OracleDbType.Varchar2, ParameterDirection.Input)
            {
                Value = code
            };
            var paramId = new OracleParameter("PARAMID", OracleDbType.Decimal, ParameterDirection.Input) { Value = id };
            var paramValue = new OracleParameter("PARAMVALUE", OracleDbType.Varchar2, ParameterDirection.Input)
            {
                Value = !string.IsNullOrEmpty(value) ? value : null
            };
            var paramFromDate = new OracleParameter("PARAMFROMDATE", OracleDbType.Date, ParameterDirection.Input)
            {
                Value = fromDate
            };
            var paramToDate = new OracleParameter("PARAMTODATE", OracleDbType.Date, ParameterDirection.Input)
            {
                Value = toDate
            };

            //execute
            context.Database.ExecuteSqlCommand(sql.ToString(), paramCode, paramId, paramValue, paramFromDate, paramToDate);
        }
        /// <summary>
        /// get report parameters
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [Trace]
        private List<ReportParameter> GetReportParameters(ReportFilterGraph filterGraph)
        {

            // reportParameters
            var reportParameters = new List<ReportParameter>();

            //iterate through each filter and create a list of report parameters  for filters
            foreach (var filter in filterGraph.Filters.Where(a => a.ReportFilterItems.Any()))
            {
                switch (filter.FilterType)
                {
                    case FilterType.Text:
                        reportParameters.AddRange(
                            filter.ReportFilterItems.Select(
                                filterReportFilterItem =>
                                        new ReportParameter(filter.FilterName, filterReportFilterItem.Value)));
                        break;
                    case FilterType.DateRange:

                        var fromDate = filter.ReportFilterItems.Count >= 1
                            ? filter.ReportFilterItems.ElementAt(0).Value.ToDateTime()
                            : new DateTime(1900, 1, 1);
                        var toDate = filter.ReportFilterItems.Count > 1
                            ? (DateTime?)filter.ReportFilterItems.ElementAt(1).Value.ToDateTime()
                            : null;

                        reportParameters.Add(new ReportParameter(filter.FilterName, null, null, fromDate, toDate));

                        break;
                    case FilterType.DropDown:
                    case FilterType.Checkbox:
                    case FilterType.CheckboxDropDown:
                    case FilterType.RadioList:
                    case FilterType.SearchAndAdd:
                        filter.ReportFilterItems.ForEach(
                            x =>
                                reportParameters.Add(x.Id.IsNumeric()
                                    ? new ReportParameter(filter.FilterName, x.Value,
                                        Convert.ToInt32(x.Id))
                                    : new ReportParameter(filter.FilterName, x.Id)));
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return reportParameters;
        }

        /// <summary>
        /// truncate temporary tables
        /// </summary>
        [Trace]
        private void TruncateTemporaryTables()
        {
            context.Database.Truncate("EMS_REPORT_XML_Params");
        }

        [Trace]
        private string ParseEnrollmentsSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            switch (sortCol)
            {
                case "id": return "ENROLLMENTID";
                case "equityholder.displayName": return "DISPLAYNAME";
                case "asOfDate": return "ENROLLMENTDATE";
                case "enrollmentElectionDate": return "ENROLLMENTELECTIONDATE";
                case "enrollmentPayrollElection": return "ENROLLMENTPAYROLLELECTION";
                case "lastElectionDate": return "LATESTELECTIONDATE";
                case "lastPayrollElection": return "CURRENTPAYROLLELECTION";
                case "status": return "ENROLLMENTSTATUS";
                case "contributionStatus": return "CONTRIBUTIONSTATUS";
                case "equityholderCode": return "EQUITYHOLDERCODE";
                case "payrollSiteId": return "PAYROLLSITEID";
                default: return "DISPLAYNAME";
            }
        }

        [Trace]
        private int GetEnrollmentsCountUsingProc(int companyId, int offeringPeriodId)
        {

            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inofferingperiodid", offeringPeriodId);
            var p3 = new OracleParameter("outcount", OracleDbType.Int32, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3 };


            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.sp_espp_get_enrollment_count(incompanyid => :incompanyid,
                                             inofferingperiodid => :inofferingperiodid,
                                             outcount => :outcount);
                        END;";

            var result = 0;

            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                result = p3.Value.ToInt();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get the total number of enrollments");
            }


            return result;

        }

        [Trace]
        private List<TempEnrollments> GetEnrollmentsUsingProc(int companyId, int offeringPeriodId, int page, int pageSize, string sort, bool sortDescending, int? equityholderId = null)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inofferingperiodid", offeringPeriodId);
            var p3 = new OracleParameter("insortcol", sort);
            var p4 = new OracleParameter("insortdir", sortDescending ? "desc" : "asc");
            var p5 = new OracleParameter("inpage", page);
            var p6 = new OracleParameter("inpagesize", pageSize);
            var p7 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7 };

            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.sp_espp_get_enrollments_list(incompanyid => :incompanyid,
                                             inofferingperiodid => :inofferingperiodid,
                                             insortcol => :insortcol,
                                             insortdir => :insortdir,
                                             inpage => :inpage,
                                             inpagesize => :inpagesize,
                                             or_cur => :or_cur);
                        END;";

            var result = new List<TempEnrollments>();

            try
            {
                result = context.Database.SqlQuery<TempEnrollments>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
            }

            return result;
        }

        [Trace]
        public List<ESPPEligibility> GetOfferingPeriodEligibilitiesWithPaging(int companyId, int offeringPeriodId, int pageSize, int pageNum, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var eligibilities = new List<ESPPEligibility>();
            var predicate = PredicateBuilder.True<ESPP_ELIGIBILITY>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            //var enrollmentPeriodNumbers = 
            //    context.ESPP_ENROLLMENT_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId)
            //        .Select(x => x.ENROLLMENTNUMBER)
            //        .ToList();
            //predicate = predicate.And(x => enrollmentPeriodNumbers.Contains(x.ENROLLMENTNUMBER.Value));
            predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId);

            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicateForEligibility(filters);
                predicate = predicate.And(filterPredicate);
            }

            var entities = context.ESPP_ELIGIBILITIES.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.ELIGIBILITYID,
                EligibilityStatus = x.ELIGIBILITYSTATUS,
                EligibilityDate = x.ELIGIBILITYDATE,
                ContributionGroup = x.ESPPCONTRIBUTIONGROUP,
                EquityHolderCode = x.EQUITYHOLDERCODE,
                FirstName = x.FIRSTNAME,
                LastName = x.LASTNAME,
                MiddleName = x.MIDDLENAME,
                OwnerName = x.OWNERNAME,
                DateOfBirth = x.BIRTHDATE,
                HireDate = x.HIREDATE,
                EnrollmentNumber = x.ENROLLMENTNUMBER,
                CompanyId = x.COMPANYID

            }).OrderBy(x => x.EquityHolderCode);

            var materialized = entities.Skip(pageSize * (pageNum - 1)).Take(pageSize).ToList();
            foreach (var entity in materialized)
            {
                var eligibility = new ESPPEligibility();
                eligibility.Id = entity.Id.ToInt();
                eligibility.CompanyId = entity.CompanyId.ToInt();
                eligibility.EligibilityStatus = (ESPPEligibilityStatus)entity.EligibilityStatus.ToInt();
                eligibility.EligibilityDate = entity.EligibilityDate;
                eligibility.Equityholdercode = entity.EquityHolderCode;
                eligibility.HireDate = entity.HireDate;
                eligibility.BirthDate = entity.DateOfBirth;
                eligibility.FirstName = entity.FirstName;
                eligibility.LastName = entity.LastName;
                eligibility.MiddleName = entity.MiddleName;
                if (entity.OwnerName == "" || entity.OwnerName == null)
                    eligibility.OwnerName = entity.LastName + ", " + entity.FirstName + " " + entity.MiddleName;
                else
                    eligibility.OwnerName = entity.OwnerName;
                eligibility.EnrollmentPeriod = new ESPPEnrollmentPeriod();
                eligibility.EnrollmentPeriod.EnrollmentNumber = (decimal)entity.EnrollmentNumber;
                eligibility.ContributionGroup = (int?)entity.ContributionGroup;
                eligibilities.Add(eligibility);
            }
            return eligibilities;
        }

        [Trace]
        public int CountOfferingPeriodEligibilities(int companyId, int offeringPeriodId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<ESPP_ELIGIBILITY>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            //var enrollmentPeriodNumbers =
            //        context.ESPP_ENROLLMENT_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId)
            //            .Select(x => x.ENROLLMENTNUMBER)
            //            .ToList();
            //predicate = predicate.And(x => enrollmentPeriodNumbers.Contains(x.ENROLLMENTNUMBER.Value));
            predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId);

            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicateForEligibility(filters);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.ESPP_ELIGIBILITIES.AsExpandable().Where(predicate).Count();
            return count;
        }


        [Trace]
        private Expression<Func<ESPP_ELIGIBILITY, bool>> BuildFilterPredicateForEligibility(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<ESPP_ELIGIBILITY>();
            if (filters != null)
            {
                if (filters.ContainsKey("equityholdercode"))
                {
                    var searchItem = filters["equityholdercode"].FirstOrDefault();
                    predicate = predicate.And(x =>
                        x.EQUITYHOLDERCODE.ToLower().Contains(searchItem.ToLower()));
                }

                if (filters.ContainsKey("ownerName"))
                {
                    var searchItem = filters["ownerName"].FirstOrDefault();

                    if (searchItem.Contains(","))
                    {
                        var lastname = searchItem.Split(',')[0].Trim();
                        var firstname = searchItem.Split(',')[1].Trim();
                        predicate =
                            predicate.And(x => x.FIRSTNAME.ToLower().Contains(firstname.ToLower()) && x.LASTNAME.ToLower().Contains(lastname.ToLower()));
                    }
                    else
                    {
                        predicate =
                            predicate.And(x => x.FIRSTNAME.ToLower().Contains(searchItem.ToLower()) || x.LASTNAME.ToLower().Contains(searchItem.ToLower()));
                    }

                }

                if (filters.ContainsKey("enrollmentPeriod.enrollmentNumber"))
                {
                    var searchItem = (decimal?)filters["enrollmentPeriod.enrollmentNumber"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.ENROLLMENTNUMBER == searchItem);
                }

                if (filters.ContainsKey("hireDate") && filters["hireDate"].Count == 2)
                {
                    if ((filters["hireDate"][0] != "") && (filters["hireDate"][0] != null))
                    {
                        var startDate = filters["hireDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.HIREDATE >= startDate);
                    }
                    if ((filters["hireDate"][1] != "") && (filters["hireDate"][1] != null))
                    {
                        var endDate = filters["hireDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.HIREDATE <= endDate);
                    }
                }

                if (filters.ContainsKey("birthDate") && filters["birthDate"].Count == 2)
                {
                    if ((filters["birthDate"][0] != "") && (filters["birthDate"][0] != null))
                    {
                        var startDate = filters["birthDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.BIRTHDATE >= startDate);
                    }
                    if ((filters["birthDate"][1] != "") && (filters["birthDate"][1] != null))
                    {
                        var endDate = filters["birthDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.BIRTHDATE <= endDate);
                    }
                }

                if (filters.ContainsKey("eligibilityStatus") && filters["eligibilityStatus"].Count > 0)
                {
                    var searchItems = filters["eligibilityStatus"].ToList();
                    var translator = new ESPPEnumTranslator();
                    var codes = new List<decimal>();
                    foreach (var item in searchItems)
                    {
                        var code = translator.TranslateEsppEligibilityStatus(item.GetValueFromDescription<ESPPEligibilityStatus>());
                        codes.Add(code);
                    }
                    predicate = predicate.And(x => codes.Contains(x.ELIGIBILITYSTATUS));
                }
            }

            return predicate;
        }

        [Trace]
        private List<ESPPEligibility> QueryOfferingPeriodEligibilities(int companyId, int? offeringPeriodId, int? eligbilityId)
        {
            return QueryOfferingPeriodEligibilities(companyId, offeringPeriodId, eligbilityId, null);
        }

        [Trace]
        private List<ESPPEligibility> QueryOfferingPeriodEligibilities(int companyId, int? offeringPeriodId, int? eligbilityId, int? equityHolderId, string equityHolderCode = null, int? enrollmentPeriodId = null)
        {
            var eligibilities = new List<ESPPEligibility>();
            var predicate = PredicateBuilder.True<ESPP_ELIGIBILITY>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (eligbilityId.HasValue)
            {
                predicate = predicate.And(x => x.ELIGIBILITYID == eligbilityId.Value);
            }
            else if (offeringPeriodId.HasValue)
            {
                //var enrollmentPeriodNumbers =
                //    context.ESPP_ENROLLMENT_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId)
                //        .Select(x => x.ENROLLMENTNUMBER)
                //        .ToList();
                //predicate = predicate.And(x => enrollmentPeriodNumbers.Contains(x.ENROLLMENTNUMBER.Value));
                predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId);
            }

            string equityholderNumber = null;
            if (equityHolderId.HasValue)
            {
                equityholderNumber =
                    context.EMS_EQUITYHOLDERS.Where(x => x.EQUITYHOLDERID == equityHolderId)
                        .Select(x => x.EQUITYHOLDERCODE).FirstOrDefault();
            }
            if (string.IsNullOrWhiteSpace(equityholderNumber)) equityholderNumber = equityHolderCode;
            if (!string.IsNullOrWhiteSpace(equityholderNumber)) predicate = predicate.And(x => x.EQUITYHOLDERCODE == equityholderNumber);

            if (enrollmentPeriodId.HasValue && enrollmentPeriodId.Value > 0) predicate = predicate.And(x => x.ENROLLMENTPERIODID == enrollmentPeriodId.Value);

            var entities = context.ESPP_ELIGIBILITIES.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.ELIGIBILITYID,
                FirstName = x.FIRSTNAME,
                LastName = x.LASTNAME,
                MiddleName = x.MIDDLENAME,
                //                OwnerName = x.OWNERNAME,
                Address1 = x.ADDRESSLINE1,
                Address2 = x.ADDRESSLINE2,
                Address3 = x.ADDRESSLINE3,
                District = x.DISTRICTORREGION,
                City = x.CITY,
                State = x.STATEORPROVINCECODE,
                Postalcode = x.POSTALCODE,
                Country = x.COUNTRYCODE,
                EquityholderCode = x.EQUITYHOLDERCODE,
                ExerciseTreatment = x.EXERCISETAXTREATMENT,
                RelationshiptoCompany = x.RELATIONSHIPTOCOMPANYCODE,
                Email = x.EMAILADDRESS,
                DateOfBirth = x.BIRTHDATE,
                HireDate = x.HIREDATE,
                LineItem = x.LINEITEM,
                Usercode = x.USERCODE1,
                EnrollmentNumber = x.ENROLLMENTNUMBER,
                Status = x.ELIGIBILITYSTATUS,
                Section16Insider = x.SECTION16INSIDER,
                EligibilityDate = x.ELIGIBILITYDATE,
                ContributionGroup = x.ESPPCONTRIBUTIONGROUP,
                CompanyId = x.COMPANYID,
                AuthField1 = x.AUTHUSERDEFINEDFIELD1,
                AuthField2 = x.AUTHUSERDEFINEDFIELD2,
                AuthField3 = x.AUTHUSERDEFINEDFIELD3,
                AuthField4 = x.AUTHUSERDEFINEDFIELD4,
                EnrollmentPeriodId = x.ENROLLMENTPERIODID,
                OfferingPeriodId = x.OFFERINGPERIODID

            }).OrderBy(x => x.EquityholderCode);
            var translator = new ESPPEnumTranslator();

            foreach (var entity in entities)
            {
                var eligibility = new ESPPEligibility();
                eligibility.Id = entity.Id.ToInt();
                eligibility.EligibilityId = eligibility.Id;
                eligibility.CompanyId = entity.CompanyId.ToInt();
                eligibility.FirstName = entity.FirstName ?? "";
                eligibility.LastName = entity.LastName ?? "";
                eligibility.MiddleName = entity.MiddleName ?? "";
                //                eligibility.OwnerName = entity.OwnerName ?? "";
                eligibility.TaxId = GetDecryptedTaxId(eligibility.Id);
                eligibility.Section16Insider = entity.Section16Insider;
                eligibility.AddressLine1 = entity.Address1 ?? "";
                eligibility.AddressLine2 = entity.Address2 ?? "";
                eligibility.AddressLine3 = entity.Address3 ?? "";
                eligibility.DistrictOrRegion = entity.District ?? "";
                eligibility.City = entity.City ?? "";
                eligibility.StateorProvinceCode = entity.State ?? "";
                eligibility.CountryCode = entity.Country ?? "";
                eligibility.PostalCode = entity.Postalcode ?? "";
                eligibility.Equityholdercode = entity.EquityholderCode ?? "";
                if (entity.ExerciseTreatment == null)
                {
                    eligibility.ExerciseTaxTreatment = ESPPEligibilityExerciseTaxTreatment.Payment;
                }
                else
                {
                    eligibility.ExerciseTaxTreatment = translator.TranslateEsppEligibilityExerciseTax(entity.ExerciseTreatment);
                }
                eligibility.RelationshiptoCompanyCode = translator.TranslateEsppRelationshiptoCompany(entity.RelationshiptoCompany);
                eligibility.EmailAddress = entity.Email ?? "";
                eligibility.BirthDate = entity.DateOfBirth;
                eligibility.HireDate = entity.HireDate;
                eligibility.LineItem = entity.LineItem ?? "";
                eligibility.UserCode1 = entity.Usercode ?? "";
                eligibility.EnrollmentNumber = entity.EnrollmentNumber;
                eligibility.EligibilityStatus = (ESPPEligibilityStatus)entity.Status.ToInt();
                eligibility.EligibilityDate = entity.EligibilityDate;
                eligibility.EnrollmentPeriod = new ESPPEnrollmentPeriod();
                eligibility.EnrollmentPeriod.EnrollmentNumber = (decimal)entity.EnrollmentNumber;
                eligibility.ContributionGroup = (int?)entity.ContributionGroup;
                eligibility.AuthUserDefinedField1 = entity.AuthField1 ?? "";
                eligibility.AuthUserDefinedField2 = entity.AuthField2 ?? "";
                eligibility.AuthUserDefinedField3 = entity.AuthField3 ?? "";
                eligibility.AuthUserDefinedField4 = entity.AuthField4 ?? "";
                eligibility.EnrollmentPeriodId = entity.EnrollmentPeriodId.ToInt();
                eligibility.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                eligibilities.Add(eligibility);
            }
            return eligibilities;
        }

        [Trace]
        public ISaveResult PersistOfferingPeriod(int companyId, ESPPOfferingPeriod offeringPeriod, bool CreateNew)
        {
            var result = new SaveResult();
            ESPP_OFFERING_PERIOD entity;
            var translator = new ESPPEnumTranslator();
            if (CreateNew)
            {
                entity = new ESPP_OFFERING_PERIOD();
                context.ESPP_OFFERING_PERIODS.Add(entity);
                var key = context.Database.SqlQuery<int>("SELECT SEQ_ESPP_OFFERING_PERIOD.NEXTVAL FROM DUAL").FirstOrDefault();
                entity.OFFERINGPERIODID = key;
                entity.COMPANYID = companyId;
                result.CreatedIds.Add(key);
            }
            else
            {
                entity =
                    context.ESPP_OFFERING_PERIODS.FirstOrDefault(x => x.COMPANYID == companyId && x.OFFERINGPERIODID == offeringPeriod.Id);
            }

            if (entity == null)
            {
                result.Errors.Add("Unable to find the offering period to update");
                return result;
            }
            entity.OFFERINGPERIODNUM = offeringPeriod.OfferingPeriodNumber;
            entity.OFFERINGBEGINDATE = offeringPeriod.BeginDate;
            entity.OFFERINGENDDATE = offeringPeriod.EndDate;
            entity.FAIRMARKETVALUEATGRANTDATE = offeringPeriod.FairMarketValueAtGrant;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.USERCODE1 = offeringPeriod.OfferingPeriodUserCode1;
            entity.USERCODE2 = offeringPeriod.OfferingPeriodUserCode2;
            entity.OFFERINGDURATION = offeringPeriod.OfferingPeriodDuration;
            entity.OFFERINGUNITS = offeringPeriod.OfferingPeriodUnits;
            entity.PURCHASEDURATION = offeringPeriod.PurchasePeriodDuration;
            entity.ROLLFORWARDON = offeringPeriod.RollForwardOn;
            entity.DISCOUNTRATE = offeringPeriod.PurchasesAndContributions.DiscountRate;
            entity.OFFERINGSHARELIMIT = offeringPeriod.PurchasesAndContributions.OfferingShareLimit == 0 ? null : offeringPeriod.PurchasesAndContributions.OfferingShareLimit;
            entity.PURCHASESHARELIMIT = offeringPeriod.PurchasesAndContributions.PurchaseShareLimit == 0 ? null : offeringPeriod.PurchasesAndContributions.PurchaseShareLimit;
            entity.SINGLECONTRIBUTIONLIMIT = offeringPeriod.PurchasesAndContributions.SingleCashContributionLimit == 0 ? null : offeringPeriod.PurchasesAndContributions.SingleCashContributionLimit;
            entity.COMPANYLIMITPERPURCHASE = offeringPeriod.PurchasesAndContributions.AggregateShareLimit == 0 ? null : offeringPeriod.PurchasesAndContributions.AggregateShareLimit;
            entity.ANNUALCASHCONTRIBUTIONLIMIT = offeringPeriod.PurchasesAndContributions.AnnualCashContributionLimit == 0 ? null : offeringPeriod.PurchasesAndContributions.AnnualCashContributionLimit;
            entity.ANNUALSHARESLIMIT = offeringPeriod.PurchasesAndContributions.AnnualSharesLimit == 0 ? null : offeringPeriod.PurchasesAndContributions.AnnualSharesLimit;
            entity.CALENDARFISCALYEAR = offeringPeriod.PurchasesAndContributions.CalendarFiscalYear == null ? null : offeringPeriod.PurchasesAndContributions.CalendarFiscalYear;
            entity.USEEASIFORELIGIBILITY = offeringPeriod.UseCertentForEligibility ? "Y" : "N";
            entity.ALLOW_FRACTIONAL_PENNY_TRANS = offeringPeriod.AllowFractionalPenny ? "Y" : "N";
            entity.TOTALCASHCONTRIBUTIONLIMIT = offeringPeriod.PurchasesAndContributions.PurchaseTotalCashLimit == 0 ? null : offeringPeriod.PurchasesAndContributions.PurchaseTotalCashLimit;
            entity.ROLL_FORWARD_TO_NEW_OFFERING = offeringPeriod.RollForwardEnrollments;
            entity.ESPPPLANID = offeringPeriod.Plan.Id;
            entity.TERM_CONTRIB_TREATMENT =
                translator.TranslateTerminationContributionTreatment(
                    offeringPeriod.PurchasesAndContributions.TerminationContributionTreatment);
            entity.GRANTPACKAGECODEID = offeringPeriod.GrantPackeCodeId;
            if (offeringPeriod.ElectionSettings.AllowAmountBasedContributions)
            {
                entity.ALLOW_AMOUNT_CONTRIB = "Y";
                entity.AMOUNT_CONTRIB_MIN = offeringPeriod.ElectionSettings.MinimumAmountBasedContribution;
                entity.AMOUNT_CONTRIB_MAX = offeringPeriod.ElectionSettings.MaximumAmountBasedContribution;
            }
            else
            {
                entity.ALLOW_AMOUNT_CONTRIB = "N";
                entity.AMOUNT_CONTRIB_MIN = null;
                entity.AMOUNT_CONTRIB_MAX = null;
            }
            if (offeringPeriod.ElectionSettings.AllowPercentBasedContributions)
            {
                entity.ALLOW_PERCENT_CONTRIB = "Y";
                entity.PERCENT_CONTRIB_MIN = offeringPeriod.ElectionSettings.MinimumPercentBasedContribution;
                entity.PERCENT_CONTRIB_MAX = offeringPeriod.ElectionSettings.MaximumPercentBasedContribution;
            }
            else
            {
                entity.ALLOW_PERCENT_CONTRIB = "N";
                entity.PERCENT_CONTRIB_MIN = null;
                entity.PERCENT_CONTRIB_MAX = null;
            }
            entity.PAYROLL_DEDUCT_ELEC_TEXT = offeringPeriod.ElectionSettings.PayrollDeductionsPortalInstuctions;

            if (offeringPeriod.ElectionSettings.ShowIncAndDec == "Y")
            {
                entity.MID_CYCLE_CHANGES_ALLOWED = null;
                entity.MID_CYCLE_CHNG_ALLOWED_TIMES = null;

                entity.MID_CYCLE_DECREASE_ALLOWED = translator.TranslatePlanMidCycleDecrease(offeringPeriod.ElectionSettings.MidcycleDecreases);
                entity.MID_CYCLE_INCREASE_ALLOWED = translator.TranslatePlanMidCycleIncrease(offeringPeriod.ElectionSettings.MidcycleIncreases);

                if (offeringPeriod.ElectionSettings.TotalDecreasesAllowed > 0)
                {
                    entity.MID_CYCLE_DEC_ALLOWED_TIMES = offeringPeriod.ElectionSettings.TotalDecreasesAllowed;
                }
                else
                {
                    entity.MID_CYCLE_DEC_ALLOWED_TIMES = null;
                }

                if (offeringPeriod.ElectionSettings.TotalIncreasesAllowed > 0)
                {
                    entity.MID_CYCLE_INC_ALLOWED_TIMES = offeringPeriod.ElectionSettings.TotalIncreasesAllowed;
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

                entity.MID_CYCLE_CHANGES_ALLOWED = translator.TranslatePlanMidCycleChange(offeringPeriod.ElectionSettings.MidcycleChanges);
                if (offeringPeriod.ElectionSettings.TotalChangesAllowed > 0)
                {
                    entity.MID_CYCLE_CHNG_ALLOWED_TIMES = offeringPeriod.ElectionSettings.TotalChangesAllowed;
                }
                else
                {
                    entity.MID_CYCLE_CHNG_ALLOWED_TIMES = null;
                }
            }

            entity.LOCKOUT_PRIOR_TO_PP_DAYS = offeringPeriod.ElectionSettings.PurchasePeriodLockoutDays;




            entity.WITHDRAWALSALLOWED = offeringPeriod.ElectionSettings.AllowWithdrawals ? "Y" : "N";
            entity.LOCKOUTPERIOD_ALLOWWITHDRAW = offeringPeriod.ElectionSettings.AllowLockoutWithdrawal ? "Y" : "N";
            entity.INCL_SUSPEND_IN_DECREASE = offeringPeriod.ElectionSettings.IncSuspendAsDecrease ? "Y" : "N";
            entity.LOCKOUT_PERIOD_TEXT = offeringPeriod.ElectionSettings.LockoutPortalInstructions;

            entity.CEASE_PARTICIPATE_SEL_GROUP = translator.TranslatePlanParticpantWdSuspendRefund(offeringPeriod.ElectionSettings.ParticipantWdContribSuspendOption).ToInt();
            if (entity.CEASE_PARTICIPATE_SEL_GROUP == 1)
            {
                entity.SEL_GROUP1_TEXT = offeringPeriod.ElectionSettings.WithdrawalPortalInstructions;
                entity.SEL_GROUP2_TEXT = null;
                entity.SEL_GROUP3_SUSPEND_TEXT = null;
                entity.SEL_GROUP3_WITHDRAW_TEXT = null;
                entity.SEL_GROUP4_WITHDRAW_DAYS = null;
            }
            else if (entity.CEASE_PARTICIPATE_SEL_GROUP == 2)
            {
                entity.SEL_GROUP1_TEXT = null;
                entity.SEL_GROUP2_TEXT = offeringPeriod.ElectionSettings.WithdrawalPortalInstructions;
                entity.SEL_GROUP3_SUSPEND_TEXT = null;
                entity.SEL_GROUP3_WITHDRAW_TEXT = null;
                entity.SEL_GROUP4_WITHDRAW_DAYS = null;
            }
            else if (entity.CEASE_PARTICIPATE_SEL_GROUP == 3)
            {
                entity.SEL_GROUP1_TEXT = null;
                entity.SEL_GROUP2_TEXT = null;
                entity.SEL_GROUP3_WITHDRAW_TEXT = offeringPeriod.ElectionSettings.WithdrawalPortalInstructions;
                entity.SEL_GROUP3_SUSPEND_TEXT = offeringPeriod.ElectionSettings.SuspensionPortalInstruction;
                entity.SEL_GROUP4_WITHDRAW_DAYS = null;
            }
            else if (entity.CEASE_PARTICIPATE_SEL_GROUP == 4)
            {
                entity.SEL_GROUP1_TEXT = null;
                entity.SEL_GROUP2_TEXT = null;
                entity.SEL_GROUP3_WITHDRAW_TEXT = null;
                entity.SEL_GROUP3_SUSPEND_TEXT = null;
                entity.SEL_GROUP4_WITHDRAW_DAYS = offeringPeriod.ElectionSettings.WithdrawBeforeXDays;
            }
            else if (entity.CEASE_PARTICIPATE_SEL_GROUP == 5)
            {
                entity.SEL_GROUP1_TEXT = null;
                entity.SEL_GROUP2_TEXT = null;
                entity.SEL_GROUP3_WITHDRAW_TEXT = null;
                entity.SEL_GROUP3_SUSPEND_TEXT = null;
                entity.SEL_GROUP4_WITHDRAW_DAYS = null;
            }
            entity.APPLYMIDCYCLECHANGETO = offeringPeriod.ElectionSettings.ApplyMidcycleChangeTo;

            var esppSaleRestrictionEnabled = offeringPeriod.ESPPSaleRestriction != null && offeringPeriod.ESPPSaleRestriction.Enabled;
            var esppSaleRestrictionTerminationEnabled = esppSaleRestrictionEnabled && offeringPeriod.ESPPSaleRestriction.TerminationEnabled;
            entity.ESPP_SALE_RESTRICTION_ENABLED = esppSaleRestrictionEnabled ? "Y" : "N";
            entity.ESPP_RESTRICTION_TERM_ENABLED = esppSaleRestrictionTerminationEnabled ? "Y" : "N";
            if (esppSaleRestrictionEnabled)
            {
                entity.ESPP_SALE_RESTRICTION_DAYS = offeringPeriod.ESPPSaleRestriction.Days;
                entity.ESPP_SALE_RESTRICTION_MONTHS = offeringPeriod.ESPPSaleRestriction.Months;
                entity.ESPP_SALE_RESTRICTION_YEARS = offeringPeriod.ESPPSaleRestriction.Years;
            }
            else
            {
                entity.ESPP_SALE_RESTRICTION_DAYS = 0;
                entity.ESPP_SALE_RESTRICTION_MONTHS = 0;
                entity.ESPP_SALE_RESTRICTION_YEARS = 0;
            }

            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("There was an issue saving the offering period.");
                Log.Error(ex, "There was an error saving the offering period");
                return result;
            }
            return result;
        }

        [Trace]
        public ISaveResult SaveEnrollmentResidualHandling(int offeringPeriodId, ESPPEnrollment enrollment)
        {

            var result = new SaveResult();

            var enrl = context.ESPP_EMPLOYEE_ENROLLMENTS.FirstOrDefault(x => x.OFFERINGPERIODID == offeringPeriodId && x.ENROLLMENTID == enrollment.Id);

            if (enrl == null)
            {
                Log.Error("Unable to find enrollment to update Residual handling changes.");
                result.Errors.Add("Unable to find the enrollment to update Residual handling changes.");
                return result;
            }
            var translator = new ESPPEnumTranslator();
            enrl.FRACTIONREFUND = translator.TranslatePlanPostPurchaseResidualHandling(enrollment.FractionRefund);
            enrl.OVERLIMITREFUND = translator.TranslatePlanPostPurchaseResidualHandling(enrollment.OverlimitRefund);
            enrl.TERMCONTRIBTREATMENT = translator.TranslateTerminationContributionTreatment(enrollment.TerminationContributionTreatment);

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error saving changes to Enrollment {EnrollmentId}", enrollment.Id);
                result.Errors.Add("Unable to save changes to Enrollment.");
                return result;
            }
            return result;
        }

        [Trace]
        private ISaveResult PersistEnrollmentPeriod(int companyId, int offeringPeriodId, ESPPEnrollmentPeriod enrollmentPeriod)
        {
            ESPP_ENROLLMENT_PERIOD period;
            var result = new SaveResult();
            if (enrollmentPeriod.Id == 0)
            {
                period = new ESPP_ENROLLMENT_PERIOD();
                context.ESPP_ENROLLMENT_PERIODS.Add(period);
                var key =
                    context.Database.SqlQuery<int>("SELECT SEQ_ESPP_ENROLLMENT_PERIOD.NEXTVAL FROM DUAL")
                        .FirstOrDefault();
                period.ENROLLMENTPERIODID = key;
                period.COMPANYID = companyId;
                period.OFFERINGPERIODID = offeringPeriodId;
                result.CreatedIds.Add(key);
            }
            else
            {
                period =
                    context.ESPP_ENROLLMENT_PERIODS.FirstOrDefault(x => x.COMPANYID == companyId && x.ENROLLMENTPERIODID == enrollmentPeriod.Id);
            }
            if (period == null)
            {
                Log.Error("Unable to find enrollment to update.");
                result.Errors.Add("Unable to find the enrollment period to update.");
                return result;
            }
            period.PREFIX = enrollmentPeriod.Prefix;
            period.ENROLLMENTNUMBER = enrollmentPeriod.EnrollmentNumber;
            period.DESCRIPTION = enrollmentPeriod.Description;
            period.ENROLLMENTBEGINDATE = enrollmentPeriod.BeginDate;
            period.ENROLLMENTENDDATE = enrollmentPeriod.EndDate;
            period.LASTDAYTIME = enrollmentPeriod.CloseDayCutOffTime;
            period.PURCHASEPERIODID = enrollmentPeriod.PurchasePeriodId;

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error saving Enrollment period.");
                result.Errors.Add("Unable to save changes to Enrollment Period.");
                return result;
            }
            return result;
        }

        /// <summary>
        /// get decryptedtax id
        /// </summary>
        /// <param name="eligibilityId"></param>
        /// <returns></returns>
        [Trace]
        private string GetDecryptedTaxId(int eligibilityId)
        {
            var p1 = new OracleParameter("eligibilityId", eligibilityId);
            var parameters = new object[] { p1 };
            var result = context.Database.SqlQuery<string>("select decrypt(taxId) from espp_eligibility where eligibilityid = :eligibilityId", parameters).FirstOrDefault();
            return result;
        }

        /// <summary>
        /// get encrypted tax id
        /// </summary>
        /// <param name="taxId"></param>
        /// <returns></returns>
        [Trace]
        private string GetEncryptedTaxId(string taxId)
        {
            var p1 = new OracleParameter("taxId", taxId);
            var parameters = new object[] { p1 };
            var result = context.Database.SqlQuery<string>("select f_encrypt(:taxId) from dual", parameters).FirstOrDefault();
            return result;
        }


        [Trace]
        private ISaveResult PersistEligbility(int companyId, int userId, ESPPEligibility eligibility, bool createNew)
        {
            var result = new SaveResult();
            ESPP_ELIGIBILITY entity;
            var translator = new ESPPEnumTranslator();
            if (createNew)
            {
                entity = new ESPP_ELIGIBILITY();
                context.ESPP_ELIGIBILITIES.Add(entity);
                var key = context.Database.SqlQuery<int>("SELECT SEQ_ESPP_ELIGIBILITY.NEXTVAL FROM DUAL").FirstOrDefault();
                entity.ELIGIBILITYID = key;
                entity.COMPANYID = companyId;
                result.CreatedIds.Add(key);
            }
            else
            {
                DeleteEligibilty(companyId, eligibility.Id);
                //entity = context.ESPP_ELIGIBILITIES.FirstOrDefault(x =>x.COMPANYID == companyId && x.ELIGIBILITYID == eligibility.Id);
                entity = new ESPP_ELIGIBILITY();
                context.ESPP_ELIGIBILITIES.Add(entity);
                entity.ELIGIBILITYID = eligibility.Id;
                entity.COMPANYID = companyId;
            }

            entity.FIRSTNAME = eligibility.FirstName;
            entity.MIDDLENAME = eligibility.MiddleName;
            entity.LASTNAME = eligibility.LastName;
            entity.OWNERNAME = eligibility.OwnerName;
            entity.TAXID = GetEncryptedTaxId(eligibility.TaxId);// Encoding.UTF8.GetBytes(GetEncryptedTaxId( eligibility.TaxId));
            entity.SECTION16INSIDER = eligibility.Section16Insider;//.ConvertNullOrEmptyTo("N");

            entity.ADDRESSLINE1 = eligibility.AddressLine1;
            entity.ADDRESSLINE2 = eligibility.AddressLine2;
            entity.ADDRESSLINE3 = eligibility.AddressLine3;
            entity.DISTRICTORREGION = eligibility.DistrictOrRegion;

            entity.CITY = eligibility.City;
            entity.STATEORPROVINCECODE = eligibility.StateorProvinceCode;
            entity.POSTALCODE = eligibility.PostalCode;
            entity.COUNTRYCODE = eligibility.CountryCode;

            entity.EQUITYHOLDERCODE = eligibility.Equityholdercode;
            entity.RELATIONSHIPTOCOMPANYCODE = translator.TranslateEsppRelationshiptoCompany(eligibility.RelationshiptoCompanyCode);
            entity.EXERCISETAXTREATMENT = translator.TranslateEsppEligibilityExerciseTax(eligibility.ExerciseTaxTreatment);
            entity.EMAILADDRESS = eligibility.EmailAddress;

            entity.HIREDATE = eligibility.HireDate;
            entity.BIRTHDATE = eligibility.BirthDate;
            entity.LINEITEM = eligibility.LineItem;
            entity.USERCODE1 = eligibility.UserCode1;

            entity.ENROLLMENTNUMBER = eligibility.EnrollmentPeriod.EnrollmentNumber;
            entity.ELIGIBILITYDATE = eligibility.EligibilityDate?.Date;
            entity.ELIGIBILITYSTATUS = translator.TranslateEsppEligibilityStatus(eligibility.EligibilityStatus);
            entity.ESPPCONTRIBUTIONGROUP = eligibility.ContributionGroup;

            entity.AUTHUSERDEFINEDFIELD1 = eligibility.AuthUserDefinedField1;
            entity.AUTHUSERDEFINEDFIELD2 = eligibility.AuthUserDefinedField2;
            entity.AUTHUSERDEFINEDFIELD3 = eligibility.AuthUserDefinedField3;
            entity.AUTHUSERDEFINEDFIELD4 = eligibility.AuthUserDefinedField4;

            entity.ENROLLMENTPERIODID = eligibility.EnrollmentPeriodId;
            entity.OFFERINGPERIODID = eligibility.OfferingPeriodId;

            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save espp eligibility: {EligibilityId} for equity holder {EquityHolderCode}", eligibility.Id, eligibility.Equityholdercode);
                    result.Errors.Add("Database error during espp eligibility save operation");
                    result.Errors.Add(ex.Message);
                    trans.Rollback();
                }
            }
            return result;
        }

        [Trace]
        private ISaveResult PersistContribution(int companyId, ESPPContribution contribution, bool createNew, int userId)
        {
            var result = new SaveResult();
            ESPP_EMPLOYEE_TRANSACTION entity;
            var translator = new ESPPEnumTranslator();
            if (createNew)
            {
                entity = new ESPP_EMPLOYEE_TRANSACTION();
                var key =
                    context.Database.SqlQuery<int>("SELECT SEQ_ESPP_EMPLOYEE_TRANSACTION.NEXTVAL FROM DUAL")
                        .FirstOrDefault();
                entity.EMPLOYEETRANSACTIONID = key;
                context.ESPP_EMPLOYEE_TRANSACTIONS.Add(entity);
                result.CreatedIds.Add(key);
                entity.TRANSACTIONTYPECODE = translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.EmployeeContribution);
            }
            else
            {
                entity =
                    context.ESPP_EMPLOYEE_TRANSACTIONS.FirstOrDefault(
                        x =>
                            x.EMPLOYEETRANSACTIONID == contribution.Id &&
                            x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.COMPANYID == companyId);
            }
            if (entity != null)
            {
                entity.TRANSACTIONDATE = contribution.ContributionDate;
                entity.TRANSACTIONAMOUNTUS = contribution.Amount;
                entity.EQUITYHOLDERID = contribution.EquityHolder.Id;
                entity.CONTRIBUTIONTYPE = translator.TranslateESPPContributionType(contribution.EsppContributionType);
                entity.PURCHASEPERIODID = contribution.PurchasePeriodId;
                entity.TRANSACTIONSHARES = 0;

                if (_featureRepository.IsMulticurrencyEnabled(companyId))
                {
                    entity.FOREIGNCONTRIBUTIONAMOUNT = contribution.ContributionAmountInput;
                    entity.FOREIGNCONTRIBUTIONCURRENCY = contribution.ContributionCurrency;
                    entity.EXCHANGERATE = contribution.CurrencyExchangeRate;
                }

                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "There was an error saving contribution");
                    var errResult = new SaveResult();
                    errResult.Errors.Add("There was an error saving contributions");
                    return errResult;
                }
            }
            return result;
        }

        [Trace]
        private List<EnrollmentElectionType> GetElectionTypes(ElectionContributionMethod contributionMethod, bool suspend, bool refund,
            bool withdraw)
        {
            var elections = new List<EnrollmentElectionType>();
            if (contributionMethod == ElectionContributionMethod.Dollar ||
                contributionMethod == ElectionContributionMethod.Percentage)
            {
                elections.Add(EnrollmentElectionType.PayrollChange);
            }

            if (contributionMethod == ElectionContributionMethod.LumpSum)
            {
                elections.Add(EnrollmentElectionType.LumpSum);
            }

            if (suspend)
            {
                elections.Add(EnrollmentElectionType.Suspend);
            }

            if (withdraw)
            {
                elections.Add(EnrollmentElectionType.Withdraw);
            }

            if (refund)
            {
                elections.Add(EnrollmentElectionType.Refund);
            }
            return elections;
        }

        [Trace]
        public List<EquityHolder> GetEnrollmentParticipantList(int companyId, int userId, int offeringPeriodId, int enrollmentPeriodId, string searchTerm)
        {
            var equityholders = new List<EquityHolder>();

            using (var ctx = context.Database.Connection)
            {
                BuildFilterPredicateForProc(null, userId, companyId);
                equityholders = GetEnrollmentParticipantWithProc(companyId, offeringPeriodId, enrollmentPeriodId, searchTerm);
            }

            return equityholders;
        }

        [Trace]
        private List<EquityHolder> GetEnrollmentParticipantWithProc(int companyId, int offeringPeriodId, int enrollmentPeriodId, string searchTerm)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inofferingperiodid", offeringPeriodId);
            var p3 = new OracleParameter("inenrollmentperiodid", enrollmentPeriodId);
            var p4 = new OracleParameter("insearchterm", searchTerm);
            var p7 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4, p7 };
            var sql = @"BEGIN 
                            pkg_espp_eligibility.sp_espp_get_participant_list(incompanyid => :incompanyid,
                                             inofferingperiodid => :inofferingperiodid,
                                             inenrollmentperiodid => :inenrollmentperiodid,
                                             insearchterm => :insearchterm,
                                             or_cur => :or_cur);
                        END;";

            var result = new List<TempEquityholder>();
            var equityHolders = new List<EquityHolder>();
            try
            {
                result = context.Database.SqlQuery<TempEquityholder>(sql, parameters).ToList();
                foreach (var entity in result)
                {
                    var eqh = new EquityHolder();
                    eqh.Id = entity.Id.ToInt();
                    eqh.CompanyId = companyId;
                    eqh.FirstName = entity.Firstname ?? "";
                    eqh.MiddleName = entity.MiddleName ?? "";
                    eqh.LastName = entity.Lastname ?? "";
                    eqh.EquityHolderCode = entity.EquityHolderCode ?? "";
                    eqh.OwnerName = entity.OwnerName ?? "";
                    equityHolders.Add(eqh);
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get the list of equityholders");
            }
            return equityHolders;
        }

        //37294  
        [Trace]
        public List<ESPPEligibility> GetEligibilityParticipantList(int companyId, string searchTerm, int enrollmentPeriodId)
        //public List<ESPPEligibility> GetEligibilityParticipantList(int companyId, string searchTerm)
        {
            var count = 0;
            var equityholders = new List<ESPPEligibility>();
            using (var ctx = context.Database.Connection)
            {
                equityholders = GetEligibilityParticipantWithProc(companyId, searchTerm, enrollmentPeriodId);
                var allCodes = equityholders.Select(x => x.Equityholdercode).ToList();

                restrictionPredicate = restrictionPredicate.And(x => x.COMPANYID == companyId && allCodes.Any(y => y == x.EQUITYHOLDERCODE));

                var validCodes = context.EMS_EQUITYHOLDERS.AsExpandable().Where(restrictionPredicate).Select(x => x.EQUITYHOLDERCODE).ToList();

                equityholders = equityholders.Where(x => validCodes.Any(y => y == x.Equityholdercode)).ToList();
                //equityholders = GetEligibilityParticipantWithProc(companyId, searchTerm);
            }

            var tuple = Tuple.Create(count, equityholders);
            return equityholders;
        }

        //37294  
        [Trace]
        private List<ESPPEligibility> GetEligibilityParticipantWithProc(int companyId, string searchTerm, int enrollmentPeriodId)
        //private List<ESPPEligibility> GetEligibilityParticipantWithProc(int companyId, string searchTerm)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inenrollmentperiodid", enrollmentPeriodId);
            var p3 = new OracleParameter("insearchterm", searchTerm);
            var p5 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p5 };
            //var parameters = new object[] { p1, p3, p5 };
            var sql = @"BEGIN 
                            pkg_espp_eligibility.sp_espp_get_eqhs_eligibility(incompanyid => :incompanyid,
                                             inenrollmentperiodid => :inenrollmentperiodid,
                                             insearchterm => :insearchterm,
                                             or_cur => :or_cur);
                        END;";

            var result = new List<ESPPEligibility>();
            var translator = new ESPPEnumTranslator();
            var equityHolders = new List<ESPPEligibility>();
            try
            {
                result = context.Database.SqlQuery<ESPPEligibility>(sql, parameters).ToList();
                foreach (var entity in result)
                {
                    var eqh = new ESPPEligibility();
                    eqh.CompanyId = companyId;
                    eqh.FirstName = entity.FirstName ?? "";
                    eqh.MiddleName = entity.MiddleName ?? "";
                    eqh.LastName = entity.LastName ?? "";
                    eqh.Equityholdercode = entity.Equityholdercode ?? "";
                    eqh.TaxId = entity.TaxId ?? "";
                    eqh.AddressLine1 = entity.AddressLine1 ?? "";
                    eqh.AddressLine2 = entity.AddressLine2 ?? "";
                    eqh.AddressLine3 = entity.AddressLine3 ?? "";
                    eqh.DistrictOrRegion = entity.DistrictOrRegion ?? "";
                    eqh.City = entity.City ?? "";
                    eqh.StateorProvinceCode = entity.StateorProvinceCode ?? "";
                    eqh.PostalCode = entity.PostalCode ?? "";
                    eqh.CountryCode = entity.CountryCode ?? "";
                    eqh.Section16Insider = entity.Section16Insider ?? "";
                    eqh.Equityholdercode = entity.Equityholdercode ?? "";
                    if (entity.ExerciseTax != null)
                        eqh.ExerciseTaxTreatment = translator.TranslateEsppEligibilityExerciseTax(entity.ExerciseTax);
                    if (entity.RelationshiptoCompany != null)
                        eqh.RelationshiptoCompanyCode = translator.TranslateEsppRelationshiptoCompany(entity.RelationshiptoCompany);
                    eqh.EmailAddress = entity.EmailAddress ?? "";
                    eqh.OwnerName = entity.OwnerName ?? "";
                    eqh.BirthDate = entity.BirthDate;
                    eqh.HireDate = entity.HireDate;

                    equityHolders.Add(eqh);
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get the list of equityholders");
            }
            return equityHolders;
        }

        [Trace]
        public string GetEnrollmentCurrencyForEquityHolder(int companyId, int offeringPeriodId, int purchasePeriodId, int equityHolderId)
        {
            var ppBeginDate =
                  context.ESPP_PURCHASE_PERIODS.Where(x => x.PURCHASEPERIODID == purchasePeriodId).Select(x => x.PERIODBEGINDATE).FirstOrDefault();
            var result = context.ESPP_EMPLOYEE_ENROLLMENTS
                                .AsExpandable()
                                .Where(x => x.OFFERINGPERIODID == offeringPeriodId
                                            && x.ENROLLMENTSTATUS != "N"
                                            && x.EMS_EQUITYHOLDER.COMPANYID == companyId
                                            && x.ASOFDATE <= ppBeginDate
                                            && x.EQUITYHOLDERID == equityHolderId)
                                .Select(x => new
                                {
                                    Currency = context.ESPP_PAYROLL_ELECTIONS
                                                    .Where(pe => pe.ENROLLMENTID == x.ENROLLMENTID)
                                                    .Select(pe => pe.ENROLLMENTCURRENCY)
                                                    .FirstOrDefault()
                                })
                                .FirstOrDefault();
            return result?.Currency ?? string.Empty;
        }

        [Trace]
        public List<EquityHolder> GetEquityholderListForContribution(int companyId, int offeringPeriodId, int purchasePeriodId, string searchTerm, int page, int pageSize)
        {
            var eqhlist = new List<EquityHolder>();

            var ppBeginDate =
                  context.ESPP_PURCHASE_PERIODS.Where(x => x.PURCHASEPERIODID == purchasePeriodId).Select(x => x.PERIODBEGINDATE).FirstOrDefault();

            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_ENROLLMENT>();
            predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId && x.ENROLLMENTSTATUS != "N"
                                           && x.EMS_EQUITYHOLDER.COMPANYID == companyId && x.ASOFDATE <= ppBeginDate);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            if (searchTerm != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchTerm.ToLower()) || x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchTerm.ToLower())
                                               || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchTerm.ToLower()) || x.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchTerm.ToLower()));
            }
            var entities = context.ESPP_EMPLOYEE_ENROLLMENTS.AsExpandable().Where(predicate).Select(x => new
            {
                EQUITYHOLDERID = x.EQUITYHOLDERID,
                EQUITYHOLDERCODE = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                FIRSTNAME = x.EMS_EQUITYHOLDER.FIRSTNAME,
                LASTNAME = x.EMS_EQUITYHOLDER.LASTNAME,
                OWNERNAME = x.EMS_EQUITYHOLDER.OWNERNAME
            }).Sort("LASTNAME", false);

            var materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            foreach (var entity in materialized)
            {
                var eqh = new EquityHolder();
                eqh.EquityHolderId = entity.EQUITYHOLDERID.ToInt();
                eqh.Id = eqh.EquityHolderId;
                eqh.EquityHolderCode = entity.EQUITYHOLDERCODE;
                eqh.FirstName = entity.FIRSTNAME.ConvertNullOrEmptyTo("");
                eqh.LastName = entity.LASTNAME.ConvertNullOrEmptyTo("");
                eqh.OwnerName = entity.OWNERNAME.ConvertNullOrEmptyTo("");
                eqhlist.Add(eqh);
            }
            var result = eqhlist.OrderBy(x => x.LastName);
            return result.ToList();
        }

        [Trace]
        public int CountEquityholderListForContribution(int companyId, int offeringPeriodId, int purchasePeriodId, string searchTerm)
        {
            var ppBeginDate =
                context.ESPP_PURCHASE_PERIODS.Where(x => x.PURCHASEPERIODID == purchasePeriodId).Select(x => x.PERIODBEGINDATE).FirstOrDefault();

            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_ENROLLMENT>();
            predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId && x.ENROLLMENTSTATUS != "N"
                                           && x.EMS_EQUITYHOLDER.COMPANYID == companyId && x.ASOFDATE <= ppBeginDate);
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            if (searchTerm != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchTerm.ToLower()) || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchTerm.ToLower()));
            }
            var count = context.ESPP_EMPLOYEE_ENROLLMENTS.AsExpandable().Where(predicate).Count();
            return count;

        }

        [Trace]
        public int GetActiveEnrollmentPeriod(int offeringPeriodId)
        {
            var currentDate = DateTime.Now.Date;
            var activeEnrollmentPeriod = context.ESPP_ENROLLMENT_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId &&
            x.ENROLLMENTBEGINDATE <= currentDate && x.ENROLLMENTENDDATE >= currentDate).Count();
            if (activeEnrollmentPeriod > 0) return 1;
            else return 0;

        }

        [Trace]
        public int GetActiveEnrollmentPeriodId(int offeringPeriodId)
        {
            var currentDate = DateTime.Now.Date;
            var activeEnrollmentPeriod = context.ESPP_ENROLLMENT_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId &&
            x.ENROLLMENTBEGINDATE <= currentDate && x.ENROLLMENTENDDATE >= currentDate).FirstOrDefault();
            if (activeEnrollmentPeriod != null && activeEnrollmentPeriod.ENROLLMENTPERIODID > 0) return activeEnrollmentPeriod.ENROLLMENTPERIODID.ToInt();
            else return 0;
        }

        [Trace]
        public Tuple<int, List<ESPPEnrollmentList>> GetESPPEnrollmentList(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var count = 0;
            var EnrollmentList = new List<ESPPEnrollmentList>();

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                BuildFilterPredicateForEnrollmentListSP(filters);
                count = GetESPPEnrollmentListCountUsingProc(companyId);
                var sort = ParseEnrollmentListSortColumn(sortColumn);
                EnrollmentList = GetESPPEnrollmentListWithProc(companyId, page, pageSize, sort, sortDescending, 0);
            }

            var tuple = Tuple.Create(count, EnrollmentList);
            return tuple;
        }

        [Trace]
        private int GetESPPEnrollmentListCountUsingProc(int companyId)
        {

            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("outcount", OracleDbType.Int32, ParameterDirection.Output);

            var parameters = new object[] { p1, p2 };
            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.sp_espp_get_EnrollPage_count(incompanyid => :incompanyid,
                                             outcount => :outcount);
                        END;";
            var result = 0;
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                result = p2.Value.ToInt();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get the total number of purchases");
            }
            return result;
        }

        [Trace]
        private List<ESPPEnrollmentList> GetESPPEnrollmentListWithProc(int companyId, int page, int pageSize, string sort, bool sortDescending, int includetemptable)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p3 = new OracleParameter("insortcol", sort);
            var p4 = new OracleParameter("insortdir", sortDescending ? "desc" : "asc");
            var p5 = new OracleParameter("inpage", page);
            var p6 = new OracleParameter("inpagesize", pageSize);
            var p8 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p3, p4, p5, p6, p8 };
            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.sp_espp_get_EnrollPage_List(incompanyid => :incompanyid,
                                             insortcol => :insortcol,
                                             insortdir => :insortdir,
                                             inpage => :inpage,
                                             inpagesize => :inpagesize,
                                             or_cur => :or_cur);
                        END;";
            var result = new List<ESPPEnrollmentList>();
            try
            {
                result = context.Database.SqlQuery<ESPPEnrollmentList>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
            }
            return result.OrderBy(x => x.LastModDateTime).ToList();
        }

        [Trace]
        private void BuildFilterPredicateForEnrollmentListSP(Dictionary<string, List<string>> filters)
        {
            var filterGraph = new ReportFilterGraph
            {
                Filters = new List<ReportFilter>()
            };
            if (filters != null)
            {
                foreach (var i in filters)
                {
                    var searchItem = i.Value.FirstOrDefault();
                    switch (i.Key.ToUpper())
                    {
                        case "NAME":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "NAME",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "EQUITYHOLDERCODE":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "EQUITYHOLDERCODE",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "PLANNAME":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PLANNAME",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;

                        case "OPNAME":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "OPNAME",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "OPBEGINDATE":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "OPBEGINDATE", FilterType = FilterType.DateRange };
                                if (filters["opBeginDate"][0] != null && filters["opBeginDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["opBeginDate"][0].ToDateTime().ToString("d") });
                                if (filters["opBeginDate"][1] != null && filters["opBeginDate"][1] != "")
                                {
                                    if (filters["opBeginDate"][0] == null || filters["opBeginDate"][0] == "")
                                        r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = "1/1/1900" });
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["opBeginDate"][1].ToDateTime().ToString("d") });
                                }
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "OPENDDATE":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "OPENDDATE", FilterType = FilterType.DateRange };
                                if (filters["opEndDate"][0] != null && filters["opEndDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["opEndDate"][0].ToDateTime().ToString("d") });
                                if (filters["opEndDate"][1] != null && filters["opEndDate"][1] != "")
                                {
                                    if (filters["opEndDate"][0] == null || filters["opEndDate"][0] == "")
                                        r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = "1/1/1900" });
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["opEndDate"][1].ToDateTime().ToString("d") });
                                }
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "PPNAME":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PPNAME",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "PPBEGINDATE":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "PPBEGINDATE", FilterType = FilterType.DateRange };
                                if (filters["ppBeginDate"][0] != null && filters["ppBeginDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["ppBeginDate"][0].ToDateTime().ToString("d") });
                                if (filters["ppBeginDate"][1] != null && filters["ppBeginDate"][1] != "")
                                {
                                    if (filters["ppBeginDate"][0] == null || filters["ppBeginDate"][0] == "")
                                        r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = "1/1/1900" });
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["ppBeginDate"][1].ToDateTime().ToString("d") });
                                }
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "PPENDDATE":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "PPENDDATE", FilterType = FilterType.DateRange };
                                if (filters["ppEndDate"][0] != null && filters["ppEndDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["ppEndDate"][0].ToDateTime().ToString("d") });
                                if (filters["ppEndDate"][1] != null && filters["ppEndDate"][1] != "")
                                {
                                    if (filters["ppEndDate"][0] == null || filters["ppEndDate"][0] == "")
                                        r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = "1/1/1900" });
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["ppEndDate"][1].ToDateTime().ToString("d") });
                                }
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "TERMINATIONDATE":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "TERMINATIONDATE", FilterType = FilterType.DateRange };
                                if (filters["terminationDate"][0] != null && filters["terminationDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["terminationDate"][0].ToDateTime().ToString("d") });
                                if (filters["terminationDate"][1] != null && filters["terminationDate"][1] != "")
                                {
                                    if (filters["terminationDate"][0] == null || filters["terminationDate"][0] == "")
                                        r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = "1/1/1900" });
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["terminationDate"][1].ToDateTime().ToString("d") });
                                }
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "ENROLLMENTSTATUS":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "ENROLLMENTSTATUS",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "PAYROLLSITEID":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PAYROLLSITEID",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "PAYROLLLOCATION":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PAYROLLLOCATION",
                                FilterType = FilterType.Text,
                                ReportFilterItems =
                                    new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "ELECTIONDATE":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "ELECTIONDATE", FilterType = FilterType.DateRange };
                                if (filters["electionDate"][0] != null && filters["electionDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["electionDate"][0].ToDateTime().ToString("d") });
                                if (filters["electionDate"][1] != null && filters["electionDate"][1] != "")
                                {
                                    if (filters["electionDate"][0] == null || filters["electionDate"][0] == "")
                                        r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = "1/1/1900" });
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["electionDate"][1].ToDateTime().ToString("d") });
                                }
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "PAYROLLAMOUNT":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "PAYROLLAMOUNT",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "ENROLLMENTTYPE":
                            if (filters["enrollmentType"].Count > 0)
                            {
                                var searchItems = filters["enrollmentType"].ToList();
                                List<string> acceptableItems = filters["enrollmentType"].ToList();
                                acceptableItems.ForEach(si =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "ENROLLMENTTYPE",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = si } }
                                    });
                                });
                            }
                            break;
                        case "LASTMODDATETIME":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "LASTMODDATETIME", FilterType = FilterType.DateRange };
                                if (filters["lastModDateTime"][0] != null && filters["lastModDateTime"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["lastModDateTime"][0].ToDateTime().ToString("d") });
                                if (filters["lastModDateTime"][1] != null && filters["lastModDateTime"][1] != "")
                                {
                                    if (filters["lastModDateTime"][0] == null || filters["lastModDateTime"][0] == "")
                                        r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = "1/1/1900" });
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["lastModDateTime"][1].ToDateTime().ToString("d") });
                                }
                                filterGraph.Filters.Add(r);
                            }
                            break;
                    }
                }

            }
            SaveReportParameters(filterGraph);
        }

        [Trace]
        private string ParseEnrollmentListSortColumn(string sortCol)
        {
            switch (sortCol)
            {
                case "name": return "NAME";
                case "equityholdercode": return "EQUITYHOLDERCODE";
                case "planName": return "PLANNAME";
                case "offeringPeriod": return "OFFERINGPERIOD";
                case "purchasePeriod": return "PURCHASEPERIOD";
                case "employeeStatus": return "EMPLOYEESTATUS";
                case "enrollmentStatus": return "ENROLLMENTSTATUS";
                case "electionType": return "ELECTIONTYPE";
                case "electionDate": return "ELECTIONDATE";
                case "payrollAmount": return "PAYROLLAMOUNT";
                case "lumpSumAmount": return "LUMPSUMAMOUNT";
                case "enrollmentType": return "ENROLLMENTTYPE";
                case "lastModDateTime": return "LASTMODDATETIME";
                case "district": return "DISTRICT";
                case "state": return "STATE";
                case "country": return "COUNTRY";
                case "payrollSiteId": return "PAYROLLSITEID";
                case "payrollLocation": return "PAYROLLLOCATION";
                default: return "NAME";
            }
        }

        [Trace]
        public string GetContinueWithPurchase(int purchasePeriodId)
        {

            var p1 = new OracleParameter("inpurchaseperiodid", purchasePeriodId);
            var p2 = new OracleParameter("outflag", OracleDbType.Int32, ParameterDirection.Output);

            var parameters = new object[] { p1, p2 };
            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.sp_can_proceed_with_purchase(inpurchaseperiodid => :inpurchaseperiodid,
                                             outflag => :outflag);
                        END;";
            var result = "";
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                result = p2.Value.ToString();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to find if we can continue with purchase");
            }
            return result;
        }

        [Trace]
        public string CheckForOverlappingOPs(int companyId, int enrollmentPeriodId, int equityHolderId)
        {
            //NOTE: this code is duplicated in pkg_espp_offering_period.f_espp_eqh_has_overlapping_ops.
            //      make sure to change it there too

            //couldn't figure out how to pass a boolean back through angular to the UI, so passing "true"/"false" as a string
            string eqhHasOverlappingOPs = "false";

            string allowSingleEP = (from p in context.ESPP_PLANS
                                    join op in context.ESPP_OFFERING_PERIODS
                                               on p.ESPPPLANID equals op.ESPPPLANID
                                    join ep in context.ESPP_ENROLLMENT_PERIODS
                                               on op.OFFERINGPERIODID equals ep.OFFERINGPERIODID
                                    where op.COMPANYID == companyId
                                          && ep.ENROLLMENTPERIODID == enrollmentPeriodId
                                    select p.RESTRICTTOSINGLEOFFERINGPERIOD).FirstOrDefault().ToString();

            if (allowSingleEP == "Y")
            {

                decimal validEquityHolderId = 0;

                validEquityHolderId = (from eqh in context.EMS_EQUITYHOLDERS
                                       where eqh.EQUITYHOLDERID == equityHolderId
                                               && eqh.COMPANYID == companyId
                                       select eqh.EQUITYHOLDERID).FirstOrDefault();

                if (validEquityHolderId == 0)
                {

                    //NOTE: the equityholder value passed in could be the eqh id, or instead be the eligibility id if one is required (no idea why it's done that way).
                    //      the code below checks to see if the passed in value is the eqh id.  if it doesn't find one that matches, then is checks for it as the eligiblity id.
                    string eqhCode = (from el in context.ESPP_ELIGIBILITIES
                                      where el.ELIGIBILITYID == equityHolderId
                                             && el.COMPANYID == companyId
                                             && el.ENROLLMENTPERIODID == enrollmentPeriodId
                                      select el.EQUITYHOLDERCODE).FirstOrDefault();

                    validEquityHolderId = (from eqh in context.EMS_EQUITYHOLDERS
                                           where eqh.COMPANYID == companyId
                                                 && eqh.EQUITYHOLDERCODE == eqhCode
                                           select eqh.EQUITYHOLDERID).FirstOrDefault();
                }

                var beginDates = from ep1 in context.ESPP_ENROLLMENT_PERIODS
                                 join op1 in context.ESPP_OFFERING_PERIODS
                                       on ep1.OFFERINGPERIODID equals op1.OFFERINGPERIODID
                                 join pp1 in context.ESPP_PURCHASE_PERIODS
                                      on ep1.PURCHASEPERIODID equals pp1.PURCHASEPERIODID into purchPer
                                 from pur in purchPer.DefaultIfEmpty()
                                 select new
                                 {
                                     enrollmentPeriodId = ep1.ENROLLMENTPERIODID,
                                     esppPlanID = op1.ESPPPLANID,
                                     periodBeginDate = pur == null ? op1.OFFERINGBEGINDATE : pur.PERIODBEGINDATE
                                 };

                List<decimal> eqhsWithOverlappingOPsAndSpecificPPs = (from op in context.ESPP_OFFERING_PERIODS
                                                                      join ee in context.ESPP_EMPLOYEE_ENROLLMENTS
                                                                                 on op.OFFERINGPERIODID equals ee.OFFERINGPERIODID
                                                                      join pp in context.ESPP_PURCHASE_PERIODS
                                                                                 on ee.PURCHASEPERIODID equals pp.PURCHASEPERIODID
                                                                      where op.COMPANYID == companyId
                                                                            && ee.EQUITYHOLDERID == validEquityHolderId
                                                                            && ee.WITHDRAWDATE == null
                                                                            && pp.PERIODBEGINDATE <= (from ep2 in context.ESPP_ENROLLMENT_PERIODS
                                                                                                      join op2 in context.ESPP_OFFERING_PERIODS
                                                                                                              on ep2.OFFERINGPERIODID equals op2.OFFERINGPERIODID
                                                                                                      where ep2.ENROLLMENTPERIODID == enrollmentPeriodId
                                                                                                              && op.ESPPPLANID == op2.ESPPPLANID
                                                                                                      select op2.OFFERINGENDDATE).FirstOrDefault()
                                                                            && op.OFFERINGENDDATE >= (from bd in beginDates
                                                                                                      where bd.enrollmentPeriodId == enrollmentPeriodId
                                                                                                              && op.ESPPPLANID == bd.esppPlanID
                                                                                                      select bd.periodBeginDate).FirstOrDefault()
                                                                      select ee.EQUITYHOLDERID).ToList();




                List<decimal> eqhsWithOverlappingOPsAndEntireOPPPs = (from op in context.ESPP_OFFERING_PERIODS
                                                                      join ee in context.ESPP_EMPLOYEE_ENROLLMENTS
                                                                                 on op.OFFERINGPERIODID equals ee.OFFERINGPERIODID
                                                                      join ep in context.ESPP_ENROLLMENT_PERIODS
                                                                                 on ee.ENROLLMENTPERIODID equals ep.ENROLLMENTPERIODID
                                                                      where op.COMPANYID == companyId
                                                                            && ee.EQUITYHOLDERID == validEquityHolderId
                                                                            && ee.WITHDRAWDATE == null
                                                                            && ep.PURCHASEPERIODID == null
                                                                            && op.OFFERINGBEGINDATE <= (from ep3 in context.ESPP_ENROLLMENT_PERIODS
                                                                                                        join op3 in context.ESPP_OFFERING_PERIODS
                                                                                                                on ep3.OFFERINGPERIODID equals op3.OFFERINGPERIODID
                                                                                                        where ep3.ENROLLMENTPERIODID == enrollmentPeriodId
                                                                                                                && op.ESPPPLANID == op3.ESPPPLANID
                                                                                                        select op3.OFFERINGENDDATE).FirstOrDefault()
                                                                            && op.OFFERINGENDDATE >= (from bd in beginDates
                                                                                                      where bd.enrollmentPeriodId == enrollmentPeriodId
                                                                                                              && op.ESPPPLANID == bd.esppPlanID
                                                                                                      select bd.periodBeginDate).FirstOrDefault()
                                                                      select ee.EQUITYHOLDERID).ToList();

                if (eqhsWithOverlappingOPsAndSpecificPPs.Contains(validEquityHolderId) || eqhsWithOverlappingOPsAndEntireOPPPs.Contains(validEquityHolderId))
                {
                    eqhHasOverlappingOPs = "true";
                }
            }

            return eqhHasOverlappingOPs;
        }
    }
}
