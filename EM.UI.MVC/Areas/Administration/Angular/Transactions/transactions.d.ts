/*
 * Ambient declarations related to the Administration/Transactions area.
 *
 *  ***********************************************************************
 *  **** Add types, interfaces, methods, properties, etc. as necessary ****
 *  ***********************************************************************
 *
 *****************************************************************************************/

declare type AcquisitionSourceType = "Dividend" | "ESPP" | "OptionExercise" | "Other" | "RSRelease" | "TransferIntoPartnerAccount" | "Unknown";
declare type GrantType = "NQSO";
declare type LotStatusType = "Active" |  "AddLotFailed" | "Created" | "Pending" | "RequestFailed";
declare type PaymentMethodType =  "ACCOUNT" | "CASH" | "LOAN" | "PAYROLL" | "PROCEEDS" | "STC" | "STOCKSWAP" | "WHTC";
declare type SaleOrderType = "DAY" | "GTC" | "MKT" | "NA";

/** @see EM.DTO.LongShares.LotSaleRequestDto */
interface HistoricalLotSaleRequest extends LotSaleRequestDto {
    equityHolderId: number;
    saleDateOverride: Date | string;
    salePriceOverride: number;
}

/** @see EM.BusinessLogic.Interfaces.Results */
interface ILotSaleSubmittedResult extends ISaveResult {
    companyTicker: string;
    currentMarketPrice?: number;
    lotsToReview: LongSharesSaleLot[];
    orderSubmissionTime: Date | string;
    saleSequenceNumber: string;
    successful: boolean;
    totalFeesAndCommissions?: number;
}

/** @see EM.DTO.Transactions.LongSharesLotDTO */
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

/** @see EM.DTO.LongShares.LotSaleRequestDto */
interface LongSharesSaleLot extends LongShareLot {
    sharesToSell: number;
}

/** @see EM.DTO.LongShares.LotSaleRequest */
interface LotSaleRequest {
    lotId: number;
    numOfShares: number;
}

/** @see EM.DTO.LongShares.LotSaleRequestDto */
interface LotSaleRequestDto {
    limitPrice?: number;
    lotShareSales: LotSaleRequest[];
    orderType: SaleOrderType;
}

/**
 * Transaction gateway shape
 *
 * @see admin.transactions.transactionsGateway.js
 */
interface TransactionGateway {
    new <T>($resource: angular.resource.IResource<T>, gatewayService: GatewayService, $q: angular.IQService);

    createManualLsTransactionPromise: (request: HistoricalLotSaleRequest) => angular.IPromise<ILotSaleSubmittedResult>;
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
    createManualLsTransaction: (request: HistoricalLotSaleRequest) => angular.IPromise<ILotSaleSubmittedResult>;
    deleteLots: (lotId: number) => Promise<any>;
    formatShareNumber: () => string;
    getLongSharesForEquityHolder: (id: number, statusFilter?: string[]) => Promise<PaginatedDataResponse<LongShareLot>>;
    getLongSharesList: () => Promise<any>;
    getLongSharesLotDetails: (id: number) => Promise<any>;
    getLongSharesTransactions: (id: number) => Promise<any>;
    getParticipant: (equityHolderId: number, asOfDate?: Date) => Promise<any>;
    getparticipantList: (searchTerm: string) => Promise<any>;
    getMaretCloseWithOffset: () => Promise<any>;
    getSeedCapOptions: () => any;
    getTransferDetail: (transactionId: number) => Promise<any>;
    initializeExercise: () => void;
    initializeRSEventDetail: () => void;
    getTransfersList: (pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) => Promise<any>;
    deleteTransferGrant: (transactionId: number) => Promise<any>;
}
