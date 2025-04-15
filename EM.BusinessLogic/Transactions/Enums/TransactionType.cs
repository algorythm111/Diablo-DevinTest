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
        [Description("Cash Payout Time Based")]
        CRSUPayout,
        [Description("Cash Payout Performance Based")]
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
        LongSharesSale,
        [Description("PIU Repurchase")]
        PIURepurchase,
        [Description("Vest with Release after 83b")]
        VR83b,
        [Description("RSA -  Retirement Eligibility Date")]
        RSAREDate,
        [Description("RSA - Vest w/Release after Retirement Eligibility Date")]
        RSAREVestWRel,
        [Description("RSA - Vest w/Deferral after Retirement Eligibility Date")]
        RSAREVestWDef

    }
}
