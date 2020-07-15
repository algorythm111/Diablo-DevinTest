/*
 * Ambient declarations related to the Administration/Transactions area.
 *
 *  ******************************************************
 *  **** Add types, interfaces, methods, as necessary ****
 *  ******************************************************
 *
 *****************************************************************************************/

declare type AcquisitionSourceType = "Dividend" | "ESPP" | "OptionExercise" | "Other" | "RSRelease" | "TransferIntoPartnerAccount" | "Unknown";
declare type GrantType = "NQSO";
declare type LotStatusType = "Active" |  "AddLotFailed" | "Created" | "Pending" | "RequestFailed";
declare type PaymentMethodType =  "ACCOUNT" | "CASH" | "LOAN" | "PAYROLL" | "PROCEEDS" | "STC" | "STOCKSWAP" | "WHTC";

interface LongShareLot {
    availableshares: number;
    costbasis: number;
    equityholdercode: string;
    grantpricepaymentmethod: PaymentMethodType;
    granttype: GrantType;
    lotdate: Date | string;
    lotid: number;
    name: string;
    numberofshares: number;
    securityname: string;
    sharessold: number;
    sourceevent: AcquisitionSourceType;
    sourceid: string;
    status: LotStatusType;
    taxpaymentmethod: PaymentMethodType;
}

/**
 * Transaction gateway shape
 *
 * @see admin.transactions.transactionsGateway.js
 */
interface TransactionGateway {
    new <T>($resource: angular.resource.IResource<T>, gatewayService: GatewayService, $q: angular.IQService);

    createManualLsTransactionPromise: (transaction: ManualLongShareTransaction) => angular.IPromise<ISaveResult>;
    getLongSharesForEquityHolderPromise: (equityHolderId: number, statusFilter?: string[]) => angular.IPromise<PaginatedDataResponse<LongShareLot>>
}

/**
 * Transaction service
 *
 * @see admin.transactions.transactionsService.js
 */
interface TransactionService {
    readonly isInitialized: { initialized: boolean };

    createlot: (equityHolderId: number, sourceId: string, sourceEvent: string) => Promise<any>;
    createManualLsTransaction: (transaction: ManualLongShareTransaction) => angular.IPromise<ISaveResult>;
    deleteLots: (lotId: number) => Promise<any>;
    formatShareNumber: () => string;
    getLongSharesForEquityHolder: (id: number, statusFilter?: string[]) => Promise<PaginatedDataResponse<LongShareLot>>;
    getLongSharesList: () => Promise<any>;
    getLongSharesLotDetails: (id: number) => Promise<any>;
    getLongSharesTransactions: (id: number) => Promise<any>;
    getParticipant: (equityHolderId: number, asOfDate?: Date) => Promise<any>;
    getparticipantList: (searchTerm: string) => Promise<any>;
}
