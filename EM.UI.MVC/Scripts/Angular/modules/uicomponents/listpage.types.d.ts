/**
 * Type definitions for out custom list page directive that wraps the
 * 3rd party ui-grid directive. 
 * These types essentially extend the uiGrid types to account for custom 
 * properties, functions, etc. used by our custom list page directive.
 */

/**
 * UI Components module
 */
declare module uic {
    /**
     * I have no idea what 'theDirFn' function is or what it does.
     */
    type TheDirFnType = {
        theDirFn: (value?: number[]) => void;
    }

    interface IListPageDirectiveController extends ng.IController {
        actions: UiGridAction[];
        allDataLoaded: boolean;
        /** external parameter - link to an external scope */
        appScopeProvider: ng.IScope | Object | undefined;
        callingDataPager: (fn: TheDirFnType) => void;
        callingDataPagerToFresh: () => void;
        columnDefs: UiGridColumnDef[];
        /** most recent date after a date search click */
        currentSelectedDate: Date;
        dataExportColumns: string;
        dataExportFormat: "csv" | "pdf";
        dataExportRows: string;
        dataPager: () => <TResult = any>(pageSize: number, nextPage: number, currentSelectedDate: Date, filterInfo?: Object, sortInfo?: Object, something?: boolean) => ng.IPromise<TResult>;
        dataPromise: ng.IPromise<any>;
        detailRelativeUrl: string;
        /** hides column chooser */
        disableColumnChooser: boolean;
        /** is using checkbox removal  */
        enableCheckboxRemoved: boolean;
        /** show or hide the previous date picker */
        enableDatePicker: boolean;
        /** must be explicitly allowed to play the server side game */
        enableServerFiltering: boolean;
        errorMsg: string;
        excludeExport: boolean;
        exportFlagOnRender: boolean;
        exportFormat: "csv" | "pdf";
        filterCountFromSessionStorage: number;
        filteredFromSessionFilters: boolean;
        /** shown filtered rows */
        filteredRows: number;
        /** server filters */
        filterObj: { [key: string]: any };
        filterPicker: "all" | "filtered" | "participants";
        filterStatus: { filtered: boolean };
        fixedFilters: UiGridFixedFilter[];
        forceserverfilter: boolean;
        getCellTemplateValue: (cellTemplate: string, field: any) => string;
        gridApi: {} | UiGridApi;
        gridOptions: UiGridOptions;
        gridSpinner: { active: boolean };
        hideHeader: boolean;
        loadAllGridData: () => ng.IPromise<any>;
        loadServerData: (columns: UiGridColumn[], sortColumns?: UiGridColumn[], initialMode?: boolean) => void;
        localStorage: UserProfileLocalStorage;
        /** global value to keep track of the next page number */
        nextPage: number;
        /** 
         * global set to true if there is no item to be filtered and server 
         * side filtering is on 
         */
        nothingIsFilteredWhenRender: boolean;
        onClickColumns: string[];
        onclickfunc: () => <TEntity>(entity: TEntity) => void;
        onClickColFunc: () => <TEntity>(entity: TEntity, field: string) => void;
        /** external parameter - list page name to display in the upper left */
        pagename: string;
        /** constant for data loading if infinite scroll is being used */
        pageSize: number;
        /** tracks how many data pages have been loaded already for infinite scroll */
        pagesLoaded: number;
        pagesource: any;
        /** external parameter - uses the row onclick method for detail pages */
        preventRowClick: boolean;
        /** external parameter - disables the row selection boxes */
        preventRowSelection: boolean;
        refreshAfterDelDirFn: (idsShouldNotBeDeleted: number[]) => void;
        refreshAfterDelFn: (fn: TheDirFnType) => void;
        restoredFiltersFromSession: boolean;
        /** external parameter - limit how many rows can be selected */
        rowSelectionLimit: number;
        searchPreviousDate: (date: Date) => void;
        selectedrows: UiGridRow[];
        /** data for the select filters in a server side scenario */
        serverfilterpromise: any;
        /** global set to true if filters and server side filtering are both true */
        serverIsFiltered: boolean;
        /** 
         * if we have more than the magic number of total records, server side 
         * filtering/sorting will be enabled 
         */
        serverSideControl: boolean;
        /** magic number of how many records needed before server side filtering kicks in */
        serverSideCutoff: number;
        /** page size for server side data delivery */
        serverSidePageSize: number;
        sessionStorage: ngStorage.StorageService;
        showErrorMsg: boolean;
        sortChanged: (grid: UiGrid, sortColumns: UiGridColumn[]) => void;
        /** server sortspart */
        sortObj: any;
        staticData: any;
        totalAvailableRows: number;
        /** what to display for returned results returned */
        totalRecords: number;
        totalUnfilteredRecords: number;
        /** 
         * optional data transformer to fire after the data promise resolves 
         */
        transformer?: <TInput = any, TOutput = any>() => (data: TInput) => TOutput;
        /** use client side filtering by default */
        useExternalFiltering: boolean;
        /**
         * External parameter - data pager as an alternate way of getting data.
         * Should not be used with datasourcepromise
         */
        useInfiniteScroll: boolean;
    }

    interface IListPageScope extends ng.IScope {
        /** Array of actions that can be done on this page. Key = display name, Value = function to fire */
        actionlist?: UiGridAction[];
        /** Optional link to an external scope */
        appscopeprovider?: ng.IScope;
        /** Optional; use it to call data pager as if refreshing the data without page reload */
        callingDataPager?: any;
        /** Optional; use it to call data source as if refreshing the data without page reload */
        callingDataSourcePromise?: any;
        clearFiltersForInvisibleColumns?: () => void;
        /** List of columns to initially be displayed in the grid */
        columndefs: uiGrid.IColumnDef[];
        configFilterOptions?: () => void;
        data: any[];
        /** function to get a page of data. IF USED WITH STATICDATA, MUST BE VERY CAREFUL.  */
        datapager?: any;
        datasourcepromise?: ng.IPromise<any>;
        /**  once grid resolves the data promise, this can optionally transform the data */
        datatransformer?: <TInput = any, TOutput = any>() => (data: TInput) => TOutput;
        /** grid will use this as a base url for detail pages */
        detailrelativeurl?: string;
        disableColumnChooser?: boolean;
        /** Optional. When true, hides the Filter Picker dropdown */
        disableFilterPicker?: boolean;
        /** Optional, if enabled, checkboxes on the rows will be removed by having an additional properity isCheckboxRemoved in row.entity, isCheckboxRemoved has to be added manually */
        enableCheckboxRemoved?: boolean;
        /** optional date picker enabled */
        enabledatepicker?: boolean;
        /** optional reload button enabled */
        enableReloadButton?: boolean;
        /** if true, allow server side filtering/sorting if over a certain record level */
        enableServerFiltering?: boolean;
        /** optional and by default false, when true, enables the grid items to be draggable and reordered */
        enableDraggableRows?: boolean;
        /** optional for excluding the export button  */
        excludeexport?: boolean;
        filterTimeout?: ng.IPromise<void>;
        /** force grid to use data from data pager and use filters from server */
        forceserverfilter?: boolean;
        getMoreData: () => void;
        gridApi: uiGrid.IGridApi;
        /** optional boolean value showing the action drop down */
        hideActionButtons?: boolean;
        /** hide header row */
        hideHeader?: boolean;
        /** Name of the list page that appears in the upper left */
        name: string;
        /** Cell specific onclick function. */
        onclickcolfunc?: () => <TEntity>(entity: TEntity, field: string) => void;
        /** 
         * Function to call on row click. Disable {@link IListPageScope.detailrelativeurl} if used.
         */
        onclickfunc: () => <TEntity>(entity: TEntity) => void;
        onColClick?: (row: uiGrid.IGridRow, col: uiGrid.IColumnDef, $event?: any) => void;
        /** function to call on grid filter changed */
        onfilterchangedfunc: () => void;
        onRowClick?: (row: uiGrid.IGridRow, $event?: any) => void;
        /** used to know where this directive is hosted off. TODO - don't do this and find a better way */
        pagesource?: any;
        /** prevents the onclick on the entire row */
        preventRowClick?: boolean;
        /** hides the selection boxes */
        preventRowSelection?: boolean;
        /** optional, use it to call the refresh grid function after a delete action, or use $state.reload() */
        refreshAfterDelFn: () => void;
        /** limit the number of rows that can be selected at a time to 1... it could be expanded later if we want to limit it to more than 1 */
        rowSelectionLimit?: number;
        /** optional selected rows */
        selectedrows: uiGrid.IGridRow[];
        /** mapping of column defs to fixed values to appear in a select filter type */
        serverSideFilterOptions?: uiGrid.IFilterOptions;
        /** optional spinner status boolean value */
        spinnerstatus?: { active: boolean };
        /** optional static data. IF USED WITH DATAPAGER, MUST BE VERY CAREFUL. No recommend to use static data if data source promise can be used!! */
        staticData?: any[];
        toggleRowSelection?: (row: uiGrid.IGridRow) => void;
        /** optional, number of available rows from the server, particularly used with dataPager + staticData or staticData alone  */
        totalAvailableRows?: number;
        updateFilters?: () => void;
        /** optional, use it to prevent two alerts when two */
        useGridAlert?: boolean;
        /** Optional. When true, the export will use the display value instead of the model value. */
        exportDisplayValue?: boolean;
    }

    type LocalStorageService = ngStorage.StorageService & UserProfileLocalStorage;

    interface UiFilterOptions extends uiGrid.IFilterOptions {
        /**
         * condition defines how rows are chosen as matching the filter term.
         * This can be set to one of the constants in uiGridConstants.filter,
         * or you can supply a custom filter function that gets passed the
         * following arguments: [searchTerm, cellValue, row, column].
         */
        condition?: number |
        ((searchTerm: string | KeyValuePair[], cellValue: any, row: UiGridRow, column: UiGridColumn) => boolean) |
        undefined;
    }

    interface UiGrid extends uiGrid.IGridInstance {
        columns: UiGridColumn[];
        gridCols: UiGridColumn[];
        rows: UiGridRow[];
    }

    interface UiGridAction {
        action: () => void;
        dataExportColumns?: "all";
        dataExportFormat?: "csv" | "pdf";
        dataExportRows?: "selected" | "visible";
        disabled: boolean;
        displayName: string;
    }

    interface UiGridApi extends uiGrid.IGridApi {
        core: UiGridCoreApi;
        grid: uiGrid.IGridInstance & UiGrid;
        draggableRows: any;
        validate: {
            isInvalid: <TEntity = any>(rowEntity: TEntity, columnDef: UiGridColumnDef) => boolean;
        };
    }

    interface UiGridCoreApi<TEntity = any> extends uiGrid.IGridCoreApi<TEntity> {
        getVisibleRows: () => UiGridRow[];
    }

    interface UiGridColumn extends uiGrid.IGridColumn {
        cellFilter?: string;
        colDef: UiGridColumnDef;
        enableFiltering?: boolean;
        onClick?: (column: UiGridColumn) => void;
        visible?: boolean;
        isDirty?: boolean;
    }

    interface UiGridColumnDef extends uiGrid.IColumnDef {
        child?: UiGridColumnDef;
        filter?: UiFilterOptions;
        headerCellClass?: string | ((grid: UiGrid, row: UiGridRow, column: UiGridColumn, rowRenderIndex: number, colRenderIndex: number) => string);
        onClick?: boolean;
        removeFromAvailable?: boolean;
        maskColumns?: string;
    }

    interface UiGridEditConstants {
        EDITABLE_CELL_DIRECTIVE: RegExp;
        EDITABLE_CELL_TEMPLATE: RegExp;
        events: {
            BEGIN_CELL_EDIT: string;
            CANCEL_CELL_EDIT: string;
            END_CELL_EDIT: string;
        }
    }

    interface UiGridFixedFilter {
        id: any;
        value: any[];
    }

    interface UiGridOptions extends uiGrid.IGridOptions {
        allRowsSelected?: boolean;
        appScopeProvider?: ng.IScope | Object;
        columnDefs?: UiGridColumnDef[];
        defaultColumns?: string[];
        scrollbarWidth?: number;
    }

    interface UiGridRow extends uiGrid.IGridRow {
        id?: number;
    }

    interface UiGridSelectOption extends uiGrid.ISelectOption {
        id?: any;
        label: string | undefined;
        value: number | string;
    }
}
