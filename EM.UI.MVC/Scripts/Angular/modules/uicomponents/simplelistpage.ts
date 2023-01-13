module uic {

    const controller = ($timeout: ng.ITimeoutService, uiGridConstants: uiGrid.IUiGridConstants, $scope: any): void => {

            //const vm = this;
            const vm = $scope.vm;

            vm.$onInit = (): void => {

                vm.gridOptions = $scope.options;

                vm.enableCheckboxRemoved = $scope.enableCheckboxRemoved;
                vm.noRowClick = $scope.noRowClick;
                vm.refreshAfterDelFn = $scope.refreshAfterDelFn;
                vm.saveChangesFn = $scope.saveChangesFn;
                vm.selectRows = $scope.selectRows;
                vm.gridOptions.selectionRowHeaderWidth = 80;
                vm.gridOptions.rowHeight = 40;
                vm.gridOptions.enableRowSelection = true;
                vm.gridOptions.enableSelectAll = true;
                vm.gridOptions.enableFiltering = true;

                vm.gridOptions.exporterFieldCallback = function(grid, row, col, value) {
                    if (col.colDef.type === "date") {
                        return value.formatMMDDYYYY();
                    }
                    return value;
                }

                vm.rowActionFn = $scope.rowActionFn;

                vm.gridOptions.columnDefs.forEach(function(columnDef) {
                    if (!columnDef.cellTemplate && columnDef.enableCellEdit && vm.gridOptions.enableCellEditOnFocus) {
                        columnDef
                            .cellTemplate =
                            "<div class=\"ui-grid-cell-contents ui-grid-cellNav \"ng-mouseenter=\"hover = true\" ng-mouseleave=\"hover = false\" title=\"TOOLTIP\"> {{COL_FIELD CUSTOM_FILTERS}} " +
                            "<a class=\"btn btn-small\"  \"ng-mouseenter=\"hover = true\"  ng-style=\"hover ? {display: 'inline', color: '#278838'} : {display: 'none'}\">" +
                            "Edit" +
                            "</a>" +
                            "</div>";
                    }

                    if (columnDef.filter && columnDef.filter.type === 'select') {
                        columnDef.filter = {
                            type: uiGridConstants.filter.SELECT,
                            condition: filterSelected
                        }
                        columnDef.filterHeaderTemplate =
                            "<div class=\"ui-grid-filter-container\" ng-style=\"col.extraStyle\" ng-repeat=\"colFilter in col.filters\" ng-class=\"{'ui-grid-filter-cancel-button-hidden' : colFilter.disableCancelFilterButton === true }\"><div ng-if=\"colFilter.type !== 'select'\"><input type=\"text\" class=\"ui-grid-filter-input ui-grid-filter-input-{{$index}}\" ng-model=\"colFilter.term\" ng-attr-placeholder=\"{{colFilter.placeholder || ''}}\" aria-label=\"{{colFilter.ariaLabel || aria.defaultFilterLabel}}\"><div role=\"button\" class=\"ui-grid-filter-button\" ng-click=\"removeFilter(colFilter, $index)\" ng-if=\"!colFilter.disableCancelFilterButton\" ng-disabled=\"colFilter.term === undefined || colFilter.term === null || colFilter.term === ''\" ng-show=\"colFilter.term !== undefined && colFilter.term !== null && colFilter.term !== ''\"><i class=\"ui-grid-icon-cancel\" ui-grid-one-bind-aria-label=\"aria.removeFilter\">&nbsp;</i></div></div><div ng-if=\"colFilter.type === 'select'\"><select class=\"ui-grid-filter-select ui-grid-filter-input-{{$index}}\" ng-model=\"colFilter.term\" ng-show=\"colFilter.selectOptions.length > 0\" ng-attr-placeholder=\"{{colFilter.placeholder || aria.defaultFilterLabel}}\" aria-label=\"{{colFilter.ariaLabel || ''}}\" ng-options=\"option.value as option.label for option in colFilter.selectOptions\"><option value=\"\"></option></select><div role=\"button\" class=\"ui-grid-filter-button-select\" ng-click=\"removeFilter(colFilter, $index)\" ng-if=\"!colFilter.disableCancelFilterButton\" ng-disabled=\"colFilter.term === undefined || colFilter.term === null || colFilter.term === ''\" ng-show=\"colFilter.term !== undefined && colFilter.term != null\"><i class=\"ui-grid-icon-cancel\" ui-grid-one-bind-aria-label=\"aria.removeFilter\">&nbsp;</i></div></div></div>"
                    }
                    // if the column def is a date, add the specific date style filters
                    if (angular.isDefined(columnDef.type)) {
                        if (columnDef.type === 'date') {
                            columnDef.filterHeaderTemplate =
                                '<div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"  type="text" ng-model="col.filters[1].term"/></div>';
                            columnDef.filters = [{ condition: checkStart }, { condition: checkEnd }];
                        }
                    }
                });

                vm.selectRowsFn = (data: any[]) => {
                    $scope.gridApi.grid.modifyRows($scope.vm.gridOptions.data);
                    data.forEach(d => $scope.gridApi.selection.selectRow(d));
                };

                if (angular.isDefined(vm.selectRows)) {
                    vm.selectRows({ fn: vm.selectRowsFn });
                }

                if ($scope.dirFunctionExporter) {
                    vm.dirFunctionExporter.exportSelected = function() {
                        $scope.gridApi.exporter.csvExport("selected", "all", "csv");
                    }
                }

                if (!vm.noRowClick) {
                    vm.gridOptions.rowTemplate =
                        "<div ng-click=\"grid.appScope.onClick(row, $event)\" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
                        "class=\"ui-grid-cell\" " +
                        "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" " +
                        "ui-grid-cell >" +
                        "</div>";
                }

                if (vm.enableCheckboxRemoved) {
                    if (angular.isUndefined(vm.gridOptions.rowTemplate)) {
                        vm.gridOptions.rowTemplate =
                            "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
                            "class=\"ui-grid-cell\" " +
                            "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" " +
                            "ui-grid-cell >" +
                            "</div>";
                    } else {
                        vm.gridOptions.rowTemplate = vm.gridOptions.rowTemplate.replace(
                            "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ",
                            "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" ");
                    }
                }


                if (!$scope.gridClass) {
                    vm.gridClass = 'accounting-grid';
                } else {
                    vm.gridClass = $scope.gridClass;
                }

                vm.selectedRows = $scope.selectedRows;

                if (angular.isUndefined(vm.selectedRows)) {
                    vm.selectedRows = [];

                    vm.gridOptions.onRegisterApi = function(gridApi) {
                        $scope.gridApi = gridApi;
                        if (gridApi.edit) {
                            gridApi.edit.on.afterCellEdit($scope,
                                function(rowEntity, colDef, newValue, oldValue) {
                                    //FIXME: temporarily using timeout get the correct validation status
                                    //open issue: https://github.com/angular-ui/ui-grid/issues/5577#issuecomment-237414060
                                    $timeout(function() {
                                            if (!$scope.gridApi.validate.isInvalid(rowEntity, colDef)) {
                                                vm.saveChangesFn(rowEntity, oldValue, colDef);
                                            };
                                        },
                                        0);
                                });
                        }
                        // if enableCheckboxRemoved is true, make sure to logically add isCheckboxRemoved propertiy to the data object.
                        if (vm.enableCheckboxRemoved) {
                            vm.gridOptions.isRowSelectable = function(row) {
                                if (row.entity.isCheckboxRemoved) {
                                    return false;
                                } else {
                                    return true;
                                }
                            };
                            $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
                        }

                        gridApi.selection.on.rowSelectionChanged($scope,
                            function() {
                                vm.selectedRows = gridApi.selection.getSelectedRows();
                            });
                        gridApi.selection.on.rowSelectionChangedBatch($scope,
                            function() {
                                vm.selectedRows = gridApi.selection.getSelectedRows();
                            });
                        // load values for select type filters
                        $scope.gridApi.core.on.rowsRendered($scope,
                            function() {
                                var grid = this.grid;
                                var gridCols = grid.columns;
                                var i = 0;
                                if (vm.gridOptions.enableRowHeaderSelection) {
                                    i = 1;
                                }
                                for (i; i < gridCols.length; i++) {
                                    var column = gridCols[i];
                                    if (column.filters[0].type === 'select') {
                                        var columnData = [];
                                        grid.rows.forEach(function(row, index) {
                                            var cellValue = grid.getCellDisplayValue(row, column);
                                            if (columnData.indexOf(cellValue) < 0 && cellValue != null) {
                                                columnData.push(grid.getCellDisplayValue(row, column));
                                            }
                                        });
                                        var selectOptions = [];
                                        columnData.forEach(function(value, index) {
                                            selectOptions.push({
                                                value: value,
                                                label: value
                                            });
                                        });
                                        column.filter.selectOptions = selectOptions.sort(function(a, b) {
                                            if (a.label > b.label) {
                                                return 1;
                                            } else if (a.label < b.label) {
                                                return -1;
                                            }
                                            return 0;
                                        });
                                    }
                                }
                            });
                    };

                }

                if (angular.isDefined(vm.refreshAfterDelFn)) {
                    vm.refreshAfterDelFn({ theDirFn: vm.refreshAfterDelDirFn });
                }
            }

            $scope.onClick = function(row, $event) {
                if (angular.isDefined(vm.rowActionFn)) {
                    vm.rowActionFn()(row.entity);
                }
            };


            vm.refreshAfterDelDirFn = function() {

                var lookUpTable = {};
                var updatedData = [];

                vm.selectedRows.forEach(function(row) {
                    lookUpTable[row.id] = true;
                });

                vm.gridOptions.data.forEach(function(row) {

                    if (!lookUpTable[row.id]) {
                        updatedData.push(row);
                    }
                });

                vm.selectedRows = [];
                vm.gridOptions.data = updatedData;
                $scope.gridApi.selection.clearSelectedRows();
            }


            function filterSelected(term, value, row, column) {
                return term === value;
            };

            // date filter functions
            function checkStart(term, value, row, column) {
                term = term.replace(/\\/g, "");
                var now = moment(value);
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
                if (!value) {
                    return false;
                }
                if (term) {
                    if (moment(term).isBefore(now, 'day')) return false;;
                }
                return true;
            }
        };

    uicModule.directive("simpleListPage",
        (): ng.IDirective<ng.IScope> => {
            return {
                restrict: 'EA',
                scope: {
                    options: "=options",
                    saveChangesFn: "=?savechanges",
                    selectedRows: "=?selected",
                    rowActionFn: "&?rowactionfn",
                    gridClass: "@?gridClass",
                    refreshAfterDelFn: "&?refreshafterdelfn",
                    noRowClick: "@?norowclick", // optional whether to use clickable row template. Default to false
                    enableCheckboxRemoved:
                        '=?enablecheckboxremoved', // optional, if enabled, checkboxes on the rows will be removed by having an additional properity isCheckboxRemoved in row.entity, isCheckboxRemoved has to be added manually
                    dirFunctionExporter:
                        "=?dirfunctionexporter", // use this export the directive functions to controller
                    selectRows: "&?selectRows" //use this to select rows by data object
                },
                controller: ["$timeout", "uiGridConstants", "$scope", controller],
                controllerAs: 'vm',
                template: (element, attrs) => {
                    if (attrs.rowclick === "enabled") { // why check this? We don't need this.
                        return '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-validate ui-grid-exporter class="vm.gridClass"</div>';
                    } else if (attrs.noedit === "true") { // added this because no edit is allowed
                        return '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-exporter class="vm.gridClass"></div>';
                    }
                    return '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-cellnav ui-grid-validate ui-grid-exporter  ng-class="{{vm.gridClass}}"></div>';
                }
            }
        }
    );

    //angular.module("uic").directive("simpleListPage", dirFn);

    //dirFn.$inject = ["$timeout", "uiGridConstants"];
    //function dirFn($timeout, uiGridConstants) {

    //    var controller = function ($scope) {

    //        const vm = this;

    //        this.$onInit = () : void => {

    //            this.gridOptions = this.options;

    //            vm.enableCheckboxRemoved = this.enableCheckboxRemoved;
    //            vm.noRowClick = this.noRowClick;
    //            vm.saveChangesFn = this.saveChangesFn;
    //            vm.gridOptions.selectionRowHeaderWidth = 80;
    //            vm.gridOptions.rowHeight = 40;
    //            vm.gridOptions.enableRowSelection = true;
    //            vm.gridOptions.enableSelectAll = true;
    //            vm.gridOptions.enableFiltering = true;
    //            vm.gridOptions.exporterFieldCallback = function (grid, row, col, value) {
    //                if (col.colDef.type === "date") {
    //                    return value.formatMMDDYYYY();
    //                }
    //                return value;
    //            }
    //            vm.rowActionFn = this.rowActionFn;
    //            vm.gridOptions.columnDefs.forEach(function (columnDef) {
    //                if (!columnDef.cellTemplate && columnDef.enableCellEdit && vm.gridOptions.enableCellEditOnFocus) {
    //                    columnDef
    //                        .cellTemplate =
    //                        "<div class=\"ui-grid-cell-contents ui-grid-cellNav \"ng-mouseenter=\"hover = true\" ng-mouseleave=\"hover = false\" title=\"TOOLTIP\"> {{COL_FIELD CUSTOM_FILTERS}} " +
    //                        "<a class=\"btn btn-small\"  \"ng-mouseenter=\"hover = true\"  ng-style=\"hover ? {display: 'inline', color: '#278838'} : {display: 'none'}\">" +
    //                        "Edit" +
    //                        "</a>" +
    //                        "</div>";
    //                }

    //                if (columnDef.filter && columnDef.filter.type === 'select') {
    //                    columnDef.filter = {
    //                        type: uiGridConstants.filter.SELECT,
    //                        condition: filterSelected
    //                    }
    //                    columnDef.filterHeaderTemplate = 
    //                        "<div class=\"ui-grid-filter-container\" ng-style=\"col.extraStyle\" ng-repeat=\"colFilter in col.filters\" ng-class=\"{'ui-grid-filter-cancel-button-hidden' : colFilter.disableCancelFilterButton === true }\"><div ng-if=\"colFilter.type !== 'select'\"><input type=\"text\" class=\"ui-grid-filter-input ui-grid-filter-input-{{$index}}\" ng-model=\"colFilter.term\" ng-attr-placeholder=\"{{colFilter.placeholder || ''}}\" aria-label=\"{{colFilter.ariaLabel || aria.defaultFilterLabel}}\"><div role=\"button\" class=\"ui-grid-filter-button\" ng-click=\"removeFilter(colFilter, $index)\" ng-if=\"!colFilter.disableCancelFilterButton\" ng-disabled=\"colFilter.term === undefined || colFilter.term === null || colFilter.term === ''\" ng-show=\"colFilter.term !== undefined && colFilter.term !== null && colFilter.term !== ''\"><i class=\"ui-grid-icon-cancel\" ui-grid-one-bind-aria-label=\"aria.removeFilter\">&nbsp;</i></div></div><div ng-if=\"colFilter.type === 'select'\"><select class=\"ui-grid-filter-select ui-grid-filter-input-{{$index}}\" ng-model=\"colFilter.term\" ng-show=\"colFilter.selectOptions.length > 0\" ng-attr-placeholder=\"{{colFilter.placeholder || aria.defaultFilterLabel}}\" aria-label=\"{{colFilter.ariaLabel || ''}}\" ng-options=\"option.value as option.label for option in colFilter.selectOptions\"><option value=\"\"></option></select><div role=\"button\" class=\"ui-grid-filter-button-select\" ng-click=\"removeFilter(colFilter, $index)\" ng-if=\"!colFilter.disableCancelFilterButton\" ng-disabled=\"colFilter.term === undefined || colFilter.term === null || colFilter.term === ''\" ng-show=\"colFilter.term !== undefined && colFilter.term != null\"><i class=\"ui-grid-icon-cancel\" ui-grid-one-bind-aria-label=\"aria.removeFilter\">&nbsp;</i></div></div></div>"
    //                }
    //                // if the column def is a date, add the specific date style filters
    //                if (angular.isDefined(columnDef.type)) {
    //                    if (columnDef.type === 'date') {
    //                        columnDef.filterHeaderTemplate = '<div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"  type="text" ng-model="col.filters[1].term"/></div>';
    //                        columnDef.filters = [{ condition: checkStart }, { condition: checkEnd }];
    //                    }
    //                }
    //            });
    //            vm.selectRowsFn = (data: any[]) => {
    //                $scope.gridApi.grid.modifyRows($scope.vm.gridOptions.data);
    //                data.forEach(d => $scope.gridApi.selection.selectRow(d));
    //            };
    //            if (angular.isDefined(this.selectRows)) {
    //                vm.selectRows({ fn: vm.selectRowsFn });
    //            }

    //            if (this.dirFunctionExporter) {
    //                vm.dirFunctionExporter.exportSelected = function () {
    //                    $scope.gridApi.exporter.csvExport("selected", "all", "csv");
    //                }
    //            }

    //            if (!vm.noRowClick) {
    //                vm.gridOptions.rowTemplate =
    //                    "<div ng-click=\"grid.appScope.onClick(row, $event)\" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
    //                    "class=\"ui-grid-cell\" " +
    //                    "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" " +
    //                    "ui-grid-cell >" +
    //                    "</div>";
    //            }

    //            if (vm.enableCheckboxRemoved) {
    //                if (angular.isUndefined(vm.gridOptions.rowTemplate)) {
    //                    vm.gridOptions.rowTemplate =
    //                        "<div ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
    //                        "class=\"ui-grid-cell\" " +
    //                        "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" " +
    //                        "ui-grid-cell >" +
    //                        "</div>";
    //                } else {
    //                    vm.gridOptions.rowTemplate = vm.gridOptions.rowTemplate.replace("ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\" ",
    //                        "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" ");
    //                }
    //            }
    //            }


    //            if (!this.gridClass) {
    //                vm.gridClass = 'accounting-grid';
    //            } else {
    //                vm.gridClass = this.gridClass;
    //            }

    //            vm.selectedRows = this.selectedRows;
    //            if (angular.isUndefined(vm.selectedRows)) {
    //                vm.selectedRows = [];

    //                vm.gridOptions.onRegisterApi = function(gridApi) {
    //                    $scope.gridApi = gridApi;
    //                    if (gridApi.edit) {
    //                        gridApi.edit.on.afterCellEdit($scope,
    //                       function (rowEntity, colDef, newValue, oldValue) {
    //                           //FIXME: temporarily using timeout get the correct validation status
    //                           //open issue: https://github.com/angular-ui/ui-grid/issues/5577#issuecomment-237414060
    //                           $timeout(function () {
    //                               if (!$scope.gridApi.validate.isInvalid(rowEntity, colDef)) {
    //                                   vm.saveChangesFn(rowEntity, oldValue, colDef);
    //                               };
    //                           },
    //                               0);
    //                       });
    //                    }
    //                    // if enableCheckboxRemoved is true, make sure to logically add isCheckboxRemoved propertiy to the data object.
    //                    if (vm.enableCheckboxRemoved) {
    //                        vm.gridOptions.isRowSelectable = function (row) {
    //                            if (row.entity.isCheckboxRemoved) {
    //                                return false;
    //                            } else {
    //                                return true;
    //                            }
    //                        };
    //                        $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
    //                    }

    //                    gridApi.selection.on.rowSelectionChanged($scope,
    //                        function() {
    //                            vm.selectedRows = gridApi.selection.getSelectedRows();
    //                        });
    //                    gridApi.selection.on.rowSelectionChangedBatch($scope,
    //                        function() {
    //                            vm.selectedRows = gridApi.selection.getSelectedRows();
    //                        });
    //                    // load values for select type filters
    //                    $scope.gridApi.core.on.rowsRendered($scope,
    //                        function() {
    //                            var grid = this.grid;
    //                            var gridCols = grid.columns;
    //                            var i = 0;
    //                            if (vm.gridOptions.enableRowHeaderSelection) {
    //                                i = 1;
    //                            }
    //                            for (i; i < gridCols.length; i++) {
    //                                var column = gridCols[i];
    //                                if (column.filters[0].type === 'select') {
    //                                    var columnData = [];
    //                                    grid.rows.forEach(function(row, index) {
    //                                        var cellValue = grid.getCellDisplayValue(row, column);
    //                                        if (columnData.indexOf(cellValue) < 0 && cellValue != null) {
    //                                            columnData.push(grid.getCellDisplayValue(row, column));
    //                                        }
    //                                    });
    //                                    var selectOptions = [];
    //                                    columnData.forEach(function(value, index) {
    //                                        selectOptions.push({
    //                                            value: value,
    //                                            label: value
    //                                        });
    //                                    });
    //                                    column.filter.selectOptions = selectOptions.sort(function(a, b) {
    //                                        if (a.label > b.label) {
    //                                            return 1;
    //                                        } else if (a.label < b.label) {
    //                                            return -1;
    //                                        }
    //                                        return 0;
    //                                    });
    //                                }
    //                            }
    //                        });
    //                };

    //            };


    //        $scope.onClick = function (row, $event) {
    //            if (angular.isDefined(vm.rowActionFn)) {
    //                vm.rowActionFn()(row.entity);
    //            }
    //        };


    //        vm.refreshAfterDelDirFn = function () {

    //            var lookUpTable = {};
    //            var updatedData = [];

    //            vm.selectedRows.forEach(function (row) {
    //                lookUpTable[row.id] = true;
    //            });

    //            vm.gridOptions.data.forEach(function (row) {

    //                if (!lookUpTable[row.id]) {
    //                    updatedData.push(row);
    //                }
    //            });

    //            vm.selectedRows = [];
    //            vm.gridOptions.data = updatedData;
    //            $scope.gridApi.selection.clearSelectedRows();
    //        }

    //        if (angular.isDefined(this.refreshAfterDelFn)) {
    //            vm.refreshAfterDelFn({ theDirFn: vm.refreshAfterDelDirFn });
    //        }

    //        function filterSelected(term, value, row, column) {
    //            return term === value;
    //        };
    //        // date filter functions
    //        function checkStart(term, value, row, column) {
    //            term = term.replace(/\\/g, "");
    //            var now = moment(value);
    //            if (!value) {
    //                return false;
    //            }
    //            if (term) {
    //                if (moment(term).isAfter(now, 'day')) return false;
    //            }
    //            return true;
    //        }

    //        function checkEnd(term, value, row, column) {
    //            term = term.replace(/\\/g, "");
    //            var now = moment(value);
    //            if (!value) {
    //                return false;
    //            }
    //            if (term) {
    //                if (moment(term).isBefore(now, 'day')) return false;;
    //            }
    //            return true;
    //        }
    //    }

    //    return {
    //        restrict: 'EA',
    //        scope: {
    //            options: "=options",
    //            saveChangesFn: "=?savechanges",
    //            selectedRows: "=?selected",
    //            rowActionFn: "&?rowactionfn",
    //            gridClass: "@?gridClass",
    //            refreshAfterDelFn: "&?refreshafterdelfn",
    //            noRowClick: "@?norowclick", // optional whether to use clickable row template. Default to false
    //            enableCheckboxRemoved: '=?enablecheckboxremoved', // optional, if enabled, checkboxes on the rows will be removed by having an additional properity isCheckboxRemoved in row.entity, isCheckboxRemoved has to be added manually
    //            dirFunctionExporter: "=?dirfunctionexporter", // use this export the directive functions to controller
    //            selectRows: "&?selectRows"  //use this to select rows by data object
    //        },
    //        controller: ["$scope", controller],
    //        controllerAs: 'vm',
    //        bindToController: true,

    //        template: function (element, attrs) {
    //            if (attrs.rowclick === "enabled") { // why check this? We don't need this.
    //                return '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-validate ui-grid-exporter class="vm.gridClass"</div>';
    //            } else if (attrs.noedit === "true") { // added this because no edit is allowed
    //                return '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-exporter class="vm.gridClass"></div>';
    //            }
    //            return '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-cellnav ui-grid-validate ui-grid-exporter  ng-class="{{vm.gridClass}}"></div>';

    //        }
    //    }
    //}
}
