namespace admin.documentManagement.selectorDirectives {

    export class DirectiveService {

        static readonly $inject = [
            "admin.documentManagement.selectorDirectives.directiveGateway",
        ];

        constructor(private directiveGatewaySvc: DirectiveGateway) { }

        getAllGrantsList(pageSize: number, grantsLoaded: number, awardsLoaded: number, asOfDate: Date, filters: uic.types.IFilters, sort: uic.types.ISort, loadAll: boolean) {
            return this.directiveGatewaySvc.getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll);
        }

        getPlanList() {
            return this.directiveGatewaySvc.getPlanListPromise();
        }

        getTransactionEvents(pageSize: number, pageNum: number, asOfDate: Date, filters: uic.types.IFilters, sort: uic.types.ISort) {
            const promise = this.directiveGatewaySvc.getTransactionEvents(pageSize, pageNum, asOfDate, filters, sort);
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

        public getSecurityTransactions(pageSize: number, page: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
            return this.directiveGatewaySvc.getSecurityTransactions(pageSize, page, filters, sort);
        }
    }

    (function () {
        angular.module("admin.documentManagement.selectorDirectives")
            .service("admin.documentManagement.selectorDirectives.directiveService", DirectiveService);
    })();
}