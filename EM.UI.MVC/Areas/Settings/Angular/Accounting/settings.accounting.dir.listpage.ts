module Settings.Accounting {

    interface IAccountingListPageScope extends ng.IScope {
        [key: string]: any;
        /** use this export the directive functions to controller */
        dirFunctionExporter: () => any;
        gridClass?: string;
        gridHeightStyle?: string;
        gridScope?: ng.IScope;
        onclickfunc?: () => (entity: any) => void;
        options?: uiGrid.IGridOptions & AccountingListPageGridOptions;
        rowActionFn?: any;
        saveChangesFn?: (entity: any, oldValue: any, columnDef: uic.UiGridColumnDef) => void;
        selectedRows?: any;
    }

    // date filter functions
    const checkEnd = (term: any, value: any, _: any, __: any): boolean => {
        term = term.replace(/\\/g, "");
        var now = moment(value);

        if (!value) {
            return false;
        }

        if (term && moment(term).isBefore(now, "day")) {
            return false;
        }

        return true;
    };

    const checkStart = (term: any, value: any, _: any, __: any): boolean => {
        term = term.replace(/\\/g, "");
        const now = moment(value);

        if (!value) {
            return false;
        }

        if (term && moment(term).isAfter(now, "day")) {
            return false;
        }

        return true;
    };

    interface AccountingListPageGridOptions extends uiGrid.IGridOptions {
        allowCheckboxRemoval: boolean;
        allowRowClick: boolean;
        init: (grid: uic.UiGrid, $scope: ng.IScope) => void;
    }

    interface AccountingListPageController {
        dirFunctionExporter: {
            exportSelected: () => any;
        }
        gridHeightStyle: string | undefined;
        gridOptions: AccountingListPageGridOptions;
        onclickfunc: () => (entity: any) => void;
        rowActionFn: () => void;
        safeForReadOnly: boolean;
        saveChangesFn: (entity: any, oldValue: any, columnDef: uic.UiGridColumnDef) => void;
        selectedRows: any[];
    }



    const controller = function ($scope: IAccountingListPageScope, $timeout: ng.ITimeoutService,
        uiGridConstants: uiGrid.IUiGridConstants, $localStorage: ngStorage.StorageService) {

        const vm = this as AccountingListPageController;

        this.onCellMouseEnter = (event: MouseEvent): void => {
            console.log("onCellMouseEnter", event);
        };

        this.onCellMouseLeave = (event: MouseEvent): void => {
            console.log("onCellMouseLeave", event);
        };

        this.$onInit = () => {
            vm.gridHeightStyle = !!$scope.gridHeightStyle ? $scope.gridHeightStyle : undefined;
            vm.gridOptions = $scope.options;
            vm.saveChangesFn = $scope.saveChangesFn;

            vm.gridOptions.enableFiltering = true;
            vm.gridOptions.enableRowSelection = true;
            vm.gridOptions.enableSelectAll = true;
            vm.gridOptions.rowHeight = 40;
            vm.gridOptions.selectionRowHeaderWidth = 80;

            //vm.onclickfunc = this.onclickfunc;
            vm.onclickfunc = $scope.onclickfunc;

            vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

            // wire up the link to the detail page

            $scope.onClick = (row: any) => {
                if (angular.isDefined(vm.onclickfunc) && vm.gridOptions.allowRowClick) {
                    vm.onclickfunc()(row.entity);
                }
            };

            vm.rowActionFn = $scope.rowActionFn;
            //$scope.rowActionFn = this.rowActionFn;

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

            vm.gridOptions.exporterFieldCallback = (_: any, __: any, col: uic.UiGridColumn, value: Date | string): string => {
                return col.colDef.type === "date" ? (value as Date).formatMMDDYYYY() : value as string;
            };

            vm.gridOptions.init = (_: any, $localScope: IAccountingListPageScope): void => {
                $timeout(() => {
                    $localScope.gridOptions.$gridServices.DomUtilityService.RebuildGrid(
                        $localScope.gridOptions.$gridScope,
                        $localScope.gridOptions.ngGrid
                    );
                }, 1000);
            };

            vm.gridOptions.columnDefs.forEach((columnDef: uic.UiGridColumnDef) => {
                if (angular.isUndefined(columnDef.minWidth)) {
                    columnDef.minWidth = 200;
                }

                columnDef.maxWidth = 10000;
                columnDef.enableCellEdit = columnDef.enableCellEdit && vm.safeForReadOnly;

                if (!columnDef.cellTemplate && columnDef.enableCellEdit) {
                    columnDef.cellTemplate = 
                        '<div class="ui-grid-cell-contents ui-grid-cellNav" ng-mouseenter="hover = true" ng-mouseleave="hover = false" title="TOOLTIP"> {{COL_FIELD CUSTOM_FILTERS}} ' +
                        '<a class="btn btn-small" ng-mouseenter="hover = true" ng-style="hover ? {display: \'inline\'} : {display: \'none\'}">' +
                        'Edit' +
                        '</a>' +
                        '</div>';
                }

                if (columnDef.filter && columnDef.filter.type === "select") {
                    columnDef.filter = {
                        condition: (term: any, value: any) => term === value,
                        type: uiGridConstants.filter.SELECT
                    }
                }

                // if the column def is a date, add the specific date style filters
                if (angular.isDefined(columnDef.type)) {
                    if (columnDef.type === "date") {
                        columnDef.filterHeaderTemplate =
                            '<div class="ui-grid-filter-container">' +
                            '<input class="ui-grid-filter-input" ng-model="col.filters[0].term" placeholder="From" style="display: inline; width: 45%" type="text" /> ' +
                            '<input class="ui-grid-filter-input" ng-model="col.filters[1].term" placeholder="To" style="display: inline; width: 50%" type="text" />' +
                            '</div>';
                        columnDef.filters = [{ condition: checkStart }, { condition: checkEnd }];
                    }
                }
            });

            vm.gridOptions.onRegisterApi = (gridApi: any) => {
                $scope.gridApi = gridApi;

                if (vm.gridOptions.allowCheckboxRemoval) {
                    vm.gridOptions.isRowSelectable = (row: any) => {
                        return !row.entity.isCheckboxRemoved;
                    };

                    $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
                }

                gridApi.edit.on.afterCellEdit($scope, (rowEntity: any, colDef: any, newValue: any, oldValue: any): void => {
                    //FIXME: temporarily using timeout get the correct validation status
                    //open issue: https://github.com/angular-ui/ui-grid/issues/5577#issuecomment-237414060
                    $timeout(() => {
                                if (!$scope.gridApi.validate.isInvalid(rowEntity, colDef)) {
                                    vm.saveChangesFn(rowEntity, oldValue, colDef);
                        }
                    }, 0);
                });

                gridApi.selection.on.rowSelectionChanged($scope,
                    () => {
                        vm.selectedRows = gridApi.selection.getSelectedRows();
                    });

                gridApi.selection.on.rowSelectionChangedBatch($scope,
                    () => {
                        vm.selectedRows = gridApi.selection.getSelectedRows();
                    });

                // load values for select type filters
                $scope.gridApi.core.on.rowsRendered($scope,
                    () => {
                        const grid = this.grid;
                        const gridCols = grid.columns;

                        for (let index = 1; index < gridCols.length; index++) {
                            const column = gridCols[index];

                            if (column.filters[0].type === "select") {
                                const columnData = [];

                                grid.rows.forEach((row: any) => {
                                    var cellValue = grid.getCellDisplayValue(row, column);
                                    if (columnData.indexOf(cellValue) < 0 && cellValue != null) {
                                        columnData.push(grid.getCellDisplayValue(row, column));
                                    }
                                });

                                const selectOptions: any[] = [];

                                columnData.forEach((value: any) => {
                                    selectOptions.push({
                                        value: value,
                                        label: value
                                    });
                                });

                                column.filter.selectOptions = selectOptions.sort((a, b): number => {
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
            }

            if (angular.isDefined(vm.dirFunctionExporter)) {
                vm.dirFunctionExporter.exportSelected = () => {
                    $scope.gridApi.exporter.csvExport("selected", "all", "csv");
                }
            }
        };
    };

    accountingModule.directive("accountingList",
        (): ng.IDirective<IAccountingListPageScope> => {
            return {
                controller: [
                    "$scope",
                    "$timeout",
                    "uiGridConstants",
                    "$localStorage",
                    controller
                ],
                controllerAs: "vm",
                restrict: "EA",
                scope: {
                    dirFunctionExporter: "=?dirfunctionexporter",
                    gridClass: "@?gridclass",
                    gridHeightStyle: "=?gridheightstyle",
                    gridScope: "=",
                    onclickfunc: "&?onclickfunc",
                    options: "=options",
                    rowActionFn: "=?rowactionfn",
                    saveChangesFn: "=?savechanges",
                    selectedRows: "=?selected"
                },
                template: (_: JQLite, attrs: ng.IAttributes): string => {
                    return attrs.rowclick === "enabled"
                        ? '<div class="vm.gridClass"><div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-validate ui-grid-exporter class="accounting-grid" ng-style="vm.gridHeightStyle"></div></div>'
                        : '<div class="vm.gridClass"><div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-cellnav ui-grid-validate ui-grid-exporter class="accounting-grid" ng-style="vm.gridHeightStyle"></div></div>';
                }
            };
        });
}
