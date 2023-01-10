(function() {
    angular.module("settings.accounting").directive("accountingList", dirFn);

    dirFn.$inject = ["$timeout", "uiGridConstants", "$localStorage"];
    function dirFn($timeout, uiGridConstants, $localStorage) {
        
        var controller = function ($scope) {
            this.$onInit = () => {
                var vm = this;
                if (this.gridHeightStyle) {
                    vm.gridHeightStyle = this.gridHeightStyle;
                }
                vm.saveChangesFn = this.saveChangesFn;
                vm.gridOptions = this.options;
                vm.gridOptions.selectionRowHeaderWidth = 80;
                vm.gridOptions.rowHeight = 40;
                vm.gridOptions.enableRowSelection = true;
                vm.gridOptions.enableSelectAll = true;
                vm.gridOptions.enableFiltering = true;
                //vm.gridOptions.enableCellEditOnFocus = true;
                vm.gridOptions.exporterFieldCallback = function (grid, row, col, value) {
                    if (col.colDef.type === "date") {
                        return value.formatMMDDYYYY();
                    }
                    return value;
                }
                vm.onclickfunc = this.onclickfunc;
                vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

                // wire up the link to the detail page
                $scope.onClick = function (row) {
                    if (angular.isDefined(vm.onclickfunc) && vm.gridOptions.allowRowClick) {
                        vm.onclickfunc()(row.entity);
                    }
                }
                $scope.rowActionFn = this.rowActionFn;

                if (vm.gridOptions.allowRowClick) {
                    vm.gridOptions.rowTemplate =
                        "<div ng-click=\"grid.appScope.onClick(row, $event)\" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
                        "class=\"ui-grid-cell\"" +
                        "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\"" +
                        "ui-grid-cell >" +
                        "</div>";
                }

                if (vm.gridOptions.allowCheckboxRemoval) {
                    vm.gridOptions.rowTemplate =
                        "<div ng-click=\"grid.appScope.onClick(row, $event)\" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
                        "class=\"ui-grid-cell\"" +
                        "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\"" +
                        "ui-grid-cell >" +
                        "</div>";
                }

                vm.gridOptions.init = function (grid, $scope) {
                    setTimeout(function () {
                        $scope.gridOptions.$gridServices.DomUtilityService.RebuildGrid(
                            $scope.gridOptions.$gridScope,
                            $scope.gridOptions.ngGrid
                        );
                    }, 1000);
                }

                //$scope.cellEdit = function(event) {
                //    var inputElm = event.target.parentElement;
                //    var clickEvent  = document.createEvent('MouseEvents');
                //    clickEvent.initEvent ('dblclick', true, true);
                //    inputElm.dispatchEvent(clickEvent);
                //}

                vm.gridOptions.columnDefs.forEach(function (columnDef) {
                    if (!columnDef.minWidth) {
                        columnDef.minWidth = 200;
                    }
                    columnDef.maxWidth = 10000;
                    columnDef.enableCellEdit = columnDef.enableCellEdit && vm.safeForReadOnly;
                    if (!columnDef.cellTemplate && columnDef.enableCellEdit) {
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
                    }// if the column def is a date, add the specific date style filters
                    if (angular.isDefined(columnDef.type)) {
                        if (columnDef.type === 'date') {
                            columnDef.filterHeaderTemplate = '<div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"  type="text" ng-model="col.filters[1].term"/></div>';
                            columnDef.filters = [{ condition: checkStart }, { condition: checkEnd }];
                        }
                    }
                });


                vm.gridOptions.onRegisterApi = function (gridApi) {
                    $scope.gridApi = gridApi;

                    if (vm.gridOptions.allowCheckboxRemoval) {
                        vm.gridOptions.isRowSelectable = function (row) {
                            return !row.entity.isCheckboxRemoved;
                        };
                        $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
                    }

                    gridApi.edit.on.afterCellEdit($scope,
                        function (rowEntity, colDef, newValue, oldValue) {
                            //FIXME: temporarily using timeout get the correct validation status
                            //open issue: https://github.com/angular-ui/ui-grid/issues/5577#issuecomment-237414060
                            $timeout(function () {
                                if (!$scope.gridApi.validate.isInvalid(rowEntity, colDef)) {
                                    vm.saveChangesFn(rowEntity, oldValue, colDef);
                                };
                            }, 0);
                        });
                    gridApi.selection.on.rowSelectionChanged($scope,
                        function () {
                            vm.selectedRows = gridApi.selection.getSelectedRows();
                        });
                    gridApi.selection.on.rowSelectionChangedBatch($scope,
                        function () {
                            vm.selectedRows = gridApi.selection.getSelectedRows();
                        });

                    // load values for select type filters
                    $scope.gridApi.core.on.rowsRendered($scope, function () {
                        var grid = this.grid;
                        var gridCols = grid.columns;
                        for (var i = 1; i < gridCols.length; i++) {
                            var column = gridCols[i];
                            if (column.filters[0].type === 'select') {
                                var columnData = [];
                                grid.rows.forEach(function (row, index) {
                                    var cellValue = grid.getCellDisplayValue(row, column);
                                    if (columnData.indexOf(cellValue) < 0 && cellValue != null) {
                                        columnData.push(grid.getCellDisplayValue(row, column));
                                    }
                                });
                                var selectOptions = [];
                                columnData.forEach(function (value, index) {
                                    selectOptions.push({
                                        value: value,
                                        label: value
                                    });
                                });
                                column.filter.selectOptions = selectOptions.sort(function (a, b) {
                                    if (a.label > b.label) {
                                        return 1;
                                    } else if (a.label < b.label) {
                                        return -1;
                                    }
                                    return 0;
                                });
                            }
                        }

                        //gridApi.grid.getColumn('selectionRowHeaderCol').colDef.allowCellFocus = false;
                        //var allColumns = gridApi.grid.columns;
                        //allColumns.forEach(function(column) {
                        //    column.colDef.allowCellFocus = false;
                        //});

                    });
                }

                if (this.dirFunctionExporter) {
                    vm.dirFunctionExporter.exportSelected = function () {
                        $scope.gridApi.exporter.csvExport("selected", "all", "csv");
                    }
                }

                function filterSelected(term, value, row, column) {
                    return term == value;
                }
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
        }

        return {
            restrict: 'EA',
            scope: {
                options: "=options",
                saveChangesFn: "=?savechanges",
                selectedRows: "=?selected",
                rowActionFn: "=?rowactionfn",
                gridClass: "@?gridclass",
                gridScope: "=",
                gridHeightStyle: "=?gridheightstyle",
                onclickfunc: "&?onclickfunc",
                dirFunctionExporter: "=?dirfunctionexporter" // use this export the directive functions to controller
            },
            controller: ["$scope", controller],
            controllerAs: 'vm',
            bindToController: true,

            template: function (element, attrs) {
                if (attrs.rowclick === "enabled") {
                    return '<div class="vm.gridClass"><div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-validate ui-grid-exporter class="accounting-grid" ng-style="vm.gridHeightStyle"></div></div>';
                }
                return '<div class="vm.gridClass"><div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-cellnav ui-grid-validate ui-grid-exporter class="accounting-grid" ng-style="vm.gridHeightStyle"></div></div>';

            }
        }
    }

})();