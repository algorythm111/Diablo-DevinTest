declare namespace admin.documentManagement.selectorDirectives {
    export interface IDirectiveGateway {
        getAllGrantsList(pageSize: number, grantsLoaded: any, awardsLoaded: any, asOfDate: any, filters: any, sort: any, loadAll: any): ng.IHttpPromise<any[]>;
        getPlanListPromise(): angular.IHttpPromise<any[]>;
    }

    export interface IDirectiveService {
        getAllGrantsList(pageSize: number, grantsLoaded: any, awardsLoaded: any, asOfDate: any, filters: any, sort: any, loadAll: any): ng.IHttpPromise<any[]>;
        getPlanList(): angular.IHttpPromise<any[]>;
    }

    export interface IGridOptions {
        columnDefs: ISimplePageColumnDef[]
        data?: any[]
    }

    export interface ISimplePageColumnDef {
        cellEditableCondition?: boolean,
        displayName: string,
        editableCellTemplate?: string,
        enableCellEdit?: true,
        enableCellEditOnFocus?: true,
        enableColumnMenu?: boolean,
        field: string,
        name?: string,
        type?: string,
        cellFilter?: string
    }

    export interface IPlan {
        id: number,
        planName: string,
        sequenceNumber: string,
        effectiveDate: string | Date,
        security: ISecurity
    }

    export interface ISecurity {
        securityName: string
    }
}