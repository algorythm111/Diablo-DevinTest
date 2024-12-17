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
        stockExchangeCurrency: string;
        grantPriceInput: grants.CurrencyInput,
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

    export interface ISecurityIssue {
        id: number;
        registeredOwner: IRegisteredOwner;
        security: ISecurity;
        certificateNumber: string;
        issueType: string;
        issueDate: Date;
        sharePrice: number;
        sharesIssued: number;
        issueStatus: string;
        certificateLocation: string;
    }

    export interface IRegisteredOwner {
        displayName: string;
        equityHolderCode: string;
    }

    export interface ISecurity {
        displaySecurityName: string;
    }

    export interface TransferorDetails {
        participantId: string;
        firstName: string,
        middleName: string,
        lastName: string,
    }

    export interface TransfereeDetails {
        grantId: string,
        participantId: string;
        participantName: string,
        sharesTransferred: number,
        dividendsTransferred: number
    }

    export interface TransferDetails {
        transferDate: Date,
        transferReason: string,
        fullGrantTransfer: boolean,
        transferorDetails: TransferorDetails
    }

    export const enum TransferType {
        FullGrantTransfer = "Full Grant Transfer",
        PartialGrantTransfer = "Partial Grant Transfer"
    }

    export interface VestingSegmentDetail {

        vestFrequency: string,
        vestDate: string,
        segmentNumber: number,
        totalShares: number,
        totalDividends: number,
        transferees: Array<TransfereeDetails>,
        isAccordianOpen: boolean
    }
}