// Ambient declaration of the transaction service (admin.transactions.transactionsService.js)

interface TransactionService {
    readonly isInitialized: { initialized: boolean };

    createlot: (equityHolderId: number, sourceId: string, sourceEvent: string) => Promise<any>;
    deleteLots: (lotId: number) => Promise<any>;
    formatShareNumber: () => string;
    getLongSharesForEquityHolder: (id: number) => Promise<PaginatedDataResponse<LongShareLot>>;
    getLongSharesList: () => Promise<any>;
    getLongSharesLotDetails: (id: number) => Promise<any>;
    getLongSharesTransactions: (id: number) => Promise<any>;
    getParticipant: (equityHolderId: number, asOfDate?: Date) => Promise<any>;
    getparticipantList: (searchTerm: string) => Promise<any>;
}
