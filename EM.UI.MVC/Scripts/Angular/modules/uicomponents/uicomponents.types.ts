declare namespace uic.types {
    // Solution for now to allow angular two way binding for primitives
    export interface IBindable<T> {
        value: T;
    }

    export interface ICallbackAction {
        action: (() => void);
        disabled?: (() => boolean) | boolean;
        displayName: string;
        hide?: (() => boolean) | boolean;
        safeForReadOnly?: boolean;
        title?: string;
    }

    export interface ISort {
        sortDescending: boolean;
        sortColumn: string;
    }

    /**
     * DEPRECATED! Use uiGrid.ISortInfo
     */
    export interface IDefaultSort {
        direction: string,
        priority: number
    }

    export interface IListPageViewModel<T> extends IListPageDataViewModel<T, T> {

    }

    export interface IListPageDataViewModel<TDATA, TVM> {
        name: string;
        datapager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: ISort) => ng.IHttpPromise<TDATA[]>;
        actionlist: ICallbackAction[];
        columndefs: IListPageColumnDefinition[];
        detailrelativeurl: string;
        selectedrows: TVM[];
        spinnerstatus: { active: boolean; };
        serverfilterpromise: ng.IPromise<IListPageServerFilter[]>;
        refreshAfterDelFn: (theDirFn: () => void) => void;
        callingDataPager: (theDirFn: () => void) => void;
        onclickfunc: (entity: TVM) => void;
        onclickcolfunc: (row: TVM, column: string) => void;
        datasourcepromise: ng.IPromise<TDATA[]>;
        enablecheckboxremoved: boolean;
        hideheader: boolean;
        datatransformer: (data: TDATA[]) => TVM[];
    }

    export interface IListPageGridViewModel<TData, TGridData> extends IListPageViewModel<TData> {
        appscopeprovider: TGridData;
    }

    export interface ISimpleListPageVIewModel<T> {
        data: T[];
        columnDefs: IListPageColumnDefinition[];
    }

    /** DEPRECATED! Use uiGrid.IColumnDef instead
     * @deprecated
     */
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

    export interface IFormattedNumbersParserResult {
        value: number | string;
        viewValue?: string;
        isValid: boolean;
        validationKey?: string;
    }

    export interface IFormattedNumbersParser {
        parse(): IFormattedNumbersParserResult;
    }

    export interface IFormattedNumbersFormatter {
        format(): string | number;
    }

    export interface IFormattedNumbersFactory {
        getParser(formattedInput: string, attrs: ng.IAttributes): IFormattedNumbersParser;

        getFormatter( input: number,  attrs: ng.IAttributes): IFormattedNumbersFormatter;
    }
}