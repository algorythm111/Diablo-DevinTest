namespace admin.documentManagement.selectorDirectives {
    (function () {
        angular.module("admin.documentManagement.selectorDirectives")
            .service("admin.documentManagement.selectorDirectives.directiveGateway", [
                "gatewaySvc",
                "$q",
                (gatewaySvc, $q) => new directiveGateway(gatewaySvc,$q)]);

        class directiveGateway implements IDirectiveGateway {
            constructor(private gatewaySvc: any, private $q: any) { }

            getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll): angular.IHttpPromise<any[]> {
                var grantListResource = this.gatewaySvc.createResourceWithParams('/em/api/awards', {
                    pageSize: pageSize, grantsLoaded: grantsLoaded, awardsLoaded: awardsLoaded,
                    asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
                });
                var deferredValue = this.$q.defer();
                var actualPromise = grantListResource.query().$promise;
                actualPromise.then(function (result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }

            getPlanListPromise() {
                var planListResource = this.gatewaySvc.createResource('/EM/api/plan');
                var deferredValue = this.$q.defer();
                var actualPromise = planListResource.query().$promise;
                actualPromise.then(function (result) {
                    deferredValue.resolve(result.data);
                });
                return deferredValue.promise;
            }

            getSecurityTransactionsList(pageSize: number, pageNum: number, filters: any, sort: any): angular.IHttpPromise<any[]>{
                var transactionListResource = this.gatewaySvc
                    .createResourceWithParams("/em/api/transaction/securitytransactions",
                        { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
                return transactionListResource.query().$promise;
            }

            getTransactionEvents(pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: any): angular.IHttpPromise<Transactions.ITransactionEvent[]> {
                var resource = this.gatewaySvc.createResourceWithParams("/em/api/transaction/exercisesAndEvents", { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
                return resource.query().$promise;
            }
        }
    })();
}
