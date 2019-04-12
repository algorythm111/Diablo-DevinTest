(function() {
    'use strict';
    angular.module('reports').controller('reportsSearchAndAddController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "uiGridConstants", "modalName", "gridHeader", "preselectedItems", "itemList", "$scope", "reportSvc"];
    function ctrlFn($uibModalInstance, uiGridConstants, modalName, gridHeader, preselectedItems, itemList, $scope, reportSvc) {

        var vm = this;
        vm.modalName = modalName.replace(':', '');
        vm.gridHeader = gridHeader;
        vm.itemList = itemList;
        vm.preselectedItems = preselectedItems;
        vm.reportSvc = reportSvc;
        vm.searchText = "";

        vm.isProcessing = true;

        vm.reportGridOptions = {
            columnDefs: [
                {
                    field: "value",
                    name: "identifier",
                    displayName: vm.gridHeader,
                    filter: {

                        placeholder: 'Filter...'
                    }
                }
            ],
            enableSorting: true,
            enableGridMenu: false,
            enableColumnMenus: false,
            enableFiltering: true,
            enableSelectAll: true,
            enableRowHeaderSelection: true,
            enableFullRowSelection: true,
            selectionRowHeaderWidth: 80,
            data: 'data',
            onRegisterApi: function (gridApi) {
                $scope.gridApi = gridApi;
                $scope.gridApi.selection.on.rowSelectionChanged($scope, function () {
                    vm.preselectedItems = $scope.gridApi.selection.getSelectedRows();
                });

                $scope.gridApi.selection.on.rowSelectionChangedBatch($scope, function() {
                    vm.preselectedItems = $scope.gridApi.selection.getSelectedRows();
                });

                var displayedList = [];
                var identifierLookUp = {};

                if (vm.preselectedItems && vm.preselectedItems.length > 0) {
                    vm.preselectedItems.forEach(function (item) {

                        if (!identifierLookUp[item.id]) {
                            identifierLookUp[item.id] = true;
                        }

                        displayedList.push(item);
                    });
                }

                vm.itemList.forEach(function (item) {
                    
                    if (!identifierLookUp[item.id]) {
                        displayedList.push(item);
                    }
                });

                $scope.data = displayedList;

                // select rows
                $scope.gridApi.grid.modifyRows($scope.data);
                vm.preselectedItems.forEach(function (entity) {
                    $scope.gridApi.selection.selectRow(entity);
                });

                vm.isProcessing = false;
            }
        };

        vm.searchItems = function () {

            if (!vm.searchText) return;

            vm.isProcessing = true;

            var searchFilterItemsPromise = vm.reportSvc.searchFilterItems(modalName[0], vm.searchText);
            searchFilterItemsPromise.then(function (response) {

                var displayedList = [];
                var identifierLookUp = {};

                if (vm.preselectedItems && vm.preselectedItems.length > 0) {
                    vm.preselectedItems.forEach(function (item) {

                        if (!identifierLookUp[item.id]) {
                            identifierLookUp[item.id] = true;
                        }
                        displayedList.push(item);
                    });
                }

                response.data.forEach(function (item) {
                    if (!identifierLookUp[item.id]) {
                        displayedList.push(item);
                    }
                });

                $scope.data = displayedList;

                vm.isProcessing = false;
            });
        }

        vm.keyPressSearch = function (event) {
            
            if (event.which === 13) {
                vm.searchItems();
            }
        }

        vm.okay = function () {
            var result = {};
            result.selectedItems = vm.preselectedItems;
            result.filterItems = $scope.data;
            $uibModalInstance.close(result);
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }
    }


})();