declare namespace admin.documentManagement.selectorDirectives {
    export interface IDirectiveGateway {
        getAllGrantsList(pageSize: number, grantsLoaded: any, awardsLoaded: any, asOfDate: any, filters: any, sort: any, loadAll: any): ng.IHttpPromise<any[]>;
        getPlanListPromise(): angular.IHttpPromise<any[]>;
    }

    export interface IDirectiveService {
        getAllGrantsList(pageSize: number, grantsLoaded: any, awardsLoaded: any, asOfDate: any, filters: any, sort: any, loadAll: any): ng.IHttpPromise<any[]>;
        getPlanList(): angular.IHttpPromise<any[]>;
    }
}