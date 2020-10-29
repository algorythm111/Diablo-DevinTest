declare namespace admin.documentManagement.selectorDirectives {
    export interface IDirectiveGateway {
        getAllGrantsList(pageSize: number, grantsLoaded: any, awardsLoaded: any, asOfDate: any, filters: any, sort: any, loadAll: any): ng.IHttpPromise<any[]>;
        getPlanListPromise(): angular.IHttpPromise<any[]>;
        getTransactionEvents(pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: any): ng.IHttpPromise<admin.Transactions.ITransactionEvent[]>;
        getSecurityTransactionsList(pageSize: number, pageNum: number, filters: any, sort: any): ng.IHttpPromise<any[]>;
    }

    export interface IDirectiveService {
        getAllGrantsList(pageSize: number, grantsLoaded: any, awardsLoaded: any, asOfDate: any, filters: any, sort: any, loadAll: any): ng.IHttpPromise<any[]>;
        getPlanList(): angular.IHttpPromise<any[]>;
        getTransactionEvents(pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: any): ng.IHttpPromise<admin.Transactions.ITransactionEvent[]>;
        getSecurityTransactionsList(pageSize: number, pageNum: number, filters: any, sort: any): ng.IHttpPromise<any[]>;
    }
}