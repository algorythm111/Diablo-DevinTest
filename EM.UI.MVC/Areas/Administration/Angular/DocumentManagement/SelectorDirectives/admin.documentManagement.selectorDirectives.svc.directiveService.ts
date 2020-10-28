namespace admin.documentManagement.selectorDirectives {
    (function () {
        angular.module("admin.documentManagement.selectorDirectives")
            .service("admin.documentManagement.selectorDirectives.directiveService", [
                "admin.documentManagement.selectorDirectives.directiveGateway",
                "$q",
                (directiveGatewaySvc, $q) => new directiveService(directiveGatewaySvc, $q)]);

        class directiveService implements IDirectiveService {
            constructor(private directiveGatewaySvc: IDirectiveGateway, private $q: any) { }

            getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll): angular.IHttpPromise<any[]> {
                return this.directiveGatewaySvc.getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll);
            }

            getPlanList(): angular.IHttpPromise<any[]> {
                var planListPromise = this.directiveGatewaySvc.getPlanListPromise();
                return planListPromise;
            }

            getSecurityTransactionsList(pageSize: number, pageNum: number, filters: any, sort: any): angular.IHttpPromise<any[]> {
                var securityTransactionListPromise = this.directiveGatewaySvc.getSecurityTransactionsList(pageSize, pageNum, filters, sort);
                return securityTransactionListPromise;
            }
        }
    })();
}