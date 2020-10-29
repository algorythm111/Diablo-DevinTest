namespace admin.Transactions {


    export interface IUibAccordionGroupOpenStatusObject {
        open: boolean;
    }

    export interface ITransactionEvent {
        id: number;
        isPiuPerformance: boolean;
        transactionListType: string;
        isEvent: boolean;
        sequenceNumber: number;
        grantNumber: string;
        awardType: string;
        clientSequenceNumber: string;
        grantDate: string;
        grantPrice: number;
        sharesGranted: number;
        transactionType: string;
        exerciseStatus: string;
        eventDate: string;
        eventShares: number;
        transactionReferenceId: number;

        equityHolder: admin.participants.IEquityHolder;
    }
}