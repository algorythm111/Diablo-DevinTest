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

            getTransactionEvents(pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: any): angular.IHttpPromise<Transactions.ITransactionEvent[]> {
                let promise = this.directiveGatewaySvc.getTransactionEvents(pageSize, pageNum, asOfDate, filters, sort);
                promise.then(r => r.data.forEach(data => {
                    // performance are PSU, PSS, PNQ, CPSU //
                    if (data.isEvent) {
                        data.transactionListType = data.awardType && data.awardType[0] === 'P' || data.awardType === 'CPSU'
                            ? "Performance Event"
                            : "RS Event";
                        if (data.awardType === 'PIU' && data.transactionType === 'PIU Repurchase') {
                            data.transactionListType = 'PIU Repurchase';
                        }
                        if (data.awardType === 'PIU' && data.transactionType !== 'PIU Repurchase') {
                            data.transactionListType = data.isPiuPerformance ? "PPIU Event" : "PIU Event";
                        }
                    } else {
                        data.transactionListType = "Stock Option Exercise";
                    }
                }));

                return promise;
            }

            getSecurityTransactionsList(pageSize: number, pageNum: number, filters: any, sort: any): angular.IHttpPromise<any[]> {
                var securityTransactionListPromise = this.directiveGatewaySvc.getSecurityTransactionsList(pageSize, pageNum, filters, sort);
                return securityTransactionListPromise;
            }
        }
    })();
}