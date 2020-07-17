declare namespace uic.types {
    // Solution for now to allow angular two way binding for primitives
    export interface IBindable<T> {
        value: T;
    }

    export interface ICallbackAction {
        displayName: string;
        action: () => void;
        disabled: boolean;
    }

    export interface ISort {
        sortDescending: boolean;
        sortColumn: string;
    }

    export interface IListPageViewModel<TRESULT> {
        name: string;
        datapager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: ISort) => ng.IHttpPromise<TRESULT>;
        actionlist: ICallbackAction[];
        columndefs: IListPageColumnDefinition[];
        detailrelativeurl: string;
        selectedrows: TRESULT[];
        spinnerstatus: { active: boolean; };
        serverfilterpromise: ng.IPromise<IListPageServerFilter[]>;
        refreshAfterDelFn: (theDirFn: () => void) => void;
        callingDataPager: (theDirFn: () => void) => void;
    }

    export interface IListPageColumnDefinition {
        field?: string;
        displayName?: string;
        visible?: boolean;
        filter?: {
            type: string
        };
        type?: "string" | "boolean" | "number" | "date" | "object" | "numberStr";
        cellFilter?: string;
        filterCellFiltered?: boolean;
        cellClass?: string;
        headerCellClass?: string;
        minWidth?: number;
        sort?: {
            direction: string;
        };
        enableCellEdit?: boolean;
        enableColumnMenu?: boolean;
    }

    export interface IListPageServerFilter {
        id: string,
        value: any
    }
}