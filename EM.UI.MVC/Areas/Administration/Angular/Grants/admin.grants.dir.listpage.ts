(function () {

    'use strict';

    angular.module("admin.grants").directive("grantList", dirFn);

    dirFn.$inject = ["uiGridConstants", "$timeout", "$localStorage"];
    function dirFn(uiGridConstants, $timeout, $localStorage) {
        const maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
        var controller = function ($scope) {
            this.$onInit = function() {
                var vm = this;

                vm.selectedrows = this.selectedrows;
                vm.filteredRows = this.filteredRows;
                vm.gridOptions = this.options;
                performMasking();

                if (angular.isUndefined(this.options)) {
                    return;
                }


                if (angular.isDefined(this.selectionRowHeaderWidth)) {
                    vm.gridOptions.selectionRowHeaderWidth = this.selectionRowHeaderWidth;
                } else {
                    vm.gridOptions.selectionRowHeaderWidth = 0;
                }

                if (angular.isDefined(this.enableRowSelection)) {
                    vm.gridOptions.enableRowSelection = this.enableRowSelection;
                } else {
                    vm.gridOptions.enableRowSelection = false;
                }


                if (angular.isDefined(this.enableSelectAll)) {
                    vm.gridOptions.enableSelectAll = this.enableSelectAll;
                } else {
                    vm.gridOptions.enableSelectAll = false;
                }


                if (angular.isDefined(this.higherFixedHeight)) {
                    vm.gridOptions.higherFixedHeight = this.higherFixedHeight;
                } else {
                    vm.gridOptions.higherFixedHeight = false;
                }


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

                $scope.onClick = function (row) {
                    if (angular.isDefined(vm.onClickFunc)) {
                        var pathArray = window.location.pathname.split('/');
                        pathArray.pop();
                        var grantType = pathArray.pop();
                        row.entity.grantType = grantType;
                        vm.onClickFunc()(row.entity);
                    }
                }

                vm.gridOptions.rowHeight = 40;
                vm.gridOptions.enableFiltering = true;

                // setting up grid api
                vm.gridOptions.onRegisterApi = function (gridApi) {
                    $scope.gridApi = gridApi;

                    if (vm.gridOptions.allowCheckboxRemoval) {
                        vm.gridOptions.isRowSelectable = function (row) {
                            return !row.entity.isCheckboxRemoved;
                        };
                        $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.OPTIONS);
                    }

                    $scope.gridApi.selection.on.rowSelectionChanged($scope,
                        function () {

                            vm.selectedRows = $scope.gridApi.selection.getSelectedRows();

                        });

                    $scope.gridApi.selection.on.rowSelectionChangedBatch($scope,
                        function () {

                            vm.selectedRows = $scope.gridApi.selection.getSelectedRows();
                        });

                    $scope.gridApi.edit.on.afterCellEdit($scope,
                        function (rowEntity, colDef, newValue, oldValue) {
                            vm.saveChanges(rowEntity, oldValue, colDef);
                        });

                    $scope.gridApi.core.on.rowsRendered($scope,
                        function () {

                            // load the possible values for select filters
                            var grid = this.grid;
                            var gridCols = grid.columns;

                            for (var i = 1; i < gridCols.length; i++) {
                                var column = gridCols[i];
                                if (column.filters[0].type === 'select') {
                                    var columnData = [];
                                    grid.rows.forEach(function (row, index) {
                                        var cellValue = grid.getCellDisplayValue(row, column);
                                        if (columnData.indexOf(cellValue) < 0) {
                                            columnData.push(grid.getCellDisplayValue(row, column));
                                        }
                                    });
                                    var selectOptions = [];
                                    columnData.forEach(function (value, index) {
                                        if (value) {
                                            selectOptions.push({
                                                value: value,
                                                label: value
                                            });
                                        }
                                    });

                                    if (column.filter.selectOptions) {
                                        if (column.filter.selectOptions.length > 0) {
                                            selectOptions = column.filter.selectOptions;
                                        }
                                    }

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

                            vm.filteredRows = $scope.gridApi.core.getVisibleRows($scope.gridApi.grid).length;

                        });

                    $scope.gridApi.core.on.filterChanged($scope, function () {
                        if (angular.isDefined(vm.onfilterchangedfunc)) {
                            vm.onfilterchangedfunc();
                        }
                    });

                };

                if (this.dirFunctionExporter) {
                    // add your functions here

                }



                if (this.onClickFunc) {
                    vm.gridOptions.rowTemplate =
                        "<div ng-click=\"grid.appScope.onClick(row, $event)\" " +
                        "ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\" " +
                        "class=\"ui-grid-cell\"" +
                        "ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\" " +
                        "ui-grid-cell >" +
                        "</div>";
                }

                // wire up the link to the detail page
                $scope.onClick = function (row, $event) {
                    if (angular.isDefined(vm.onClickFunc)) {
                        vm.onClickFunc()(row.entity);
                    }
                }
                function performMasking() {
                    vm.gridOptions.columnDefs = vm.gridOptions.columnDefs.filter(item =>
                        !(item.maskColumns?.split('|').some(m => maskingRestrictions.includes(m)))
                    );
                }
            };

        }

        return {
            restrict: 'EA',
            link: function (scope, element, attrs) {
                if (attrs.customclass) { // so far just support one class
                    element.addClass(attrs.customclass);
                }
            },
            scope: {
                options: "=options",
                selectionRowHeaderWidth: "@?selectionrowheaderwidth", // optional, default 0
                enableRowSelection: "@?enablerowselection", // optional, default false
                enableSelectAll: "@?enableselectall", // optional, default false
                selectedRows: "=selectedrows", // for delete selected
                higherFixedHeight: "=?higherfixedheight", // optional, higher fixed height
                saveChanges: "=?savechanges", // optional, using it to call save in-cell editing function
                onClickFunc: '&?onclickfunc', // function to call on row click. the row will be passed in as a parameter
                onfilterchangedfunc: '&?onfilterchangedfunc', // function to call on grid filter changed
                useExtraLargeHeight: '@?useextralargeheight', // optional, extra large height, which is greater than higherFixedHeight. This is a workaround since class="{{expression}}" binding is not working
                filteredRows: '=?filteredrows', //optional, used to pass back the filtered rows number
                dirFunctionExporter: "=?dirfunctionexporter"
            },
            controller: ["$scope", controller],
            controllerAs: 'vm',
            bindToController: true,
            template: '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-validate class="grant-grid" ng-class="{\'grant-grid-more-height\': vm.higherFixedHeight, \'grant-grid-lg\': vm.useExtraLargeHeight}"></div>'
        }

        //return {
        //    restrict: 'EA',
        //    scope: {
        //        options: "=options",
        //        selectionRowHeaderWidth: "@?selectionrowheaderwidth", // optional, default 0
        //        enableRowSelection: "@?enablerowselection", // optional, default false
        //        enableSelectAll: "@?enableselectall", // optional, default false
        //        selectedRows: "=selectedrows", // for delete selected
        //        higherFixedHeight: "=?higherfixedheight", // optional, higher fixed height
        //        saveChanges: "=?savechanges", // optional, using it to call save in-cell editing function
        //        onClickFunc: '&?onclickfunc', // function to call on row click. the row will be passed in as a parameter
        //        onfilterchangedfunc: '&?onfilterchangedfunc', // function to call on grid filter changed
        //        classList: '@?classlist' // css classes that will be used
        //    },
        //    controller: ["$scope", controller],
        //    controllerAs: 'vm',
        //    bindToController: true,
        //    //template: '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-validate class="grant-grid grant-grid-lg" ng-class="{\'grant-grid-more-height\': vm.higherFixedHeight}"></div>'
        //    //template: '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-validate class="grant-grid {{::vm.classList}}" ng-class="{\'grant-grid-more-height\': vm.higherFixedHeight}"></div>'
        //    template: '<div ui-grid="vm.gridOptions" ui-grid-selection ui-grid-edit ui-grid-validate class="grant-grid" ng-class="{\'grant-grid-more-height\': vm.higherFixedHeight}"></div>'
        //}
    }

})();
