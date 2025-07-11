using EntityFramework.Functions;
using System;
using System.Data.Entity;

namespace EM.Entities.Functions
{
    public static class OracleFunctions
    {
        /// <summary>
        /// Share balance for options
        /// </summary>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_GRANT_SHARE_BALANCE")]
        public static decimal F_BS__EMS_GRANT_SHARE_BALANCE(decimal InGrantID, DateTime InAsofDate)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }

        /// <summary>
        /// Wrapper for PKG_EMS_OPTION_CANCELLATION.f_shares_cancelled
        /// </summary>
        /// <param name="p_grantid"></param>
        /// <param name="p_asofdate"></param>
        /// <param name="p_transactioncode">CANP, CANT, or ALL</param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_SHARES_CANCELLED")]
        public static decimal F_WRAP_OPTION_SHARES_CANCELLED(decimal p_grantid, DateTime p_asofdate, string p_transactioncode)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }
        /// <summary>
        /// Wrapper for  pkg_espp_offeringPeriods.get_PayrollSiteId
        /// </summary>
        /// <param name="InCompanyId"></param>
        /// <param name="InEquityholderId"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PAYROLL_SITE_ID")]
        public static string F_WRAP_PAYROLL_SITE_ID(decimal InCompanyId, decimal InEquityholderId)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }

        /// <summary>
        /// Wrapper for PKG_LOGI_DATACUBE.GET_FORFEITUREMETHOD
        /// </summary>
        /// <param name="P_COMPANYID">The company ID.</param>
        /// <param name="INEXPGROUPID">The experience group ID.</param>
        /// <param name="INVESTINGYEARS">The number of investing years.</param>
        /// <param name="INAWARDTYPE">The award type.</param>
        /// <param name="INASOFDATE">The "as of" date.</param>
        /// <param name="P_GRANTID">The grant ID (optional).</param>
        /// <param name="P_GRANTTABLE">The grant table.</param>
        /// <returns>The forfeiture method description.</returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_GET_FORFEITUREMETHOD")]
        public static string F_WRAP_GET_FORFEITUREMETHOD(long P_COMPANYID, decimal INEXPGROUPID, decimal INVESTINGYEARS, string INAWARDTYPE, DateTime INASOFDATE, long P_GRANTID, string P_GRANTTABLE)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }
        /// <summary>
        /// Wrapper for PKG_EMS_RS_CANCELLATION.f_shares_cancelled
        /// </summary>
        /// <param name="p_rsawardid"></param>
        /// <param name="p_asofdate"></param>
        /// <param name="p_cancellationreason">CANP, CANT, or ALL</param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_RS_SHARES_CANCELLED")]
        public static decimal F_WRAP_RS_SHARES_CANCELLED(decimal p_rsawardid, DateTime p_asofdate, string p_cancellationreason)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get share balance for RS. 
        /// </summary>
        /// <param name="in_rsawardid"></param>
        /// <param name="in_asofdate"></param>
        /// <param name="in_calledfromWtAvgShrs"></param>
        /// <param name="in_includeDivEquiv"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_RS_SHARE_BALANCE")]
        public static decimal F_EMS_RS_SHARE_BALANCE(decimal in_rsawardid, DateTime in_asofdate, string in_calledfromWtAvgShrs, string in_includeDivEquiv)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get outsanding shares for RS. 
        /// </summary>
        /// <param name="in_rsawardid"></param>
        /// <param name="in_asofdate"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_RS_SHARE_OUTSTANDING")]
        public static decimal F_EMS_RS_SHARE_OUTSTANDING(decimal in_rsawardid, DateTime in_asofdate)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get vested shares RS. 
        /// </summary>
        /// <param name="in_rsawardid"></param>
        /// <param name="in_asofdate"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_RS_SHARES_VESTED")]
        public static decimal F_EMS_RS_SHARES_VESTED(decimal in_rsawardid, DateTime in_asofdate)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }
        /// <summary>
        /// Get PIU Shares repurchased 
        /// </summary>
        /// <param name="in_rsawardid"></param>
        /// <param name="in_asofdate"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_PIU_SHARES_REPURCHASED")]
        public static decimal F_EMS_PIU_SHARES_REPURCHASED(decimal in_rsawardid, DateTime in_asofdate)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get shares cancelled for RS
        /// </summary>
        /// <param name="in_rsawardid"></param>
        /// <param name="in_fromdate"></param>
        /// <param name="in_todate"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_RS_GET_SHARES_FORF")]
        public static decimal F_EMS_RS_GET_SHARES_FORF(decimal in_rsawardid, DateTime in_fromdate, DateTime in_todate)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the Last Refresh Date Timestamp
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_LAST_REFRESH_TIMESTAMP")]
        public static DateTime? F_EMS_GET_LAST_REFRESH_TIMESTAMP()
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the expiration status for FTP password
        /// </summary>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EMS_SERV_U")]
        public static DateTime? F_WRAP_PKG_EMS_SERV_U(string loginId)
        {
            // must be called from EF and not here
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get DEU's cancelled from pkg_ems_deu.f_ems_deu_cancelled
        /// </summary>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_DEU_CANCELLED")]
        public static decimal F_WRAP_DEU_CANCELLED(decimal p_indeuid, DateTime? p_inasofdate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get the tax amount from a tax event
        /// </summary>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_TRANSACTION_TAX_AMOUNT")]
        public static decimal F_EMS_TRANSACTION_TAX_AMOUNT(decimal InTransactionID, string InTransactionTypeCode)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get the taxable gain from a tax event
        /// </summary>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_TRANSACTION_TAXABLE_GAIN")]
        public static decimal F_EMS_TRANSACTION_TAXABLE_GAIN(decimal? InRSAwardID, string InTransactionTypeCode, decimal? InSharesExercised, decimal? InSameDaySaleShares, string InStatus, DateTime? InExerciseDate, decimal? InExercisePrice, decimal? InMarketPrice, decimal? InGrantID, string InTaxPriceCode, decimal? InTradePrice, decimal? InForceRecalc, decimal InExerciseID)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_TRX_TYPE_RS")]
        public static string F_EMS_GET_TRX_TYPE_RS(decimal InTransactionID)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets incremental shares for a performance option/award
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_PERF_INCREMENTAL_SHARES")]
        public static decimal F_EMS_PERF_INCREMENTAL_SHARES(decimal InCompanyid, decimal InAwardID, string in_awardTable, DateTime InAsofDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets shares vested for a performance award
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_SHARES_VESTED")]
        public static decimal F_EMS_SHARES_VESTED(decimal InVestingScheduleID, DateTime InVestingStartDate, DateTime InAsofDate, decimal InSharesGranted, string InRoundingType, decimal InSecurityID, int InSplitAdjust)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets shares vested for a grant/award
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_SHARES_VESTED")]
        public static decimal? F_EMS_GET_SHARES_VESTED(decimal in_awardid, string in_awardtype, DateTime in_asofdate, string in_deduct_shrscancelled, string in_expense_purpose, string inCanc4MktBased)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets equity holder name
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_EQUITYHOLDER_NAME")]
        public static string F_EMS_EQUITYHOLDER_NAME(decimal InEquityHolderID, string InNameFormat, decimal? InCompanyID, decimal? InRoleId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets shares vested for a grant/award
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EMS_RPT_SAVE_PARMS")]
        public static decimal F_WRAP_PKG_EMS_RPT_SAVE_PARMS(string InParamCode, string InParamValue, string InParamId, DateTime? InParamFromDate, DateTime? InParamToDate)
        {
            throw new NotSupportedException();
        }


        /// <summary>
        /// Gets award name for grant id
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_FMT_GRANT_NUMBER")]
        public static string F_BS__EMS_FMT_GRANT_NUMBER(decimal InGrantId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets award name for award id
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_FMT_AWARD_NUMBER")]
        public static string F_BS__EMS_FMT_AWARD_NUMBER(decimal InAwardId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets award prefix for grant id
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_FMT_GRANT_PREFIX")]
        public static string F_BS__EMS_FMT_GRANT_PREFIX(decimal InGrantId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets award suffix for grant id
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_FMT_GRANT_SUFFIX")]
        public static string F_BS__EMS_FMT_GRANT_SUFFIX(decimal InGrantId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets award prefix for award id
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_FMT_AWARD_PREFIX")]
        public static string F_BS__EMS_FMT_AWARD_PREFIX(decimal InAwardId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets award suffix for award id
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_FMT_AWARD_SUFFIX")]
        public static string F_BS__EMS_FMT_AWARD_SUFFIX(decimal InAwardId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the most recent termination date for an equityholder
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EQH_TERM_DATE")]
        public static DateTime? F_WRAP_PKG_EQH_TERM_DATE(decimal InEquityholderID, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the most recent termination type for an equityholder
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EQH_TERM_TYPE")]
        public static decimal? F_WRAP_PKG_EQH_TERM_TYPE(decimal InEquityholderID, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the most recent hire date for an equityholder
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EQH_HIRE_DATE")]
        public static DateTime? F_WRAP_PKG_EQH_HIRE_DATE(decimal InEquityholderID, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the vested balance for options (not RS)
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_GRANT_VESTED_BALANCE")]
        public static decimal? F_BS__EMS_GRANT_VESTED_BALANCE(decimal InGrantId, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the exercisable shares for an option
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_EXERCISABLE_SHARES")]
        public static decimal? F_EMS_GET_EXERCISABLE_SHARES(decimal InGrantId, DateTime InAsOfDate, string InAsOfDateSensitive)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the total vested shares from the RS tax event table, meaning they were released
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_RS_DIV_EQ_TOTAL_VESTED")]
        public static decimal? F_EMS_RS_DIV_EQ_TOTAL_VESTED(decimal in_rsawardid, DateTime in_asofdate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets awarded DEU count. Wrapper for PKG_EMS_DEU.F_EMS_DEU_TOTAL_SHARES_AWARDED
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_DEU_TOTAL_AWARDED")]
        public static decimal? F_WRAP_PKG_DEU_TOTAL_AWARDED(decimal InRSAwardID, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets DEU incremental shares. Wrapper for PKG_EMS_DEU.F_WRAP_PKG_DEU_INC_BANKED
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_DEU_INC_BANKED")]
        public static decimal? F_WRAP_PKG_DEU_INC_BANKED(decimal InRSAwardID, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets DEUs scheduled to vest. Wrapper for PKG_EMS_DEU.f_ems_get_deusscheduledtovest
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_DEU_SCHED_VEST")]
        public static decimal? F_WRAP_PKG_DEU_SCHED_VEST(decimal InRSAwardID)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the total grant price associated with an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EXER_EXERCISE_COST")]
        public static decimal? F_WRAP_PKG_EXER_EXERCISE_COST(decimal inexerciseid)
        {
            throw new NotSupportedException();
        }


        /// <summary>
        /// Gets the cash distribution associated with an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EXER_CASH_ISSUED")]
        public static decimal? F_WRAP_PKG_EXER_CASH_ISSUED(decimal inexerciseid)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the shares distribution associated with an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EXER_SHARES_ISSUED")]
        public static decimal? F_WRAP_PKG_EXER_SHARES_ISSUED(decimal inexerciseid)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the total fees and commissions for an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EXER_FEE_AMOUNT")]
        public static decimal? F_WRAP_PKG_EXER_FEE_AMOUNT(decimal inexerciseid)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets max shares that can be exercised. Wrapper for PKG_EMS_OPTION_EXERCISE.F_WRAP_MAX_SHARES_AVAIL_TO_EXERCISE
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_MAX_SHARES_FOR_EXERCISE")]
        public static decimal? F_WRAP_MAX_SHARES_FOR_EXERCISE(decimal INGRANTID, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the status as of a given date. Wrapper function for PKG_EMS_EQUITYHOLDER.STATUS_AS_OF_DATE
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_EQH_STATUS")]
        public static string F_WRAP_EQH_STATUS(decimal InEquityholderID, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the a specific cost component of an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PPT_EXER_COST")]
        public static decimal? F_WRAP_PPT_EXER_COST(decimal p_exerciseid, string p_exercisecostcode)
        {
            // possible string codes
            // COMMISSIONFEE
            // SECFEE
            // SHIPPINGFEE
            // BROKERFEE
            // TRANSACTIONFEE
            // null for 'other fees'
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the status as of a given date. Wrapper function for pkg_ems_option_exercise.TAX_TRANSACTION_TYPE_CODE
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_TAX_TRANS_TYPE_CODE")]
        public static string F_WRAP_TAX_TRANS_TYPE_CODE(decimal ingrantid, DateTime inexercisedate, decimal insamedaysaleshares, string inshareelection)
        {
            throw new NotSupportedException();
        }


        /// <summary>
        /// Gets the option type if the person has term'd
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_TERM_OPTION_TYPE")]
        public static string F_EMS_TERM_OPTION_TYPE(decimal InGrantID, DateTime InExerciseDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the dividend rates for the securities list
        /// </summary>
        /// <param name="InSecurityId"></param>
        /// <param name="InAsOfDate"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_DIVIDEND_RATE")]
        public static decimal F_EMS_DIVIDEND_RATE(decimal InSecurityId, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the dividend per share for the securities list
        /// </summary>
        /// <param name="InSecurityId"></param>
        /// <param name="InAsOfDate"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_DIVIDEND_PER_SHARE")]
        public static decimal F_EMS_DIVIDEND_PER_SHARE(decimal InSecurityId, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the outstanding shares for the securities list
        /// </summary>
        /// <param name="InSecurityId"></param>
        /// <param name="InAsOfDate"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_GET_OUTSTND_SHARES")]
        public static decimal F_BS__EMS_GET_OUTSTND_SHARES(decimal InSecurityId, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the authorized shares for the securities list
        /// </summary>
        /// <param name="InSecurityId"></param>
        /// <param name="InAsOfDate"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_BS__EMS_GET_AUTHSHRS")]
        public static decimal F_BS__EMS_GET_AUTHSHRS(decimal InSecurityId, DateTime InAsOfDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the total tax due for an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_EXER_TAX_AMOUNT")]
        public static decimal? F_WRAP_EXER_TAX_AMOUNT(decimal INEXERCISEID)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the total tax due for an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_EXER_RESIDUAL_AMOUNT")]
        public static decimal? F_WRAP_EXER_RESIDUAL_AMOUNT(decimal INEXERCISEID)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the total tax due for an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EXER_NET_PROCEEDS")]
        public static decimal? F_WRAP_PKG_EXER_NET_PROCEEDS(decimal INEXERCISEID)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the total tax cost for an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_TRANSACTION_TAXITEM_COST")]
        public static decimal? F_EMS_TRANSACTION_TAXITEM_COST(decimal InTransactionID, string InTransactionTypeCode, decimal InSequenceNum, decimal InTaxableGain)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the rounded value depending on rounding scope valid InRoundingPurposeCode for the the process
        ///   1 - Grant Price Payment Withheld
        ///   2 - Grant Price Payment Swapped
        ///   3 - RES Tax Payment Withheld
        ///   4 - Tax Payment Swapped
        ///   5 - Performance - Cancelled Shares
        ///   6 - Performance - Incremental Shares
        ///   7 - Dividend Equivalence
        ///   8 - Vesting
        ///  15 - Performance Banking Shares
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_ROUND_VALUE")]
        public static decimal? F_EMS_ROUND_VALUE(decimal InPlanID, decimal InRoundingPurposeCode, decimal? InNumber, decimal InUseDeuPrecision, decimal InUsePlanSharePrecision)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// rounds the nullable decimal provided according to the rounding type provided and precision provided
        /// InRoundingType
        /// ceil - ceiling
        /// c - ceiling
        /// up - ceiling
        /// u - ceiling
        /// floor - floor
        /// f - floor
        /// down - floor
        /// d - floor
        /// anything else will do round 5/4
        /// InPrecision default 0
        /// </summary>
        /// <param name="InNumber"></param>
        /// <param name="InRoundingType"></param>
        /// <param name="InPrecision"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_ROUND")]
        public static decimal? F_EMS_ROUND(decimal? InNumber, string InRoundingType, int InPrecision)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// gets the conversion factor for securities split
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_SPLIT_FACTOR")]
        public static decimal? F_EMS_GET_SPLIT_FACTOR(decimal? InSecurityID, DateTime? InBeginDate, DateTime InAsofDate)
        {
            throw new NotSupportedException();
        }
        /// <summary>
        /// Gets the total tax cost for an exercise
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_EQH_LOOKUP_ID")]
        public static decimal? F_EMS_EQH_LOOKUP_ID(decimal InEquityholderId, DateTime InAsOfDate, int InLookupCategoryId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the equitity holder status change date based on equity holder id and equity holder asof date
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_EQH_DATE_STATUS_CHANGE")]
        public static DateTime? F_EMS_EQH_DATE_STATUS_CHANGE(decimal InEquityHolderID, DateTime InAsofDate)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// get the last time a column has a non-null value before a given as of date. For non lookup table stuff
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_EQH_LAST_VAL")]
        public static string F_EMS_EQH_LAST_VAL(decimal InEquityHolderID, DateTime InAsofDate, string InColName)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// get the last time a column has a non-null value before a given as of date. It does the lookup for you. UseValue means value or desc in the lookup table
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_EQH_LAST_VAL_LOOKUP")]
        public static string F_EMS_EQH_LAST_VAL_LOOKUP(decimal InEquityHolderID, DateTime InAsofDate, string InColName, string InUseValue)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// get the last time a column has a value before a given as of date. It does the lookup for you. UseValue means value or desc in the lookup table
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_EQH_LAST_VAL_LOOKUP_NULL")]
        public static string F_EMS_EQH_LAST_VAL_LOOKUP_NULL(decimal InEquityHolderID, DateTime InAsofDate, string InColName, string InUseValue)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// gets the time difference between start and end of a batch report.
        /// </summary>
        /// <param name="InJobId"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_BAT_LOG_DIFF")]
        public static decimal F_EMS_BAT_LOG_DIFF(decimal InJobId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="InReportBatchId"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_SCHEDULE_STATUS")]
        public static string F_EMS_GET_SCHEDULE_STATUS(decimal InReportBatchId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="InReportBatchId"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_SCHEDULE_FREQ")]
        public static string F_EMS_GET_SCHEDULE_FREQ(decimal InReportBatchId)
        {
            throw new NotSupportedException();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="InReportBatchId"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_SCHEDULE_NEXTRUNTIME")]
        public static string F_EMS_GET_SCHEDULE_NEXTRUNTIME(decimal InReportBatchId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="InReportBatchId"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_DAYSOFWEEK")]
        public static string F_EMS_DAYSOFWEEK(decimal InReportBatchId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get the next as of date to use for broker exports
        /// </summary>
        /// <param name="TimeNow"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_NEXT_AS_OF_DATE")]
        public static DateTime? F_EMS_GET_NEXT_AS_OF_DATE(DateTime? TimeNow)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get the market price for use with exercises
        /// </summary>
        /// <param name="TimeNow"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_MARKET_PRICE2")]
        public static decimal? F_EMS_GET_MARKET_PRICE2(decimal in_grantid, DateTime in_asofdate)
        {
            throw new NotSupportedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_EQH_MOST_RECENT_STAT_CHG")]
        public static DateTime? F_EMS_EQH_MOST_RECENT_STAT_CHG(decimal in_equityholderid, string in_statuscode,
            DateTime in_asofdate)
        {
            throw new NotSupportedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_GET_EMS_ORDER_BY_FIXID")]
        public static int F_GET_EMS_ORDER_BY_FIXID(int InFixOrderID)
        {
            throw new NotSupportedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_SHRS_AVAIL_FOR_SALE")]
        public static decimal? F_WRAP_SHRS_AVAIL_FOR_SALE(decimal p_ineqhId, decimal? purchaseId, string p_inCountTransfersAsDisposed)
        {
            throw new NotSupportedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_EQH_QUALIFIEDSTATUS")]
        public static string F_WRAP_EQH_QUALIFIEDSTATUS(decimal peqhId, decimal ppId, decimal? opId, decimal? planId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets shares vested for a grant/award
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_VESTED_LESS_CANCELLED")]
        public static decimal? F_WRAP_VESTED_LESS_CANCELLED(decimal in_awardid, DateTime in_asofdate)
        {
            throw new NotSupportedException();
        }
        /// <summary>
        /// Gets Election Date
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_ESPP_ELECTIONDATE")]
        public static DateTime? F_WRAP_PKG_ESPP_ELECTIONDATE(decimal InEnrollmentId, string InType)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets Election amount
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_ESPP_ELECTIONAMT")]
        public static decimal? F_WRAP_PKG_ESPP_ELECTIONAMT(decimal InEnrollmentId, string InType)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets Election amount
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_CERT_PREFIX_AND_NUM")]
        public static string F_EMS_GET_CERT_PREFIX_AND_NUM(decimal InCompanyId, decimal InSecurityIssueId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets shares vested for a grant/award
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_EMS_GET_SHARES_VESTED")]
        public static decimal? F_WRAP_EMS_GET_SHARES_VESTED(decimal in_awardid, string in_awardtype, DateTime in_asofdate, string in_deduct_shrscancelled, string in_expense_purpose)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the number of brokerage account numbers associated with the specified equity holder and company.
        /// </summary>
        /// <param name="inCompanyId">The ID of the company.</param>
        /// <param name="inEquityHolderId">The ID of the equity holder.</param>
        /// <returns>An <see cref="int"/> value representing the number of brokerage account numbers associated with
        /// the specified equity holder and company.</returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_PART_BROKERAGE_ACCT_COUNT")]
        public static decimal F_PART_BROKERAGE_ACCT_COUNT(decimal? inCompanyId, decimal inEquityHolderId)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Checks if Equity holder payment methods or elections are in blackout in a given date range
        /// </summary>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_IS_EQH_IN_BLACKOUTPERIOD")]
        public static string F_WRAP_EMS_IS_EQH_IN_BLACKOUTPERIOD(decimal equityHolderId,
            decimal securityId,
            string idType,
            DateTime asOfDate,
            DateTime? endDate,
            string grantPaymentMethod,
            string taxPaymentMethod,
            string shareElection)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Wrapper function pkg_ems_security.F_GET_MARKET_PRICE
        /// Default forEspp value should be 0
        /// </summary>
        /// <param name="asOfDate"></param>
        /// <param name="stockOptionPlanId"></param>
        /// <param name="fmvType"></param>
        /// <param name="forEspp"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_GET_MARKET_PRICE")]
        public static decimal F_WRAP_GET_MARKET_PRICE(DateTime asOfDate, decimal stockOptionPlanId, string fmvType, decimal forEspp)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Get the value of a company connector property
        /// </summary>
        [DbFunction("CodeFirstDatabaseSchema", "F_GET_CONNECTOR_COMPANY_PROP")]
        public static string F_GET_CONNECTOR_COMPANY_PROP(decimal connectorId, decimal companyId, string keyName)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Wrapper function for REGEXP_INSTR
        /// </summary>
        /// <param name="source_string"></param>
        /// <param name="search_pattern"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_REGEXP_INSTR")]
        public static decimal? F_REGEXP_INSTR(string source_string, string search_pattern)
        {
            throw new NotSupportedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_CONCAT")]
        public static string F_CONCAT(string first, string second)
        {
            throw new NotImplementedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_TO_CHAR")]
        public static string F_TO_CHAR(decimal value, string format)
        {
            throw new NotImplementedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_DATE_TO_CHAR")]
        public static string F_DATE_TO_CHAR(DateTime? value, string format)
        {
            throw new NotImplementedException();
        }

        [Function(FunctionType.BuiltInFunction, "TO_CHAR")]
        public static string ToChar(this decimal value) => Function.CallNotSupported<string>();

        [Function(FunctionType.BuiltInFunction, "CONCAT")]
        public static string CONCAT(string char1, string char2) => Function.CallNotSupported<string>();

        [Function(FunctionType.BuiltInFunction, "RTRIM")]
        public static string RTRIM(string @char, string set) => Function.CallNotSupported<string>();

        /// <summary>
        /// Gets next schedule time for import/export
        /// </summary>
        /// <param name="InScheduleID"></param>
        /// <param name="InCurrTimestamp"></param>
        /// <param name="InStartEndFlag"></param>
        /// <returns></returns>
        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_GET_NEXT_SCHEDULE_TIME")]
        public static DateTime? F_EMS_GET_NEXT_SCHEDULE_TIME(decimal InScheduleID, DateTime InCurrTimestamp, string InStartEndFlag)
        {
            throw new NotSupportedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_EMS_TO_NUMBER")]
        public static decimal? F_EMS_TO_NUMBER(string InNumber)
        {
            throw new NotSupportedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EJQ_REPORTJOB_PATH")]
        public static string F_WRAP_PKG_EJQ_REPORTJOB_PATH(decimal jobId, string reportType, string nameOrPath)
        {
            throw new NotSupportedException();
        }

        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_IS_DEU_PAYMENT_PROCESSED")]
        public static string F_WRAP_IS_DEU_PAYMENT_PROCESSED(decimal P_inDeuPaymentId)
        {
            throw new NotSupportedException();
        }
        [DbFunction("CodeFirstDatabaseSchema", "F_WRAP_PKG_EQH_DELETE_TRANSACTION_TAX_LIST")]
        public static int F_WRAP_PKG_EQH_DELETE_TRANSACTION_TAX_LIST(decimal? inCompanyId, string inEquityHolderCode)
        {
            throw new NotSupportedException();
        }

        
    }
}
