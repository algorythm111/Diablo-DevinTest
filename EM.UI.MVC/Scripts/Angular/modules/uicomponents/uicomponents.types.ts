declare namespace uic.types {
    // Solution for now to allow angular two way binding for primitives
    export interface IBindable<T> {
        value: T;
    }

    export interface ICallbackAction {
        action: ((event: MouseEvent) => void);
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

    export interface IFilters {
        [key: string]: Array<any>;
    }

    export interface IListPageViewModel<T> extends IListPageDataViewModel<T, T> {

    }

    export interface IListPageDataViewModel<TDATA, TVM> {
        name: string;
        datapager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: ISort) => ng.IHttpPromise<TDATA[]>;
        actionlist: uic.types.ICallbackAction[];
        columndefs: IListPageColumnDefinition[];
        detailrelativeurl: string;
        selectedrows: TVM[];
        spinnerstatus: { active: boolean; };
        serverfilterpromise: ng.IPromise<IListPageServerFilter[]>;
        refreshAfterDelFn: (theDirFn: () => void) => void;
        callingDataPager: (theDirFn: () => void) => void;
        callingDataPagerFn: () => void;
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

    export interface IListPageColumnDefinition extends uiGrid.IColumnDef {
        child?: any;
        /** When true header filter will be hidden */
        filteringDisabled?: boolean;

        /** When true clicking on this column will be caught by the onClickColFunc */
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

        getFormatter(input: number, attrs: ng.IAttributes): IFormattedNumbersFormatter;
    }
}