namespace admin.transactions.services {
    export const enum TransactionType {
        OptionExercise = "OptionExercise",
        OptionGrant = "OptionGrant",
        FullRSTax = "FullRSTax",
        RSTaxAtDeferral = "RSTaxAtDeferral",
        RSTaxAtRelease = "RSTaxAtRelease",
        OptionExerciseSDS = "OptionExerciseSDS",
        PerfPayment = "PerfPayment",
        ISOExerciseNQSO = "ISOExerciseNQSO",
        ISOExerciseSDS = "ISOExerciseSDS",
        _83bElection = "_83bElection",
        CRSUPayout = "CRSUPayout",
        CPSUPayout = "CPSUPayout",
        DividendTaxedAsDividend = "DividendTaxedAsDividend",
        DividendTaxedAsOI = "DividendTaxedAsOI",
        RSUREDate = "RSUREDate",
        RSUREVestWRel = "RSUREVestWRel",
        RSUREVestWDef = "RSUREVestWDef",
        LongSharesSale = "LongSharesSale",
        PIURepurchase = "PIURepurchase"
    }

    export const enum TransactionStatus {
        Modeled = "Modeled",
        Elected = "Elected",
        Transacted = "Transacted",
        Settled = "Settled",
        Final = "Final",
        Cancelled = "Cancelled",
        Pending = "Pending"
    }

    export interface IEnumProvider {
        transactionTypes: {
            [key: string]: IEnumDetail<TransactionType>
        };
        transactionStatuses: {
            [key: string]: IEnumDetail<TransactionStatus>
        };
    }
}