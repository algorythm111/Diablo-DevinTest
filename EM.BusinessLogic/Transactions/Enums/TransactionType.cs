using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum TransactionType
    {
        [Description("Stock Option Exercise")]
        OptionExercise,
        [Description("Stock Option Grant")]
        OptionGrant,
        [Description("Normal Vesting w/ Release")]
        FullRSTax,
        [Description("Vesting w/ Deferral")]
        RSTaxAtDeferral,
        [Description("Deferred Release")]
        RSTaxAtRelease,
        [Description("Stock Option Exercise - Same Day Sale")]
        OptionExerciseSDS,
        [Description("PSU Performance Payment")]
        PerfPayment,
        [Description("ISO Exercise - Taxed as NQSO")]
        ISOExerciseNQSO,
        [Description("ISO Exercise - Disqualifying Disposition")]
        ISOExerciseSDS,
        [Description("RSA, PSS, RSP 83(b) Election")]
        _83bElection,
        [Description("CRSU - Normal Vesting w/ Payout")]
        CRSUPayout,
        [Description("CPSU - Normal Vesting w/ Payout")]
        CPSUPayout,
        [Description("Dividend Payout - DIVI")]
        DividendTaxedAsDividend,
        [Description("Dividend Payout - OI")]
        DividendTaxedAsOI,
        [Description("RSU/ DSU -  Retirement Eligibility Date")]
        RSUREDate,
        [Description("RSU/ DSU - Vest w/Release after Retirement Eligibility Date")]
        RSUREVestWRel,
        [Description("RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date")]
        RSUREVestWDef,
        [Description("Long Share Sales")]
        LongSharesSale
    }
}
