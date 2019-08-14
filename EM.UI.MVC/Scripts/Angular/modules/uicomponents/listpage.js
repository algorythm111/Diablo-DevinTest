
(function () {
    'use strict';

    angular.module("uic").directive("listPage", directiveFunction);

    directiveFunction.$inject = ["$location", "uiGridConstants", "$uibModal", "$q", "$sessionStorage", "$timeout", "$localStorage"];
    function directiveFunction($location, uiGridConstants, $uibModal, $q, $sessionStorage, $timeout, $localStorage) {

        // although this directive controller uses $scope (for watch/emit/etc), the caller doesn't need this
        var controller = function ($scope, $element) {
            var vm = this;
            var storagePrefix = "ui-grid-" + $location.absUrl();
            if ($sessionStorage[storagePrefix] == null) {
                $sessionStorage[storagePrefix] = {};
            }

            vm.storage = $sessionStorage[storagePrefix];

            vm.gridSpinner = this.spinnerstatus;
            if(angular.isUndefined(vm.gridSpinner)) { 
                vm.gridSpinner = { active: true };

            };
            vm.enableServerFiltering = this.enableserverfiltering; // must be explicitly allowed to play the server side game 
            vm.serverfilterpromise = this.serverSideFilterOptions; // data for the select filters in a server side scenario
            vm.serverSideControl = false; // if we have more than the magic number of total records, server side filtering/sorting will be enabled
            vm.serverSideCutoff = 100; // magic number of how many records needed before server side filtering kicks in
            vm.serverSidePageSize = 100; // page size for server side data delivery
            vm.serverIsFiltered = false; // global set to true if filters and server side filtering are both true
            vm.nothingIsFilteredWhenRender = true; // global set to true if there is no item to be filtered and server side filtering is on
            vm.filterObj = null; // server filters
            vm.sortObj = null; // server sortspart
            vm.useExternalFiltering = false; // use client side filtering by default
            vm.filterStatus = { filtered: false };
            vm.filteredRows = 0; // shown filtered rows
            vm.totalRecords = 0; // what to display for returned results returned
            vm.totalUnfilteredRecords = 0;
            vm.totalAvailableRows = this.totalAvailableRows;
            if (angular.isUndefined(vm.totalAvailableRows)) {
                vm.totalAvailableRows = 0;
            };
            $scope.data = []; // empty initial array for data
            vm.pageSize = 100; // constant for data loading if infinite scroll is being used
            vm.pagesLoaded = 0; // tracks how many data pages have been loaded already for infinite scroll
            vm.nextPage = 0; // global value to keep track of the next page number
            vm.currentSelectedDate = new Date(); // most recent date after a date search click
            vm.hideActionButtons = this.hideActionButtons;
            if (angular.isUndefined(vm.hideActionButtons)) {
                vm.hideActionButtons = false;
            };
            vm.selectedrows = this.selectedrows;
            if (angular.isUndefined(vm.selectedrows)) {
                vm.selectedrows = [];
            };

            // show or hide the previous date picker
            vm.enableDatePicker = false;
            if (angular.isDefined(this.enabledatepicker)) {
                vm.enableDatePicker = this.enabledatepicker;
            };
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
            vm.disableColumnChooser = this.disableColumnChooser == true ? true : false;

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
            if (angular.isDefined(this.datapager)) {
                vm.dataPager = this.datapager;
                vm.useInfiniteScroll = true;
            }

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


            // force loading all pages. needed for filtering and exports
            vm.allDataLoaded = false;
            var batchLoad = false;
            vm.loadAllGridData = function () {
                var deferredPromise = $q.defer();

                if (vm.allDataLoaded === true) {
                    return deferredPromise.resolve();
                }

                if (vm.pagename === "Grants" && vm.gridOptions.allRowsSelected)
                {
                    vm.gridSpinner.active = true;
                    var promise = vm.dataPager()(vm.pageSize, nextPage, vm.currentSelectedDate, vm.filterObj, vm.sortObj, true);
             
                    promise.then(function (result) {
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
                        var neededPageCount;
                        if (batchLoad) {
                            neededPageCount = Math.ceil(vm.totalRecords / vm.pageSize);
                        } else {
                            neededPageCount = Math.ceil(outstandingRecords / vm.pageSize);
                        }                        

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
                             
            }

            // external parameter - default columns to show
            vm.columnDefs = this.columndefs;

            // set up column onClicks if defined
            vm.onClickColumns = this.columndefs
                .filter(function(x) { return x.onClick; })
                .map(function (x) { return x.field; });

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
            vm.gridOptions.data = 'data';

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

            if (angular.isDefined(vm.rowSelectionLimit)) {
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
                var colOnClickEnabled = vm.onClickColumns.length > 0 && angular.isDefined(vm.onClickColFunc);
                if (colOnClickEnabled) {
                    vm.columnDefs
                        .filter(function (def) { return def.onClick; })
                        .forEach(function (def) {
                            def.cellTemplate = angular.isUndefined(def.cellTemplate)
                                ? '<div class="ui-grid-cell-contents" ng-click="grid.appScope.onColClick(row, col, $event)">{{row.entity.' + def.field + '}}</div>'
                                : def.cellTemplate.toLowerCase().indexOf('<div ') === 0
                                    ? def.cellTemplate = '<div ng-click="grid.appScope.onColClick(row, col, $event)" ' + def.cellTemplate.substring(5)
                                    : def.cellTemplate;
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
                    if (vm.pagename === "Purchases")
                    {
                        vm.gridOptions.rowTemplate =
                            "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
                            "class=\"ui-grid-cell\" " +
                            "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved,  'ui-grid-row-cell-bold': row.entity.approved == 'Total'}\" " +
                            "ui-grid-cell >" +
                            "</div>";
                    }
                    else {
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

            // reset data array and pagesLoaded. Reset or update currentSelectedDate. search for previous date data
            vm.searchPreviousDate = function (newDate) {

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
            }


            // custom column picker support
            vm.selectedColumns = function () {
                var cols = [];
                vm.columnDefs.forEach(function (columnDef) {
                    if (columnDef.visible) {
                        cols.push(columnDef.displayName);
                    }
                });
                return cols;
            }

            vm.availableColumns = function () {
                var cols = [];
                vm.columnDefs.forEach(function (columnDef) {
                    if (columnDef.visible === false) {
                        cols.push(columnDef.displayName);
                    }
                });
                return cols;
            }

            vm.showCustomColumns = function () {
                var modalInstance = $uibModal.open({
                    template:
                        '<div class="modal-header"> ' +
                        '    <h3 class="modal-title">Customize Columns</h3> ' +
                        '</div> ' +
                        '<div class="modal-body" style="height: 80vh; overflow: scroll;"> ' +
                        '    <div class="row"> ' +
                        '        <div class="col-sm-5"> ' +
                        '           <h4>Available Columns</h4> ' +
                        '       </div> ' +
                        '       <div class="col-sm-2"></div> ' +
                        '       <div class="col-sm-5"> ' +
                        '           <h4>Selected Columns</h4> ' +
                        '       </div> ' +
                        '   </div> ' +
                        '   <div class="row"> ' +
                        '       <div class="col-sm-5"> ' +
                        '           <ul class="list-group bounded-height"> ' +
                        '               <li ng-repeat="aCol in ctrl.availableColumns track by $index" class="list-group-item" ng-click="ctrl.clickAvailableColumn(aCol, $event)"  ng-class="{active:ctrl.currentAvailableColumns.indexOf(aCol) > -1}">{{aCol}}</li> ' +
                        '           </ul> ' +
                        '       </div> ' +
                        '       <div class="col-sm-2"> ' +
                        '           <div class="row text-center"> ' +
                        '               <button class="btn btn-default" ng-disabled="ctrl.currentAvailableColumns.length === 0" ng-click="ctrl.selectAvailableColumn()"> ' +
                        '                   <i class="fa fa-arrow-right"></i> ' +
                        '               </button> ' +
                        '           </div> ' +
                        '           <div class="row text-center"> ' +
                        '               <button class="btn btn-default" ng-disabled="ctrl.currentSelectedColumns.length === 0" ng-click="ctrl.unselectSelectedColumn()"> ' +
                        '                   <i class="fa fa-arrow-left"></i> ' +
                        '               </button> ' +
                        '           </div> ' +
                        '       </div> ' +
                        '       <div class="col-sm-5"> ' +
                        '           <ul class="list-group bounded-height" ui-sortable ng-model="ctrl.selectedColumns"> ' +
                        '               <li ng-repeat="sCol in ctrl.selectedColumns track by $index" class="list-group-item" ng-click="ctrl.clickSelectedColumn(sCol, $event)"  ng-class="{active: ctrl.currentSelectedColumns.indexOf(sCol) > -1}">{{sCol}}</li> ' +
                        '           </ul> ' +
                        '       </div> ' +
                        '   </div> ' +
                        '</div> ' +
                        '<div class="modal-footer"> ' +
                        '   <button class="btn btn-primary" type="button" ng-click="ctrl.reset()">Reset</button> ' +
                        '   <button class="btn btn-primary" type="button" ng-click="ctrl.ok()">OK</button> ' +
                        '   <button class="btn btn-default" type="button" ng-click="ctrl.cancel()">Cancel</button> ' +
                        '</div> '
                        ,
                    controller: 'customColumnController',
                    controllerAs: 'ctrl',
                    size: 'lg',
                    scope: $scope,
                    resolve: {
                        selectedCols: function () {
                            return vm.selectedColumns();
                        },
                        columnDefs: function () {
                            return vm.gridOptions.columnDefs;
                        },
                        defaultCols: function () {
                            return vm.gridOptions.defaultColumns;
                        }
                    }
                });

                modalInstance.result.then(function (result) {
                    applyColumnSelection(result.selectedColumns, result.availableColumns);
                });
            }

            vm.sortChanged = function (grid, sortColumns) {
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
            }

            //TODO: we will remove this function later since we always show filters
            vm.toggleFilterDisplay = function () {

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
                    clearSessionFilters($scope.gridApi.grid);
                }
            }
           
            // control the all/filter drop down
            vm.filterPicker = 'all';
            var filterReset = false;
            

            // pre-wire column defs with extra info
            if (angular.isDefined(vm.columnDefs)) {
                vm.columnDefs.forEach(function (columnDef) {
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

                    if (columnDef.filter && columnDef.filter.type === 'select') {

                        if (columnDef.filter.selectOptions) {
                            if (columnDef.filter.selectOptions.length > 0) {
                                var filterOptions = columnDef.filter.selectOptions;
                                columnDef.filter.selectOptions = filterOptions;
                                columnDef.filter = {
                                    type: uiGridConstants.filter.SELECT,
                                    condition: filterSelected,
                                    selectOptions: filterOptions
                                };
                            } else {
                                columnDef.filter = {
                                    type: uiGridConstants.filter.SELECT,
                                    condition: filterSelected
                                };
                            }
                        } else {
                            columnDef.filter = {
                                type: uiGridConstants.filter.SELECT,
                                condition: filterSelected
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
                        if (columnDef.type === 'date') {
                            columnDef.filterHeaderTemplate = '<div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"  type="text" ng-model="col.filters[1].term"/></div>';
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
                vm.dataPromise.then(function (result) {
                    if (angular.isDefined(vm.transformer)) {
                        var origData;
                        if (angular.isDefined(result.data)) { // support presence of metadata which is the parent of .data
                            origData = result.data;
                            vm.totalRecords = result.totalResults;
                        } else {
                            origData = result;
                            vm.totalRecords = result.length;
                        }

                        var newData = vm.transformer()(origData);
                        $scope.data = newData;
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

                });
                vm.dataPromise.catch(function (err) {
                    vm.errorMsg = JSON.stringify(err);
                    vm.showErrorMsg = true;
                    console.log("Encountered a problem getting data:" + JSON.stringify(err));
                });
                vm.dataPromise.finally(function () {
                    vm.gridSpinner.active = false;
                });
            }

            // refresh the grid after delete on list page
            vm.refreshAfterDelDirFn = function (idsShouldNotBeDeleted) {

                var lookUpTable = {};
                var updatedData = [];

                if (idsShouldNotBeDeleted && idsShouldNotBeDeleted.length > 0) {
                    vm.selectedrows.forEach(function(row) {
                        if (idsShouldNotBeDeleted.indexOf(row.id) === -1) {
                            lookUpTable[row.id] = true;
                        }
                    });
                } else {
                    vm.selectedrows.forEach(function (row) {
                        lookUpTable[row.id] = true;
                    });
                }

                $scope.data.forEach(function(row) {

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

            }

            // calling the refresh-after-delete function from the directive to the caller's controller
            if (angular.isDefined(this.refreshAfterDelFn)) {
                vm.refreshAfterDelFn({ theDirFn: vm.refreshAfterDelDirFn });
            }
            
            // server side data load. 
            vm.loadServerData = function (gridCols, sortCols, initialMode) {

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
                        vm.nextPage = vm.pageLoaded +1;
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

                        },300);
                    } else {
                        $scope.data = $scope.data.concat(result.data);
                    }

                    if (angular.isDefined(vm.staticData) && vm.staticData.length >= 0) {
                        vm.staticData = $scope.data;
                    }
                    vm.gridSpinner.active = false;
                    if (vm.serverIsFiltered) {
                        vm.filteredRows = result.totalResults;
                        vm.filterPicker = 'filtered';
                        vm.filterStatus.filtered = true;
                    } else {
                        vm.totalRecords = result.totalResults;
                        vm.filterPicker = 'all';
                        vm.filterStatus.filtered = false;
                    }

                    $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading);
                    
                    vm.filterStatus.filtered = true;;
                    vm.gridSpinner.active = false;
                });
                promise.finally(function() {
                    if (!vm.gridOptions.enableFiltering) {
                        vm.toggleFilterDisplay();
                    }

                });
            };

            // infinite scroll data retrieval
            $scope.getMoreData = function () {

                if (angular.isDefined(vm.dataPager) &&
                (angular.isUndefined(vm.staticData) ||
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
                        promise.then(function(result) {
                            $scope.gridApi.infiniteScroll.saveScrollPercentage();

                            vm.totalRecords = result.totalResults;
                            vm.totalAvailableRows = vm.totalRecords;
                            vm.totalUnfilteredRecords = vm.totalRecords;

                            if (vm.totalRecords > vm.serverSideCutoff && vm.enableServerFiltering) {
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
                                    $timeout(function() {
                                        $scope.gridApi.infiniteScroll.resetScroll(false, true);
                                    },300);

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
                                    .then(function() {
                                        deferredPromise.resolve();
                                    });
                            }

                        });
                        promise.finally(function() {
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
            }

            vm.callingDataPagerToFresh = function () {
                vm.pagesLoaded = 0;
                $scope.getMoreData();
                vm.selectedrows = [];
                $scope.gridApi.selection.clearSelectedRows();
            }

            // passing back the getMoreData function from the directive to the caller's controller, resetting the list page
            if (angular.isDefined(this.callingDataPager)) {
                vm.callingDataPager({
                    theDirFn: vm.callingDataPagerToFresh
                });
            }

            // wire up the link to the detail page
            $scope.onRowClick = function (row, $event) {
                if (angular.isDefined(vm.onclickfunc)) {
                    vm.onclickfunc()(row.entity);
                } else {
                    var targetId = row.entity.id;
                    if (angular.isDefined(vm.pagesource)) {
                        if (vm.pagesource === 'award') {
                            var extraInfo = row.entity.awardType;
                            window.location.href = vm.detailRelativeUrl + extraInfo + '/' + targetId;
                        }else if (vm.pagesource === "ESPPOfferingPeriods") {
                            window.location.href = vm.detailRelativeUrl + targetId + "#/Profile";
                        }else if (vm.pagesource === "ESPPPurchasePeriods") {
                            window.location.href = vm.detailRelativeUrl + targetId + "/PurchasePeriodsProfile";
                        } else if (vm.pagesource === "ESPPEnrollments") {
                            targetId = row.entity.enrollmentId;
                            window.location.href = vm.detailRelativeUrl + row.entity.offeringPeriodID + "#/Enrollment/" + targetId + "/Details";
                        }
                    } else {
                        window.location.href = vm.detailRelativeUrl + targetId;
                    }
                }
            }

            $scope.onColClick = function (row, col, $event) {
                var field = vm.onClickColumns.filter(function (x) { return x === col.field; });
                if (field.length) {
                    vm.onClickColFunc()(row.entity, field[0]);
                    return;
                }

                // Cover the case where row click is enabled as well as column click
                if (angular.isDefined(vm.onclickfunc)) {
                    $scope.onRowClick(row, $event);
                }
            }

            $scope.toggleRowSelection = function (row, $event) {
                $scope.gridApi.grid.modifyRows($scope.data);
                $scope.gridApi.selection.toggleRowSelection(row.entity);
            }

            $scope.updateFilters = function () {
                filterReset = true;
                vm.filterStatus.filtered = false;
                vm.filteredRows = 0;
                $scope.gridApi.grid.clearAllFilters();
                $sessionStorage["participant_ids"]= null;
                $scope.$emit("filtersChanged");
                $scope.getMoreData();
            }

            // essentially the constructor for ui-grid that fires onces its done intializing to do any post wire-up
            vm.gridOptions.onRegisterApi = function (gridApi) {
                $scope.gridApi = gridApi;
                $scope.gridApi.core.on.sortChanged($scope, function (grid, sort) {
                    vm.sortChanged(grid, sort);
                    $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);
                });

                // if enableCheckboxRemoved is true, make sure to logically add isCheckboxRemoved propertiy to the data object.
                if (vm.enableCheckboxRemoved) {
                    vm.gridOptions.isRowSelectable = function (row) {
                        if (row.entity.isCheckboxRemoved) {
                            return false;
                        } else {
                            return true;
                        }
                    };
                    $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
                }
               

                // when data pager is used, useInfiniteScroll will be set to true
                // needLoadMoreData($scope, dataPagerFunction) is to register the call triggered by dataLoaded(scrollTop, scrollDown)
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
                                    saveToStorage(columnName + "_filter", filters);
                                } else {
                                    removeFromStorage(columnName + "_filter");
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


                $scope.configFilterOptions = function () {

                    // load the possible values for select filters
                    var grid = $scope.gridApi.grid;
                    var gridCols = grid.columns;
                    for (var i = 1; i < gridCols.length; i++) {
                        var column = gridCols[i];
                        if (column.filters[0].type === 'select') {
                            var columnData = [];
                            var rows = grid.rows;

                            var selectOptions = [];
                            if (!vm.serverSideControl) {

                                if (column.colDef.child) {
                                    rows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid);
                                }
                                rows.forEach(function(row, index) {
                                    var cellValue = grid.getCellDisplayValue(row, column);
                                    if (columnData.indexOf(cellValue) < 0) {
                                        columnData.push(grid.getCellDisplayValue(row, column));
                                    }
                                });
                                columnData.forEach(function(value, index) {
                                    selectOptions.push({
                                        id: value,
                                        value: value
                                    });
                                });
                                if (column.colDef.child) {
                                    column.filter.selectOptions = null;
                                }
                                if (column.filter.selectOptions) {
                                    if (column.filter.selectOptions.length > 0 &&
                                        column.filter.selectOptions.length > selectOptions.length) {
                                        selectOptions = column.filter.selectOptions;
                                    }
                                }
                            } else {
                                // check for the presence of fixed value overrides
                                vm.fixedFilters.forEach(function(filt) {
                                    if (filt.id === column.field) {
                                        selectOptions = [];
                                        filt.value.forEach(function(item) {
                                            selectOptions.push({
                                                id: item,
                                                value: item
                                            });
                                        });
                                    }
                                });
                            }

                            column.filter.selectOptions = selectOptions.sort(function(a, b) {
                                if (a.id > b.id) {
                                    return 1;
                                } else if (a.id < b.id) {
                                    return -1;
                                }
                                return 0;
                            });
                        }
                    }
                }


                // complete the server side filter promise, if applicable
                vm.fixedFilters = [];
                if (angular.isDefined(vm.serverfilterpromise)) {
                    vm.serverfilterpromise.then(function (result) {
                        result.forEach(function (item) {
                            vm.fixedFilters.push(item);
                        });
                        $scope.configFilterOptions();
                    });
                }

                 $scope.gridApi.core.on.rowsRendered($scope, function () {
                    if (!filterReset) {
                        if (!vm.serverIsFiltered) {
                            if (vm.nothingIsFilteredWhenRender) {
                                vm.filteredRows = 0;

                            } else {
                                vm.filteredRows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;
                                if (vm.filteredRows !== $scope.data.length) {
                                    vm.filterPicker = 'filtered';
                                    vm.filterStatus.filtered = true;
                                } else {
                                    vm.filterPicker = 'all';
                                    vm.filterStatus.filtered = false;
                                }
                            }

                            if ($sessionStorage["participant_ids"]) {
                                vm.filteredFromSessionFilters = true;
                                vm.filterPicker = 'participants';
                                vm.filterCountFromSessionStorage = $sessionStorage["participant_ids"].length;
                            }
                        }
                        
                    } else {
                        filterReset = false;
                    }

                    $timeout(function() {
                        // preselect rows
                        if (vm.selectedrows && vm.selectedrows.length > 0) {
                            $scope.gridApi.grid.modifyRows($scope.data);
                            vm.selectedrows.forEach(function(entity) {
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
                        if (vm.exportFormat === 'csv') {
                            $scope.gridApi.exporter.csvExport(vm.exportRows, vm.exportColumns, vm.exportFormat);
                        } else if (vm.exportFormat === 'pdf') {
                            $scope.gridApi.exporter.pdfExport(vm.exportRows, vm.exportColumns, vm.exportFormat);
                        };
                        vm.exportFlagOnRender = false;
                    }
                });

                // using rowSelectionChanged and rowSelectionChangedBatch event to track if all rows are selected. 
                // This is used to select all rows on infinite scroll if necessary.
                $scope.gridApi.selection.on.rowSelectionChanged($scope, function () {

                    if (vm.gridOptions.allRowsSelected) {
                        vm.gridOptions.allRowsSelected = false;
                    }
                    vm.selectedrows = $scope.gridApi.selection.getSelectedRows();

                    vm.actions = completeActionList(vm.actions);
                });

                $scope.gridApi.selection.on.rowSelectionChangedBatch($scope, function ($event) {

                    var gridApi = $scope.gridApi;
                    var selectedCount = gridApi.selection.getSelectedCount();
                    //in purchases page, when we do preview purchase, the Total row does not have row selection enabled
                    //When user click select all checkbox in the grid, the total row is not selected and hence
                    // selection row is not always equal to grid visible rows length it is one minus the value.  
                    //The below check validates it and makes sure when select all is clicked all data is getting loaded
                    if (vm.pagename === "Purchases" && gridApi.grid.rows[0].entity.approved === "Total")
                    {
                        if (selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length -1)
                        {
                            vm.gridOptions.allRowsSelected = true;
                        }
                    }
                    else {
                        vm.gridOptions.allRowsSelected = selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length;
                    }
                    
                    if (vm.gridOptions.allRowsSelected && $scope.data.length < vm.totalAvailableRows) {
                        vm.loadAllGridData().then(function () {
                            vm.gridSpinner.active = true;
                            $timeout(function() {
                                gridApi.selection.selectAllVisibleRows();
                            }, 100);
                            $timeout(function () {
                                vm.gridSpinner.active = false;
                            }, 200);

                        });

                    }

                    vm.selectedrows = gridApi.selection.getSelectedRows();
                    vm.actions = completeActionList(vm.actions);
                });
                
            }


            function initFilterObj(gridCols) {
                // set filters, to be sent to the API
                if (gridCols) {
                    vm.filterObj = {};
                    vm.serverIsFiltered = false;
                    gridCols.forEach(function (col) {
                        //if (col.filters[0].term) { //old code
                        //The old code doesnt work if only todate is entered and page does server side filter.  To date is capture is col.filters[1]
                        //The old code checks only for col.filters[0]
                        //new code checks if date then either filters[0] or filters[1] should be defined  or if not date, checks for filters[0]
                        //check if filters is date and check for from date or to date has value else check if filter has value for regular field
                        if ((col.filters.length == 2 && (angular.isDefined(col.filters[0].term) ||angular.isDefined(col.filters[1].term))) || (col.filters[0].term))
                        {
                            var defName = col.field;
                            var term = col.filters[0].term;
                            if (angular.isDefined(col.filters[0].type)) {
                                // type indicates a select filter
                                if (col.filters[0].type === 'select') {
                                    var subItems = [];
                                    col.filters[0].term.forEach(function (subItem) {
                                        subItems.push(subItem.value);
                                        vm.serverIsFiltered = true;
                                    });
                                    vm.filterObj[defName] = subItems;
                                }
                            } else {
                                // date filter
                                if (col.filters.length === 2) {
                                    var startDate = col.filters[0].term;
                                    if ((startDate != "") && angular.isDefined(startDate) && (col.cellFilter === "datetimeformat"))
                                        startDate = convertDateCompanyFormatToDBFormat(startDate); 

                                    var endDate = col.filters[1].term;
                                    if ((endDate != "") && angular.isDefined(endDate) && (col.cellFilter === "datetimeformat"))
                                        endDate = convertDateCompanyFormatToDBFormat(endDate);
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
            }

            function convertDateCompanyFormatToDBFormat( dt)
            {
                var dateFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
                var formatLowerCase = dateFormat.toLowerCase();
                var formatItems = formatLowerCase.split("/");
                var dateItems = dt.split("/");
                var monthIndex = formatItems.indexOf("mm");
                var dayIndex = formatItems.indexOf("dd");
                var yearIndex = formatItems.indexOf("yyyy");
                var month = parseInt(dateItems[monthIndex]);
                return month + "/" + dateItems[dayIndex]+"/"+dateItems[yearIndex];
            }
            function initSortObj(sortCols) {
                // set sorts
                if (sortCols) {
                    vm.sortObj = {};
                    sortCols.forEach(function (col) {
                        vm.sortObj.sortColumn = col.field;
                        vm.sortObj.sortDescending = col.sort.direction !== 'asc';
                    });
                }
            }

            //returns a deep copy of elements that are set to visible by default.
            function defaultColumns() {
                var cols = [];
                if (angular.isDefined(vm.columnDefs)) {
                    for (var i = 0; i < vm.columnDefs.length; i++) {
                        if (vm.columnDefs[i].visible) {
                            cols.push(vm.columnDefs[i].displayName);
                        }
                    }
                    cols = angular.copy(cols); // ?? why
                }
                return cols;
            }

            //export data from the grid
            function exportFunction() {

                if (this.dataExportFormat === 'csv') {
                    $scope.gridApi.exporter.csvExport(this.dataExportRows, this.dataExportColumns, this.dataExportFormat);
                } else if (this.dataExportFormat === 'pdf') {
                    $scope.gridApi.exporter.pdfExport(this.dataExportRows, this.dataExportColumns, this.dataExportFormat);
                };



            }

            //add more action to the actionlist
            function completeActionList(actionList) {
                if (!vm.hideActionButtons && angular.isDefined(actionList)) {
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
                    if (vm.excludeExport) return actionList;
                    actionList.push(
                    {
                        displayName: "EXPORT SELECTED",
                        action: exportFunction,
                        dataExportColumns: "all",
                        dataExportRows: dataExportRows,
                        dataExportFormat: "csv",
                        disabled: disabled
                    });
                    return actionList;
                };
            }


            function applySortStyles(grid, row, col, rowRenderIndex, colRenderIndex) {
                if (col.sort.direction === uiGridConstants.ASC || col.sort.direction === uiGridConstants.DESC) {
                    return 'certent-underline';
                }
                return '';
            }

            function saveToStorage(key, value) {
                vm.storage[key] = value;
            }

            function getFromStorage(key) {
                return vm.storage[key];
            }

            function removeFromStorage(key) {
                vm.storage[key] = null;
            }

            function getColumnDefs() {
                var columnDefs = [];
                var originalCols = vm.columnDefs;
                var sessionCols = getFromStorage("columnDefs");
                if (sessionCols && sessionCols.length > 0) {
                    for (var i = 0; i < sessionCols.length; i++) {
                        var sessionColumn = sessionCols[i];
                        for (var j = 0; j < originalCols.length; j++) {
                            var col = originalCols[j];
                            if (sessionColumn.displayName === col.displayName) {
                                col.visible = sessionColumn.visible;
                                columnDefs.push(col);
                                break;
                            }
                        }
                    }
                } else {
                    columnDefs = vm.columnDefs;
                }
                return columnDefs;
            }

            function findWithAttr(array, attr, value) {
                for (var i = 0; i < array.length; i += 1) {
                    if (array[i][attr] === value) {
                        return i;
                    }
                }
                return null;
            }

            function applyColumnSelection(selectedColumns, availableColumns) {
                var sortedDefs = [];
                var colLocations = [];
                selectedColumns.forEach(function(col) {
                    var defIndex = findWithAttr(vm.columnDefs, 'displayName', col);
                    var def = vm.columnDefs[defIndex];
                    def.visible = true;
                    sortedDefs.push(def);
                    colLocations.push(defIndex);
                });

                availableColumns.forEach(function (col) {
                    var defIndex = findWithAttr(vm.columnDefs, 'displayName', col);
                    var def = vm.columnDefs[defIndex];
                    def.visible = false;
                    sortedDefs.push(def);
                });
                vm.columnDefs = sortedDefs;
                vm.gridOptions.columnDefs = sortedDefs;
                //save columns changes to session.
                saveToStorage("columnDefs", sortedDefs);
                saveToStorage("selectedCols", selectedColumns);
                saveToStorage("availableCols", availableColumns);
                $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);
                $scope.clearFiltersForInvisibleColumns();
            }
            $scope.clearFiltersForInvisibleColumns = function () {
                var columns = $scope.gridApi.grid.columns;
                for(var i = 0; i < columns.length; i++) {
                    if (columns[i].enableFiltering && (!columns[i].visible)) {
                        if (columns[i].filters.length > 0)
                        {
                            for (var j = 0; j < columns[i].filters.length;  j++)
                            {
                                if (angular.isDefined(columns[i].filters[j].term)) {
                                    columns[i].filters[j].term = '';
                                }
                            }
                        }
                        
                    }
                }
            };

            // date filter functions
            function checkStart(term, value, row, column) {
                term = term.replace(/\\/g, "");
                var now = moment(value);
                if (column.cellFilter === "datetimeformat") {
                    term = convertDatetoProperFormat(term);
                    now = convertDatetoProperFormat(value);
                }
                if (!value) {
                    return false;
                }
                if (term) {
                    if (moment(term).isAfter(now, 'day')) return false;
                }
                return true;
            }

            function checkEnd(term, value, row, column) {
                term = term.replace(/\\/g, "");
                var now = moment(value);
                if (column.cellFilter === "datetimeformat") {
                    term = convertDatetoProperFormat(term);
                    now = convertDatetoProperFormat(value);
                }
                if (!value) {
                    return false;
                }
                if (term) {
                    if (moment(term).isBefore(now, 'day')) return false;;
                }
                return true;
            }

            function convertDatetoProperFormat(value) {

                var dateFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
                var formatLowerCase = dateFormat.toLowerCase();
                var formatItems = formatLowerCase.split("/");
                var dateItems = value.split("/");
                var monthIndex = formatItems.indexOf("mm");
                var dayIndex = formatItems.indexOf("dd");
                var yearIndex = formatItems.indexOf("yyyy");
                var month = parseInt(dateItems[monthIndex]);
                month--;
                var mydate = new Date(dateItems[yearIndex], month, dateItems[dayIndex]);
                return mydate;
                };

            function filterSelected(term, value, row, column) {
                var flag = false;
                if (term.length == 0) {
                    flag = true;
                }
                term.forEach(function(term) {
                    if (term && term.value && value && term.value.toLowerCase() == value.toLowerCase()) {
                        flag = true;
                    } 
                });
                return flag;
            }

            function applySessionFilters(grid) {
                var gridColumns = grid.columns;
                for (var key in vm.storage) {
                    if (vm.storage.hasOwnProperty(key)) {
                        if (key.endsWith("_filter")) {
                            var columnName = key.substring(0, key.length - "_filter".length);
                            //TODO: better not to use forEach() since we can't break it. The loop should break once displayName === columnName, use for loop instead (Charlie 2/23/17)
                            //TODO: Also, unnecessary number of checks when there is actually no filter item, should improve this 
                            gridColumns.forEach(function (col) {
                                var sessionFilters = getFromStorage(key);
                                
                                if (col.displayName == columnName && sessionFilters) {
                                    if (!vm.gridOptions.enableFiltering) {
                                        vm.gridOptions.enableFiltering = true;
                                    }
                                    vm.nothingIsFilteredWhenRender = false;
                                    col.filters = sessionFilters;

                                    if (col.filter.type === 'select') {
                                        col.filters[0].condition = filterSelected;
                                    }
                                }
                            });
                        }
                    }
                }
            }

            function clearSessionFilters(grid) {
                var gridColumns = grid.columns;
                for (var key in vm.storage) {
                    if (vm.storage.hasOwnProperty(key)) {
                        if (key.endsWith("_filter")) {
                            removeFromStorage(key);
                        }
                    }
                }
            }

            // doing this to make sure filter is configured at the end of the render
            // a better way to do is to modify the setVisibleRows function in ui-grid.js, but it maye be risky for now
            $scope.$watch(function () {
                return $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;
            },
                function (newVal, oldVal) {
                    var visibleRowsCount = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;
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

            $scope.$watch(function() {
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

        }

        return {
            restrict: 'EA',
            scope:
            {
                name: '@name',// name of the list page that appears in the upper left
                datasourcepromise: '=?datasourcepromise', // array of data that will be displayed in the grid. for static display. DO NOT USE WITH DATA PAGER.
                datapager: '&?datapager', // function to get a page of data. IF USED WITH STATICDATA, MUST BE VERY CAREFUL. 
                staticData: '=?staticdata', // optional static data. IF USED WITH DATAPAGER, MUST BE VERY CAREFUL. No recommend to use static data if data source promise can be used!! 
                actionlist: '=actionlist', // array of actions that can be done on this page. Key = display name, Value = function to fire
                columndefs: '=columndefs', // list of columns to initially be displayed in the grid
                detailrelativeurl: '=detailrelativeurl', // grid will use this as a base url for detail pages
                onclickfunc: '&?onclickfunc', // function to call on row click. the row will be passed in as a parameter. disabled detailrelativeurl if used
                onclickcolfunc: '&?onclickcolfunc', // cell specific function on click. the row and column field will be passed in as a parameter.
                pagesource: '=pagesource', // used to know where this directive is hosted off. TODO - don't do this and find a better way
                datatransformer: '&?datatransformer', // once grid resolves the data promise, this can optionally transform the data
                preventRowClick: '@?preventrowclick', // prevents the onclick on the entire row
                preventRowSelection: '@preventrowselection', // hides the selection boxes
                disableColumnChooser: '@disablecolumnchooser', // object containing things that should be local to the ui-grid scope
                appscopeprovider: '=?appscopeprovider', // optional link to an external scope
                enabledatepicker: '=?enabledatepicker', // optional date picker enabled
                selectedrows: '=?selectedrows', // optional selected rows
                spinnerstatus: '=?spinnerstatus', // optional spinner status boolean value
                hideActionButtons: '@?hideactionbuttons', // optional boolean value showing the action drop down
                totalAvailableRows: "=?totalavailablerows", // optional, number of available rows from the server, particularly used with dataPager + staticData or staticData alone 
                useGridAlert: "@?usegridalert", //optional, use it to prevent two alerts when two
                refreshAfterDelFn: "&?refreshafterdelfn", //optional, use it to call the refresh grid function after a delete action, or use $state.reload()
                callingDataPager: "&?callingdatapager", // optional, use it to call data pager as if refreshing the data without page reload
                rowSelectionLimit: "&?rowselectionlimit", // limit the number of rows that can be selected at a time to 1... it could be expanded later if we want to limit it to more than 1
                enableServerFiltering: '@?enableserverfiltering', // if true, allow server side filtering/sorting if over a certain record level
                serverSideFilterOptions: '=?serverfilterpromise', // mapping of column defs to fixed values to appear in a select filter type
                excludeexport: '@?excludeexport', // optional for excluding the export button
                enableCheckboxRemoved: '=?enablecheckboxremoved', // optional, if enabled, checkboxes on the rows will be removed by having an additional properity isCheckboxRemoved in row.entity, isCheckboxRemoved has to be added manually
                onfilterchangedfunc: '&?onfilterchangedfunc' // function to call on grid filter changed
            },
            controller: ['$scope', '$element', controller],
            controllerAs: 'vm',
            bindToController: true,
            template: '<div> '+ 
                '    <div class="title-bar"> '+
                '        <div class="container-fluid"> ' +
                '            <div class="row ui-grid-header-row-container"> ' +
                '                <div class="col-sm-9 pull-left row"> ' +
                '                    <!-- page name that will appear to the left of the records shown--> ' +
                '                    <div class="pull-left"> ' +
                '                        <h1>{{vm.pagename}}</h1> ' +
                '                    </div> ' +
                '                    <!-- record count for all / filtered --> ' +
                '                    <div class="pull-left col-sm-3"> ' +
                '                        <select class="form-control input-sm filter-picker" ng-model="vm.filterPicker" ng-change="updateFilters()" ng-class="{filtered: vm.filterStatus.filtered}"> ' +
                '                            <option ng-show="!vm.filteredFromSessionFilters" value="all">All ({{vm.totalUnfilteredRecords}})</option> ' +
                '                            <option ng-show="vm.gridOptions.enableFiltering && !vm.filteredFromSessionFilters" value="filtered">Filtered ({{vm.filteredRows}})</option> ' +
                '                            <option ng-if="vm.filteredFromSessionFilters" value="participants">Selected Participants ({{vm.filterCountFromSessionStorage}})</option> ' +
                '                        </select> ' +
                '                    </div> ' +
                '                    <!-- custom column selector --> ' +
                '                    <div class="col-sm-2 ui-grid-data-controls pull-left"> ' +
                '                        <div class="row"> ' +
                '                            <div class="col-sm-5 icon-custom-cols-background" ng-if="!vm.disableColumnChooser"> ' +
                '                                <span class="pull-left icon icon-sm icon-custom-cols" ng-click="vm.showCustomColumns()"></span> ' +
                '                            </div> ' +
                '                            <div class="col-sm-2" ng-if="!vm.disableColumnChooser">&nbsp;</div> ' +
                '                        </div> ' +
                '                    </div> ' +
                '                    <!-- previous date input field--> ' +
                '                    <div class="col-sm-4 pull-left" ng-if="vm.enableDatePicker"> ' +
                '                        <div class="row"> ' +
                '                            <div class="col-sm-8"> ' +
                '                                <date-picker-input date-model="vm.currentSelectedDate" focus-out="vm.searchPreviousDate(vm.currentSelectedDate)" is-disabled="vm.gridSpinner.active"></date-picker-input> ' +
                '                            </div> ' +
                '                        </div>                         ' +
                '                    </div> ' +
                '                </div> ' +
                '                <div ng-if="ctrl.showErrorMsg==true" class="col-sm-7 ng-cloak"> ' +
                '                    <div class="alert alert-danger" role="alert"> ' +
                '                        <span class="glyphicon glyphicon-exclamation-sign" aria-hidden="true"></span> ' +
                '                        <span class="sr-only">Error:</span> ' +
                '                        Error Encountered: {{vm.errorMsg}} ' +
                '                    </div> ' +
                '                </div> ' +
                '                <!-- actions --> ' +
                '                <actions-dropdown ng-if="!vm.hideActionButtons" action-list="vm.actions" action-menu-name="ACTIONS" btn-sz-class="btn-lg"></actions-dropdown> ' +
                '            </div> ' +
                '            <div ng-if="vm.useGridAlert" class="col-sm-6 col-sm-offset-3"> ' +
                '                <form-alert class="borderless"></form-alert> ' +
                '            </div> ' +
                '        </div> ' +
                '    </div> ' +
                '    <div class="ui-grid-container"> ' +
                '        <div class="row"> ' +
                '            <div class="col-sm-12"> ' +
                '                <treasure-overlay-spinner active="vm.gridSpinner.active"> ' +
                '                    <div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-move-columns ui-grid-exporter ui-grid-infinite-scroll ui-grid-resize-columns class="custom-grid"></div> ' +
                '                </treasure-overlay-spinner> ' +
                '            </div> ' +
                '        </div> ' +
                '    </div> ' +
                '    <script type="text/ng-template" id="ui-grid/uiGridHeaderCell"> ' +
                '        <div role="columnheader" ' +
                '             ng-class="{ \'sortable\': sortable }" ' +
                    '             ui-grid-one-bind-aria-labelledby-grid="col.uid + \'-header-text\' + col.uid + \'-sortdir-text\'" '+
                        '             aria-sort="{{col.sort.direction == asc ? \'ascending\' : ( col.sort.direction == desc ? \'descending\' : (!col.sort.direction ? \'none\' : \'other\'))}}"> ' +
                            '            <div role="button" ' +
                            '                 tabindex="0" ' +
                            '                 class="ui-grid-cell-contents ui-grid-header-cell-primary-focus" ' +
                            '                 col-index="renderIndex" ' +
                            '                 title="TOOLTIP"> ' +
                            '                <span class="ui-grid-header-cell-label" ' +
                            '                      ui-grid-one-bind-id-grid="col.uid + \'-header-text\'"> '+
                                '                    {{ col.displayName CUSTOM_FILTERS }} ' +
                                '                </span> ' +
                                '                <span ui-grid-one-bind-id-grid="col.uid + \'-sortdir-text\'" '+
                                    '                      ui-grid-visible="col.sort.direction" ' +
                                    '                      aria-label="{{getSortDirectionAriaLabel()}}"> ' +
                                    '                    <i ng-class="{ \'ui-grid-icon-up-dir\': col.sort.direction == asc, \'ui-grid-icon-down-dir\': col.sort.direction == desc, \'ui-grid-icon-blank\': !col.sort.direction }" '+
                                        '                       title="{{isSortPriorityVisible() ? i18n.headerCell.priority + \' \' + ( col.sort.priority + 1 )  : null}}" '+
                                            '                       aria-hidden="true"> ' +
                                            '                    </i> ' +
                                            '                    <sub ui-grid-visible="isSortPriorityVisible()" ' +
                                            '                         class="ui-grid-sort-priority-number"> ' +
                                            '                        {{col.sort.priority + 1}} ' +
                                            '                    </sub> ' +
                                            '                </span> ' +
                                            '            </div> ' +
                                            '            <div role="button" ' +
                                            '                 tabindex="0" ' +
                                            '                 ui-grid-one-bind-id-grid="col.uid + \'-menu-button\'" '+
                                                '                 class="ui-grid-column-menu-button" ' +
                                                '                 ng-if="grid.options.enableColumnMenus && !col.isRowHeader  && col.colDef.enableColumnMenu !== false" ' +
                                                '                 ng-click="toggleMenu($event)" ' +
                                                '                 ng-class="{\'ui-grid-column-menu-button-last-col\': isLastCol}" '+
                                                    '                 ui-grid-one-bind-aria-label="i18n.headerCell.aria.columnMenuButtonLabel" ' +
                                                    '                 aria-haspopup="true"> ' +
                                                    '                <i class="ui-grid-icon-angle-down" ' +
                                                    '                   aria-hidden="true"> ' +
                                                    '                    &nbsp; ' +
                                                    '                </i> ' +
                                                    '            </div> ' +
                                                    '            <div ui-grid-filter ng-hide="col.colDef.filteringDisabled === true"></div> ' +
                                                    '        </div> ' +
                                                    '    </script> ' +
                                                    '    <script type="text/ng-template" id="ui-grid/ui-grid-filter"> ' +
                                                    '        <div class="ui-grid-filter-container" ' +
                                                    '             ng-repeat="colFilter in col.filters" ' +
                                                    '             ng-class="{\'ui-grid-filter-cancel-button-hidden\' : colFilter.disableCancelFilterButton === true }"> '+
                                                        '            <div ng-if="colFilter.type !== \'select\'"> ' +
                                                            '                <input type="text" ' +
                                                            '                       class="ui-grid-filter-input ui-grid-filter-input-{{$index}}" ' +
                                                            '                       ng-model="colFilter.term" ' +
                                                            '                       ng-attr-placeholder="{{colFilter.placeholder || \'\'}}" '+
                                                                '                       aria-label="{{colFilter.ariaLabel || aria.defaultFilterLabel}}" /> ' +
                                                                '                <div role="button" ' +
                                                                '                     class="ui-grid-filter-button" ' +
                                                                '                     ng-click="removeFilter(colFilter, $index)" ' +
                                                                '                     ng-if="!colFilter.disableCancelFilterButton" ' +
                                                                '                     ng-disabled="colFilter.term === undefined || colFilter.term === null || colFilter.term === \'\'" '+
                                                                    '                     ng-show="colFilter.term !== undefined && colFilter.term !== null && colFilter.term !== \'\'"> '+
                                                                        '                    <i class="ui-grid-icon-cancel" ' +
                                                                        '                       ui-grid-one-bind-aria-label="aria.removeFilter"> ' +
                                                                        '                        &nbsp; ' +
                                                                        '                    </i> ' +
                                                                        '                </div> ' +
                                                                        '            </div> ' +
                                                                        '            <div ng-if="colFilter.type === \'select\'"> ' +
                                                                            '                <multiselect class="multiselect" ng-model="colFilter.term" ' +
                                                                            '                             options="option.value as option.id for option in colFilter.selectOptions" ' +
                                                                            '                             header="-- SELECT --" selected-header="options selected" multiple="true" complex-models="true" ' +
                                                                            '                             enable-filter="true" filter-placeholder="select..."> ' +
                                                                            '                </multiselect> ' +
                                                                            '            </div> ' +
                                                                            '        </div> ' +
                                                                            '    </script> ' +
                                                                            '</div> '
        }
    }

})();