

interface TransactionGateway {
    new <T>($resource: angular.resource.IResource<T>, gatewayService: GatewayService, $q: angular.IQService);

    getLongSharesForEquityHolderPromise: (equityHolderId: number, statusFilter?: string[]) => angular.IPromise<PaginatedDataResponse<LongShareLot>>
}
