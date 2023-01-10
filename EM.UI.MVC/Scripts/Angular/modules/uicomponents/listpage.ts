import IRootElementService = ng.IRootElementService;
import ILocationService = ng.ILocationService;
import IModalService = ng.ui.bootstrap.IModalService;
import ITimeoutService = ng.ITimeoutService;
import IUiGridConstants = uiGrid.IUiGridConstants;
import StorageService = ngStorage.StorageService;

module uic {

    // although this directive controller uses $scope 
    // (for watch/emit/etc), the caller doesn't need this
    const controller = function ($scope: IListPageScope, $element: IRootElementService,
        $localStorage: LocalStorageService, $location: ILocationService,
        $q: IQService, $sessionStorage: StorageService, $timeout: ITimeoutService,
        $uibModal: IModalService, uiGridConstants: IUiGridConstants): void {

        const vm = this as IListPageDirectiveController;

        // control the all/filter drop down
        vm.filterPicker = "all";
        var filterReset = false;

        vm.$onInit = (): void => {
            console.log("ListPageDirectiveController.$onInit");

            vm.gridSpinner = this.spinnerstatus;
            if (angular.isUndefined(vm.gridSpinner)) {
                vm.gridSpinner = { active: true };
            }

            vm.enableServerFiltering = this.enableserverfiltering;
            vm.forceserverfilter = this.forceserverfilter;
            vm.serverfilterpromise = this.serverSideFilterOptions;
            vm.serverSideControl = false;
            vm.serverSideCutoff = 100;
            vm.serverSidePageSize = 100;
            vm.serverIsFiltered = false;
            vm.nothingIsFilteredWhenRender = true;
            vm.filterObj = null;
            vm.sortObj = null;
            vm.useExternalFiltering = false;
            vm.filterStatus = { filtered: false };
            vm.filteredRows = 0;
            vm.totalRecords = 0;
            vm.totalUnfilteredRecords = 0;
            vm.totalAvailableRows = this.totalAvailableRows;
            vm.hideHeader = this.hideHeader;

            if (angular.isUndefined(vm.totalAvailableRows)) {
                vm.totalAvailableRows = 0;
            }

            vm.pageSize = 100;
            vm.pagesLoaded = 0;
            vm.nextPage = 0;
            vm.currentSelectedDate = new Date();

            vm.hideActionButtons = this.hideActionButtons;
            if (angular.isUndefined(vm.hideActionButtons)) {
                vm.hideActionButtons = false;
            }

            vm.selectedrows = this.selectedrows;
            if (angular.isUndefined(vm.selectedrows)) {
                vm.selectedrows = [];
            }

            // show or hide the previous date picker
            vm.enableDatePicker = false;
            if (angular.isDefined(this.enabledatepicker)) {
                vm.enableDatePicker = this.enabledatepicker;
            }

            vm.excludeExport = false;
            if (angular.isDefined(this.excludeexport)) {
                vm.excludeExport = this.excludeexport;
            }

            // is using checkbox removal 
            vm.enableCheckboxRemoved = this.enableCheckboxRemoved;

            // external parameter - uses the row onclick method for detail pages
            vm.preventRowClick = this.preventRowClick;

            // external parameter - disables the row selection boxes
            vm.preventRowSelection = this.preventRowSelection;

            // hides column chooser
            vm.disableColumnChooser = !!this.disableColumnChooser;

            // external parameter - list page name to display in the upper left
            vm.pagename = this.name;

            // external parameter - link to an external scope
            vm.appScopeProvider = this.appscopeprovider;

            // external parameter - optional data transformer to fire after the data promise resolves
            if (angular.isDefined(this.datatransformer)) {
                vm.transformer = this.datatransformer;
            }

            // external parameter - data pager as an alternate way of getting data. should not be used with datasourcepromise
            vm.useInfiniteScroll = false;

            if (angular.isDefined($scope.datapager)) {
                vm.dataPager = $scope.datapager;
                vm.useInfiniteScroll = true;
            }
            //if (angular.isDefined(this.datapager)) {
            //    vm.dataPager = this.datapager;
            //    vm.useInfiniteScroll = true;
            //}

            // external parameter - limit how many rows can be selected
            vm.rowSelectionLimit = this.rowSelectionLimit;

            // init static data
            if (angular.isDefined(this.staticData) && this.staticData.length > 0) {
                $scope.data = this.staticData;
                vm.staticData = this.staticData;
                vm.gridSpinner.active = false;
                vm.totalUnfilteredRecords = vm.totalAvailableRows;
                vm.totalRecords = vm.totalAvailableRows || vm.staticData.length;
            }

            // external parameter - default columns to show
            vm.columnDefs = $scope.columndefs;
            //vm.columnDefs = this.columndefs;

            // set up column onClicks if defined
            vm.onClickColumns = vm.columnDefs
                //vm.onClickColumns = this.columndefs
                .filter((column: UiGridColumnDef) => {
                    const result = !!column.onClick;
                    return result;
                    //return !!column.onClick;
                })
                .map((column: UiGridColumnDef) => {
                    return column.field;
                });

            // external parameter - base URL for detail pages
            vm.detailRelativeUrl = this.detailrelativeurl;
            vm.onclickfunc = this.onclickfunc;
            vm.onClickColFunc = this.onclickcolfunc;
            vm.pagesource = this.pagesource;

            // this will be used for doing advanced things with the grid. Not available until after grid initialization.
            vm.gridApi = {};

            // this is the container object that configures ui-grid
            vm.gridOptions = {};

            // container for things that should local to the ui-grid scope. optional
            if (vm.appScopeProvider) {
                vm.gridOptions.appScopeProvider = vm.appScopeProvider;
            }

            // default list of columns to display. external dependency. Default columns should always be set before columnDefs for reset to work.
            vm.gridOptions.defaultColumns = defaultColumns();
            vm.gridOptions.columnDefs = getColumnDefs();

            // datasource for the grid. this does NOT participate in the digest cycle and will need to manually refreshed if updated.
            vm.gridOptions.data = "data";

            // infinite scroll settings
            vm.gridOptions.infiniteScrollRowsFromEnd = 50;
            vm.gridOptions.infiniteScrollDown = true;
            vm.gridOptions.infiniteScrollUp = false;

            // default filter is on as per the old UI spec
            vm.gridOptions.enableFiltering = true;
            vm.gridOptions.useExternalFiltering = false;

            // enable grid menu for export
            vm.gridOptions.enableGridMenu = false;

            // row selection
            //vm.gridOptions.rowHeight = 60;
            if (!vm.preventRowSelection) {
                vm.gridOptions.noUnselect = false;
                vm.gridOptions.multiSelect = true;
                vm.gridOptions.selectionRowHeaderWidth = 80;
                vm.gridOptions.enableRowSelection = true;
                vm.gridOptions.enableRowHeaderSelection = true;
                vm.gridOptions.enableSelectAll = true;
                vm.gridOptions.allRowsSelected = false;
            }

            if (vm.rowSelectionLimit === 1) {
                vm.gridOptions.enableSelectAll = false;
                if (vm.pagename === "Contributions") {
                    vm.gridOptions.multiSelect = true;
                }
                else {
                    vm.gridOptions.multiSelect = false;
                }
            }

            // enables the column menu
            vm.gridOptions.enableColumnMenus = true;

            // external parameter - what actions to display in the upper right
            vm.actions = completeActionList(this.actionlist);

            // this flag controls the list of action (all vs selected)
            vm.actionSelectionFlag = false;

            // enable sorting
            vm.gridOptions.enableSorting = true;

            vm.gridOptions.scrollbarWidth = 0;

            vm.restoredFiltersFromSession = false;

            // default row template for what it should look like. Out of the box, we added onClick. If grid editing capability is required, we'll need to rewrite this.
            if (!vm.preventRowClick) {

                // provide column click navigation if configured
                const colOnClickEnabled = vm.onClickColumns.length > 0 && angular.isDefined(vm.onClickColFunc);

                if (colOnClickEnabled) {
                    vm.columnDefs
                        .filter((def: UiGridColumnDef) => { return def.onClick; })
                        .forEach((def: UiGridColumnDef) => {
                            def.cellTemplate = vm.getCellTemplateValue(def.cellTemplate, def.field);
                        });
                }

                // always default to enable row onClick if column onClick is not defined, to preserve current dependency on how some pages
                // rely on the navigation in this component (listpage.js) based on pagesource.
                vm.gridOptions.rowTemplate = !colOnClickEnabled
                    ? "<div ng-click=\"grid.appScope.onRowClick(row, $event)\" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" "
                    : "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" ";
                vm.gridOptions.rowTemplate +=
                    "class=\"ui-grid-cell\" " +
                    "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" " +
                    "ui-grid-cell >" +
                    "</div>";
            }

            if (vm.enableCheckboxRemoved) {
                if (angular.isUndefined(vm.gridOptions.rowTemplate)) {
                    if (vm.pagename === "Purchases") {
                        vm.gridOptions.rowTemplate =
                            "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
                            "class=\"ui-grid-cell\" " +
                            "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved,  'ui-grid-row-cell-bold': row.entity.approved == 'Total'}\" " +
                            "ui-grid-cell >" +
                            "</div>";
                    } else {
                        vm.gridOptions.rowTemplate =
                            "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
                            "class=\"ui-grid-cell\" " +
                            "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" " +
                            "ui-grid-cell >" +
                            "</div>";
                    }
                } else {
                    vm.gridOptions.rowTemplate = vm.gridOptions.rowTemplate.replace("ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ",
                        "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" ");
                }
            }

            // pre-wire column defs with extra info
            if (angular.isDefined(vm.columnDefs)) {
                vm.columnDefs.forEach(function (columnDef: UiGridColumnDef) {
                    columnDef.enableColumnMenu = false;
                    columnDef.headerCellClass = applySortStyles;
                    // if column title is long then increase the minwidth of the column by multiplying number of characters to 9. 
                    // 9 is just a guess on the width of each character and it seems to work fine.
                    // this also enables horizontal scrolling
                    if (columnDef.displayName.length > 15) {
                        columnDef.minWidth = columnDef.displayName.length * 9.5;
                    }

                    if (!vm.sortObj && columnDef.sort) {
                        vm.sortObj = {
                            sortColumn: columnDef.field,
                            sortDescending: columnDef.sort.direction == "desc"
                        }
                    }

                    columnDef.sortDirectionCycle = [null, uiGridConstants.DESC, uiGridConstants.ASC];

                    // If the column width isn't set, set it to 150px.
                    // This is to prevent shrinking of columns with shorter titles
                    if (!columnDef.minWidth) {
                        columnDef.minWidth = 150;
                    }

                    if (columnDef.filter && columnDef.filter.type === "select") {

                        if (columnDef.filter.selectOptions) {
                            if (columnDef.filter.selectOptions.length > 0) {
                                var filterOptions = columnDef.filter.selectOptions;
                                columnDef.filter.selectOptions = filterOptions;
                                columnDef.filter = {
                                    condition: filterSelected,
                                    selectOptions: filterOptions,
                                    type: uiGridConstants.filter.SELECT
                                };
                            } else {
                                columnDef.filter = {
                                    condition: filterSelected,
                                    type: uiGridConstants.filter.SELECT
                                };
                            }
                        } else {
                            columnDef.filter = {
                                condition: filterSelected,
                                type: uiGridConstants.filter.SELECT
                            };
                        }

                        // check for the presence of fixed value overrides
                        if (vm.serverSideControl) {
                            vm.fixedFilters.forEach(function (filt) {
                                if (filt.id === columnDef.field) {
                                    columnDef.filter.selectOptions = filt.value;
                                }
                            });
                        }
                    }

                    // if the column def is a date, add the specific date style filters
                    if (angular.isDefined(columnDef.type)) {
                        if (columnDef.type === "date") {
                            columnDef.filterHeaderTemplate = `
                            <div class="ui-grid-filter-container">
                                <input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> 
                                <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input" type="text" ng-model="col.filters[1].term"/>
                            </div>
                        `;
                            columnDef.filters = [{ condition: checkStart }, { condition: checkEnd }];
                        }
                    }
                });
            }

            // external parameter - data to show
            if (angular.isDefined(this.datasourcepromise)) {
                vm.dataPromise = this.datasourcepromise;
                vm.gridSpinner.active = true;
                vm.serverSideControl = false;

                vm.dataPromise.then((result: any) => {
                    if (angular.isDefined(vm.transformer)) {
                        var origData = angular.isDefined(result.data) ? result.data : result;
                        vm.totalRecords = angular.isDefined(result.data) ? result.totalResults : result.length;

                        $scope.data = vm.transformer()(origData);
                    } else {
                        if (angular.isDefined(result.data)) { // support presence of metadata which is the parent of .data
                            $scope.data = result.data;
                            vm.totalRecords = result.totalResults;
                        } else {
                            $scope.data = result;
                            vm.totalRecords = result.length;
                        }
                    }

                    vm.totalUnfilteredRecords = vm.totalRecords;

                    // default the filter to on
                    if (!vm.gridOptions.enableFiltering) {
                        vm.toggleFilterDisplay();
                    }
                }).catch((error: any) => {
                    vm.errorMsg = JSON.stringify(error);
                    vm.showErrorMsg = true;
                    console.log(`Encountered a problem getting data:${JSON.stringify(error)}`);
                }).finally(() => {
                    vm.gridSpinner.active = false;
                });
            }

            
            // essentially the constructor for ui-grid that fires onces its 
            // done intializing to do any post wire-up
            vm.gridOptions.onRegisterApi = (gridApi: UiGridApi): void => {
                $scope.gridApi = gridApi;
                $scope.gridApi.core.on.sortChanged($scope, function (grid: UiGrid, sort: UiGridColumn[]) {
                    vm.sortChanged(grid, sort);
                    $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);
                });

                // if enableCheckboxRemoved is true, make sure to logically
                // add isCheckboxRemoved propertiy to the data object.
                if (vm.enableCheckboxRemoved) {
                    vm.gridOptions.isRowSelectable = function (row: UiGridRow) {
                        return !row.entity.isCheckboxRemoved;
                    };
                    $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
                }


                // when data pager is used, useInfiniteScroll will be set to true
                // needLoadMoreData($scope, dataPagerFunction) is to register the
                // call triggered by dataLoaded(scrollTop, scrollDown)
                if (vm.useInfiniteScroll) {
                    gridApi.infiniteScroll.on.needLoadMoreData($scope, $scope.getMoreData);
                }

                $scope.gridApi.core.on.filterChanged($scope,
                    function () {
                        if (!vm.gridSpinner.active) {
                            if (angular.isDefined(vm.onfilterchangedfunc)) {
                                vm.onfilterchangedfunc();
                            }
                            // if server filtering is used, we will reset the pageLoaded and nextPage.
                            if (vm.serverSideControl) {
                                vm.pagesLoaded = 0;
                                vm.nextPage = 1;
                                $scope.gridApi.selection.clearSelectedRows();
                                $scope.gridApi.infiniteScroll.resetScroll(false, false);
                            }

                            vm.actions = completeActionList(vm.actions);

                            var grid = this.grid;
                            var gridCols = grid.columns;
                            var nothingToBeFilteredFlag = true;

                            // we don't care about the first column because it the selection field.
                            for (var i = 1; i < gridCols.length; i++) {
                                var column = gridCols[i];
                                var columnName = column.displayName;
                                var filters = column.filters;
                                if (filters[0].term > "") {
                                    nothingToBeFilteredFlag = false;
                                    saveToSessionStorage(columnName + "_filter", filters);
                                } else {
                                    removeFromSessionStorage(columnName + "_filter");
                                }
                            }

                            vm.nothingIsFilteredWhenRender = nothingToBeFilteredFlag;

                            if (angular.isDefined($scope.filterTimeout)) {
                                $timeout.cancel($scope.filterTimeout);
                            }
                            $scope.filterTimeout = $timeout(function () {
                                if (vm.serverSideControl) {
                                    if (angular.isDefined(vm.dataPager)) {
                                        // grab data from the server with filters
                                        var initialMode = true;
                                        vm.loadServerData(gridCols, null, initialMode);
                                    }
                                }
                            },
                                1000);
                        }

                    });

                $scope.configFilterOptions = () => {
                    // load the possible values for select filters
                    // var grid = $scope.gridApi.grid;
                    let grid = $scope.gridApi.grid as UiGrid;
                    var gridCols = grid.columns;

                    for (var index = 1; index < gridCols.length; index++) {
                        var column = gridCols[index] as UiGridColumn;
                        if (column.filters[0].type === "select") {
                            var columnData = [];
                            var rows = grid.rows;
                            var selectOptions = [];

                            if (!vm.serverSideControl) {
                                if (angular.isDefined(column.colDef.child)) {
                                    // if (column.colDef.child) {
                                    rows = $scope.gridApi.core.getVisibleRows();
                                    // rows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid);
                                }

                                rows.forEach((row: UiGridRow) => {
                                    const cellValue = grid.getCellDisplayValue(row, column);
                                    if (columnData.indexOf(cellValue) < 0) {
                                        columnData.push(grid.getCellDisplayValue(row, column));
                                    }
                                });

                                columnData.forEach((value: any) => {
                                    selectOptions.push({
                                        id: value,
                                        value: value
                                    });
                                });

                                if (angular.isDefined(column.colDef.child)) {
                                    column.filter.selectOptions = null;
                                }

                                if (angular.isDefined(column.filter.selectOptions)) {
                                    if (column.filter.selectOptions.length > 0 &&
                                        column.filter.selectOptions.length > selectOptions.length) {
                                        selectOptions = column.filter.selectOptions;
                                    }
                                }
                            } else {
                                // check for the presence of fixed value overrides
                                vm.fixedFilters.forEach((filter: UiGridFixedFilter) => {
                                    if (filter.id === column.field) {
                                        selectOptions = [];
                                        filter.value.forEach((item: any) => {
                                            selectOptions.push({
                                                id: item,
                                                value: item
                                            });
                                        });
                                    }
                                });
                            }

                            column.filter.selectOptions = selectOptions.sort(function (a, b) {
                                if (a.id > b.id) {
                                    return 1;
                                } else if (a.id < b.id) {
                                    return -1;
                                }
                                return 0;
                            });
                        }
                    }
                };

                // complete the server side filter promise, if applicable
                vm.fixedFilters = [];

                if (angular.isDefined(vm.serverfilterpromise)) {
                    vm.serverfilterpromise.then((result: UiGridFixedFilter[]) => {
                        vm.fixedFilters.push(...result);

                        // result.forEach((item: UiGridFixedFilter) => {
                        //     vm.fixedFilters.push(item);
                        // });

                        $scope.configFilterOptions();
                    });
                }

                $scope.gridApi.core.on.rowsRendered($scope, () => {
                    if (!filterReset) {
                        if (!vm.serverIsFiltered) {
                            if (vm.nothingIsFilteredWhenRender) {
                                vm.filteredRows = 0;

                            } else {
                                vm.filteredRows = $scope.gridApi.core.getVisibleRows().length;
                                // vm.filteredRows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;

                                if (vm.filteredRows !== $scope.data.length) {
                                    vm.filterPicker = "filtered";
                                    vm.filterStatus.filtered = true;
                                } else {
                                    vm.filterPicker = "all";
                                    vm.filterStatus.filtered = false;
                                }
                            }

                            if ($sessionStorage["participant_ids"]) {
                                vm.filteredFromSessionFilters = true;
                                vm.filterPicker = "participants";
                                vm.filterCountFromSessionStorage = $sessionStorage["participant_ids"].length;
                            }
                        }

                    } else {
                        filterReset = false;
                    }

                    $timeout(() => {
                        // preselect rows
                        if (vm.selectedrows && vm.selectedrows.length > 0) {
                            $scope.gridApi.grid.modifyRows($scope.data);
                            vm.selectedrows.forEach((entity: any) => {
                                $scope.gridApi.selection.selectRow(entity);
                            });
                        }
                    });

                    //if we haven't already restored filters from session and filtering toggle is set to true, then apply session filters
                    if (!vm.restoredFiltersFromSession) {
                        applySessionFilters($scope.gridApi.grid);
                        vm.restoredFiltersFromSession = true;
                    }

                    //var visibleRowsCount = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;
                    //if (visibleRowsCount > 0 && visibleRowsCount === $scope.data.length) {
                    //    $timeout(function() {
                    //        $scope.configFilterOptions();
                    //    });
                    //}

                    if (vm.exportFlagOnRender) {
                        if (vm.exportFormat === "csv") {
                            $scope.gridApi.exporter.csvExport(vm.exportRows, vm.exportColumns);
                            // $scope.gridApi.exporter.csvExport(vm.exportRows, vm.exportColumns, vm.exportFormat);
                        } else if (vm.exportFormat === "pdf") {
                            $scope.gridApi.exporter.pdfExport(vm.exportRows, vm.exportColumns);
                            // $scope.gridApi.exporter.pdfExport(vm.exportRows, vm.exportColumns, vm.exportFormat);
                        };
                        vm.exportFlagOnRender = false;
                    }
                });

                // using rowSelectionChanged and rowSelectionChangedBatch event to track if all rows are selected. 
                // This is used to select all rows on infinite scroll if necessary.
                $scope.gridApi.selection.on.rowSelectionChanged($scope, () => {
                    if (vm.gridOptions.allRowsSelected) {
                        vm.gridOptions.allRowsSelected = false;
                    }

                    vm.selectedrows = $scope.gridApi.selection.getSelectedRows();
                    vm.actions = completeActionList(vm.actions);
                });

                $scope.gridApi.selection.on.rowSelectionChangedBatch($scope, () => {
                    const gridApi = $scope.gridApi as UiGridApi;
                    const selectedCount = gridApi.selection.getSelectedRows().length;
                    // var selectedCount = gridApi.selection.getSelectedCount();

                    //in purchases page, when we do preview purchase, the Total row does not have row selection enabled
                    //When user click select all checkbox in the grid, the total row is not selected and hence
                    // selection row is not always equal to grid visible rows length it is one minus the value.  
                    //The below check validates it and makes sure when select all is clicked all data is getting loaded
                    if (vm.pagename === "Purchases" && gridApi.grid.rows[0].entity.approved === "Total") {
                        if (selectedCount === gridApi.core.getVisibleRows().length - 1) {
                            vm.gridOptions.allRowsSelected = true;
                        }
                        // if (selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length - 1) {
                        //     vm.gridOptions.allRowsSelected = true;
                        // }
                    } else {
                        vm.gridOptions.allRowsSelected = selectedCount === gridApi.core.getVisibleRows().length;
                        // vm.gridOptions.allRowsSelected = selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length;
                    }

                    if (vm.gridOptions.allRowsSelected && $scope.data.length < vm.totalAvailableRows) {
                        vm.loadAllGridData().then(() => {
                            vm.gridSpinner.active = true;
                            $timeout(() => {
                                gridApi.selection.selectAllVisibleRows();
                            }, 100);
                            $timeout(() => {
                                vm.gridSpinner.active = false;
                            }, 200);
                        });
                    }

                    vm.selectedrows = gridApi.selection.getSelectedRows();
                    vm.actions = completeActionList(vm.actions);
                });
            };

            // essentially the constructor for ui-grid that fires onces its 
            // done intializing to do any post wire-up
            vm.gridOptions.onRegisterApi = (gridApi: UiGridApi): void => {
                $scope.gridApi = gridApi;
                $scope.gridApi.core.on.sortChanged($scope, function (grid: UiGrid, sort: UiGridColumn[]) {
                    vm.sortChanged(grid, sort);
                    $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);
                });

                // if enableCheckboxRemoved is true, make sure to logically
                // add isCheckboxRemoved propertiy to the data object.
                if (vm.enableCheckboxRemoved) {
                    vm.gridOptions.isRowSelectable = function (row: UiGridRow) {
                        return !row.entity.isCheckboxRemoved;
                    };
                    $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
                }


                // when data pager is used, useInfiniteScroll will be set to true
                // needLoadMoreData($scope, dataPagerFunction) is to register the
                // call triggered by dataLoaded(scrollTop, scrollDown)
                if (vm.useInfiniteScroll) {
                    gridApi.infiniteScroll.on.needLoadMoreData($scope, $scope.getMoreData);
                }

                $scope.gridApi.core.on.filterChanged($scope,
                    function () {
                        if (!vm.gridSpinner.active) {
                            if (angular.isDefined(vm.onfilterchangedfunc)) {
                                vm.onfilterchangedfunc();
                            }
                            // if server filtering is used, we will reset the pageLoaded and nextPage.
                            if (vm.serverSideControl) {
                                vm.pagesLoaded = 0;
                                vm.nextPage = 1;
                                $scope.gridApi.selection.clearSelectedRows();
                                $scope.gridApi.infiniteScroll.resetScroll(false, false);
                            }

                            vm.actions = completeActionList(vm.actions);

                            var grid = this.grid;
                            var gridCols = grid.columns;
                            var nothingToBeFilteredFlag = true;

                            // we don't care about the first column because it the selection field.
                            for (var i = 1; i < gridCols.length; i++) {
                                var column = gridCols[i];
                                var columnName = column.displayName;
                                var filters = column.filters;
                                if (filters[0].term > "") {
                                    nothingToBeFilteredFlag = false;
                                    saveToSessionStorage(columnName + "_filter", filters);
                                } else {
                                    removeFromSessionStorage(columnName + "_filter");
                                }
                            }

                            vm.nothingIsFilteredWhenRender = nothingToBeFilteredFlag;

                            if (angular.isDefined($scope.filterTimeout)) {
                                $timeout.cancel($scope.filterTimeout);
                            }
                            $scope.filterTimeout = $timeout(function () {
                                if (vm.serverSideControl) {
                                    if (angular.isDefined(vm.dataPager)) {
                                        // grab data from the server with filters
                                        var initialMode = true;
                                        vm.loadServerData(gridCols, null, initialMode);
                                    }
                                }
                            },
                                1000);
                        }

                    });

                $scope.configFilterOptions = () => {
                    // load the possible values for select filters
                    // var grid = $scope.gridApi.grid;
                    let grid = $scope.gridApi.grid as UiGrid;
                    var gridCols = grid.columns;

                    for (var index = 1; index < gridCols.length; index++) {
                        var column = gridCols[index] as UiGridColumn;
                        if (column.filters[0].type === "select") {
                            var columnData = [];
                            var rows = grid.rows;
                            var selectOptions = [];

                            if (!vm.serverSideControl) {
                                if (angular.isDefined(column.colDef.child)) {
                                    // if (column.colDef.child) {
                                    rows = $scope.gridApi.core.getVisibleRows();
                                    // rows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid);
                                }

                                rows.forEach((row: UiGridRow) => {
                                    const cellValue = grid.getCellDisplayValue(row, column);
                                    if (columnData.indexOf(cellValue) < 0) {
                                        columnData.push(grid.getCellDisplayValue(row, column));
                                    }
                                });

                                columnData.forEach((value: any) => {
                                    selectOptions.push({
                                        id: value,
                                        value: value
                                    });
                                });

                                if (angular.isDefined(column.colDef.child)) {
                                    column.filter.selectOptions = null;
                                }

                                if (angular.isDefined(column.filter.selectOptions)) {
                                    if (column.filter.selectOptions.length > 0 &&
                                        column.filter.selectOptions.length > selectOptions.length) {
                                        selectOptions = column.filter.selectOptions;
                                    }
                                }
                            } else {
                                // check for the presence of fixed value overrides
                                vm.fixedFilters.forEach((filter: UiGridFixedFilter) => {
                                    if (filter.id === column.field) {
                                        selectOptions = [];
                                        filter.value.forEach((item: any) => {
                                            selectOptions.push({
                                                id: item,
                                                value: item
                                            });
                                        });
                                    }
                                });
                            }

                            column.filter.selectOptions = selectOptions.sort(function (a, b) {
                                if (a.id > b.id) {
                                    return 1;
                                } else if (a.id < b.id) {
                                    return -1;
                                }
                                return 0;
                            });
                        }
                    }
                };

                // complete the server side filter promise, if applicable
                vm.fixedFilters = [];

                if (angular.isDefined(vm.serverfilterpromise)) {
                    vm.serverfilterpromise.then((result: UiGridFixedFilter[]) => {
                        vm.fixedFilters.push(...result);

                        // result.forEach((item: UiGridFixedFilter) => {
                        //     vm.fixedFilters.push(item);
                        // });

                        $scope.configFilterOptions();
                    });
                }

                $scope.gridApi.core.on.rowsRendered($scope, () => {
                    if (!filterReset) {
                        if (!vm.serverIsFiltered) {
                            if (vm.nothingIsFilteredWhenRender) {
                                vm.filteredRows = 0;

                            } else {
                                vm.filteredRows = $scope.gridApi.core.getVisibleRows().length;
                                // vm.filteredRows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;

                                if (vm.filteredRows !== $scope.data.length) {
                                    vm.filterPicker = "filtered";
                                    vm.filterStatus.filtered = true;
                                } else {
                                    vm.filterPicker = "all";
                                    vm.filterStatus.filtered = false;
                                }
                            }

                            if ($sessionStorage["participant_ids"]) {
                                vm.filteredFromSessionFilters = true;
                                vm.filterPicker = "participants";
                                vm.filterCountFromSessionStorage = $sessionStorage["participant_ids"].length;
                            }
                        }

                    } else {
                        filterReset = false;
                    }

                    $timeout(function () {
                        // preselect rows
                        if (vm.selectedrows && vm.selectedrows.length > 0) {
                            $scope.gridApi.grid.modifyRows($scope.data);
                            vm.selectedrows.forEach(function (entity) {
                                $scope.gridApi.selection.selectRow(entity);
                            });
                        }

                    });

                    //if we haven't already restored filters from session and filtering toggle is set to true, then apply session filters
                    if (!vm.restoredFiltersFromSession) {
                        applySessionFilters($scope.gridApi.grid);
                        vm.restoredFiltersFromSession = true;
                    }

                    //var visibleRowsCount = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;
                    //if (visibleRowsCount > 0 && visibleRowsCount === $scope.data.length) {
                    //    $timeout(function() {
                    //        $scope.configFilterOptions();
                    //    });
                    //}

                    if (vm.exportFlagOnRender) {
                        if (vm.exportFormat === "csv") {
                            $scope.gridApi.exporter.csvExport(vm.exportRows, vm.exportColumns);
                            // $scope.gridApi.exporter.csvExport(vm.exportRows, vm.exportColumns, vm.exportFormat);
                        } else if (vm.exportFormat === "pdf") {
                            $scope.gridApi.exporter.pdfExport(vm.exportRows, vm.exportColumns);
                            // $scope.gridApi.exporter.pdfExport(vm.exportRows, vm.exportColumns, vm.exportFormat);
                        };
                        vm.exportFlagOnRender = false;
                    }
                });

                // using rowSelectionChanged and rowSelectionChangedBatch event to track if all rows are selected. 
                // This is used to select all rows on infinite scroll if necessary.
                $scope.gridApi.selection.on.rowSelectionChanged($scope, () => {
                    if (vm.gridOptions.allRowsSelected) {
                        vm.gridOptions.allRowsSelected = false;
                    }

                    vm.selectedrows = $scope.gridApi.selection.getSelectedRows();
                    vm.actions = completeActionList(vm.actions);
                });

                $scope.gridApi.selection.on.rowSelectionChangedBatch($scope, () => {
                    const gridApi = $scope.gridApi as UiGridApi;
                    const selectedCount = gridApi.selection.getSelectedRows().length;
                    // var selectedCount = gridApi.selection.getSelectedCount();

                    //in purchases page, when we do preview purchase, the Total row does not have row selection enabled
                    //When user click select all checkbox in the grid, the total row is not selected and hence
                    // selection row is not always equal to grid visible rows length it is one minus the value.  
                    //The below check validates it and makes sure when select all is clicked all data is getting loaded
                    if (vm.pagename === "Purchases" && gridApi.grid.rows[0].entity.approved === "Total") {
                        if (selectedCount === gridApi.core.getVisibleRows().length - 1) {
                            vm.gridOptions.allRowsSelected = true;
                        }
                        // if (selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length - 1) {
                        //     vm.gridOptions.allRowsSelected = true;
                        // }
                    } else {
                        vm.gridOptions.allRowsSelected = selectedCount === gridApi.core.getVisibleRows().length;
                        // vm.gridOptions.allRowsSelected = selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length;
                    }

                    if (vm.gridOptions.allRowsSelected && $scope.data.length < vm.totalAvailableRows) {
                        vm.loadAllGridData().then(() => {
                            vm.gridSpinner.active = true;
                            $timeout(() => {
                                gridApi.selection.selectAllVisibleRows();
                            }, 100);
                            $timeout(() => {
                                vm.gridSpinner.active = false;
                            }, 200);
                        });
                    }

                    vm.selectedrows = gridApi.selection.getSelectedRows();
                    vm.actions = completeActionList(vm.actions);
                });
            };

            // doing this to make sure filter is configured at the end of the render
            // a better way to do is to modify the setVisibleRows function in ui-grid.js, but it maye be risky for now
            $scope.$watch(function () {
                const result = $scope.gridApi.core.getVisibleRows().length;
                return result;
                // return $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;
            },
                (newVal: any, oldVal: any) => {
                    var visibleRowsCount = $scope.gridApi.core.getVisibleRows().length;
                    // var visibleRowsCount = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;
                    if (newVal !== oldVal && visibleRowsCount > 0) {
                        $timeout(function () {
                            $scope.configFilterOptions();
                        });
                    }
                });

            //kick off any last minute initialization
            if (vm.useInfiniteScroll) {

                if (angular.isUndefined(vm.staticData) || vm.staticData.length === 0) {
                    $scope.getMoreData();
                }
            }

            $scope.$watch(function () {
                return vm.totalUnfilteredRecords;
            }, function (newVal, oldVal) {
                // Disable EXPORT ALL when there are no records
                if ((vm.dataPromise && angular.isFunction(vm.dataPromise.then)) || angular.isFunction(vm.dataPager)) {
                    var exportAllItem: uic.types.ICallbackAction = _.find(vm.actionlist, { displayName: "EXPORT ALL" });
                    if (exportAllItem) {
                        exportAllItem.disabled = !newVal;
                    }
                }
            });

            $scope.$watch(function () {
                return vm.gridSpinner.active;
            },
                function (newVal, oldVal) {
                    if (angular.isDefined(newVal) && newVal !== oldVal) {
                        var filterContainers = $element[0].getElementsByClassName("ui-grid-filter-container");
                        Array.prototype.forEach.call(filterContainers, function (filterContainer) {
                            var inputElms = filterContainer.getElementsByTagName("input");
                            var btnElm = filterContainer.getElementsByTagName("button")[0];
                            Array.prototype.forEach.call(inputElms,
                                function (inputElm) {
                                    inputElm.disabled = newVal;
                                });
                            if (btnElm) {
                                btnElm.disabled = newVal;
                                btnElm.style.backgroundColor = newVal ? "#EBEBE4" : "";
                            }
                        });
                    }
                });

        };  // END $ONINIT

        const storagePrefix = `ui-grid-${$location.absUrl()}`;
        const pageSetting = "listPageSettings";

        // Session storage will maintain filters and Local Storage will keep 
        // custom column data so they persist when browser is closed. 
        if (angular.isUndefined($sessionStorage[storagePrefix]) || $sessionStorage[storagePrefix] == null) {
            $sessionStorage[storagePrefix] = {};
        }

        if (angular.isUndefined($localStorage[pageSetting]) || $localStorage[pageSetting] == null) {
            $localStorage[pageSetting] = {};
        }

        if (angular.isUndefined($localStorage[pageSetting][storagePrefix]) || $localStorage[pageSetting][storagePrefix] == null) {
            $localStorage[pageSetting][storagePrefix] = {};
        }

        // if ($localStorage[pageSetting] == null) {
        //     $localStorage[pageSetting] = {};
        // }

        // if ($localStorage[pageSetting][storagePrefix] == null) {
        //     $localStorage[pageSetting][storagePrefix] = {};
        // }

        vm.sessionStorage = $sessionStorage[storagePrefix] as ngStorage.StorageService;
        vm.localStorage = $localStorage[pageSetting][storagePrefix] as UserProfileLocalStorage;
        // vm.sessionStorage = $sessionStorage[storagePrefix] as ngStorage.StorageService;
        // vm.localStorage = $localStorage[pageSetting][storagePrefix] as UserProfileLocalStorage;

        // vm.gridSpinner = this.spinnerstatus;
        // if (angular.isUndefined(vm.gridSpinner)) {
        //     vm.gridSpinner = { active: true };
        // }

        // vm.enableServerFiltering = this.enableserverfiltering;
        // vm.forceserverfilter = this.forceserverfilter;
        // vm.serverfilterpromise = this.serverSideFilterOptions;
        // vm.serverSideControl = false;
        // vm.serverSideCutoff = 100;
        // vm.serverSidePageSize = 100;
        // vm.serverIsFiltered = false;
        // vm.nothingIsFilteredWhenRender = true;
        // vm.filterObj = null;
        // vm.sortObj = null;
        // vm.useExternalFiltering = false;
        // vm.filterStatus = { filtered: false };
        // vm.filteredRows = 0
        // vm.totalRecords = 0;
        // vm.totalUnfilteredRecords = 0;
        // vm.totalAvailableRows = this.totalAvailableRows;
        // vm.hideHeader = this.hideHeader;

        // if (angular.isUndefined(vm.totalAvailableRows)) {
        //     vm.totalAvailableRows = 0;
        // }

        $scope.data = []; // empty initial array for data
        // vm.pageSize = 100;
        // vm.pagesLoaded = 0;
        // vm.nextPage = 0; 
        // vm.currentSelectedDate = new Date();

        // vm.hideActionButtons = this.hideActionButtons;
        // if (angular.isUndefined(vm.hideActionButtons)) {
        //     vm.hideActionButtons = false;
        // }

        // vm.selectedrows = this.selectedrows;
        // if (angular.isUndefined(vm.selectedrows)) {
        //     vm.selectedrows = [];
        // }

        // // show or hide the previous date picker
        // vm.enableDatePicker = false;
        // if (angular.isDefined(this.enabledatepicker)) {
        //     vm.enableDatePicker = this.enabledatepicker;
        // }

        // vm.excludeExport = false;
        // if (angular.isDefined(this.excludeexport)) {
        //     vm.excludeExport = this.excludeexport;
        // }

        // // is using checkbox removal 
        // vm.enableCheckboxRemoved = this.enableCheckboxRemoved;

        // // external parameter - uses the row onclick method for detail pages
        // vm.preventRowClick = this.preventRowClick;

        // // external parameter - disables the row selection boxes
        // vm.preventRowSelection = this.preventRowSelection;

        // // hides column chooser
        // vm.disableColumnChooser = this.disableColumnChooser == true ? true : false;

        // // external parameter - list page name to display in the upper left
        // vm.pagename = this.name;

        // // external parameter - link to an external scope
        // vm.appScopeProvider = this.appscopeprovider;

        // // external parameter - optional data transformer to fire after the data promise resolves
        // if (angular.isDefined(this.datatransformer)) {
        //     vm.transformer = this.datatransformer;
        // }

        // // external parameter - data pager as an alternate way of getting data. should not be used with datasourcepromise
        // vm.useInfiniteScroll = false;

        // if (angular.isDefined(this.datapager)) {
        //     vm.dataPager = this.datapager;
        //     vm.useInfiniteScroll = true;
        // }

        // // external parameter - limit how many rows can be selected
        // vm.rowSelectionLimit = this.rowSelectionLimit;

        // // init static data
        // if (angular.isDefined(this.staticData) && this.staticData.length > 0) {
        //     $scope.data = this.staticData;
        //     vm.staticData = this.staticData;
        //     vm.gridSpinner.active = false;
        //     vm.totalUnfilteredRecords = vm.totalAvailableRows;
        //     vm.totalRecords = vm.totalAvailableRows || vm.staticData.length;
        // }

        // force loading all pages. needed for filtering and exports
        vm.allDataLoaded = false;
        var batchLoad = false;

        vm.loadAllGridData = (): ng.IPromise<any> => {
            var deferredPromise = $q.defer();

            if (vm.allDataLoaded) {
                deferredPromise.resolve();
                return deferredPromise.promise;
                //return deferredPromise.resolve();
            }

            if (vm.pagename === "Grants" && vm.gridOptions.allRowsSelected) {
                vm.gridSpinner.active = true;
                const promise = vm.dataPager()(vm.pageSize, nextPage, vm.currentSelectedDate,
                    vm.filterObj, vm.sortObj, true);

                promise.then((result: any) => {
                    $scope.data = result.data;
                    vm.gridSpinner.active = false;
                    deferredPromise.resolve();
                });

                return deferredPromise.promise;
            }

            if (angular.isDefined(vm.dataPager)) {
                vm.gridSpinner.active = true;

                if (vm.allDataLoaded === false) {
                    if (angular.isDefined(vm.staticData) && vm.staticData.length > 0) {
                        vm.pagesLoaded = Math.floor(vm.staticData.length / 100);
                    }

                    var outstandingRecords = vm.totalRecords - $scope.data.length;

                    // if there is a lot of data to get, increase our data retrieval chunk size
                    if (outstandingRecords > 500) {
                        vm.pageSize = 1000; // kick up the page size for batch load    
                        vm.pagesLoaded = 0; // reset the data source for a bulk load
                        batchLoad = true;
                    }

                    let neededPageCount = batchLoad
                        ? Math.ceil(vm.totalRecords / vm.pageSize)
                        : Math.ceil(outstandingRecords / vm.pageSize);

                    var promises = [];

                    while (neededPageCount > 0) {
                        var nextPage = vm.pagesLoaded + 1;
                        var promise = vm.dataPager()(vm.pageSize, nextPage, vm.currentSelectedDate, vm.filterObj, vm.sortObj);
                        vm.pagesLoaded = vm.pagesLoaded + 1;
                        neededPageCount--;
                        promises.push(promise);
                    }

                    $q.all(promises).then(function (values) {
                        var newData = [];
                        values.forEach(function (completePromise) {
                            newData = newData.concat(completePromise.data);
                        });
                        if (batchLoad) {
                            $scope.data = newData;
                        } else {
                            $scope.data = $scope.data.concat(newData);
                        }

                        $scope.gridApi.infiniteScroll.dataLoaded(false, false);
                        $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.ALL);
                        vm.allDataLoaded = true;

                        //store the whole list 
                        if (angular.isDefined(vm.staticData) && vm.staticData.length > 0) {
                            vm.staticData = $scope.data;
                        }

                        vm.gridSpinner.active = false;
                        deferredPromise.resolve();
                    });
                } else {
                    deferredPromise.resolve();
                    vm.gridSpinner.active = false;
                }

                return deferredPromise.promise;
            }
        };

        vm.getCellTemplateValue = (cellTemplate: string, field: any): string => {
            return angular.isUndefined(cellTemplate)
                ? `<div class="ui-grid-cell-contents" ng-click="grid.appScope.onColClick(row, col, \$event)">{{row.entity.${field}}}</div>`
                : cellTemplate.toLowerCase().indexOf("<div ") === 0
                    ? cellTemplate = `<div ng-click="grid.appScope.onColClick(row, col, \$event)" ${cellTemplate.substring(5)}`
                    : cellTemplate;
        };

        // // external parameter - default columns to show
        // vm.columnDefs = this.columndefs;

        // // set up column onClicks if defined
        // vm.onClickColumns = this.columndefs
        //     .filter((column: uic.types.IListPageColumnDefinition) => { return column.onClick; })
        //     .map((column: uic.types.IListPageColumnDefinition) => { return column.field; });

        // // external parameter - base URL for detail pages
        // vm.detailRelativeUrl = this.detailrelativeurl;
        // vm.onclickfunc = this.onclickfunc;
        // vm.onClickColFunc = this.onclickcolfunc;
        // vm.pagesource = this.pagesource;

        // // this will be used for doing advanced things with the grid. Not available until after grid initialization.
        // vm.gridApi = {};

        // // this is the container object that configures ui-grid
        // vm.gridOptions = {};

        // // container for things that should local to the ui-grid scope. optional
        // if (vm.appScopeProvider) {
        //     vm.gridOptions.appScopeProvider = vm.appScopeProvider;
        // }

        // // default list of columns to display. external dependency. Default columns should always be set before columnDefs for reset to work.
        // vm.gridOptions.defaultColumns = defaultColumns();
        // vm.gridOptions.columnDefs = getColumnDefs();

        // // datasource for the grid. this does NOT participate in the digest cycle and will need to manually refreshed if updated.
        // vm.gridOptions.data = 'data';

        // // infinite scroll settings
        // vm.gridOptions.infiniteScrollRowsFromEnd = 50;
        // vm.gridOptions.infiniteScrollDown = true;
        // vm.gridOptions.infiniteScrollUp = false;

        // // default filter is on as per the old UI spec
        // vm.gridOptions.enableFiltering = true;
        // vm.gridOptions.useExternalFiltering = false;

        // // enable grid menu for export
        // vm.gridOptions.enableGridMenu = false;

        // // row selection
        // //vm.gridOptions.rowHeight = 60;
        // if (!vm.preventRowSelection) {
        //     vm.gridOptions.noUnselect = false;
        //     vm.gridOptions.multiSelect = true;
        //     vm.gridOptions.selectionRowHeaderWidth = 80;
        //     vm.gridOptions.enableRowSelection = true;
        //     vm.gridOptions.enableRowHeaderSelection = true;
        //     vm.gridOptions.enableSelectAll = true;
        //     vm.gridOptions.allRowsSelected = false;
        // }

        // if (vm.rowSelectionLimit === 1) {
        //     vm.gridOptions.enableSelectAll = false;
        //     if (vm.pagename === "Contributions") {
        //         vm.gridOptions.multiSelect = true;
        //     }
        //     else {
        //         vm.gridOptions.multiSelect = false;
        //     }
        // }

        // // enables the column menu
        // vm.gridOptions.enableColumnMenus = true;

        // // external parameter - what actions to display in the upper right
        // vm.actions = completeActionList(this.actionlist);

        // // this flag controls the list of action (all vs selected)
        // vm.actionSelectionFlag = false;

        // // enable sorting
        // vm.gridOptions.enableSorting = true;

        // vm.gridOptions.scrollbarWidth = 0;

        // vm.restoredFiltersFromSession = false;

        // // default row template for what it should look like. Out of the box, we added onClick. If grid editing capability is required, we'll need to rewrite this.
        // if (!vm.preventRowClick) {

        //     // provide column click navigation if configured
        //     const colOnClickEnabled = vm.onClickColumns.length > 0 && angular.isDefined(vm.onClickColFunc);

        //     if (colOnClickEnabled) {
        //         vm.columnDefs
        //             .filter((def: UiGridColumnDef) => { return def.onClick; })
        //             .forEach((def: UiGridColumnDef) => {
        //                 def.cellTemplate = vm.getCellTemplateValue(def.cellTemplate, def.field);
        //             });
        //     }

        //     // always default to enable row onClick if column onClick is not defined, to preserve current dependency on how some pages
        //     // rely on the navigation in this component (listpage.js) based on pagesource.
        //     vm.gridOptions.rowTemplate = !colOnClickEnabled
        //         ? "<div ng-click=\"grid.appScope.onRowClick(row, $event)\" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" "
        //         : "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" ";
        //     vm.gridOptions.rowTemplate +=
        //         "class=\"ui-grid-cell\" " +
        //         "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" " +
        //         "ui-grid-cell >" +
        //         "</div>";
        // }

        // if (vm.enableCheckboxRemoved) {
        //     if (angular.isUndefined(vm.gridOptions.rowTemplate)) {
        //         if (vm.pagename === "Purchases") {
        //             vm.gridOptions.rowTemplate =
        //                 "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
        //                 "class=\"ui-grid-cell\" " +
        //                 "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved,  'ui-grid-row-cell-bold': row.entity.approved == 'Total'}\" " +
        //                 "ui-grid-cell >" +
        //                 "</div>";
        //         } else {
        //             vm.gridOptions.rowTemplate =
        //                 "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
        //                 "class=\"ui-grid-cell\" " +
        //                 "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" " +
        //                 "ui-grid-cell >" +
        //                 "</div>";
        //         }
        //     } else {
        //         vm.gridOptions.rowTemplate = vm.gridOptions.rowTemplate.replace("ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ",
        //             "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" ");
        //     }
        // }

        // reset data array and pagesLoaded. Reset or update currentSelectedDate. search for previous date data
        vm.searchPreviousDate = (newDate: Date) => {
            if (angular.isUndefined(vm.dataPager)) {
                return;
            }
            if (angular.isDefined(vm.dataPager)) {
                vm.gridSpinner.active = true;
                if (newDate) {
                    vm.currentSelectedDate = newDate;
                } else {
                    vm.currentSelectedDate = new Date();
                }
                $scope.data.length = 0;
                vm.pagesLoaded = 0;

                //var deferredPromise = $q.defer();
                //vm.nextPage = vm.pagesLoaded + 1;
                $scope.getMoreData();
                //var promise = vm.dataPager()(vm.pageSize, nextPage, vm.currentSelectedDate);

                //promise.then(function (result) {
                //    $scope.gridApi.infiniteScroll.saveScrollPercentage();
                //    vm.pagesLoaded = vm.pagesLoaded + 1;
                //    vm.totalRecords = result.totalResults;
                //    var keepLoading = vm.totalRecords - (vm.pagesLoaded * vm.pageSize) > 0;
                //    $scope.data = $scope.data.concat(result.data);
                //    $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading).then(function () {
                //        deferredPromise.resolve();
                //    });
                //});
                //promise.finally(function () {
                //    vm.gridSpinner.active = false;
                //    vm.pickerButtonDisabled = false;
                //    $timeout(function () {
                //        $scope.gridApi.infiniteScroll.resetScroll(true, true);
                //    }, 0);
                //});
                //return deferredPromise.promise;
            }
        };

        // custom column picker support
        vm.selectedColumns = function () {
            const cols = getColumnDefs()
                .filter(x => x.visible)
                .map(x => x.displayName);
            return cols;
        };

        vm.availableColumns = function () {
            var cols = [];
            vm.columnDefs.forEach(function (columnDef) {
                if (columnDef.visible === false) {
                    cols.push(columnDef.displayName);
                }
            });
            return cols;
        };

        vm.showCustomColumns = function () {
            var modalInstance = $uibModal.open({
                controller: "customColumnController",
                controllerAs: "ctrl",
                resolve: {
                    columnDefs: function () {
                        return vm.gridOptions.columnDefs;
                    },
                    defaultCols: function () {
                        return vm.gridOptions.defaultColumns;
                    },
                    selectedCols: function () {
                        return vm.selectedColumns();
                    }
                },
                scope: $scope,
                size: "lg",
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/customcolumns.template.html"
            });

            modalInstance.result.then(function (result) {
                applyColumnSelection(result.selectedColumns, result.availableColumns);
            });
        };

        vm.sortChanged = (grid: UiGrid, sortColumns: UiGridColumn[]): void => {
            if (!vm.serverSideControl) {
                // only load all data for sorting if the server isn't doing the sorting
                vm.loadAllGridData();
            } else {
                // reset pages before calling sorting
                vm.pagesLoaded = 0;
                vm.nextPage = 1;
                vm.loadServerData(grid.gridCols, sortColumns);
            }
            vm.columnDefs.forEach(function (col) {
                col.headerCellClass = applySortStyles;
            });
        };

        //TODO: we will remove this function later since we always show filters
        vm.toggleFilterDisplay = (): void => {
            if (vm.serverSideControl) {
                if (angular.isDefined(vm.dataPager)) {
                    vm.gridOptions.useExternalFiltering = true;
                }

            }

            vm.gridOptions.enableFiltering = !vm.gridOptions.enableFiltering;
            
            if (vm.gridOptions.enableFiltering) {
                $scope.gridApi.selection.clearSelectedRows();
                vm.selectedrows = [];
            }

            $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);
            
            if (vm.useInfiniteScroll && !vm.serverSideControl) {
                // if using infinite scroll, load all data so filters work as expected
                vm.loadAllGridData();
            }

            if (!vm.gridOptions.enableFiltering) {
                $scope.updateFilters();
                clearSessionFilters();
            }
        };

        //// control the all/filter drop down
        //vm.filterPicker = "all";
        //var filterReset = false;

        // // pre-wire column defs with extra info
        // if (angular.isDefined(vm.columnDefs)) {
        //     vm.columnDefs.forEach(function (columnDef: UiGridColumnDef) {
        //         columnDef.enableColumnMenu = false;
        //         columnDef.headerCellClass = applySortStyles;
        //         // if column title is long then increase the minwidth of the column by multiplying number of characters to 9. 
        //         // 9 is just a guess on the width of each character and it seems to work fine.
        //         // this also enables horizontal scrolling
        //         if (columnDef.displayName.length > 15) {
        //             columnDef.minWidth = columnDef.displayName.length * 9.5;
        //         }

        //         if (!vm.sortObj && columnDef.sort) {
        //             vm.sortObj = {
        //                 sortColumn: columnDef.field,
        //                 sortDescending: columnDef.sort.direction == "desc"
        //             }
        //         }

        //         columnDef.sortDirectionCycle = [null, uiGridConstants.DESC, uiGridConstants.ASC];

        //         // If the column width isn't set, set it to 150px.
        //         // This is to prevent shrinking of columns with shorter titles
        //         if (!columnDef.minWidth) {
        //             columnDef.minWidth = 150;
        //         }

        //         if (columnDef.filter && columnDef.filter.type === 'select') {

        //             if (columnDef.filter.selectOptions) {
        //                 if (columnDef.filter.selectOptions.length > 0) {
        //                     var filterOptions = columnDef.filter.selectOptions;
        //                     columnDef.filter.selectOptions = filterOptions;
        //                     columnDef.filter = {
        //                         condition: filterSelected,
        //                         selectOptions: filterOptions,
        //                         type: uiGridConstants.filter.SELECT
        //                     };
        //                 } else {
        //                     columnDef.filter = {
        //                         condition: filterSelected,
        //                         type: uiGridConstants.filter.SELECT
        //                     };
        //                 }
        //             } else {
        //                 columnDef.filter = {
        //                     condition: filterSelected,
        //                     type: uiGridConstants.filter.SELECT
        //                 };
        //             }

        //             // check for the presence of fixed value overrides
        //             if (vm.serverSideControl) {
        //                 vm.fixedFilters.forEach(function (filt) {
        //                     if (filt.id === columnDef.field) {
        //                         columnDef.filter.selectOptions = filt.value;
        //                     }
        //                 });
        //             }
        //         }

        //         // if the column def is a date, add the specific date style filters
        //         if (angular.isDefined(columnDef.type)) {
        //             if (columnDef.type === 'date') {
        //                 columnDef.filterHeaderTemplate = `
        //                     <div class="ui-grid-filter-container">
        //                         <input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> 
        //                         <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input" type="text" ng-model="col.filters[1].term"/>
        //                     </div>
        //                 `;
        //                 columnDef.filters = [{ condition: checkStart }, { condition: checkEnd }];
        //             }
        //         }
        //     });
        // }

        // // external parameter - data to show
        // if (angular.isDefined(this.datasourcepromise)) {
        //     vm.dataPromise = this.datasourcepromise;
        //     vm.gridSpinner.active = true;
        //     vm.serverSideControl = false;

        //     vm.dataPromise.then((result: any) => {
        //         if (angular.isDefined(vm.transformer)) {
        //             var origData = angular.isDefined(result.data) ? result.data : result;
        //             vm.totalRecords = angular.isDefined(result.data) ? result.totalResults : result.length;

        //             $scope.data = vm.transformer()(origData);
        //         } else {
        //             if (angular.isDefined(result.data)) { // support presence of metadata which is the parent of .data
        //                 $scope.data = result.data;
        //                 vm.totalRecords = result.totalResults;
        //             } else {
        //                 $scope.data = result;
        //                 vm.totalRecords = result.length;
        //             }
        //         }

        //         vm.totalUnfilteredRecords = vm.totalRecords;

        //         // default the filter to on
        //         if (!vm.gridOptions.enableFiltering) {
        //             vm.toggleFilterDisplay();
        //         }
        //     }).catch((error: any) => {
        //         vm.errorMsg = JSON.stringify(error);
        //         vm.showErrorMsg = true;
        //         console.log(`Encountered a problem getting data:${JSON.stringify(error)}`);
        //     }).finally(() => {
        //         vm.gridSpinner.active = false;
        //     });
        // }

        // refresh the grid after delete on list page
        vm.refreshAfterDelDirFn = (idsShouldNotBeDeleted: number[]): void => {

            const lookUpTable = {};
            var updatedData = [];

            if (angular.isDefined(idsShouldNotBeDeleted) && idsShouldNotBeDeleted.length > 0) {
                vm.selectedrows.forEach((row: UiGridRow) => {
                    if (idsShouldNotBeDeleted.indexOf(row.id) === -1) {
                        lookUpTable[row.id] = true;
                    }
                });
            } else {
                vm.selectedrows.forEach((row: UiGridRow) => {
                    lookUpTable[row.id] = true;
                });
            }

            $scope.data.forEach(function (row) {

                if (!lookUpTable[row.id]) {
                    updatedData.push(row);
                }
            });

            //vm.totalRecords -= vm.selectedrows.length;
            vm.totalUnfilteredRecords -= vm.selectedrows.length;
            if (vm.filteredRows > 0) {
                vm.filteredRows -= vm.selectedrows.length;
            }
            vm.selectedrows = [];
            vm.actionSelectionFlag = false;
            vm.actions = completeActionList(vm.actions);
            $scope.data = updatedData;
            $scope.gridApi.selection.clearSelectedRows();
        };

        // calling the refresh-after-delete function from the directive to the caller's controller
        if (angular.isDefined(this.refreshAfterDelFn)) {
            vm.refreshAfterDelFn({ theDirFn: vm.refreshAfterDelDirFn });
        }

        // server side data load. 
        vm.loadServerData = (gridCols: UiGridColumn[], sortCols: UiGridColumn[], initialMode: any): void => {
            initFilterObj(gridCols);
            initSortObj(sortCols);

            var promise = vm.dataPager()(vm.serverSidePageSize, vm.nextPage, vm.currentSelectedDate, vm.filterObj, vm.sortObj);
            vm.gridSpinner.active = true;
            promise.then(function (result) {
                $scope.gridApi.infiniteScroll.saveScrollPercentage();

                vm.totalRecords = result.totalResults;
                vm.totalAvailableRows = vm.totalRecords;

                // transform the data before set it to $scope.data
                if (angular.isDefined(vm.transformer)) {
                    result.data = vm.transformer()(result.data);
                }
                vm.pagesLoaded = vm.pagesLoaded + 1;
                if (angular.isDefined(vm.staticData) && vm.staticData.length > 0) {
                    vm.pageLoaded = Math.floor(vm.staticData.length / 100);
                    vm.nextPage = vm.pageLoaded + 1;
                }

                var keepLoading = vm.totalRecords - (vm.pagesLoaded * vm.pageSize) > 0 && result.data.length >= vm.serverSideCutoff;

                // specifically handle filter typing fast case to prevent duplicate data
                if (initialMode) {
                    $scope.data = result.data;
                    $timeout(function () {

                        $scope.gridApi.infiniteScroll.resetScroll(false, true);

                    }, 300);
                }

                else if (vm.pagesLoaded === 1) {
                    $scope.data = result.data;

                    $timeout(function () {

                        $scope.gridApi.infiniteScroll.resetScroll(false, true);

                    }, 300);
                } else {
                    $scope.data = $scope.data.concat(result.data);
                }

                if (angular.isDefined(vm.staticData) && vm.staticData.length >= 0) {
                    vm.staticData = $scope.data;
                }
                vm.gridSpinner.active = false;
                if (vm.serverIsFiltered) {
                    vm.filteredRows = result.totalResults;
                    vm.filterPicker = "filtered";
                    vm.filterStatus.filtered = true;
                } else {
                    vm.totalRecords = result.totalResults;
                    vm.filterPicker = "all";
                    vm.filterStatus.filtered = false;
                }

                $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading);

                vm.filterStatus.filtered = true;;
                vm.gridSpinner.active = false;
            });
            promise.finally(function () {
                if (!vm.gridOptions.enableFiltering) {
                    vm.toggleFilterDisplay();
                }

            });
        };

        // infinite scroll data retrieval
        $scope.getMoreData = () => {
            if (angular.isDefined(vm.dataPager) && (angular.isUndefined(vm.staticData) ||
                (vm.staticData.length < vm.totalAvailableRows || vm.staticData.length === 0))) {
                vm.gridSpinner.active = true;

                //TODO: fix calculation issue when making multiple promise calls
                var deferredPromise = $q.defer();
                vm.nextPage = vm.pagesLoaded + 1;

                if (angular.isDefined(vm.staticData) && vm.staticData.length > 0) {
                    vm.pageLoaded = Math.floor(vm.staticData.length / 100);
                    vm.nextPage = vm.pageLoaded + 1;
                }

                // for the first call of getMoreData, serverSideControl must be false, which will be set to true/false after getting the first 100 data
                if (vm.serverSideControl) {
                    vm.loadServerData($scope.gridApi.grid.columns);
                } else {
                    var promise = vm.dataPager()(vm.pageSize, vm.nextPage, vm.currentSelectedDate);
                    promise.then((result: any) => {
                        $scope.gridApi.infiniteScroll.saveScrollPercentage();

                        vm.totalRecords = result.totalResults;
                        vm.totalAvailableRows = vm.totalRecords;
                        vm.totalUnfilteredRecords = vm.totalRecords;

                        if ((vm.totalRecords > vm.serverSideCutoff || vm.forceserverfilter) && vm.enableServerFiltering) {
                            vm.useInfiniteScroll = true;
                            vm.gridOptions.useExternalFiltering = true;
                            vm.serverSideControl = true;
                        } else {
                            vm.useInfiniteScroll = false;
                        }

                        // nothingIsFilteredWhenRender is set to T/F in applySessionFilters() when rows rendered
                        // If server side filter is used && there is something to filter, we call loadServerData() to apply the server side filtering.  
                        if (vm.serverSideControl && !vm.nothingIsFilteredWhenRender) {
                            vm.loadServerData($scope.gridApi.grid.columns);
                        } else {
                            // transform the data before set it to $scope.data
                            if (angular.isDefined(vm.transformer)) {
                                result.data = vm.transformer()(result.data);
                            }

                            vm.pagesLoaded = vm.pagesLoaded + 1;
                            var keepLoading = vm.totalRecords - (vm.pagesLoaded * vm.pageSize) > 0;

                            if (vm.pagesLoaded === 1) {
                                $scope.data = result.data;

                                // Do this after the columns and rows processors have finished and it is all rendered.
                                $timeout(function () {
                                    $scope.gridApi.infiniteScroll.resetScroll(false, true);
                                }, 300);

                            } else {
                                $scope.data = $scope.data.concat(result.data);
                            }

                            // if staticData is used, store the most current data
                            if (angular.isDefined(vm.staticData) && vm.staticData.length >= 0) {
                                vm.staticData = $scope.data;
                            }
                            vm.gridSpinner.active = false;

                            // infiniteScroll.dataLoaded(scrollTop, scrollDown)
                            // When set scrollTop/scrollDown to true, we tell the grid there is more data needed to load upward or downward
                            // This will later triggle getMoreData() when scroll
                            $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading)
                                .then(function () {
                                    deferredPromise.resolve();
                                });
                        }
                    }).finally(() => {
                        // default the filter to on
                        if (!vm.gridOptions.enableFiltering) {
                            vm.toggleFilterDisplay();
                        }
                    });

                    return deferredPromise.promise;
                }
            } else {

                // this will make sure filter is opened when staticData is used
                if (!vm.gridOptions.enableFiltering) {
                    vm.toggleFilterDisplay();
                }
            }
        };

        vm.callingDataPagerToFresh = (): void => {
            vm.pagesLoaded = 0;
            $scope.getMoreData();
            vm.selectedrows = [];
            $scope.gridApi.selection.clearSelectedRows();
        };

        // passing back the getMoreData function from the directive to the caller's controller, resetting the list page
        if (angular.isDefined(this.callingDataPager)) {
            vm.callingDataPager({
                theDirFn: vm.callingDataPagerToFresh
            });
        }

        // wire up the link to the detail page
        $scope.onRowClick = (row: uiGrid.IGridRow) => {
            if (angular.isDefined(vm.onclickfunc)) {
                vm.onclickfunc()(row.entity);
            } else {
                var targetId = row.entity.id;
                if (angular.isDefined(vm.pagesource)) {
                    if (vm.pagesource === "award") {
                        var extraInfo = row.entity.awardType;
                        var perfInfo = row.entity.performanceAwardType;
                        if (perfInfo && row.entity.awardType === "PIU") {
                            window.location.href = vm.detailRelativeUrl + "P" + extraInfo + "/" + targetId;
                        } else {
                            window.location.href = vm.detailRelativeUrl + extraInfo + "/" + targetId;
                        }
                    } else if (vm.pagesource === "ESPPOfferingPeriods") {
                        window.location.href = vm.detailRelativeUrl + targetId + "#/Profile";
                    } else if (vm.pagesource === "ESPPPurchasePeriods") {
                        window.location.href = vm.detailRelativeUrl + targetId + "/PurchasePeriodsProfile";
                    } else if (vm.pagesource === "ESPPEnrollments") {
                        targetId = row.entity.enrollmentId;
                        window.location.href = vm.detailRelativeUrl + row.entity.offeringPeriodID + "#/Enrollment/" + targetId + "/Details";
                    }
                } else {
                    window.location.href = vm.detailRelativeUrl + targetId;
                }
            }
        };

        $scope.onColClick = (row: UiGridRow, col: UiGridColumn, $event: any) => {
            var field = vm.onClickColumns.filter(function (x) { return x === col.field; });

            if (field.length) {
                vm.onClickColFunc()(row.entity, field[0]);
                return;
            }

            // Cover the case where row click is enabled as well as column click
            if (angular.isDefined(vm.onclickfunc)) {
                $scope.onRowClick(row, $event);
            }
        };

        $scope.toggleRowSelection = (row: UiGridRow) => {
            $scope.gridApi.grid.modifyRows($scope.data);
            $scope.gridApi.selection.toggleRowSelection(row.entity);
        };

        $scope.updateFilters = () => {
            filterReset = true;
            vm.filterStatus.filtered = false;
            vm.filteredRows = 0;
            vm.pagesLoaded = 0;
            $scope.gridApi.grid.clearAllFilters(true, true, true);
            // $scope.gridApi.grid.clearAllFilters();
            $sessionStorage["participant_ids"] = null;
            $scope.$emit("filtersChanged");
            $scope.getMoreData();
        };

        //// essentially the constructor for ui-grid that fires onces its 
        //// done intializing to do any post wire-up
        //vm.gridOptions.onRegisterApi = (gridApi: UiGridApi): void => {
        //    $scope.gridApi = gridApi;
        //    $scope.gridApi.core.on.sortChanged($scope, function (grid: UiGrid, sort: UiGridColumn[]) {
        //        vm.sortChanged(grid, sort);
        //        $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);
        //    });

        //    // if enableCheckboxRemoved is true, make sure to logically
        //    // add isCheckboxRemoved propertiy to the data object.
        //    if (vm.enableCheckboxRemoved) {
        //        vm.gridOptions.isRowSelectable = function (row: UiGridRow) {
        //            return !row.entity.isCheckboxRemoved;
        //        };
        //        $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
        //    }


        //    // when data pager is used, useInfiniteScroll will be set to true
        //    // needLoadMoreData($scope, dataPagerFunction) is to register the
        //    // call triggered by dataLoaded(scrollTop, scrollDown)
        //    if (vm.useInfiniteScroll) {
        //        gridApi.infiniteScroll.on.needLoadMoreData($scope, $scope.getMoreData);
        //    }

        //    $scope.gridApi.core.on.filterChanged($scope,
        //        function () {
        //            if (!vm.gridSpinner.active) {
        //                if (angular.isDefined(vm.onfilterchangedfunc)) {
        //                    vm.onfilterchangedfunc();
        //                }
        //                // if server filtering is used, we will reset the pageLoaded and nextPage.
        //                if (vm.serverSideControl) {
        //                    vm.pagesLoaded = 0;
        //                    vm.nextPage = 1;
        //                    $scope.gridApi.selection.clearSelectedRows();
        //                    $scope.gridApi.infiniteScroll.resetScroll(false, false);
        //                }

        //                vm.actions = completeActionList(vm.actions);

        //                var grid = this.grid;
        //                var gridCols = grid.columns;
        //                var nothingToBeFilteredFlag = true;

        //                // we don't care about the first column because it the selection field.
        //                for (var i = 1; i < gridCols.length; i++) {
        //                    var column = gridCols[i];
        //                    var columnName = column.displayName;
        //                    var filters = column.filters;
        //                    if (filters[0].term > "") {
        //                        nothingToBeFilteredFlag = false;
        //                        saveToSessionStorage(columnName + "_filter", filters);
        //                    } else {
        //                        removeFromSessionStorage(columnName + "_filter");
        //                    }
        //                }

        //                vm.nothingIsFilteredWhenRender = nothingToBeFilteredFlag;

        //                if (angular.isDefined($scope.filterTimeout)) {
        //                    $timeout.cancel($scope.filterTimeout);
        //                }
        //                $scope.filterTimeout = $timeout(function () {
        //                    if (vm.serverSideControl) {
        //                        if (angular.isDefined(vm.dataPager)) {
        //                            // grab data from the server with filters
        //                            var initialMode = true;
        //                            vm.loadServerData(gridCols, null, initialMode);
        //                        }
        //                    }
        //                },
        //                    1000);
        //            }

        //        });

        //    $scope.configFilterOptions = () => {
        //        // load the possible values for select filters
        //        // var grid = $scope.gridApi.grid;
        //        let grid = $scope.gridApi.grid as UiGrid;
        //        var gridCols = grid.columns;

        //        for (var index = 1; index < gridCols.length; index++) {
        //            var column = gridCols[index] as UiGridColumn;
        //            if (column.filters[0].type === "select") {
        //                var columnData = [];
        //                var rows = grid.rows;
        //                var selectOptions = [];

        //                if (!vm.serverSideControl) {
        //                    if (angular.isDefined(column.colDef.child)) {
        //                        // if (column.colDef.child) {
        //                        rows = $scope.gridApi.core.getVisibleRows();
        //                        // rows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid);
        //                    }

        //                    rows.forEach((row: UiGridRow) => {
        //                        const cellValue = grid.getCellDisplayValue(row, column);
        //                        if (columnData.indexOf(cellValue) < 0) {
        //                            columnData.push(grid.getCellDisplayValue(row, column));
        //                        }
        //                    });

        //                    columnData.forEach((value: any) => {
        //                        selectOptions.push({
        //                            id: value,
        //                            value: value
        //                        });
        //                    });

        //                    if (angular.isDefined(column.colDef.child)) {
        //                        column.filter.selectOptions = null;
        //                    }

        //                    if (angular.isDefined(column.filter.selectOptions)) {
        //                        if (column.filter.selectOptions.length > 0 &&
        //                            column.filter.selectOptions.length > selectOptions.length) {
        //                            selectOptions = column.filter.selectOptions;
        //                        }
        //                    }
        //                } else {
        //                    // check for the presence of fixed value overrides
        //                    vm.fixedFilters.forEach((filter: UiGridFixedFilter) => {
        //                        if (filter.id === column.field) {
        //                            selectOptions = [];
        //                            filter.value.forEach((item: any) => {
        //                                selectOptions.push({
        //                                    id: item,
        //                                    value: item
        //                                });
        //                            });
        //                        }
        //                    });
        //                }

        //                column.filter.selectOptions = selectOptions.sort(function (a, b) {
        //                    if (a.id > b.id) {
        //                        return 1;
        //                    } else if (a.id < b.id) {
        //                        return -1;
        //                    }
        //                    return 0;
        //                });
        //            }
        //        }
        //    };

        //    // complete the server side filter promise, if applicable
        //    vm.fixedFilters = [];

        //    if (angular.isDefined(vm.serverfilterpromise)) {
        //        vm.serverfilterpromise.then((result: UiGridFixedFilter[]) => {
        //            vm.fixedFilters.push(...result);

        //            // result.forEach((item: UiGridFixedFilter) => {
        //            //     vm.fixedFilters.push(item);
        //            // });

        //            $scope.configFilterOptions();
        //        });
        //    }

        //    $scope.gridApi.core.on.rowsRendered($scope, () => {
        //        if (!filterReset) {
        //            if (!vm.serverIsFiltered) {
        //                if (vm.nothingIsFilteredWhenRender) {
        //                    vm.filteredRows = 0;

        //                } else {
        //                    vm.filteredRows = $scope.gridApi.core.getVisibleRows().length;
        //                    // vm.filteredRows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;

        //                    if (vm.filteredRows !== $scope.data.length) {
        //                        vm.filterPicker = "filtered";
        //                        vm.filterStatus.filtered = true;
        //                    } else {
        //                        vm.filterPicker = "all";
        //                        vm.filterStatus.filtered = false;
        //                    }
        //                }

        //                if ($sessionStorage["participant_ids"]) {
        //                    vm.filteredFromSessionFilters = true;
        //                    vm.filterPicker = "participants";
        //                    vm.filterCountFromSessionStorage = $sessionStorage["participant_ids"].length;
        //                }
        //            }

        //        } else {
        //            filterReset = false;
        //        }

        //        $timeout(function () {
        //            // preselect rows
        //            if (vm.selectedrows && vm.selectedrows.length > 0) {
        //                $scope.gridApi.grid.modifyRows($scope.data);
        //                vm.selectedrows.forEach(function (entity) {
        //                    $scope.gridApi.selection.selectRow(entity);
        //                });
        //            }

        //        });

        //        //if we haven't already restored filters from session and filtering toggle is set to true, then apply session filters
        //        if (!vm.restoredFiltersFromSession) {
        //            applySessionFilters($scope.gridApi.grid);
        //            vm.restoredFiltersFromSession = true;
        //        }

        //        //var visibleRowsCount = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;
        //        //if (visibleRowsCount > 0 && visibleRowsCount === $scope.data.length) {
        //        //    $timeout(function() {
        //        //        $scope.configFilterOptions();
        //        //    });
        //        //}

        //        if (vm.exportFlagOnRender) {
        //            if (vm.exportFormat === "csv") {
        //                $scope.gridApi.exporter.csvExport(vm.exportRows, vm.exportColumns);
        //                // $scope.gridApi.exporter.csvExport(vm.exportRows, vm.exportColumns, vm.exportFormat);
        //            } else if (vm.exportFormat === "pdf") {
        //                $scope.gridApi.exporter.pdfExport(vm.exportRows, vm.exportColumns);
        //                // $scope.gridApi.exporter.pdfExport(vm.exportRows, vm.exportColumns, vm.exportFormat);
        //            };
        //            vm.exportFlagOnRender = false;
        //        }
        //    });

        //    // using rowSelectionChanged and rowSelectionChangedBatch event to track if all rows are selected. 
        //    // This is used to select all rows on infinite scroll if necessary.
        //    $scope.gridApi.selection.on.rowSelectionChanged($scope, () => {
        //        if (vm.gridOptions.allRowsSelected) {
        //            vm.gridOptions.allRowsSelected = false;
        //        }

        //        vm.selectedrows = $scope.gridApi.selection.getSelectedRows();
        //        vm.actions = completeActionList(vm.actions);
        //    });

        //    $scope.gridApi.selection.on.rowSelectionChangedBatch($scope, () => {
        //        const gridApi = $scope.gridApi as UiGridApi;
        //        const selectedCount = gridApi.selection.getSelectedRows().length;
        //        // var selectedCount = gridApi.selection.getSelectedCount();

        //        //in purchases page, when we do preview purchase, the Total row does not have row selection enabled
        //        //When user click select all checkbox in the grid, the total row is not selected and hence
        //        // selection row is not always equal to grid visible rows length it is one minus the value.  
        //        //The below check validates it and makes sure when select all is clicked all data is getting loaded
        //        if (vm.pagename === "Purchases" && gridApi.grid.rows[0].entity.approved === "Total") {
        //            if (selectedCount === gridApi.core.getVisibleRows().length - 1) {
        //                vm.gridOptions.allRowsSelected = true;
        //            }
        //            // if (selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length - 1) {
        //            //     vm.gridOptions.allRowsSelected = true;
        //            // }
        //        } else {
        //            vm.gridOptions.allRowsSelected = selectedCount === gridApi.core.getVisibleRows().length;
        //            // vm.gridOptions.allRowsSelected = selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length;
        //        }

        //        if (vm.gridOptions.allRowsSelected && $scope.data.length < vm.totalAvailableRows) {
        //            vm.loadAllGridData().then(() => {
        //                vm.gridSpinner.active = true;
        //                $timeout(() => {
        //                    gridApi.selection.selectAllVisibleRows();
        //                }, 100);
        //                $timeout(() => {
        //                    vm.gridSpinner.active = false;
        //                }, 200);
        //            });
        //        }

        //        vm.selectedrows = gridApi.selection.getSelectedRows();
        //        vm.actions = completeActionList(vm.actions);
        //    });
        //};

        function initFilterObj(gridCols: uiGrid.IColumnDef[]): void {
            if (angular.isUndefined(gridCols) || gridCols === null) {
                return;
            }

            // set filters, to be sent to the API
            vm.filterObj = {};
            vm.serverIsFiltered = false;

            gridCols.forEach(function (col: uiGrid.IColumnDef) {
                //if (col.filters[0].term) { //old code
                //The old code doesnt work if only todate is entered and page does server side filter.  To date is capture is col.filters[1]
                //The old code checks only for col.filters[0]
                //new code checks if date then either filters[0] or filters[1] should be defined  or if not date, checks for filters[0]
                //check if filters is date and check for from date or to date has value else check if filter has value for regular field
                if ((col.filters.length == 2 && (angular.isDefined(col.filters[0].term) || angular.isDefined(col.filters[1].term))) || (col.filters[0].term)) {
                    var defName = col.field;
                    var term = col.filters[0].term;

                    if (angular.isDefined(col.filters[0].type)) {
                        // type indicates a select filter
                        if (col.filters[0].type === "select") {
                            const subItems: any[] = [];

                            if (Array.isArray(col.filters[0].term)) {
                                (col.filters[0].term as any[]).forEach((subItem: any) => {
                                    subItems.push(subItem.value);
                                    vm.serverIsFiltered = true;
                                });

                                vm.filterObj[defName] = subItems;
                            }                        
                        }
                    } else {
                        // date filter
                        if (col.filters.length === 2) {
                            var startDate = col.filters[0].term;
                            if ((startDate != "") && angular.isDefined(startDate) && (col.cellFilter === "datetimeformat")) {
                                startDate = convertDateCompanyFormatToDBFormat(startDate);
                            }

                            var endDate = col.filters[1].term;

                            if ((endDate != "") && angular.isDefined(endDate) && (col.cellFilter === "datetimeformat")) {
                                endDate = convertDateCompanyFormatToDBFormat(endDate);
                            }
                            vm.filterObj[defName] = [startDate, endDate];
                            vm.serverIsFiltered = true;
                        } else {
                            vm.filterObj[defName] = [term];
                            if (term) {
                                vm.serverIsFiltered = true;
                            }
                        }
                    }
                }
            });
        }

        function convertDateCompanyFormatToDBFormat(dt: string): string {
            const dateFormat = angular.isDefined($localStorage.companyDateFormat)
                ? $localStorage.companyDateFormat.toUpperCase()
                : "MM/DD/YYYY";
            var formatLowerCase = dateFormat.toLowerCase();
            var formatItems = formatLowerCase.split("/");
            var dateItems = dt.split("/");

            var monthIndex = formatItems.indexOf("mm");
            var dayIndex = formatItems.indexOf("dd");
            var yearIndex = formatItems.indexOf("yyyy");
            var month = parseInt(dateItems[monthIndex]);

            return `${month}/${dateItems[dayIndex]}/${dateItems[yearIndex]}`;
        }

        function initSortObj(sortCols: UiGridColumn[]): void {
            if (angular.isUndefined(sortCols) || sortCols === null) {
                return;
            }

            // set sorts
            vm.sortObj = {};
            sortCols.forEach(function (col: UiGridColumn) {
                vm.sortObj.sortColumn = col.field;
                vm.sortObj.sortDescending = col.sort.direction !== "asc";
            });
        }

        // returns a deep copy of elements that are set to visible by default.
        function defaultColumns(): string[] {
            if (angular.isUndefined(vm.columnDefs)) {
                return [];
            }

            // const cols: string[] = [];

            const result = vm.columnDefs
                .filter((column: UiGridColumnDef) => column.visible)
                .map((column: UiGridColumnDef) => column.displayName);

            return result;
                // for (var i = 0; i < vm.columnDefs.length; i++) {
                //     if (vm.columnDefs[i].visible) {
                //         cols.push(vm.columnDefs[i].displayName);
                //     }
                // }

                // cols = angular.copy(cols); // ?? why
            

            // return cols;
        }

        function exportAllFunction() {
            $uibModal.open({
                backdrop: "static",
                controller: "listpageExportController",
                controllerAs: "ctrl",
                keyboard: false,
                scope: $scope,
                size: "md",
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/listpage.export.template.html"
            });
        }

        function exportFunction(): void {
            if (this.dataExportFormat === "csv") {
                $scope.gridApi.exporter.csvExport(this.dataExportRows, this.dataExportColumns);
                // $scope.gridApi.exporter.csvExport(this.dataExportRows, this.dataExportColumns, this.dataExportFormat);
            } else if (this.dataExportFormat === "pdf") {
                $scope.gridApi.exporter.pdfExport(this.dataExportRows, this.dataExportColumns);
                // $scope.gridApi.exporter.pdfExport(this.dataExportRows, this.dataExportColumns, this.dataExportFormat);
            }
        }

        //add more action to the actionlist
        function completeActionList(actionList: UiGridAction[]) {
            if (vm.hideActionButtons || angular.isUndefined(actionList)) {
                return;
            }

                if (!vm.excludeExport && !actionList.some(x => x.displayName === "EXPORT ALL")) {
                    actionList.push({
                        action: exportAllFunction,
                        disabled: true,
                        displayName: "EXPORT ALL"
                    });
                }

                // torch the "export" action and re-hydrate it based on our selection state
                var exportIndex1 = _.findLastIndex(actionList, { displayName: "EXPORT SELECTED" });

                if (exportIndex1 > -1) {
                    actionList.splice(exportIndex1, 1);
                }

                var disabled;
                var dataExportRows;

                if (vm.selectedrows.length > 0) {
                    disabled = false;
                    dataExportRows = "selected";
                } else {
                    disabled = true;
                    dataExportRows = "visible";
                }

                if (vm.excludeExport) {
                    return actionList;
                }

                actionList.push({
                    action: exportFunction,
                    dataExportColumns: "all",
                    dataExportFormat: "csv",
                    dataExportRows: dataExportRows,
                    disabled: disabled,
                    displayName: "EXPORT SELECTED"
                });

                return actionList;
        }

        function applySortStyles(grid: UiGrid, row: UiGridRow, col, rowRenderIndex: number, colRenderIndex: number): string {
            if (col.sort.direction === uiGridConstants.ASC || col.sort.direction === uiGridConstants.DESC) {
                return "certent-underline";
            }

            return "";
        }

        function saveToSessionStorage<TValue>(key: string, value: TValue): void {
            vm.sessionStorage[key] = value;
        }

        function getFromSessionStorage<TValue>(key: string): TValue {
            return vm.sessionStorage[key] as TValue;
        }

        function removeFromSessionStorage(key: string): void {
            vm.sessionStorage[key] = null;
        }

        function saveToLocalStorage<TValue>(key: string, value: TValue): void {
            vm.localStorage[key] = value;
        }

        function getFromLocalStorage<TResult>(key: string): TResult {
            return vm.localStorage[key] as TResult;
        }

        // function removeFromLocalStorage(key: string): void {
        //     vm.localStorage[key] = null;
        // }

        function getColumnDefs(): UiGridColumnDef[] {
            var columnDefs = [] as UiGridColumnDef[];
            var originalCols = [...vm.columnDefs];
            var sessionCols = getFromLocalStorage<UiGridColumnDef[]>("columnDefs");
            var isColsUnchanged = true;
            
            if (sessionCols && sessionCols.length > 0 && sessionCols.length === originalCols.length) {
                for (var i = 0; i < sessionCols.length; i++) {
                    var foundCol = false;
                    var sessionColumn = sessionCols[i];
                    for (var j = 0; j < originalCols.length; j++) {
                        var col = originalCols[j];
                        // Since values are now stored using browser local storage we need to add validation for any dev changes to column configuration.
                        // Note: Visible config is left off intentionally because it will be user configured 
                        // Note: headerCellClass is left off intentionally because it always gets overritten by default on line 479
                        if (sessionColumn.displayName === col.displayName &&
                            sessionColumn.field === col.field &&
                            (sessionColumn.type === col.type || (sessionColumn.type === "string" && col.type === undefined)) &&
                            (sessionColumn.sort === col.sort || (sessionColumn.sort !== undefined && col.sort !== undefined && sessionColumn.sort.direction === col.sort.direction)) &&
                            (sessionColumn.filter === col.filter || (sessionColumn.filter !== undefined && col.filter !== undefined && sessionColumn.filter.type === col.filter.type)) &&
                            sessionColumn.cellFilter === col.cellFilter &&
                            sessionColumn.cellClass === col.cellClass &&
                            (sessionColumn.cellTemplate === col.cellTemplate || sessionColumn.cellTemplate === vm.getCellTemplateValue(col.cellTemplate, col.field)) &&
                            sessionColumn.filterCellFiltered === col.filterCellFiltered &&
                            sessionColumn.enableCellEdit === col.enableCellEdit &&
                            (sessionColumn.enableColumnMenu === col.enableColumnMenu || (sessionColumn.enableColumnMenu === false && col.enableColumnMenu === undefined)) &&
                            sessionColumn.width === col.width &&
                            (sessionColumn.minWidth === col.minWidth || (sessionColumn.minWidth === 150 && col.minWidth === undefined) || (col.displayName.length > 15 && sessionColumn.minWidth == col.displayName.length * 9.5)) &&
                            sessionColumn.maxWidth === col.maxWidth) {
                            col.visible = sessionColumn.visible;
                            columnDefs.push(col);
                            foundCol = true;
                            break;
                        }
                    }

                    if (!foundCol) {
                        isColsUnchanged = false;
                        break;
                    }
                }
            } else {
                columnDefs = vm.columnDefs;
            }

            if (!isColsUnchanged) {
                columnDefs = vm.columnDefs;
            }

            return columnDefs;
        }

        function findWithAttr(array: any[], attribute: string, value: any) {
            for (var index = 0; index < array.length; index += 1) {
                if (array[index][attribute] === value) {
                    return index;
                }
            }
            return null;
        }

        function applyColumnSelection(selectedColumns: UiGridColumn[], availableColumns: UiGridColumn[]): void {
            const sortedDefinitions: UiGridColumnDef[] = [];
            const columnLocations: number[] = [];
            
            selectedColumns.forEach((col: UiGridColumn) => {
                const definitionIndex = findWithAttr(vm.columnDefs, "displayName", col);
                const definition = vm.columnDefs[definitionIndex];
                definition.visible = true;
                sortedDefinitions.push(definition);
                columnLocations.push(definitionIndex);
            });

            availableColumns.forEach((col: UiGridColumn) => {
                const definitionIndex = findWithAttr(vm.columnDefs, "displayName", col);
                const definition = vm.columnDefs[definitionIndex];
                definition.visible = false;
                sortedDefinitions.push(definition);
            });

            vm.columnDefs = sortedDefinitions;
            vm.gridOptions.columnDefs = sortedDefinitions;
            //save columns changes to session.
            saveToLocalStorage("columnDefs", sortedDefinitions);
            saveToLocalStorage("selectedCols", selectedColumns);
            saveToLocalStorage("availableCols", availableColumns);
            $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);
            $scope.clearFiltersForInvisibleColumns();
        }

        $scope.clearFiltersForInvisibleColumns = (): void => {
            // var columns = $scope.gridApi.grid.columns;

            $scope.gridApi.grid.columns.forEach((column: UiGridColumn) => {
                if (column.enableFiltering && !column.visible && column.filters.length > 0) {
                    column.filters.forEach((filter: uiGrid.IFilterOptions) => {
                        if (angular.isDefined(filter.term)) {
                            filter.term = "";
                        }
                    });
                }
             });

            // for (var index = 0; index < columns.length; index++) {
            //     const currentColumn = columns[index] as UiGridColumn;

            //     if (currentColumn.enableFiltering && (!currentColumn.visible)) {
            //         if (currentColumn.filters.length > 0) {
            //             for (var j = 0; j < currentColumn.filters.length; j++) {
            //                 const currentFilters = currentColumn.filters[j];
            //                 if (angular.isDefined(currentFilters.term)) {
            //                     currentFilters.term = "";
            //                 }
            //             }
            //         }
            //     }
            // }
        };

        // date filter functions
        function checkStart(term: string, value: any, row: UiGridRow, column: UiGridColumn) {
            const termAsString = term.replace(/\\/g, "");
            let termAsDate: Date | moment.Moment;

            // term = term.replace(/\\/g, "");
            let now: Date | moment.Moment = moment(value);

            if (column.cellFilter === "datetimeformat") {
                termAsDate = convertDateToProperFormat(termAsString);
                // term = convertDateToProperFormat(term);
                now = convertDateToProperFormat(value);
            }

            if (!value) {
                return false;
            }

            if (angular.isDefined(termAsString) || angular.isDefined(termAsDate)) {
                if (moment(termAsString).isAfter(now, "day") || moment(termAsDate).isAfter(now, "day")) {
                    return false;
                }
            }

            return true;
        }

        function checkEnd(term: string, value: any, row: UiGridRow, column: UiGridColumn): boolean {
            const termAsString = term.replace(/\\/g, "");
            let termAsDate: Date | moment.Moment;
            // term = term.replace(/\\/g, "");
            var now: Date | moment.Moment = moment(value);

            if (column.cellFilter === "datetimeformat") {
                termAsDate = convertDateToProperFormat(termAsString);
                now = convertDateToProperFormat(value);
            }
            
            if (!value) {
                return false;
            }

            if (angular.isDefined(termAsString) || angular.isDefined(termAsDate)) {
                if (moment(termAsString).isAfter(now, "day") || moment(termAsDate).isAfter(now, "day")) {
                    return false;
                }
            }

            return true;
        }

        function convertDateToProperFormat(value: string): Date {
            const dateFormat = angular.isDefined($localStorage.companyDateFormat) 
                ? $localStorage.companyDateFormat.toUpperCase() 
                : "MM/DD/YYYY";

            const formatItems = dateFormat.toLowerCase().split("/");
            const dateItems = value.split("/");
            const monthIndex = formatItems.indexOf("mm");
            const dayIndex = formatItems.indexOf("dd");
            const yearIndex = formatItems.indexOf("yyyy");
            const month = parseInt(dateItems[monthIndex]) - 1;

            return new Date(+dateItems[yearIndex], month, +dateItems[dayIndex]);
        };

        function filterSelected(term: string | KeyValuePair[], value: any): boolean {
            let flag = false;
            
            if (term.length === 0) {
                flag = true;
            }

            if (Array.isArray(term)) {
                (term as KeyValuePair[]).forEach((kvp: KeyValuePair) => {
                    if (angular.isDefined(kvp) && angular.isDefined(kvp.value) && angular.isDefined(value) && kvp.value.toLowerCase() == value.toLowerCase()) {
                        flag = true;
                    }
                });
            }

            return flag;
        }

        function applySessionFilters(grid: uiGrid.IGridInstance): void {
            var gridColumns = grid.columns;

            for (var key in vm.sessionStorage) {
                if (vm.sessionStorage.hasOwnProperty(key)) {
                    if (key.endsWith("_filter")) {
                        var columnName = key.substring(0, key.length - "_filter".length);
                        // TODO: better not to use forEach() since we can't break it. The 
                        // loop should break once displayName === columnName, use for
                        // loop instead (Charlie 2/23/17)
                        // TODO: Also, unnecessary number of checks when there is
                        // actually no filter item, should improve this 
                        gridColumns.forEach((col: UiGridColumn) => {
                            var sessionFilters = getFromSessionStorage<uiGrid.IFilterOptions[]>(key);

                            if (col.displayName == columnName && sessionFilters) {
                                if (!vm.gridOptions.enableFiltering) {
                                    vm.gridOptions.enableFiltering = true;
                                }

                                vm.nothingIsFilteredWhenRender = false;
                                col.filters = sessionFilters;

                                if (col.filter.type === "select") {
                                    col.filters[0].condition = filterSelected;
                                }
                            }
                        });
                    }
                }
            }
        }

        function clearSessionFilters(): void {
            for (const key in vm.sessionStorage) {
                if (vm.sessionStorage.hasOwnProperty(key)) {
                    if (key.endsWith("_filter")) {
                        removeFromSessionStorage(key);
                    }
                }
            }
        }


    };

    //     return {
    //         restrict: 'EA',
    //         scope:
    //         {
    //             name: '@name',// name of the list page that appears in the upper left
    //             datasourcepromise: '=?datasourcepromise', // array of data that will be displayed in the grid. for static display. DO NOT USE WITH DATA PAGER.
    //             datapager: '&?datapager', // function to get a page of data. IF USED WITH STATICDATA, MUST BE VERY CAREFUL.
    //             staticData: '=?staticdata', // optional static data. IF USED WITH DATAPAGER, MUST BE VERY CAREFUL. No recommend to use static data if data source promise can be used!!
    //             actionlist: '=actionlist', // array of actions that can be done on this page. Key = display name, Value = function to fire
    //             columndefs: '=columndefs', // list of columns to initially be displayed in the grid
    //             detailrelativeurl: '=detailrelativeurl', // grid will use this as a base url for detail pages
    //             onclickfunc: '&?onclickfunc', // function to call on row click. the row will be passed in as a parameter. disabled detailrelativeurl if used
    //             onclickcolfunc: '&?onclickcolfunc', // cell specific function on click. the row and column field will be passed in as a parameter.
    //             pagesource: '=pagesource', // used to know where this directive is hosted off. TODO - don't do this and find a better way
    //             datatransformer: '&?datatransformer', // once grid resolves the data promise, this can optionally transform the data
    //             preventRowClick: '@?preventrowclick', // prevents the onclick on the entire row
    //             preventRowSelection: '@preventrowselection', // hides the selection boxes
    //             disableFilterPicker: '=?disablefilterpicker', // Optional. When true, hides the Filter Picker dropdown
    //             disableColumnChooser: '@disablecolumnchooser', // object containing things that should be local to the ui-grid scope
    //             appscopeprovider: '=?appscopeprovider', // optional link to an external scope
    //             enabledatepicker: '=?enabledatepicker', // optional date picker enabled
    //             enableReloadButton: '=?enablereloadbutton', // optional reload button enabled
    //             selectedrows: '=?selectedrows', // optional selected rows
    //             spinnerstatus: '=?spinnerstatus', // optional spinner status boolean value
    //             hideActionButtons: '@?hideactionbuttons', // optional boolean value showing the action drop down
    //             totalAvailableRows: "=?totalavailablerows", // optional, number of available rows from the server, particularly used with dataPager + staticData or staticData alone
    //             useGridAlert: "@?usegridalert", //optional, use it to prevent two alerts when two
    //             refreshAfterDelFn: "&?refreshafterdelfn", //optional, use it to call the refresh grid function after a delete action, or use $state.reload()
    //             callingDataPager: "&?callingdatapager", // optional, use it to call data pager as if refreshing the data without page reload
    //             rowSelectionLimit: "=?rowselectionlimit", // limit the number of rows that can be selected at a time to 1... it could be expanded later if we want to limit it to more than 1
    //             enableServerFiltering: '@?enableserverfiltering', // if true, allow server side filtering/sorting if over a certain record level
    //             serverSideFilterOptions: '=?serverfilterpromise', // mapping of column defs to fixed values to appear in a select filter type
    //             excludeexport: '@?excludeexport', // optional for excluding the export button
    //             enableCheckboxRemoved: '=?enablecheckboxremoved', // optional, if enabled, checkboxes on the rows will be removed by having an additional properity isCheckboxRemoved in row.entity, isCheckboxRemoved has to be added manually
    //             onfilterchangedfunc: '&?onfilterchangedfunc', // function to call on grid filter changed
    //             forceserverfilter: '@?forceserverfilter',  // force grid to use data from data pager and use filters from server.
    //             hideHeader: '@?hideheader', // hide header row
    //         },
    //         controller: ['$scope', '$element', controller],
    //         controllerAs: 'vm',
    //         bindToController: true,
    //         templateUrl: '/em/Scripts/Angular/modules/uicomponents/listpage.template.html'
    //     }
    // }

    uicModule.directive("listPage",
        (): ng.IDirective => {
            return {
                controller: [
                    "$scope",
                    "$element",
                    "$localStorage",
                    "$location",
                    "$q",
                    "$sessionStorage",
                    "$timeout",
                    "$uibModal",
                    "uiGridConstants",
                    controller
                ],
                controllerAs: "vm",
                restrict: "EA",
                scope: {
                    actionlist: "=actionlist", // array of actions that can be done on this page. Key = display name, Value = function to fire
                    appscopeprovider: "=?appscopeprovider", // optional link to an external scope
                    callingDataPager: "&?callingdatapager", // optional, use it to call data pager as if refreshing the data without page reload
                    columndefs: "=columndefs", // list of columns to initially be displayed in the grid
                    datapager: "&?datapager", // function to get a page of data. IF USED WITH STATICDATA, MUST BE VERY CAREFUL. 
                    datasourcepromise: "=?datasourcepromise", // array of data that will be displayed in the grid. for static display. DO NOT USE WITH DATA PAGER.
                    datatransformer: "&?datatransformer", // once grid resolves the data promise, this can optionally transform the data
                    detailrelativeurl: "=detailrelativeurl", // grid will use this as a base url for detail pages
                    disableColumnChooser: "@disablecolumnchooser", // object containing things that should be local to the ui-grid scope
                    disableFilterPicker: "=?disablefilterpicker", // Optional. When true, hides the Filter Picker dropdown
                    enableCheckboxRemoved: "=?enablecheckboxremoved", // optional, if enabled, checkboxes on the rows will be removed by having an additional properity isCheckboxRemoved in row.entity, isCheckboxRemoved has to be added manually
                    enabledatepicker: "=?enabledatepicker", // optional date picker enabled
                    enableReloadButton: "=?enablereloadbutton", // optional reload button enabled
                    enableServerFiltering: "@?enableserverfiltering", // if true, allow server side filtering/sorting if over a certain record level
                    excludeexport: "@?excludeexport", // optional for excluding the export button
                    forceserverfilter: "@?forceserverfilter",  // force grid to use data from data pager and use filters from server.
                    hideActionButtons: "@?hideactionbuttons", // optional boolean value showing the action drop down
                    hideHeader: "@?hideheader", // hide header row
                    name: "@name",// name of the list page that appears in the upper left
                    onclickcolfunc: "&?onclickcolfunc", // cell specific function on click. the row and column field will be passed in as a parameter.
                    onclickfunc: "&?onclickfunc", // function to call on row click. the row will be passed in as a parameter. disabled detailrelativeurl if used
                    onfilterchangedfunc: "&?onfilterchangedfunc", // function to call on grid filter changed
                    pagesource: "=pagesource", // used to know where this directive is hosted off. TODO - don't do this and find a better way
                    preventRowClick: "@?preventrowclick", // prevents the onclick on the entire row
                    preventRowSelection: "@preventrowselection", // hides the selection boxes
                    refreshAfterDelFn: "&?refreshafterdelfn", //optional, use it to call the refresh grid function after a delete action, or use $state.reload()
                    rowSelectionLimit: "=?rowselectionlimit", // limit the number of rows that can be selected at a time to 1... it could be expanded later if we want to limit it to more than 1
                    selectedrows: "=?selectedrows", // optional selected rows
                    serverSideFilterOptions: "=?serverfilterpromise", // mapping of column defs to fixed values to appear in a select filter type
                    spinnerstatus: "=?spinnerstatus", // optional spinner status boolean value
                    staticData: "=?staticdata", // optional static data. IF USED WITH DATAPAGER, MUST BE VERY CAREFUL. No recommend to use static data if data source promise can be used!! 
                    totalAvailableRows: "=?totalavailablerows", // optional, number of available rows from the server, particularly used with dataPager + staticData or staticData alone 
                    useGridAlert: "@?usegridalert", //optional, use it to prevent two alerts when two
                },
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/listpage.template.html"
            };
        }
    );
}
