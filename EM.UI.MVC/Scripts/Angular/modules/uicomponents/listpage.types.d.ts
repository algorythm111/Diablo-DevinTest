declare module uic {
    export interface IListPageDirectiveController extends ng.IController {
        /** most recent date after a date search click */
        currentSelectedDate: Date;
        /** must be explicitly allowed to play the server side game */
        enableServerFiltering: boolean;
        /** shown filtered rows */
        filteredRows: number;
        /** server filters */
        filterObj: { [key: string]: any };
        filterStatus: { filtered: boolean };
        forceserverfilter: boolean;
        gridSpinner: { active: boolean };
        hideHeader: boolean;
        localStorage: UserProfileLocalStorage;
        /** global value to keep track of the next page number */
        nextPage: number;
        /** 
         * global set to true if there is no item to be filtered and server 
         * side filtering is on 
         */
        nothingIsFilteredWhenRender: boolean;
        /** constant for data loading if infinite scroll is being used */
        pageSize: number;
        /** tracks how many data pages have been loaded already for infinite scroll */
        pagesLoaded: number;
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
        /** server sortspart */
        sortObj: any;
        totalAvailableRows: number;
        /** what to display for returned results returned */
        totalRecords: number;
        totalUnfilteredRecords: number;
        /** use client side filtering by default */
        useExternalFiltering: boolean;
    }

    export interface IListPageScope extends ng.IScope {
        [key: string]: any;
    }

    type LocalStorageService = ng.local.storage.ILocalStorageService & UserProfileLocalStorage;

    interface UiGrid extends uiGrid.IGridInstance {
        rows: uiGrid.IGridRow[];
    }

    interface UiGridApi extends uiGrid.IGridApi {
        grid: uiGrid.IGridInstance & UiGrid;
    }

    interface UiGridColumn extends uiGrid.IGridColumn {
        colDef: UiGridColumnDef;
        enableFiltering?: boolean;
        visible?: boolean;
    }


    interface UiGridColumnDef extends uiGrid.IColumnDef {
        child?: UiGridColumnDef;
    }

}