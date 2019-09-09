using System;

namespace EM.Tests.UI.Model.Diablo.Enums
{
    public class ReportAttribute : Attribute
    {
        /// <summary>
        /// Report code, used in the URL
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// The actual report name in the pop-up window and on the report list
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Title on the LaunchReport page
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// CSV download file
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Number of columns in CSV report
        /// </summary>
        public int ColumnsCount { get; set; }
    }

    public static class ReportsEnumExtensions
    {
        public static string Code(this ReportsEnum reportsEnum) => reportsEnum.GetAttribute().Code;
        public static string Name(this ReportsEnum reportsEnum) => reportsEnum.GetAttribute().Name;
        public static string Title(this ReportsEnum reportsEnum) => reportsEnum.GetAttribute().Title;
        public static string FileName(this ReportsEnum reportsEnum) => reportsEnum.GetAttribute().FileName;
        public static int ColumnsCount(this ReportsEnum reportsEnum) => reportsEnum.GetAttribute().ColumnsCount;

        private static ReportAttribute GetAttribute(this ReportsEnum reportsEnum)
        {
            return GetAttributeOfType<ReportAttribute>(reportsEnum);
        }

        private static T GetAttributeOfType<T>(Enum enumVal) where T : Attribute
        {
            var type = enumVal.GetType();
            var memInfo = type.GetMember(enumVal.ToString());
            var attributes = memInfo[0].GetCustomAttributes(typeof(T), false);
            return (attributes.Length > 0) ? (T)attributes[0] : null;
        }
    }

    public enum ReportsEnum
    {
        [Report(Code = "DEMOG_AR", Title = "Account Opening Import Template", Name = "Account Opening Import Template")]
        AccountOpeningImportTemplate,

        [Report(Code = "ACCT_ENTRIES_LIAB_AWRD", Title = "Accounting Entries - Liab - by Award Type", Name = "Accounting Entries - Liab - by Award Type")]
        AccountingEntriesLiabbyAwardType,

        [Report(Code = "ACCT_ENTRIES_LIAB_BRCH", Title = "Accounting Entries - Liab - by Branch", Name = "Accounting Entries - Liab - by Branch")]
        AccountingEntriesLiabbyBranch,

        [Report(Code = "ACCT_ENTRIES_LIAB_CNTY", Title = "Accounting Entries - Liab - by Country", Name = "Accounting Entries - Liab - by Country")]
        AccountingEntriesLiabbyCountry,

        [Report(Code = "ACCT_ENTRIES_LIAB_DEPT", Title = "Accounting Entries - Liab - by Department", Name = "Accounting Entries - Liab - by Department")]
        AccountingEntriesLiabbyDepartment,

        [Report(Code = "ACCT_ENTRIES_LIAB_EXPG", Title = "Accounting Entries - Liab - by Exp Group", Name = "Accounting Entries - Liab - by Exp Group")]
        AccountingEntriesLiabbyExpGroup,

        [Report(Code = "ACCT_ENTRIES_LIAB_NAME", Title = "Accounting Entries - Liab - by Name", Name = "Accounting Entries - Liab - by Name")]
        AccountingEntriesLiabbyName,

        [Report(Code = "ACCT_ENTRIES_LIAB_PLAN", Title = "Accounting Entries - Liab - by Plan", Name = "Accounting Entries - Liab - by Plan")]
        AccountingEntriesLiabbyPlan,

        [Report(Code = "ACCT_ENTRIES_LIAB_SECT", Title = "Accounting Entries - Liab - by Section", Name = "Accounting Entries - Liab - by Section")]
        AccountingEntriesLiabbySection,

        [Report(Code = "ACCT_ENTRIES_LIAB_SUBS", Title = "Accounting Entries - Liab - by Subsidiary", Name = "Accounting Entries - Liab - by Subsidiary")]
        AccountingEntriesLiabbySubsidiary,

        [Report(Code = "ACCT_ENTRIES_LIAB_TAXN", Title = "Accounting Entries - Liab - by Tax Entity", Name = "Accounting Entries - Liab - by Tax Entity")]
        AccountingEntriesLiabbyTaxEntity,

        [Report(Code = "ACCT_ENTRIES_OPT_AWRD", Title = "Accounting Entries - Options - by Award Type", Name = "Accounting Entries - Options - by Award Type")]
        AccountingEntriesOptionsbyAwardType,

        [Report(Code = "ACCT_ENTRIES_OPT_BRCH", Title = "Accounting Entries - Options - by Branch", Name = "Accounting Entries - Options - by Branch")]
        AccountingEntriesOptionsbyBranch,

        [Report(Code = "ACCT_ENTRIES_OPT_CNTY", Title = "Accounting Entries - Options - by Country", Name = "Accounting Entries - Options - by Country")]
        AccountingEntriesOptionsbyCountry,

        [Report(Code = "ACCT_ENTRIES_OPT_DEPT", Title = "Accounting Entries - Options - by Department", Name = "Accounting Entries - Options - by Department")]
        AccountingEntriesOptionsbyDepartment,

        [Report(Code = "ACCT_ENTRIES_OPT_EXPG", Title = "Accounting Entries - Options - by Exp Group", Name = "Accounting Entries - Options - by Exp Group")]
        AccountingEntriesOptionsbyExpGroup,

        [Report(Code = "ACCT_ENTRIES_OPT_NAME", Title = "Accounting Entries - Options - by Name", Name = "Accounting Entries - Options - by Name")]
        AccountingEntriesOptionsbyName,

        [Report(Code = "ACCT_ENTRIES_OPT_PLAN", Title = "Accounting Entries - Options - by Plan", Name = "Accounting Entries - Options - by Plan")]
        AccountingEntriesOptionsbyPlan,

        [Report(Code = "ACCT_ENTRIES_OPT_SECT", Title = "Accounting Entries - Options - by Section", Name = "Accounting Entries - Options - by Section")]
        AccountingEntriesOptionsbySection,

        [Report(Code = "ACCT_ENTRIES_OPT_SUBS", Title = "Accounting Entries - Options - by Subsidiary", Name = "Accounting Entries - Options - by Subsidiary")]
        AccountingEntriesOptionsbySubsidiary,

        [Report(Code = "ACCT_ENTRIES_OPT_TAXN", Title = "Accounting Entries - Options - by Tax Entity", Name = "Accounting Entries - Options - by Tax Entity")]
        AccountingEntriesOptionsbyTaxEntity,

        [Report(Code = "ACCT_ENTRIES_RS_AWRD", Title = "Accounting Entries - RS - by Award Type", Name = "Accounting Entries - RS - by Award Type", FileName = "Acct_entries_rs_awrd.csv", ColumnsCount = 6)]
        AccountingEntriesRSbyAwardType,

        [Report(Code = "ACCT_ENTRIES_RS_BRCH", Title = "Accounting Entries - RS - by Branch", Name = "Accounting Entries - RS - by Branch")]
        AccountingEntriesRSbyBranch,

        [Report(Code = "ACCT_ENTRIES_RS_CNTY", Title = "Accounting Entries - RS - by Country", Name = "Accounting Entries - RS - by Country")]
        AccountingEntriesRSbyCountry,

        [Report(Code = "ACCT_ENTRIES_RS_DEPT", Title = "Accounting Entries - RS - by Department", Name = "Accounting Entries - RS - by Department")]
        AccountingEntriesRSbyDepartment,

        [Report(Code = "ACCT_ENTRIES_RS_EXPG", Title = "Accounting Entries - RS - by Exp Group", Name = "Accounting Entries - RS - by Exp Group")]
        AccountingEntriesRSbyExpGroup,

        [Report(Code = "ACCT_ENTRIES_RS_NAME", Title = "Accounting Entries - RS - by Name", Name = "Accounting Entries - RS - by Name")]
        AccountingEntriesRSbyName,

        [Report(Code = "ACCT_ENTRIES_RS_PLAN", Title = "Accounting Entries - RS - by Plan", Name = "Accounting Entries - RS - by Plan")]
        AccountingEntriesRSbyPlan,

        [Report(Code = "ACCT_ENTRIES_RS_SECT", Title = "Accounting Entries - RS - by Section", Name = "Accounting Entries - RS - by Section")]
        AccountingEntriesRSbySection,

        [Report(Code = "ACCT_ENTRIES_RS_SUBS", Title = "Accounting Entries - RS - by Subsidiary", Name = "Accounting Entries - RS - by Subsidiary")]
        AccountingEntriesRSbySubsidiary,

        [Report(Code = "ACCT_ENTRIES_RS_TAXN", Title = "Accounting Entries - RS - by Tax Entity", Name = "Accounting Entries - RS - by Tax Entity")]
        AccountingEntriesRSbyTaxEntity,

        [Report(Code = "ACCT_EXPN_COMB_SUBS", Title = "All Awards - Expense Accrual - by Subsidiary", Name = "All Awards - Expense Accrual - by Subsidiary")]
        AllAwardsExpenseAccrualbySubsidiary,

        [Report(Code = "APIC_FAS123_POOL", Title = "APIC FAS 123 Pool", Name = "APIC FAS 123 Pool")]
        APICFAS12Pool,

        [Report(Code = "AWARD_DETAIL", Title = "Award Detail", Name = "Award Detail")]
        AwardDetail,

        [Report(Code = "AWARD_EXCHANGE", Title = "Award Exchange/Reprice", Name = "Award Exchange/Reprice")]
        AwardExchangeReprice,

        [Report(Code = "Award_Forf_Pct", Title = "Award Forfeiture Pct Details", Name = "Award Forfeiture Pct Details")]
        AwardForfeiturePctDetails,

        [Report(Code = "ACT_AWD_NOTICE_LIST", Title = "Award Notice Download List", Name = "Award Notice Download List")]
        AwardNoticeDownloadList,

        [Report(Code = "ADMIN009", Title = "Award Treatment at Termination Report", Name = "Award Treatment at Termination Report")]
        AwardTreatmentatTerminationReport,

        [Report(Code = "SA_Vesting_Detail", Title = "Award Vesting Schedule Detail", Name = "Award Vesting Schedule Report")]
        AwardVestingScheduleDetail,

        [Report(Code = "Admin_branch_assigns", Title = "Branch Assignments", Name = "Branch Assignments")]
        BranchAssignments,

        [Report(Code = "BRK_FIX_ORDERS", Title = "Brokerage Orders", Name = "Brokerage Orders")]
        BrokerageOrders,

        [Report(Code = "RECON_EXPR_TRANS_SYS", Title = "Cancellation/Forfeiture/Expirations by System Entry Date", Name = "Cancellation/Forfeiture/Expiration Records by System Entry Date")]
        CancellationForfeitureExpirationsbySystemEntryDate,

        [Report(Code = "RECON_EXPR_TRANS", Title = "Cancellation/Forfeiture/Expirations by System Entry Date", Name = "Cancellation/Forfeiture/Expiration Records by Transaction Date")]
        CancellationForfeitureExpirationsbyTransactionDate,

        [Report(Code = "DataValErrors", Title = "Cap Table Analytics Data Validation Errors", Name = "Cap Table Analytics Data Validation Errors")]
        CapTableAnalyticsDataValidationErrors,

        [Report(Code = "CAP002", Title = "Capitalization Summary Report", Name = "Capitalization Summary - Available Common Shares")]
        CapitalizationSummaryReport,

        [Report(Code = "CapTbl_Details", Title = "Capitalization Table Details", Name = "Capitalization Table Details")]
        CapitalizationTableDetails,

        [Report(Code = "CapTbl_Summary", Title = "Capitalization Table Summary", Name = "Capitalization Table Summary")]
        CapitalizationTableSummary,

        [Report(Code = "ACT_DE_CASH_RESIDUAL", Title = "Cash Distribution of Dividend Equivalent Fractional Residual", Name = "Cash Distribution of Dividend Equivalent Fractional Residual")]
        CashDistributionofDividendEquivalentFractionalResidual,

        [Report(Code = "ACT_CSAR_001", Title = "Cash-Settled SAR Payroll Distribution", Name = "Cash-Settled SAR Payroll Distribution")]
        CashSettledSARPayrollDistribution,

        [Report(Code = "CE-CAPITALIZATION-ONLY", Title = "Common Equivalents - Capitalization Only", Name = "Common Equivalents - Capitalization Only")]
        CommonEquivalentsCapitalizationOnly,

        [Report(Code = "CE-CAPITALIZATION-DET", Title = "Common Equivalents - Capitalization Only - Detail", Name = "Common Equivalents - Capitalization Only - Detail")]
        CommonEquivalentsCapitalizationOnlyDetail,

        [Report(Code = "ACCT_CE_SUMM", Title = "Common Equivalents - Dilution Summary", Name = "Common Equivalents - Dilution Summary", FileName = "Acct_ce_summ.csv", ColumnsCount = 3)]
        CommonEquivalentsDilutionSummary,

        [Report(Code = "ACCT_CE_OPT_DETAILS", Title = "Common Equivalents Detail - All Others", Name = "Common Equivalents Detail - All Others")]
        CommonEquivalentsDetailAllOthers,

        [Report(Code = "ACCT_CE_RS_DETAILS", Title = "Common Equivalents Detail - RS and Perf. RS", Name = "Common Equivalents Detail - Restricted Stock")]
        CommonEquivalentsDetailRSandPerfRS,

        [Report(Code = "ACCT026", Title = "Common Stock Outstanding", Name = "Common Stock Outstanding")]
        CommonStockOutstanding,

        [Report(Code = "ISS_COMP_SETL_DIST", Title = "Company Settlement Distribution Report", Name = "Company Settlement Distribution Report")]
        CompanySettlementDistributionReport,

        [Report(Code = "CS_DTA_RECON", Title = "Cost Sharing - DTA Expense Reconciliation", Name = "Cost Sharing - DTA Expense Reconciliation")]
        CostSharingDTAExpenseReconciliation,

        [Report(Code = "ACT_PAYROLL_CRSU", Title = "CRSU/CPSU Payout Report", Name = "Cash-Settled RSU and PSU Payout Report")]
        CRSUCPSUPayoutReport,

        [Report(Code = "DEFTAX_OPT_DTA", Title = "Deferred Tax - DTA Tracking - Options", Name = "Deferred Tax - DTA Tracking - Options")]
        DeferredTaxDTATrackingOptions,

        [Report(Code = "DEFTAX_RS_DTA", Title = "Deferred Tax - DTA Tracking - RS", Name = "Deferred Tax - DTA Tracking - RS")]
        DeferredTaxDTATrackingRS,

        [Report(Code = "DEFTAX_CSAR_COMP_TAX", Title = "Deferred Tax - Liability Awards - Comp Expense", Name = "Deferred Tax - Liability Awards - Comp Expense")]
        DeferredTaxLiabilityAwardsCompExpense,

        [Report(Code = "DEFTAX_CSAR_FORF_TAX", Title = "Deferred Tax - Liability Awards - Forfeitures", Name = "Deferred Tax - Liability Awards - Forfeitures")]
        DeferredTaxLiabilityAwardsForfeitures,

        [Report(Code = "DEFTAX_CSAR_EXER_TAX", Title = "Deferred Tax - Liability Awards - Settlements", Name = "Deferred Tax - Liability Awards - Settlements")]
        DeferredTaxLiabilityAwardsSettlements,

        [Report(Code = "DEFTAX_OPT_ISODD_TAX", Title = "Deferred Tax - Option Awards - ISO DDs", Name = "Deferred Tax - Option Awards - ISO DDs")]
        DeferredTaxOptionAwardsISODDs,

        [Report(Code = "DEFTAX_OPT_COMP_AWRD", Title = "Deferred Tax- Options - Comp Expense by Award", Name = "Deferred Tax- Options - Comp Expense by Award")]
        DeferredTaxOptionsCompExpensebyAward,

        [Report(Code = "DEFTAX_OPT_COMP_BRCH", Title = "Deferred Tax- Options - Comp Expense by Branch", Name = "Deferred Tax- Options - Comp Expense by Branch")]
        DeferredTaxOptionsCompExpensebyBranch,

        [Report(Code = "DEFTAX_OPT_COMP_CNTY", Title = "Deferred Tax- Options - Comp Expense by Cntry", Name = "Deferred Tax- Options - Comp Expense by Cntry")]
        DeferredTaxOptionsCompExpensebyCntry,

        [Report(Code = "DEFTAX_OPT_COMP_DEPT", Title = "Deferred Tax- Options - Comp Expense by Dept", Name = "Deferred Tax- Options - Comp Expense by Dept")]
        DeferredTaxOptionsCompExpensebyDept,

        [Report(Code = "DEFTAX_OPT_COMP_EXPG", Title = "Deferred Tax- Options - Comp Expense by ExpGrp", Name = "Deferred Tax- Options - Comp Expense by ExpGrp")]
        DeferredTaxOptionsCompExpensebyExpGrp,

        [Report(Code = "DEFTAX_OPT_COMP_NAME", Title = "Deferred Tax- Options - Comp Expense by Name", Name = "Deferred Tax- Options - Comp Expense by Name")]
        DeferredTaxOptionsCompExpensebyName,

        [Report(Code = "DEFTAX_OPT_COMP_PLAN", Title = "Deferred Tax- Options - Comp Expense by Plan", Name = "Deferred Tax- Options - Comp Expense by Plan")]
        DeferredTaxOptionsCompExpensebyPlan,

        [Report(Code = "DEFTAX_OPT_COMP_SECT", Title = "Deferred Tax- Options - Comp Expense by Sect", Name = "Deferred Tax- Options - Comp Expense by Sect")]
        DeferredTaxOptionsCompExpensebySect,

        [Report(Code = "DEFTAX_OPT_COMP_SUBS", Title = "Deferred Tax- Options - Comp Expense by Sub", Name = "Deferred Tax- Options - Comp Expense by Sub")]
        DeferredTaxOptionsCompExpensebySub,

        [Report(Code = "DEFTAX_OPT_COMP_TAX", Title = "Deferred Tax- Options - Comp Expense by TaxEnt", Name = "Deferred Tax- Options - Comp Expense by TaxEnt")]
        DeferredTaxOptionsCompExpensebyTaxEnt,

        [Report(Code = "DEFTAX_OPT_EXER_AWRD", Title = "Deferred Tax- Options - Exercises by Award", Name = "Deferred Tax- Options - Exercises by Award")]
        DeferredTaxOptionsExercisesbyAward,

        [Report(Code = "DEFTAX_OPT_EXER_BRCH", Title = "Deferred Tax- Options - Exercises by Branch", Name = "Deferred Tax- Options - Exercises by Branch")]
        DeferredTaxOptionsExercisesbyBranch,

        [Report(Code = "DEFTAX_OPT_EXER_CNTY", Title = "Deferred Tax- Options - Exercises by Cntry", Name = "Deferred Tax- Options - Exercises by Cntry")]
        DeferredTaxOptionsExercisesbyCntry,

        [Report(Code = "DEFTAX_OPT_EXER_DEPT", Title = "Deferred Tax- Options - Exercises by Dept", Name = "Deferred Tax- Options - Exercises by Dept")]
        DeferredTaxOptionsExercisesbyDept,

        [Report(Code = "DEFTAX_OPT_EXER_EXPG", Title = "Deferred Tax- Options - Exercises by ExpGrp", Name = "Deferred Tax- Options - Exercises by ExpGrp")]
        DeferredTaxOptionsExercisesbyExpGrp,

        [Report(Code = "DEFTAX_OPT_EXER_NAME", Title = "Deferred Tax- Options - Exercises by Name", Name = "Deferred Tax- Options - Exercises by Name")]
        DeferredTaxOptionsExercisesbyName,

        [Report(Code = "DEFTAX_OPT_EXER_PLAN", Title = "Deferred Tax- Options - Exercises by Plan", Name = "Deferred Tax- Options - Exercises by Plan")]
        DeferredTaxOptionsExercisesbyPlan,

        [Report(Code = "DEFTAX_OPT_EXER_SECT", Title = "Deferred Tax- Options - Exercises by Sect", Name = "Deferred Tax- Options - Exercises by Sect")]
        DeferredTaxOptionsExercisesbySect,

        [Report(Code = "DEFTAX_OPT_EXER_SUBS", Title = "Deferred Tax- Options - Exercises by Sub", Name = "Deferred Tax- Options - Exercises by Sub")]
        DeferredTaxOptionsExercisesbySub,

        [Report(Code = "DEFTAX_OPT_EXER_TAX", Title = "Deferred Tax- Options - Exercises by TaxEnt", Name = "Deferred Tax- Options - Exercises by TaxEnt")]
        DeferredTaxOptionsExercisesbyTaxEnt,

        [Report(Code = "DEFTAX_OPT_EXPR_AWRD", Title = "Deferred Tax- Options - Expiration by Award", Name = "Deferred Tax- Options - Expiration by Award Type")]
        DeferredTaxOptionsExpirationbyAward,

        [Report(Code = "DEFTAX_OPT_EXPR_BRCH", Title = "Deferred Tax- Options - Expiration by Branch", Name = "Deferred Tax- Options - Expiration by Branch")]
        DeferredTaxOptionsExpirationbyBranch,

        [Report(Code = "DEFTAX_OPT_EXPR_CNTY", Title = "Deferred Tax- Options - Expiration by Cntry", Name = "Deferred Tax- Options - Expiration by Cntry")]
        DeferredTaxOptionsExpirationbyCntry,

        [Report(Code = "DEFTAX_OPT_EXPR_DEPT", Title = "Deferred Tax- Options - Expiration by Dept", Name = "Deferred Tax- Options - Expiration by Dept")]
        DeferredTaxOptionsExpirationbyDept,

        [Report(Code = "DEFTAX_OPT_EXPR_EXPG", Title = "Deferred Tax- Options - Expiration by ExpGrp", Name = "Deferred Tax- Options - Expiration by ExpGrp")]
        DeferredTaxOptionsExpirationbyExpGrp,

        [Report(Code = "DEFTAX_OPT_EXPR_NAME", Title = "Deferred Tax- Options - Expiration by Name", Name = "Deferred Tax- Options - Expiration by Name")]
        DeferredTaxOptionsExpirationbyName,

        [Report(Code = "DEFTAX_OPT_EXPR_PLAN", Title = "Deferred Tax- Options - Expiration by Plan", Name = "Deferred Tax- Options - Expiration by Plan")]
        DeferredTaxOptionsExpirationbyPlan,

        [Report(Code = "DEFTAX_OPT_EXPR_SECT", Title = "Deferred Tax- Options - Expiration by Sect", Name = "Deferred Tax- Options - Expiration by Sect")]
        DeferredTaxOptionsExpirationbySect,

        [Report(Code = "DEFTAX_OPT_EXPR_SUBS", Title = "Deferred Tax- Options - Expiration by Sub", Name = "Deferred Tax- Options - Expiration by Sub")]
        DeferredTaxOptionsExpirationbySub,

        [Report(Code = "DEFTAX_OPT_EXPR_TAX", Title = "Deferred Tax- Options - Expiration by TaxEnt", Name = "Deferred Tax- Options - Expiration by TaxEnt")]
        DeferredTaxOptionsExpirationbyTaxEnt,

        [Report(Code = "DEFTAX_OPT_FORF_AWRD", Title = "Deferred Tax- Options - Forfeits by Award", Name = "Deferred Tax- Options - Forfeits by Award")]
        DeferredTaxOptionsForfeitsbyAward,

        [Report(Code = "DEFTAX_OPT_FORF_BRCH", Title = "Deferred Tax- Options - Forfeits by Branch", Name = "Deferred Tax- Options - Forfeits by Branch")]
        DeferredTaxOptionsForfeitsbyBranch,

        [Report(Code = "DEFTAX_OPT_FORF_CNTY", Title = "Deferred Tax- Options - Forfeits by Cntry", Name = "Deferred Tax- Options - Forfeits by Cntry")]
        DeferredTaxOptionsForfeitsbyCntry,

        [Report(Code = "DEFTAX_OPT_FORF_DEPT", Title = "Deferred Tax- Options - Forfeits by Dept", Name = "Deferred Tax- Options - Forfeits by Dept")]
        DeferredTaxOptionsForfeitsbyDept,

        [Report(Code = "DEFTAX_OPT_FORF_EXPG", Title = "Deferred Tax- Options - Forfeits by ExpGrp", Name = "Deferred Tax- Options - Forfeits by ExpGrp")]
        DeferredTaxOptionsForfeitsbyExpGrp,

        [Report(Code = "DEFTAX_OPT_FORF_NAME", Title = "Deferred Tax- Options - Forfeits by Name", Name = "Deferred Tax- Options - Forfeits by Name")]
        DeferredTaxOptionsForfeitsbyName,

        [Report(Code = "DEFTAX_OPT_FORF_PLAN", Title = "Deferred Tax- Options - Forfeits by Plan", Name = "Deferred Tax- Options - Forfeits by Plan")]
        DeferredTaxOptionsForfeitsbyPlan,

        [Report(Code = "DEFTAX_OPT_FORF_SECT", Title = "Deferred Tax- Options - Forfeits by Sect", Name = "Deferred Tax- Options - Forfeits by Sect")]
        DeferredTaxOptionsForfeitsbySect,

        [Report(Code = "DEFTAX_OPT_FORF_SUBS", Title = "Deferred Tax- Options - Forfeits by Sub", Name = "Deferred Tax- Options - Forfeits by Sub")]
        DeferredTaxOptionsForfeitsbySub,

        [Report(Code = "DEFTAX_OPT_FORF_TAX", Title = "Deferred Tax- Options - Forfeits by TaxEnt", Name = "Deferred Tax- Options - Forfeits by TaxEnt")]
        DeferredTaxOptionsForfeitsbyTaxEnt,

        [Report(Code = "DEFTAX_RECON", Title = "Deferred Tax Reconciliation Report", Name = "Deferred Tax Reconciliation Report")]
        DeferredTaxReconciliationReport,

        [Report(Code = "DEFTAX_RS_COMP_AWRD", Title = "Deferred Tax- Restricted Stock - Expense by Award", Name = "Deferred Tax- Restricted Stock - Expense by Award")]
        DeferredTaxRestrictedStockExpensebyAward,

        [Report(Code = "DEFTAX_RS_COMP_BRCH", Title = "Deferred Tax- Restricted Stock - Expense by Branch", Name = "Deferred Tax- Restricted Stock - Comp Expense by Branch")]
        DeferredTaxRestrictedStockExpensebyBranch,

        [Report(Code = "DEFTAX_RS_COMP_CNTY", Title = "Deferred Tax- Restricted Stock - Expense by Cntry", Name = "Deferred Tax- Restricted Stock - Expense by Cntry")]
        DeferredTaxRestrictedStockExpensebyCntry,

        [Report(Code = "DEFTAX_RS_COMP_DEPT", Title = "Deferred Tax- Restricted Stock - Expense by Dept", Name = "Deferred Tax- Restricted Stock - Expense by Dept")]
        DeferredTaxRestrictedStockExpensebyDept,

        [Report(Code = "DEFTAX_RS_COMP_EXPG", Title = "Deferred Tax- Restricted Stock - Expense by ExpGrp", Name = "Deferred Tax- Restricted Stock - Expense by ExpGrp")]
        DeferredTaxRestrictedStockExpensebyExpGrp,

        [Report(Code = "DEFTAX_RS_COMP_NAME", Title = "Deferred Tax- Restricted Stock - Expense by Name", Name = "Deferred Tax- Restricted Stock - Expense by Name")]
        DeferredTaxRestrictedStockExpensebyName,

        [Report(Code = "DEFTAX_RS_COMP_PLAN", Title = "Deferred Tax- Restricted Stock - Expense by Plan", Name = "Deferred Tax- Restricted Stock - Expense by Plan")]
        DeferredTaxRestrictedStockExpensebyPlan,

        [Report(Code = "DEFTAX_RS_COMP_SECT", Title = "Deferred Tax- Restricted Stock - Expense by Sect", Name = "Deferred Tax- Restricted Stock - Expense by Sect")]
        DeferredTaxRestrictedStockExpensebySect,

        [Report(Code = "DEFTAX_RS_COMP_SUBS", Title = "Deferred Tax- Restricted Stock - Expense by Sub", Name = "Deferred Tax- Restricted Stock - Expense by Sub")]
        DeferredTaxRestrictedStockExpensebySub,

        [Report(Code = "DEFTAX_RS_COMP_TAX", Title = "Deferred Tax- Restricted Stock - Expense by TaxEnt", Name = "Deferred Tax- Restricted Stock - Expense by TaxEnt")]
        DeferredTaxRestrictedStockExpensebyTaxEnt,

        [Report(Code = "DEFTAX_RS_FORF_AWRD", Title = "Deferred Tax- Restricted Stock - Forfeits by Award", Name = "Deferred Tax- Restricted Stock - Forfeits by Award")]
        DeferredTaxRestrictedStockForfeitsbyAward,

        [Report(Code = "DEFTAX_RS_FORF_BRCH", Title = "Deferred Tax- Restricted Stock - Forfeits by Brnch", Name = "Deferred Tax- Restricted Stock - Forfeits by Brnch")]
        DeferredTaxRestrictedStockForfeitsbyBrnch,

        [Report(Code = "DEFTAX_RS_FORF_CNTY", Title = "Deferred Tax- Restricted Stock - Forfeits by Cntry", Name = "Deferred Tax- Restricted Stock - Forfeits by Cntry")]
        DeferredTaxRestrictedStockForfeitsbyCntry,

        [Report(Code = "DEFTAX_RS_FORF_DEPT", Title = "Deferred Tax- Restricted Stock - Forfeits by Dept", Name = "Deferred Tax- Restricted Stock - Forfeits by Dept")]
        DeferredTaxRestrictedStockForfeitsbyDept,

        [Report(Code = "DEFTAX_RS_FORF_EXPG", Title = "Deferred Tax- Restricted Stock - Forfeits by ExpGr", Name = "Deferred Tax- Restricted Stock - Forfeits by ExpGr")]
        DeferredTaxRestrictedStockForfeitsbyExpGr,

        [Report(Code = "DEFTAX_RS_FORF_NAME", Title = "Deferred Tax- Restricted Stock - Forfeits by Name", Name = "Deferred Tax- Restricted Stock - Forfeits by Name")]
        DeferredTaxRestrictedStockForfeitsbyName,

        [Report(Code = "DEFTAX_RS_FORF_PLAN", Title = "Deferred Tax- Restricted Stock - Forfeits by Plan", Name = "Deferred Tax- Restricted Stock - Forfeits by Plan")]
        DeferredTaxRestrictedStockForfeitsbyPlan,

        [Report(Code = "DEFTAX_RS_FORF_SECT", Title = "Deferred Tax- Restricted Stock - Forfeits by Sect", Name = "Deferred Tax- Restricted Stock - Forfeits by Sect")]
        DeferredTaxRestrictedStockForfeitsbySect,

        [Report(Code = "DEFTAX_RS_FORF_SUBS", Title = "Deferred Tax- Restricted Stock - Forfeits by Sub", Name = "Deferred Tax- Restricted Stock - Forfeits by Sub")]
        DeferredTaxRestrictedStockForfeitsbySub,

        [Report(Code = "DEFTAX_RS_FORF_TAX", Title = "Deferred Tax- Restricted Stock - Forfeits by TaxEnt", Name = "Deferred Tax- Restricted Stock - Forfeits by TaxEnt")]
        DeferredTaxRestrictedStockForfeitsbyTaxEnt,

        [Report(Code = "DEFTAX_RS_VEST_AWRD", Title = "Deferred Tax- Restricted Stock - Vesting by Award", Name = "Deferred Tax- Restricted Stock - Vesting by Award")]
        DeferredTaxRestrictedStockVestingbyAward,

        [Report(Code = "DEFTAX_RS_VEST_BRCH", Title = "Deferred Tax- Restricted Stock - Vesting by Branch", Name = "Deferred Tax- Restricted Stock - Vesting by Branch")]
        DeferredTaxRestrictedStockVestingbyBranch,

        [Report(Code = "DEFTAX_RS_VEST_CNTY", Title = "Deferred Tax- Restricted Stock - Vesting by Cntry", Name = "Deferred Tax- Restricted Stock - Vesting by Cntry")]
        DeferredTaxRestrictedStockVestingbyCntry,

        [Report(Code = "DEFTAX_RS_VEST_DEPT", Title = "Deferred Tax- Restricted Stock - Vesting by Dept", Name = "Deferred Tax- Restricted Stock - Vesting by Dept")]
        DeferredTaxRestrictedStockVestingbyDept,

        [Report(Code = "DEFTAX_RS_VEST_EXPG", Title = "Deferred Tax- Restricted Stock - Vesting by ExpGrp", Name = "Deferred Tax- Restricted Stock - Vesting by ExpGrp")]
        DeferredTaxRestrictedStockVestingbyExpGrp,

        [Report(Code = "DEFTAX_RS_VEST_NAME", Title = "Deferred Tax- Restricted Stock - Vesting by Name", Name = "Deferred Tax- Restricted Stock - Vesting by Name")]
        DeferredTaxRestrictedStockVestingbyName,

        [Report(Code = "DEFTAX_RS_VEST_PLAN", Title = "Deferred Tax- Restricted Stock - Vesting by Plan", Name = "Deferred Tax- Restricted Stock - Vesting by Plan")]
        DeferredTaxRestrictedStockVestingbyPlan,

        [Report(Code = "DEFTAX_RS_VEST_SECT", Title = "Deferred Tax- Restricted Stock - Vesting by Sect", Name = "Deferred Tax- Restricted Stock - Vesting by Sect")]
        DeferredTaxRestrictedStockVestingbySect,

        [Report(Code = "DEFTAX_RS_VEST_SUBS", Title = "Deferred Tax- Restricted Stock - Vesting by Sub", Name = "Deferred Tax- Restricted Stock - Vesting by Sub")]
        DeferredTaxRestrictedStockVestingbySub,

        [Report(Code = "DEFTAX_RS_VEST_TAX", Title = "Deferred Tax- Restricted Stock - Vesting by TaxEnt", Name = "Deferred Tax- Restricted Stock - Vesting by TaxEnt")]
        DeferredTaxRestrictedStockVestingbyTaxEnt,

        [Report(Code = "RECON_DEL_EXER", Title = "Deleted Exercises and RS Taxable Events", Name = "Deleted Exercises and RS Taxable Events")]
        DeletedExercisesandRSTaxableEvents,

        [Report(Code = "RECON_DEL_FORF", Title = "Deleted Forfeitures / Cancellations", Name = "Deleted Forfeitures / Cancellations")]
        DeletedForfeituresCancellations,

        [Report(Code = "RECON_DEL_AWDS", Title = "Deleted Grants", Name = "Deleted Grants")]
        DeletedGrants,

        [Report(Code = "RECON_DEL_PARTS", Title = "Deleted Participants", Name = "Deleted Participants")]
        DeletedParticipants,

        [Report(Code = "Admin_dept_assigns", Title = "Department Assignments", Name = "Department Assignments")]
        DepartmentAssignments,

        [Report(Code = "FIN_PRXY_DIR_COMP_DET_10", Title = "Director Compensation Detail Table", Name = "Director Compensation Detail Table")]
        DirectorCompensationDetailTable,

        [Report(Code = "FIN_PRXY_DIR_SUMM_10", Title = "Director Compensation Table", Name = "Director Compensation Table")]
        DirectorCompensationTable,

        [Report(Code = "Disc_Option_Details", Title = "Disclosure - Option Detail", Name = "Disclosure - Option Detail")]
        DisclosureOptionDetail,

        [Report(Code = "Disc_OPT_GRP_PRICING", Title = "Disclosure - Option Group Pricing", Name = "Disclosure - Option Group Pricing")]
        DisclosureOptionGroupPricing,

        [Report(Code = "Disc_OPT_GRP_PRIC_DETAIL", Title = "Disclosure - Option Group Pricing Detail", Name = "Disclosure - Option Group Pricing Detail")]
        DisclosureOptionGroupPricingDetail,

        [Report(Code = "Disc_Options", Title = "Disclosure - Option Summary", Name = "Disclosure Report - Option Summary")]
        DisclosureOptionSummary,

        [Report(Code = "Disc_RSAwards", Title = "Disclosure - RS Award Summary", Name = "Disclosure Report - RS Award Summary")]
        DisclosureRSAwardSummary,

        [Report(Code = "Disc_RSAwards_Detail", Title = "Disclosure - RS Awards Detail", Name = "Disclosure - RS Awards Detail")]
        DisclosureRSAwardsDetail,

        [Report(Code = "Div_Equiv", Title = "Dividend Equivalents Earning", Name = "Dividend Equivalents Earning")]
        DividendEquivalentsEarning,

        [Report(Code = "ACT_DIV_STATUS", Title = "Dividend Transaction Status Report", Name = "Dividend Transaction Status Report")]
        DividendTransactionStatusReport,

        [Report(Code = "ACT_DIV_TAXES", Title = "Dividend Transaction Taxes Report", Name = "Dividend Transaction Taxes Report")]
        DividendTransactionTaxesReport,

        [Report(Code = "EASi_DataSrc_Grants", Title = "EASi Data Source - Grants", Name = "EASi Data Source - Grants")]
        EASiDataSourceGrants,

        [Report(Code = "EASi_DataSrc_Ppts", Title = "EASi Data Source - Participants", Name = "EASi Data Source - Participants")]
        EASiDataSourceParticipants,

        [Report(Code = "ACT_TAX_WAGES", Title = "Employee Wages Report", Name = "Employee Wages Report")]
        EmployeeWagesReport,

        [Report(Code = "FIN_PRXY_EQ_COMP_EXP", Title = "Equity Compensation Plan Information", Name = "Equity Compensation Plan Information")]
        EquityCompensationPlanInformation,

        [Report(Code = "ADMIN005", Title = "Equityholders In Blackout Period", Name = "Equityholders In Blackout Period")]
        EquityholdersInBlackoutPeriod,

        [Report(Code = "FORM3921", Title = "Employee Form 3921", Name = "Employee Form 3921")]
        EmployeeForm3921,

        [Report(Code = "IMP_ESPP_PROD_CONTROL", Title = "ESPP Importer Control", Name = "ESPP Importer Control")]
        ESPPImporterControl,

        [Report(Code = "FIN_PRXY_EXEC_COMP_DET_10", Title = "Executive Compensation Detail Table", Name = "Executive Compensation Detail Table")]
        ExecutiveCompensationDetailTable,

        [Report(Code = "FIN_PRXY_EXEC_COMP_10", Title = "Executive Summary Compensation Table", Name = "Executive Summary Compensation Table")]
        ExecutiveSummaryCompensationTable,

        [Report(Code = "Exerciseable_shares", Title = "Exercisable Shares Template Report", Name = "Exercisable Shares Template Report")]
        ExercisableSharesTemplateReport,

        [Report(Code = "ACT_OPT_EXERCONF", Title = "Exercise Confirmation Statement", Name = "Exercise Confirmation Statement")]
        ExerciseConfirmationStatement,

        [Report(Code = "ACT-YR-Exercises", Title = "Exercise Gain Report (IRC)", Name = "Exercise Gain Report (IRC)")]
        ExerciseGainReportIRC,

        [Report(Code = "ACT_PARTSTMt_EX", Title = "Exercise Statement", Name = "Exercise Statement")]
        ExerciseStatement,

        [Report(Code = "BRK_EXER_SETL_DET_ALLCMP", Title = "Exercise Trans Details - To Be Settled - All Comps", Name = "Exercise Trans Details - To Be Settled - All Comps")]
        ExerciseTransDetailsToBeSettledAllComps,

        [Report(Code = "BRK_EXER_SETL_DET", Title = "Exercise Trans Details - To Be Settled - All Comps", Name = "Exercise Transaction Details - To Be Settled")]
        ExerciseTransactionDetailsToBeSettled,

        [Report(Code = "RECON_EXER_TRANS_SYS", Title = "Exercise/Taxable Event/Vesting/Release Records by System Entry Date", Name = "Exercise/Taxable Event/Vesting/Release Records by System Entry Date")]
        ExerciseTaxableEventVestingReleaseRecordsbySystemEntryDate,

        [Report(Code = "RECON_EXER_TRANS", Title = "Exercise/Taxable Event/Vesting/Release Records by System Entry Date", Name = "Exercise/Taxable Event/Vesting/Release Records by Transaction Date")]
        ExerciseTaxableEventVestingReleaseRecordsbyTransactionDate,

        [Report(Code = "ACCT_EWTO_EXPTERM", Title = "Expected Term", Name = "Expected Term")]
        ExpectedTerm,

        [Report(Code = "ACCT_EWTO_EXPTERM_SUMM", Title = "Expected Term Summary", Name = "Expected Term Summary")]
        ExpectedTermSummary,

        [Report(Code = "ACCT_EWTO_EXPTERM_WAV", Title = "Expected Term WAV", Name = "Expected Term WAV")]
        ExpectedTermWAV,

        [Report(Code = "ACCT_EWTO_EXPTERM_WAVSUMM", Title = "Expected Term WAV Summary", Name = "Expected Term WAV Summary")]
        ExpectedTermWAVSummary,

        [Report(Code = "ADMIN003", Title = "Experience Group Assignments by Experience Group", Name = "Experience Group Assignments by Experience Group")]
        ExperienceGroupAssignmentsbyExperienceGroup,

        [Report(Code = "ADMIN002", Title = "Experience Group Assignments by Name", Name = "Experience Group Assignments by Name")]
        ExperienceGroupAssignmentsbyName,

        [Report(Code = "EXP_GRP_VAL_PARMS", Title = "Experience Group Valuation Parameters", Name = "Experience Group Valuation Parameters")]
        ExperienceGroupValuationParameters,

        [Report(Code = "ADMIN004", Title = "Experience Groups - Unassigned Report", Name = "Experience Groups - Unassigned Report")]
        ExperienceGroupsUnassignedReport,

        [Report(Code = "adm_fp_assigned", Title = "Fiscal Periods Assigned", Name = "Fiscal Periods Assigned")]
        FiscalPeriodsAssigned,

        [Report(Code = "BRK_FIX_ORDER_ISSUES", Title = "FIX Order Problems", Name = "FIX Order Problems")]
        FIXOrderProblems,

        [Report(Code = "SA_FMV_01", Title = "FMV Setup - Plan Parameters", Name = "FMV Setup - Plan Parameters")]
        FMVSetupPlanParameters,

        [Report(Code = "FMV_02", Title = "FMV Setup - Rounding Rules", Name = "FMV Setup - Rounding Rules")]
        FMVSetupRoundingRules,

        [Report(Code = "CAP_TAB_FUL_SUM", Title = "Fully Diluted Capitalization Table - Summary", Name = "Fully Diluted Capitalization Table - Summary")]
        FullyDilutedCapitalizationTableSummary,

        [Report(Code = "futureClosingStatement", Title = "Future Closing", Name = "Future Closing")]
        FutureClosing,

        [Report(Code = "ACT_GRT_ACT_STATUS", Title = "Grant Action Status", Name = "Grant Action Status")]
        GrantActionStatus,

        [Report(Code = "RCN_GRANTS_SE_DT", Title = "Grants by System Entry Date", Name = "Grants by System Entry Date")]
        GrantsbySystemEntryDate,

        [Report(Code = "RCN_GRANTS_TXN_DT", Title = "Grants by Transaction Date", Name = "Reconciliation - Grants by Transaction Date")]
        GrantsbyTransactionDate,

        [Report(Code = "FIN_PRXY_PLAN_AWDS", Title = "Grants of Plan Based Awards", Name = "Grants of Plan Based Awards")]
        GrantsofPlanBasedAwards,

        [Report(Code = "ACT_RS_SUSP", Title = "Grants under Suspension", Name = "Grants under Suspension")]
        GrantsunderSuspension,

        [Report(Code = "AWARD_RETELGB_DATE", Title = "Grants with Retirement Eligibility - by Date", Name = "Grants with Retirement Eligibility - by Date")]
        GrantswithRetirementEligibilitybyDate,

        [Report(Code = "AWARD_RETELGB_NAME", Title = "Grants with Retirement Eligibility - by Name", Name = "Grants with Retirement Eligibility - by Name")]
        GrantswithRetirementEligibilitybyName,

        [Report(Code = "ACCT_HIST_EXPTERM", Title = "Historical Expected Life", Name = "Historical Expected Life")]
        HistoricalExpectedLife,

        [Report(Code = "ACCT_HIST_EXPTERM_SUMM", Title = "Historical Expected Life Summary", Name = "Historical Expected Life Summary")]
        HistoricalExpectedLifeSummary,

        [Report(Code = "HIST_FORF_OPT_DETAIL", Title = "Historical Forfeiture Report Option Detail", Name = "Historical Forfeiture Report Option Detail")]
        HistoricalForfeitureReportOptionDetail,

        [Report(Code = "HIST_FORF_OPT_SUMMARY", Title = "Historical Forfeiture Report Option Summary", Name = "Historical Forfeiture Report Option Summary")]
        HistoricalForfeitureReportOptionSummary,

        [Report(Code = "HIST_FORF_RS_DETAIL", Title = "Historical Forfeiture Report RS Detail", Name = "Historical Forfeiture Report RS Detail")]
        HistoricalForfeitureReportRSDetail,

        [Report(Code = "HIST_FORF_RS_SUMMARY", Title = "Historical Forfeiture Report RS Summary", Name = "Historical Forfeiture Report RS Summary")]
        HistoricalForfeitureReportRSSummary,

        [Report(Code = "HISTORICAL_VOLATILITY", Title = "Historical Volatility", Name = "Historical Volatility")]
        HistoricalVolatility,

        [Report(Code = "IFRS_ACCT_ENTRIES", Title = "IFRS - Accounting Entries", Name = "IFRS - Accounting Entries")]
        IFRSAccountingEntries,

        [Report(Code = "IFRS_DTA_ACCRUAL", Title = "IFRS - DTA Accrual", Name = "IFRS - DTA Accrual")]
        IFRSDTAAccrual,

        [Report(Code = "IFRS_DTA_REVERSAL", Title = "IFRS - DTA Reversal", Name = "IFRS - DTA Reversal")]
        IFRSDTAReversal,

        [Report(Code = "ACTV_IMP_CONTROL", Title = "Importer Control", Name = "Importer Control")]
        ImporterControl,

        [Report(Code = "ACT_OPT_IRC422", Title = "IRC 422(d) ISO Adjusted Grants", Name = "IRC 422(d) ISO Adjusted Grants")]
        IRC422ISOAdjustedGrants,

        [Report(Code = "ACT_OPT_NON422", Title = "IRC 422(d) Non-Compliant Equityholders", Name = "IRC 422(d) Non-Compliant Equityholders")]
        IRC422NonCompliantEquityholders,

        [Report(Code = "ACT_TAX_A3921", Title = "IRS Reporting Form 3921 - ISO Exercises", Name = "IRS Reporting Form 3921 - ISO Exercises")]
        IRSReportingForm392ISOExercises,

        [Report(Code = "ACT_OPT_ISO_DD_AFTER_EX", Title = "ISO Disqualifying Dispositions After Exercise", Name = "ISO Disqualifying Dispositions After Exercise")]
        ISODisqualifyingDispositionsAfterExercise,

        [Report(Code = "ACT_OPT_ISO_DD", Title = "ISO Disqualifying Dispositions After Exercise", Name = "ISO Disqualifying Dispositions Upon Exercise")]
        ISODisqualifyingDispositionsUponExercise,

        [Report(Code = "ACT_OPT_ISO_POTL_DD", Title = "ISO Potential Disqualifying Dispositions", Name = "ISO Potential Disqualifying Dispositions")]
        ISOPotentialDisqualifyingDispositions,

        [Report(Code = "ADMIN001", Title = "Login IDs - Reset", Name = "Login IDs - Reset")]
        LoginIDsReset,

        [Report(Code = "marketPrices", Title = "Market Prices Report", Name = "Market Prices Report")]
        MarketPrices,

        [Report(Code = "ACCT_MODF_AUDIT", Title = "Modification Accounting - Audit Report", Name = "Modification Accounting - Audit Report")]
        ModificationAccountingAuditReport,

        [Report(Code = "ADMIN006", Title = "Name and Address List", Name = "Name and Address List", FileName = "Admin006")]
        NameAndAddress,

        [Report(Code = "ACT003", Title = "Option & SAR Exercises", Name = "Option & SAR Exercises Report")]
        OptionSARExercises,

        [Report(Code = "ACT_OPT_AUDIT", Title = "Option Audit Report", Name = "Option Audit Report")]
        OptionAuditReport,

        [Report(Code = "ACCT_EXPN_OPT_AWD", Title = "Option Awards - Expense Accrual - by Award Type", Name = "Option Grants - Expense Accrual - by Award Type")]
        OptionAwardsExpenseAccrualbyAwardType,

        [Report(Code = "ACCT_EXPN_OPT_CNTRY", Title = "Option Awards - Expense Accrual - by Country", Name = "Option Grants - Expense Accrual - by Country")]
        OptionAwardsExpenseAccrualbyCountry,

        [Report(Code = "ACCT_EXPN_OPT_DEPT", Title = "Option Awards - Expense Accrual - by Department", Name = "Option Grants - Expense Accrual - by Department")]
        OptionAwardsExpenseAccrualbyDepartment,

        [Report(Code = "ACCT_EXPN_OPT_EXPR", Title = "Option Awards - Expense Accrual - by Exp Group", Name = "Option Grants - Expense Accrual - by Exp Group")]
        OptionAwardsExpenseAccrualbyExpGroup,

        [Report(Code = "ACCT_EXPN_OPT_ALI", Title = "Option Awards - Expense Accrual - by Line Item", Name = "Option Grants - Expense Accrual - by Line Item")]
        OptionAwardsExpenseAccrualbyLineItem,

        [Report(Code = "ACCT_EXPN_OPT_LOC", Title = "Option Awards - Expense Accrual - by Location", Name = "Option Grants - Expense Accrual - by Location")]
        OptionAwardsExpenseAccrualbyLocation,

        [Report(Code = "ACCT_EXPN_OPT_PLAN", Title = "Option Awards - Expense Accrual - by Plan", Name = "Option Grants - Expense Accrual - by Plan")]
        OptionAwardsExpenseAccrualbyPlan,

        [Report(Code = "ACCT_EXPN_OPT_SECT", Title = "Option Awards - Expense Accrual - by Section", Name = "Option Grants - Expense Accrual - by Section")]
        OptionAwardsExpenseAccrualbySection,

        [Report(Code = "ACCT_EXPN_OPT_SUBS", Title = "Option Awards - Expense Accrual - by Subsidiary", Name = "Option Grants - Expense Accrual - by Subsidiary")]
        OptionAwardsExpenseAccrualbySubsidiary,

        [Report(Code = "ACCT_EXPN_OPT_TAX", Title = "Option Awards - Expense Accrual - by Tax Entity", Name = "Option Grants - Expense Accrual - by Tax Entity")]
        OptionAwardsExpenseAccrualbyTaxEntity,

        [Report(Code = "ACCT_EXPN_OPT_TITL", Title = "Option Awards - Expense Accrual - by Title", Name = "Option Grants - Expense Accrual - by Title")]
        OptionAwardsExpenseAccrualbyTitle,

        [Report(Code = "ACT005", Title = "Option Exercise Tax Summary", Name = "Option Exercise Tax Summary")]
        OptionExerciseTaxSummary,

        [Report(Code = "ACT004", Title = "Option Exercises - Taxes", Name = "Option Exercises - Taxes")]
        OptionExercisesTaxes,

        [Report(Code = "FIN_PRXY_EXER_VEST", Title = "Option Exercises and Stock Vested", Name = "Option Exercises and Stock Vested")]
        OptionExercisesandStockVested,

        [Report(Code = "FIN_PRXY_EXER_VEST_DET", Title = "Option Exercises and Stock Vested Detail", Name = "Option Exercises and Stock Vested Detail")]
        OptionExercisesandStockVestedDetail,

        [Report(Code = "ACT006", Title = "Option Forfeitures", Name = "Option Forfeitures")]
        OptionForfeitures,

        [Report(Code = "act_opt_grnt_expir_date", Title = "Option Future Expirations", Name = "Option Future Expirations")]
        OptionFutureExpirations,

        [Report(Code = "OPT_FUTURE_VEST", Title = "Option Future Vesting Report", Name = "Option Future Vesting")]
        OptionFutureVestingReport,

        [Report(Code = "Opt_Grt_Timing", Title = "Option Grant Timing", Name = "Option Grant Timing")]
        OptionGrantTiming,

        [Report(Code = "ACCT_FV_OPT_AWD", Title = "Option Grants - Fair Value - by Award Type", Name = "Option Grants - Fair Value - by Award Type")]
        OptionGrantsFairValuebyAwardType,

        [Report(Code = "ACCT_FV_OPT_CNTRY", Title = "Option Grants - Fair Value - by Country", Name = "Option Grants - Fair Value - by Country")]
        OptionGrantsFairValuebyCountry,

        [Report(Code = "ACCT_FV_OPT_DEPT", Title = "Option Grants - Fair Value - by Department", Name = "Option Grants - Fair Value - by Department")]
        OptionGrantsFairValuebyDepartment,

        [Report(Code = "ACCT_FV_OPT_EXPR", Title = "Option Grants - Fair Value - by Experience Group", Name = "Option Grants - Fair Value - by Experience Group")]
        OptionGrantsFairValuebyExperienceGroup,

        [Report(Code = "ACCT_FV_OPT_LOC", Title = "Option Grants - Fair Value - by Location", Name = "Option Grants - Fair Value - by Location")]
        OptionGrantsFairValuebyLocation,

        [Report(Code = "ACCT_FV_OPT_PLAN", Title = "Option Grants - Fair Value - by Plan", Name = "Option Grants - Fair Value - by Plan")]
        OptionGrantsFairValuebyPlan,

        [Report(Code = "ACCT_FV_OPT_SECT", Title = "Option Grants - Fair Value - by Section", Name = "Option Grants - Fair Value - by Section")]
        OptionGrantsFairValuebySection,

        [Report(Code = "ACCT_FV_OPT_SUBS", Title = "Option Grants - Fair Value - by Subsidiary", Name = "Option Grants - Fair Value - by Subsidiary")]
        OptionGrantsFairValuebySubsidiary,

        [Report(Code = "ACCT_FV_OPT_TAX", Title = "Option Grants - Fair Value - by Tax Entity", Name = "Option Grants - Fair Value - by Tax Entity")]
        OptionGrantsFairValuebyTaxEntity,

        [Report(Code = "act_opt_awd_ovr_parm", Title = "Option Override Parameters by Grant", Name = "Option Override Parameters by Grant")]
        OptionOverrideParametersbyGrant,

        [Report(Code = "OPTVSTEXER001", Title = "Options Exercised with Unvested Shares", Name = "Options Exercised with Unvested Shares")]
        OptionsExercisedwithUnvestedShares,

        [Report(Code = "ACT_OPT_GRANTED", Title = "Options Granted", Name = "Options Granted", FileName = "Act_Opt_Granted.csv")]
        OptionsGranted,

        [Report(Code = "ACT_OPT_OS", Title = "Options Outstanding", Name = "Options Outstanding")]
        OptionsOutstanding,

        [Report(Code = "act_opt_os_dep", Title = "Options Outstanding - By Department", Name = "Options Outstanding - By Department")]
        OptionsOutstandingByDepartment,

        [Report(Code = "ACT_OPT_InMoney", Title = "Options Outstanding and in the Money", Name = "Options Outstanding and in the Money")]
        OptionsOutstandingandintheMoney,

        [Report(Code = "ORDER_LOG", Title = "Order / Exercise History Log", Name = "Order / Exercise History Log")]
        OrderExerciseHistoryLog,

        [Report(Code = "ACCT_OPERIOD_EXPN_RS", Title = "Out of Period Expense - Restricted Stock", Name = "Out of Period Expense - Restricted Stock")]
        OutofPeriodExpenseRestrictedStock,

        [Report(Code = "ACCT_OPERIOD_FORF_OPT", Title = "Out of Period Forfeitures - Options", Name = "Out of Period Forfeitures - Options")]
        OutofPeriodForfeituresOptions,

        [Report(Code = "ACCT_OPERIOD_FORF_RS", Title = "Out of Period Forfeitures - Restricted Stock", Name = "Out of Period Forfeitures - Restricted Stock")]
        OutofPeriodForfeituresRestrictedStock,

        [Report(Code = "FIN_PRXY_EQ_AWD_OS", Title = "Outstanding Equity Awards", Name = "Outstanding Equity Awards")]
        OutstandingEquityAwards,

        [Report(Code = "CAP001", Title = "Ownership Percent Summary Report", Name = "Ownership Percent Summary Report", FileName = "OwnershipPercentReport.csv", ColumnsCount = 29)]
        OwnershipPercentSummaryReport,

        [Report(Code = "ACT_PART_HOLDINGS", Title = "Participant Holdings - All", Name = "Participant Holdings")]
        ParticipantHoldingsAll,

        [Report(Code = "Part_Summary", Title = "Participant Summary", Name = "Participant Summary", FileName = "ParticipantSummary.csv", ColumnsCount = 39)]
        ParticipantSummary,

        [Report(Code = "ACT_TAX_EQHYTD_TOTALS", Title = "Participant YTD W/H and Supplemental Comp", Name = "Participant YTD W/H and Supplemental Comp")]
        ParticipantYTDWHandSupplementalComp,

        [Report(Code = "PPTS_NOT_ASSIGNED", Title = "Participants Not Assigned to Experience Groups", Name = "Participants Not Assigned to Experience Groups")]
        ParticipantsNotAssignedtoExperienceGroups,

        [Report(Code = "PPT_RETELGB_DATE", Title = "Participants with Retirement Eligibility - by Date", Name = "Participants with Retirement Eligibility - by Date")]
        ParticipantswithRetirementEligibilitybyDate,

        [Report(Code = "PPT_RETELGB_NAME", Title = "Participants with Retirement Eligibility - by Name", Name = "Participants with Retirement Eligibility - by Name")]
        ParticipantswithRetirementEligibilitybyName,

        [Report(Code = "ACT_TAX_PAYROLL", Title = "Payroll Tax Report", Name = "Payroll Tax Report")]
        PayrollTaxReport,

        [Report(Code = "PERF_AWARD_BANK_STMT", Title = "Performance Award Earning Statement", Name = "Performance Award Earning Statement")]
        PerformanceAwardEarningStatement,

        [Report(Code = "RECON_PERF_AWARDS", Title = "Performance Award Records by Grant Transaction Date", Name = "Performance Award Records by Grant Transaction Date")]
        PerformanceAwardRecordsbyGrantTransactionDate,

        [Report(Code = "RECON_PERF_INCR_SYS", Title = "Performance Award Records by Incremental Shares System Entry Date", Name = "Performance Award Records by Incremental Shares System Entry Date")]
        PerformanceAwardRecordsbyIncrementalSharesSystemEntryDate,

        [Report(Code = "RECON_PERF_AWARDS_SYS", Title = "Performance Award Records by New Grant System Date", Name = "Performance Award Records by New Grant System Date")]
        PerformanceAwardRecordsbyNewGrantSystemDate,

        [Report(Code = "PERF_AWARD_BANK_EVENT", Title = "Performance Grant Banking Event", Name = "Performance Grant Banking Event")]
        PerformanceGrantBankingEvent,

        [Report(Code = "PERF_AWARD_BANK_SUMM", Title = "Performance Grant Banking Summary", Name = "Performance Grant Banking Summary")]
        PerformanceGrantBankingSummary,

        [Report(Code = "PerfAwardDetail", Title = "Performance Grant Vesting Detail", Name = "Performance Grant Vesting Detail")]
        PerformanceGrantVestingDetail,

        [Report(Code = "FAS_PLAN_PARAMS", Title = "Plan FAS Parameter Report", Name = "Plan FAS Parameter Report")]
        PlanFASParameterReport,

        [Report(Code = "PLAN_RECON_DETAIL", Title = "Plan Reconciliation Detail", Name = "Plan Reconciliation Detail")]
        PlanReconciliationDetail,

        [Report(Code = "PLAN_RECON_SUMM", Title = "Plan Reconciliation Summary", Name = "Plan Reconciliation Summary")]
        PlanReconciliationSummary,

        [Report(Code = "COMPANY_SETUP", Title = "Plan Setup", Name = "Plan Setup")]
        PlanSetup,

        [Report(Code = "PLAN_RECON_SHR_RESRV", Title = "Plan Share Reserve History", Name = "Plan Share Reserve History")]
        PlanShareReserveHistory,

        [Report(Code = "ADM_PLAN_SHR_RES_PARMS", Title = "Plan Share Reserve Parameters", Name = "Plan Share Reserve Parameters")]
        PlanShareReserveParameters,

        [Report(Code = "ACT_PARTSTMT_COMP", Title = "Portfolio Statement", Name = "Portfolio Statement")]
        PortfolioStatement,

        [Report(Code = "FIN_PRXY_TERM_PMTS", Title = "Potential Payments Upon Termination", Name = "Potential Payments Upon Termination")]
        PotentialPaymentsUponTermination,

        [Report(Code = "ACT_RES_BAL_001", Title = "Residual Balance from Fractional Share Rounding", Name = "Residual Balance from Fractional Share Rounding")]
        ResidualBalancefromFractionalShareRounding,

        [Report(Code = "ACT010", Title = "Restricted Award Status", Name = "Restricted Award Status")]
        RestrictedAwardStatus,

        [Report(Code = "ACCT_EXPN_RS_AWD", Title = "Restricted Stock - Expense Accrual - by Award Type", Name = "Restricted Stock - Expense Accrual - by Award Type")]
        RestrictedStockExpenseAccrualbyAwardType,

        [Report(Code = "ACCT_EXPN_RS_CNTRY", Title = "Restricted Stock - Expense Accrual - by Country", Name = "Restricted Stock - Expense Accrual - by Country")]
        RestrictedStockExpenseAccrualbyCountry,

        [Report(Code = "ACCT_EXPN_RS_DEPT", Title = "Restricted Stock - Expense Accrual - by Department", Name = "Restricted Stock - Expense Accrual - by Department")]
        RestrictedStockExpenseAccrualbyDepartment,

        [Report(Code = "ACCT_EXPN_RS_EXPR", Title = "Restricted Stock - Expense Accrual - by Exp Group", Name = "Restricted Stock - Expense Accrual - by Exp Group")]
        RestrictedStockExpenseAccrualbyExpGroup,

        [Report(Code = "ACCT_EXPN_RS_ALI", Title = "Restricted Stock - Expense Accrual - by Line Item", Name = "Restricted Stock - Expense Accrual - by Line Item")]
        RestrictedStockExpenseAccrualbyLineItem,

        [Report(Code = "ACCT_EXPN_RS_LOC", Title = "Restricted Stock - Expense Accrual - by Location", Name = "Restricted Stock - Expense Accrual - by Location")]
        RestrictedStockExpenseAccrualbyLocation,

        [Report(Code = "ACCT_EXPN_RS_PLAN", Title = "Restricted Stock - Expense Accrual - by Plan", Name = "Restricted Stock - Expense Accrual - by Plan")]
        RestrictedStockExpenseAccrualbyPlan,

        [Report(Code = "ACCT_EXPN_RS_SECT", Title = "Restricted Stock - Expense Accrual - by Section", Name = "Restricted Stock - Expense Accrual - by Section")]
        RestrictedStockExpenseAccrualbySection,

        [Report(Code = "ACCT_EXPN_RS_SUBS", Title = "Restricted Stock - Expense Accrual - by Subsidiary", Name = "Restricted Stock - Expense Accrual - by Subsidiary")]
        RestrictedStockExpenseAccrualbySubsidiary,

        [Report(Code = "ACCT_EXPN_RS_TAX", Title = "Restricted Stock - Expense Accrual - by Tax Entity", Name = "Restricted Stock - Expense Accrual - by Tax Entity")]
        RestrictedStockExpenseAccrualbyTaxEntity,

        [Report(Code = "ACCT_EXPN_RS_TITL", Title = "Restricted Stock - Expense Accrual - by Title", Name = "Restricted Stock - Expense Accrual - by Title")]
        RestrictedStockExpenseAccrualbyTitle,

        [Report(Code = "ACCT_FV_RS_AWD", Title = "Restricted Stock - Fair Value - by Award Type", Name = "Restricted Stock - Fair Value - by Award Type")]
        RestrictedStockFairValuebyAwardType,

        [Report(Code = "ACCT_FV_RS_CNTRY", Title = "Restricted Stock - Fair Value - by Country", Name = "Restricted Stock - Fair Value - by Country")]
        RestrictedStockFairValuebyCountry,

        [Report(Code = "ACCT_FV_RS_DEPT", Title = "Restricted Stock - Fair Value - by Department", Name = "Restricted Stock - Fair Value - by Department")]
        RestrictedStockFairValuebyDepartment,

        [Report(Code = "ACCT_FV_RS_EXPR", Title = "Restricted Stock - Fair Value - by Exp Group", Name = "Restricted Stock - Fair Value - by Exp Group")]
        RestrictedStockFairValuebyExpGroup,

        [Report(Code = "ACCT_FV_RS_LOC", Title = "Restricted Stock - Fair Value - by Location", Name = "Restricted Stock - Fair Value - by Location")]
        RestrictedStockFairValuebyLocation,

        [Report(Code = "ACCT_FV_RS_PLAN", Title = "Restricted Stock - Fair Value - by Plan", Name = "Restricted Stock - Fair Value - by Plan")]
        RestrictedStockFairValuebyPlan,

        [Report(Code = "ACCT_FV_RS_SECT", Title = "Restricted Stock - Fair Value - by Section", Name = "Restricted Stock - Fair Value - by Section")]
        RestrictedStockFairValuebySection,

        [Report(Code = "ACCT_FV_RS_SUBS", Title = "Restricted Stock - Fair Value - by Subsidiary", Name = "Restricted Stock - Fair Value - by Subsidiary")]
        RestrictedStockFairValuebySubsidiary,

        [Report(Code = "ACCT_FV_RS_TAX", Title = "Restricted Stock - Fair Value - by Tax Entity", Name = "Restricted Stock - Fair Value - by Tax Entity")]
        RestrictedStockFairValuebyTaxEntity,

        [Report(Code = "ACT_RS_DTR", Title = "Restricted Stock Daily Transaction Recap", Name = "Restricted Stock Daily Transaction Recap")]
        RestrictedStockDailyTransactionRecap,

        [Report(Code = "RS_FUTURE_VEST", Title = "Restricted Stock Future Vesting Report", Name = "Restricted Stock Future Vesting")]
        RestrictedStockFutureVesting,

        [Report(Code = "ACT_PARTSTMT_RS", Title = "Restricted-Based Award Transaction Statement", Name = "Restricted-Based Award Transaction Statement")]
        RestrictedBasedAwardTransactionStatement,

        [Report(Code = "ACT_RFIR_DAY", Title = "Risk Free Interest Rate Daily Input", Name = "Risk Free Interest Rate Daily Input")]
        RiskFreeInterestRateDailyInput,

        [Report(Code = "ACT_RS_RELEASE", Title = "RS - Confirmation of Release", Name = "Restricted Stock - Confirmation of Release")]
        RSConfirmationofRelease,

        [Report(Code = "ACT011", Title = "RS Cancellation Report", Name = "Restricted Stock Cancellation Report")]
        RSCancellationReport,

        [Report(Code = "BRK_RS_NONSTC_ACT_RECON", Title = "RS Release Activity Reconciliation - Non STC Only", Name = "RS Release Activity Reconciliation - Non STC Only")]
        RSReleaseActivityReconciliationNonSTCOnly,

        [Report(Code = "BRK_RS_STC_ACT_RECON", Title = "RS Release Activity Reconciliation - STC Only", Name = "RS Release Activity Reconciliation - STC Only")]
        RSReleaseActivityReconciliationSTCOnly,

        [Report(Code = "LEG002", Title = "Rule 701 - Option Detail Report", Name = "Rule 701 - Option Detail Report", FileName = "Leg002.csv", ColumnsCount = 7)]
        Rule701OptionDetailReport,

        [Report(Code = "LEG003", Title = "Rule 701 - Security Detail Report", Name = "Rule 701 - Security Detail Report")]
        Rule701SecurityDetailReport,

        [Report(Code = "LEG001", Title = "Rule 701 - Summary Report", Name = "Rule 701 - Summary Report")]
        Rule701SummaryReport,

        [Report(Code = "ACCT_CSAR_LIAB", Title = "SAR Liability Report", Name = "SAR Liability Report")]
        SARLiabilityReport,

        [Report(Code = "ACCT010", Title = "S-Corp Dividend Distribution", Name = "S-Corp Dividend Distribution")]
        SCorpDividendDistribution,

        [Report(Code = "ACT_SECT16_FORM3", Title = "Section 16 Form 3 Filing Report", Name = "Section 16 Form 3 Filing Report")]
        Section1FormFilingReport3,

        [Report(Code = "ACT_SECT16_FORM4", Title = "Section 16 Form 4 Filing Report", Name = "Section 16 Form 4 Filing Report")]
        Section1FormFilingReport4,

        [Report(Code = "Admin_sect_assigns", Title = "Section Assignments", Name = "Section Assignments")]
        SectionAssignments,

        [Report(Code = "SEC_TRANS_LIST", Title = "Security Transaction List", Name = "Security Transaction List")]
        SecurityTransactionList,

        [Report(Code = "ACT_XFR_AGT_001", Title = "Share Issuance Request RES", Name = "Share Issuance Request RES")]
        ShareIssuanceRequestRES,

        [Report(Code = "ACT_XFR_AGT_002", Title = "Share Issuance Request-Option/SAR", Name = "Share Issuance Request-Option/SAR")]
        ShareIssuanceRequestOptionSAR,

        [Report(Code = "SPLITS_FMV", Title = "Splits Reconciliation Report - FMV", Name = "Splits Reconciliation Report - FMV")]
        SplitsReconciliationReportFMV,

        [Report(Code = "SPLITS_SOX", Title = "Splits Reconciliation Report - Option Exercises", Name = "Splits Reconciliation Report - Option Exercises")]
        SplitsReconciliationReportOptionExercises,

        [Report(Code = "SPLITS_SOG", Title = "Splits Reconciliation Report - Option Grants", Name = "Splits Reconciliation Report - Option Grants")]
        SplitsReconciliationReportOptionGrants,

        [Report(Code = "SPLITS_RSA", Title = "Splits Reconciliation Report - RS Awards", Name = "Splits Reconciliation Report - RS Awards")]
        SplitsReconciliationReportRSAwards,

        [Report(Code = "SPLITS_RSTE", Title = "Splits Reconciliation Report - RS Taxable Events", Name = "Splits Reconciliation Report - RS Taxable Events")]
        SplitsReconciliationReportRSTaxableEvents,

        [Report(Code = "ACCT_MISC_STATCHG", Title = "Status Change Audit Report", Name = "Status Change Audit Report")]
        StatusChangeAuditReport,

        [Report(Code = "CAP003", Title = "Stock Ledger", Name = "Stock Ledger", FileName = "StockLedger.csv", ColumnsCount = 10)]
        StockLedger,

        [Report(Code = "act_opt_dtr", Title = "Stock Option Daily Transaction Recap", Name = "Stock Option Daily Transaction Recap")]
        StockOptionDailyTransactionRecap,

        [Report(Code = "adm_subsid_assign", Title = "Subsidiary Assignments", Name = "Subsidiary Assignments")]
        SubsidiaryAssignments,

        [Report(Code = "BRK_EXER_SETL_SUM", Title = "Summary of Exercise Transactions - To Be Settled", Name = "Summary of Exercise Transactions - To Be Settled")]
        SummaryofExerciseTransactionsToBeSettled,

        [Report(Code = "ACT_TAX_ELECTION", Title = "Tax Elections by Award", Name = "Tax Elections by Award")]
        TaxElectionsbyAward,

        [Report(Code = "TAX_ENT_RATES", Title = "Tax Entity Rates", Name = "Tax Entity Rates")]
        TaxEntityRates,

        [Report(Code = "adm_misc_tax_list", Title = "Tax Item Listing for a Company", Name = "Tax Item Listing for a Company")]
        TaxItemListingforaCompany,

        [Report(Code = "ACT009", Title = "Tax Related Activity", Name = "Tax Related Activity")]
        TaxRelatedActivity,

        [Report(Code = "RECON_TAXEVENT_TRANS_SYS", Title = "Taxable Event Records by Sys Entry Date", Name = "Taxable Event Records by Sys Entry Date")]
        TaxableEventRecordsbySysEntryDate,

        [Report(Code = "RECON_TAXEVENT_TRANS", Title = "Taxable Event Records by Sys Entry Date", Name = "Taxable Event Records by Transaction Date")]
        TaxableEventRecordsbyTransactionDate,

        [Report(Code = "ADMINT100", Title = "Terminated Employee List", Name = "Terminated Employee List")]
        TerminatedEmployeeList,

        [Report(Code = "MISC_TPBA_001", Title = "Termination Provisions by Grant", Name = "Termination Provisions by Grant")]
        TerminationProvisionsbyGrant,

        [Report(Code = "Admin_title_assigns", Title = "Title Assignments", Name = "Title Assignments")]
        TitleAssignments,

        [Report(Code = "ADMIN007", Title = "User Login, Role and Access Summary", Name = "User Login, Role and Access Summary")]
        UserLoginRoleandAccessSummary,

        [Report(Code = "ACCT_VEST_ACCL_MODS", Title = "Vesting Accelerations / Modifications", Name = "Vesting Accelerations / Modifications")]
        VestingAccelerationsModifications,

        [Report(Code = "RECON_VEST83B_TRANS", Title = "Vesting after 83(b) Election", Name = "Vesting after 83(b) Election")]
        Vestingafter83Election,

        [Report(Code = "ACCT_VESTING_SCHEDULE", Title = "Vesting Schedule", Name = "Vesting Schedule")]
        VestingSchedule,

        [Report(Code = "FIN_PRXY_VST_F", Title = "Vesting Schedule Footnote Report", Name = "Vesting Schedule Footnote Report")]
        VestingScheduleFootnoteReport,

        [Report(Code = "ACT_RS_VST_TX_SUM", Title = "Vesting Tax Event Summary", Name = "Restricted Award Vesting & Tax Event Summary")]
        VestingTaxEventSummary,

        [Report(Code = "act_tranche_detail", Title = "Vesting Tranche Detail (SPLVESTING Format)", Name = "Vesting Tranche Detail (SPLVESTING Format)")]
        VestingTrancheDetailSPLVESTINGFormat,

        [Report(Code = "ACT_WARRANTS_ISSUED", Title = "Warrants Issued to Date", Name = "Warrants Issued to Date")]
        WarrantsIssuedtoDate,

        [Report(Code = "ADM_TAX_LIST_ITEM", Title = "Withholding Taxes Item List by Tax Item", Name = "Withholding Taxes Item List by Tax Item")]
        WithholdingTaxesItemListbyTaxItem,

        [Report(Code = "ADM_TAX_LIST_TYPE", Title = "Withholding Taxes Item List by Transaction Type", Name = "Withholding Taxes Item List by Transaction Type")]
        WithholdingTaxesItemListbyTransactionType,

        // ESPP REPORTS

        [Report(Code = "ESPP007", Title = "25K Limit Detail", Name = "25K Limit Detail", FileName = "", ColumnsCount = -1)]
        _25KLimitDetail,

        [Report(Code = "ESPP011", Title = "25K Limit Summary", Name = "25K Limit Summary", FileName = "", ColumnsCount = -1)]
        _25KLimitSummary,

        [Report(Code = "ACCT_ENTRIES_ESPP", Title = "Accounting Entries - ESPP", Name = "Accounting Entries - ESPP", FileName = "", ColumnsCount = -1)]
        AccountingEntriesEspp,

        [Report(Code = "ESPP_ACTV_PRVW", Title = "Activate Offering Period Results", Name = "Activate Offering Period Results", FileName = "", ColumnsCount = -1)]
        ActivateOfferingPeriodResults,

        [Report(Code = "ESPP_CE_D", Title = "Common Equivalents Detail - ESPP", Name = "Common Equivalents Detail - ESPP", FileName = "", ColumnsCount = -1)]
        CommonEquivalentsDetailEspp,

        [Report(Code = "ESPP001", Title = "EquityHolder Contributions", Name = "EquityHolder Contributions", FileName = "Espp001", ColumnsCount = -1)]
        EquityHolderContributions,

        [Report(Code = "ESPP_CNTB_REFUND", Title = "Contributions Refunded", Name = "Contributions Refunded", FileName = "", ColumnsCount = -1)]
        ContributionsRefunded,

        [Report(Code = "DEFTAX_ESPP_COMP", Title = "Def Tax - Compensation Expense by Tax Entity", Name = "Deferred Tax - Compensation Expense by Tax Entity", FileName = "", ColumnsCount = -1)]
        DefTaxCompensationExpenseByTaxEntity,

        [Report(Code = "DEFTAX_ESPP_TAX", Title = "Def Tax - Disqualifying Dispositions by Tax Entity", Name = "Deferred Tax - Disq. Dispositions by Tax Entity", FileName = "", ColumnsCount = -1)]
        DefTaxDisqualifyingDispositionsByTaxEntity,

        [Report(Code = "DEFTAX_ESPP_PURCH_TAX", Title = "Def Tax - ESPP Purchases by Tax Entity", Name = "Deferred Tax - ESPP Purchases subtotaled by Tax Entity", FileName = "", ColumnsCount = -1)]
        DefTaxEsppPurchasesByTaxEntity,

        [Report(Code = "DEFTAX_ESPP_SETTLE", Title = "Def Tax - ESPP Settlement Comp Expense True Up", Name = "Deferred Tax - ESPP Settlement Comp Expense subtotaled by Tax Entity", FileName = "", ColumnsCount = -1)]
        DefTaxEsppSettlementCompExpenseTrueUp,

        [Report(Code = "DEFTAX_ESPP_FORF", Title = "Deferred Tax - ESPP - Forfeiture", Name = "Deferred Tax - ESPP - Forfeiture", FileName = "", ColumnsCount = -1)]
        DeferredTaxEsppForfeiture,

        [Report(Code = "ESPP_DDETAIL", Title = "Disposition & Lot Detail", Name = "Disposition & Lot Detail", FileName = "", ColumnsCount = -1)]
        DispositionLotDetail,

        [Report(Code = "ESPP0015", Title = "Disposition Detail", Name = "Disposition Detail", FileName = "", ColumnsCount = -1)]
        DispositionDetail,

        [Report(Code = "ESPP014", Title = "Disposition Status", Name = "Disposition Status", FileName = "", ColumnsCount = -1)]
        DispositionStatus,

        [Report(Code = "ESPP016", Title = "Disposition Summary", Name = "Disposition Summary", FileName = "", ColumnsCount = -1)]
        DispositionSummary,

        [Report(Code = "FORM3922", Title = "Employee Form 3922", Name = "Employee Form 3922", FileName = "", ColumnsCount = -1)]
        EmployeeForm3922,

        [Report(Code = "ESPP_AWARD_DETAIL", Title = "ESPP Award Detail", Name = "ESPP Award Detail", FileName = "", ColumnsCount = -1)]
        EsppAwardDetail,

        [Report(Code = "espp_data_chk", Title = "ESPP Data Check", Name = "ESPP Data Check", FileName = "", ColumnsCount = -1)]
        EsppDataCheck,

        [Report(Code = "ESPP_6039_DISP", Title = "ESPP Dispositions Information Statement", Name = "ESPP Dispositions Information Statement", FileName = "", ColumnsCount = -1)]
        EsppDispositionsInformationStatement,

        [Report(Code = "ESPP_ELECTION_002", Title = "ESPP Elections Report for Payroll", Name = "ESPP Elections Report for Payroll", FileName = "", ColumnsCount = -1)]
        EsppElectionsReportForPayroll,

        [Report(Code = "ESPP_ELIG_001", Title = "ESPP Eligibility Report", Name = "ESPP Eligibility Report", FileName = "", ColumnsCount = -1)]
        EsppEligibilityReport,

        [Report(Code = "ACCT_EXPN_ESPP_CNTRY", Title = "ESPP Expense Accrual - by Country", Name = "ESPP Expense Accrual, by Country", FileName = "", ColumnsCount = -1)]
        EsppExpenseAccrualByCountry,

        [Report(Code = "ACCT_EXPN_ESPP_DEPT", Title = "ESPP Expense Accrual - by Department", Name = "ESPP Expense Accrual, by Department", FileName = "", ColumnsCount = -1)]
        EsppExpenseAccrualByDepartment,

        [Report(Code = "ACCT_EXPN_ESPP_LOC", Title = "ESPP Expense Accrual - by Location", Name = "ESPP Expense Accrual, by Location", FileName = "", ColumnsCount = -1)]
        EsppExpenseAccrualByLocation,

        [Report(Code = "ACCT_EXPN_ESPP_SEC", Title = "ESPP Expense Accrual - by Section", Name = "ESPP Expense Accrual, by Section", FileName = "", ColumnsCount = -1)]
        EsppExpenseAccrualBySection,

        [Report(Code = "ACCT_EXPN_ESPP_SUBS", Title = "ESPP Expense Accrual - by Subsidiary", Name = "ESPP Expense Accrual, by Subsidiary", FileName = "", ColumnsCount = -1)]
        EsppExpenseAccrualBySubsidiary,

        [Report(Code = "ACCT_EXPN_ESPP_TAX", Title = "ESPP Expense Accrual - by Tax Entity", Name = "ESPP Expense Accrual, by Tax Entity", FileName = "", ColumnsCount = -1)]
        EsppExpenseAccrualByTaxEntity,

        [Report(Code = "ESPP_FAS_PARAMS", Title = "ESPP FAS Parameter Report", Name = "ESPP FAS Parameter Report", FileName = "", ColumnsCount = -1)]
        EsppFasParameterReport,

        [Report(Code = "IMP_ESPP_PROD_CONTROL", Title = "ESPP Importer Control", Name = "ESPP Importer Control", FileName = "", ColumnsCount = -1)]
        EsppImporterControl,

        [Report(Code = "ESPP_PART_SUM", Title = "ESPP Participant Summary", Name = "ESPP Participant Summary", FileName = "", ColumnsCount = -1)]
        EsppParticipantSummary,

        [Report(Code = "ESPP_6039_PURCH", Title = "ESPP Purchases Information Statement", Name = "ESPP Purchases Information Statement", FileName = "", ColumnsCount = -1)]
        EsppPurchasesInformationStatement,

        [Report(Code = "ESPP_EAC_RPT", Title = "Estimated Contributions", Name = "Estimated Contributions", FileName = "", ColumnsCount = -1)]
        EstimatedContributions,

        [Report(Code = "ACCT_FV_ESPP_LOC", Title = "Fair Value Details ESPP by Branch Location", Name = "ESPP FV Details, by Branch Location", FileName = "", ColumnsCount = -1)]
        FairValueDetailsEsppByBranchLocation,

        [Report(Code = "ACCT_FV_ESPP_CNTRY", Title = "Fair Value Details ESPP by Country", Name = "ESPP FV Details, by Country", FileName = "", ColumnsCount = -1)]
        FairValueDetailsEsppByCountry,

        [Report(Code = "ACCT_FV_ESPP_DEPT", Title = "Fair Value Details ESPP by Department", Name = "ESPP FV Details, by Department", FileName = "", ColumnsCount = -1)]
        FairValueDetailsEsppByDepartment,

        [Report(Code = "ACCT_FV_ESPP_SUBS", Title = "Fair Value Details ESPP by Subsidiary", Name = "ESPP FV Details, by Subsidiary", FileName = "", ColumnsCount = -1)]
        FairValueDetailsEsppBySubsidiary,

        [Report(Code = "ACCT_FV_ESPP_TAX", Title = "Fair Value Details ESPP by Tax Entity", Name = "ESPP FV Details, by Tax Entity", FileName = "", ColumnsCount = -1)]
        FairValueDetailsEsppByTaxEntity,

        [Report(Code = "ACT_TAX_A3922", Title = "IRS Reporting Form 3922, 423 ESPP Transfers", Name = "IRS Reporting Form 3922, 423 ESPP Transfers", FileName = "", ColumnsCount = -1)]
        IrsReportingForm3922423EsppTransfers,

        [Report(Code = "ESPP006", Title = "Participant Transactions", Name = "Participant Transactions", FileName = "", ColumnsCount = -1)]
        ParticipantTransactions,

        [Report(Code = "ESPP010", Title = "Purchase Confirmations", Name = "Purchase Confirmation", FileName = "", ColumnsCount = -1)]
        PurchaseConfirmations,

        [Report(Code = "ESPP009", Title = "Purchase Period and Reserves Report", Name = "Purchase Period and Reserves Report", FileName = "", ColumnsCount = -1)]
        PurchasePeriodAndReservesReport,

        [Report(Code = "ESPP003", Title = "Purchases", Name = "ESPP Purchases", FileName = "", ColumnsCount = -1)]
        Purchases,

        [Report(Code = "ESPP_REFUND_SUMM", Title = "Refund Summary", Name = "Refund Summary", FileName = "", ColumnsCount = -1)]
        RefundSummary,

        [Report(Code = "ESPP_SHR_ISSUE", Title = "Share Issuance Request - ESPP", Name = "Share Issuance Request - ESPP", FileName = "", ColumnsCount = -1)]
        ShareIssuanceRequestEspp,
    }
}
