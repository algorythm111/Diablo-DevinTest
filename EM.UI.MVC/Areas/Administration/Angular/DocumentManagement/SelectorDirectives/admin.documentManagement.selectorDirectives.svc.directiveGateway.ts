namespace admin.documentManagement.selectorDirectives {

    export class DirectiveGateway {

        static readonly $inject = ["gatewaySvc", "$q"];

        constructor(private readonly gatewaySvc: GatewayService, private readonly $q: ng.IQService) { }

        public getAllGrantsList(pageSize: number, grantsLoaded: number, awardsLoaded: number, asOfDate: Date, filters: uic.types.IFilters, sort: uic.types.ISort, loadAll: boolean) {
            const url = '/em/api/awards';
            const params = {
                pageSize: pageSize,
                grantsLoaded: grantsLoaded,
                awardsLoaded: awardsLoaded,
                asOfDate: asOfDate,
                filters: filters,
                sort: sort,
                loadAll: loadAll,
            };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then(result => {
                deferredValue.resolve(result);
            });
            return deferredValue.promise as IPromise<PaginatedDataResponse<any>>;
        }

        public getPlanListPromise() {
            const url = '/EM/api/plan';
            const resource = this.gatewaySvc.createResource(url);
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public getSecurityTransactions(pageSize: number, page: number, filters: uic.types.IFilters, sort: uic.types.ISort): ng.IPromise<PaginatedDataResponse<any>> {
            const url = '/em/api/documentmanagement/securitytransactions';
            const params = { pageSize: pageSize, page: page, filters: filters, sort: sort };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            return resource.query().$promise;
        }

        public getTransactionEvents(pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: any): angular.IHttpPromise<Transactions.ITransactionEvent[]> {
            const url = "/em/api/transaction/exercisesAndEvents";
            const params = { page: pageNum, pageSize: pageSize, filters: filters, sort: sort };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            return resource.query().$promise;
        }
    }

    (function () {
        angular.module("admin.documentManagement.selectorDirectives")
            .service("admin.documentManagement.selectorDirectives.directiveGateway", DirectiveGateway);
    })();
}
