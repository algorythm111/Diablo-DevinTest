namespace admin.transactions.services {
    (function () {
        let enumProvider: IEnumProvider = {
            transactionStatuses: {
                [TransactionStatus.Cancelled]: {
                    description: "Cancelled",
                    enum: TransactionStatus.Cancelled
                },
                [TransactionStatus.Elected]: {
                    description: "Elected",
                    enum: TransactionStatus.Elected
                },
                [TransactionStatus.Final]: {
                    description: "Final",
                    enum: TransactionStatus.Final
                },
                [TransactionStatus.Modeled]: {
                    description: "Modeled",
                    enum: TransactionStatus.Modeled
                },
                [TransactionStatus.Pending]: {
                    description: "Pending",
                    enum: TransactionStatus.Pending
                },
                [TransactionStatus.Settled]: {
                    description: "Settled",
                    enum: TransactionStatus.Settled
                },
                [TransactionStatus.Transacted]: {
                    description: "Transacted",
                    enum: TransactionStatus.Transacted
                },
            },
            transactionTypes: {
                [TransactionType.CPSUPayout]: {
                    description: "Cash Payout Performance Based",
                    enum: TransactionType.CPSUPayout
                },
                [TransactionType.CRSUPayout]: {
                    description: "Cash Payout Time Based",
                    enum: TransactionType.CRSUPayout
                },
                [TransactionType.DividendTaxedAsDividend]: {
                    description: "Dividend Payout - DIVI",
                    enum: TransactionType.DividendTaxedAsDividend
                },
                [TransactionType.DividendTaxedAsOI]: {
                    description: "Dividend Payout - OI",
                    enum: TransactionType.DividendTaxedAsOI
                },
                [TransactionType.FullRSTax]: {
                    description: "Normal Vesting w/ Release",
                    enum: TransactionType.FullRSTax
                },
                [TransactionType.ISOExerciseNQSO]: {
                    description: "ISO Exercise - Taxed as NQSO",
                    enum: TransactionType.ISOExerciseNQSO
                },
                [TransactionType.ISOExerciseSDS]: {
                    description: "ISO Exercise - Disqualifying Disposition",
                    enum: TransactionType.ISOExerciseSDS
                },
                [TransactionType.LongSharesSale]: {
                    description: "Long Share Sales",
                    enum: TransactionType.LongSharesSale
                },
                [TransactionType.OptionExercise]: {
                    description: "Stock Option Exercise",
                    enum: TransactionType.OptionExercise
                },
                [TransactionType.OptionExerciseSDS]: {
                    description: "Stock Option Exercise - Same Day Sale",
                    enum: TransactionType.OptionExerciseSDS
                },
                [TransactionType.OptionGrant]: {
                    description: "Stock Option Grant",
                    enum: TransactionType.OptionGrant
                },
                [TransactionType.PerfPayment]: {
                    description: "PSU Performance Payment",
                    enum: TransactionType.PerfPayment
                },
                [TransactionType.PIURepurchase]: {
                    description: "PIU Repurchase",
                    enum: TransactionType.PIURepurchase
                },
                [TransactionType.RSTaxAtDeferral]: {
                    description: "Vesting w/ Deferral",
                    enum: TransactionType.RSTaxAtDeferral
                },
                [TransactionType.RSTaxAtRelease]: {
                    description: "Deferred Release",
                    enum: TransactionType.RSTaxAtRelease
                },
                [TransactionType.RSUREDate]: {
                    description: "RSU/ DSU -  Retirement Eligibility Date",
                    enum: TransactionType.RSUREDate
                },
                [TransactionType.RSUREVestWDef]: {
                    description: "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date",
                    enum: TransactionType.RSUREVestWDef
                },
                [TransactionType.RSUREVestWRel]: {
                    description: "RSU/ DSU - Vest w/Release after Retirement Eligibility Date",
                    enum: TransactionType.RSUREVestWRel
                },
                [TransactionType._83bElection]: {
                    description: "RSA, PSS, RSP 83(b) Election",
                    enum: TransactionType._83bElection
                },
            }
        }

        angular.module("admin.transactions.services")
            .value("admin.transactions.services.enumProvider", enumProvider);
    })();
}