declare module uic {
    /** I have no idea what this is as the original code is NOT self-documenting */
    type TheDirFnType = {
        theDirFn: (value?: number[]) => void;
    }

    export interface IListPageDirectiveController extends ng.IController {
        actions: UiGridAction[];
        allDataLoaded: boolean;
        /** external parameter - link to an external scope */
        appScopeProvider: ng.IScope | Object | undefined;
        callingDataPager: (fn: TheDirFnType) => void;
        callingDataPagerToFresh: () => void;
        columnDefs: UiGridColumnDef[];
        /** most recent date after a date search click */
        currentSelectedDate: Date;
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
        /** shown filtered rows */
        filteredRows: number;
        /** server filters */
        filterObj: { [key: string]: any };
        filterPicker: "all" | "filtered" | "participants";
        filterStatus: { filtered: boolean };
        forceserverfilter: boolean;
        gridApi: {} | UiGridApi;
        gridOptions: UiGridOptions;
        gridSpinner: { active: boolean };
        hideHeader: boolean;
        loadServerData: (columns: UiGridColumn[], sortColumns?: UiGridColumn[], initialMode?: any) => void;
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
        /** external parameter - limit how many rows can be selected */
        rowSelectionLimit: number;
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
        transformer?: () => (data: any) => any;
        /** use client side filtering by default */
        useExternalFiltering: boolean;
        /**
         * External parameter - data pager as an alternate way of getting data.
         * Should not be used with datasourcepromise
         */
        useInfiniteScroll: boolean;
    }

    export interface IListPageScope extends ng.IScope {
        [key: string]: any;
    }

    type LocalStorageService = ng.local.storage.ILocalStorageService & UserProfileLocalStorage;

    interface UiGrid extends uiGrid.IGridInstance {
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
        grid: uiGrid.IGridInstance & UiGrid;
    }

    interface UiGridColumn extends uiGrid.IGridColumn {
        cellFilter?: string;
        colDef: UiGridColumnDef;
        enableFiltering?: boolean;
        visible?: boolean;
    }

    interface UiGridColumnDef extends uiGrid.IColumnDef {
        child?: UiGridColumnDef;
        onClick?: (column: UiGridColumn) => void;
    }

    interface UiGridOptions extends uiGrid.IGridOptions {
        allRowsSelected?: boolean;
        appScopeProvider?: ng.IScope | Object;
        defaultColumns?: string[];
        scrollbarWidth?: number;
    }

    interface UiGridRow extends uiGrid.IGridRow {
        id: number;
    }
}