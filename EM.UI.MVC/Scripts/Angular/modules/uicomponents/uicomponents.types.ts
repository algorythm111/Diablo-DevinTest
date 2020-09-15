declare namespace uic.types {
    // Solution for now to allow angular two way binding for primitives
    export interface IBindable<T> {
        value: T;
    }

    export interface ICallbackAction {
        displayName: string;
        action: () => void;
        disabled: boolean;
        safeForReadOnly?: boolean;
    }

    export interface ISort {
        sortDescending: boolean;
        sortColumn: string;
    }

    export interface IDefaultSort {
        direction: string,
        priority: number
    }

    export interface IListPageViewModel<T> {
        name: string;
        datapager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: ISort) => ng.IHttpPromise<T>;
        actionlist: ICallbackAction[];
        columndefs: IListPageColumnDefinition[];
        detailrelativeurl: string;
        selectedrows: T[];
        spinnerstatus: { active: boolean; };
        serverfilterpromise: ng.IPromise<IListPageServerFilter[]>;
        refreshAfterDelFn: (theDirFn: () => void) => void;
        callingDataPager: (theDirFn: () => void) => void;
        onclickfunc: (entity: T) => void;
        onclickcolfunc: (row: T, column: string) => void;
        datasourcepromise: ng.IPromise<T[]>;
        enablecheckboxremoved: boolean;
        hideheader: boolean;
    }

    export interface IListPageGridViewModel<TData, TGridData> extends IListPageViewModel<TData> {
        appscopeprovider: TGridData;
    }

    export interface ISimpleListPageVIewModel<T> {
        data: T[];
        columnDefs: IListPageColumnDefinition[];
    }

    export interface IListPageColumnDefinition {
        field?: string;
        name?: string,
        displayName?: string;
        visible?: boolean;
        filter?: {
            type: "select" | "date"
        };
        // "text" may not be valid value for ui.grid, but I am adding it here for backwards compatibility with already written code
        type?: "string" | "boolean" | "number" | "date" | "object" | "numberStr" | "text";
        cellFilter?: string;
        filterCellFiltered?: boolean;
        cellClass?: string;
        headerCellClass?: string;
        minWidth?: number;
        width?: number | string;
        sort?: {
            direction: string;
        };
        enableCellEdit?: boolean;
        enableColumnMenu?: boolean;
        cellTemplate?: string;
        filteringDisabled?: boolean;
        cellEditableCondition?: boolean,
        editableCellTemplate?: string,
        enableCellEditOnFocus?: true,
        defaultSort?: uic.types.IDefaultSort,
        onClick?: boolean
    }

    export interface IListPageServerFilter {
        id: string,
        value: any
    }
}