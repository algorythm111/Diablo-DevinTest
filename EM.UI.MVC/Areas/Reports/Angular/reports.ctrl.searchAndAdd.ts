(function() {
    'use strict';
    angular.module('reports').controller('reportsSearchAndAddController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "uiGridConstants", "modalName", "gridHeader", "preselectedItems", "itemList", "$scope", "reportSvc", "customAttributeService"];
    function ctrlFn($uibModalInstance, uiGridConstants, modalName, gridHeader, preselectedItems, itemList, $scope, reportSvc, customAttributeService) {

        var vm = this;
       
        vm.modalName = modalName.replace(':', '');
        vm.gridHeader = gridHeader;
        vm.itemList = itemList;
        vm.preselectedItems = preselectedItems;
        vm.reportSvc = reportSvc; 
        vm.customAttributeService = customAttributeService;
        vm.searchText = "";
        
        vm.participantAttrPopUpEditMode = true;
        vm.isProcessing = true;
        vm.getCategoryName = vm.reportSvc.allCatagoryList;
        vm.attributes = [];
        vm.isEmployeeGroup = (vm.modalName === 'Employee Group') ? true : false;

        vm.isParticipantName = (vm.modalName === 'Participant Name') ? true : false;
        vm.init = function () {
            // Use category data directly
            let apiresponse = 0;
            if (vm.isEmployeeGroup) {
                vm.attributes = preselectedItems;
            }
            vm.attributes?.forEach(each => {
                each.categoryDetails = vm.getCategoryName?.filter(r =>
                    !vm.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                );
                let paDropdownValues = vm.customAttributeService.getSelectedCategoryValues(each.participantAttributeId);
                paDropdownValues.then(result1 => {
                    let allDropdownValuesFromAPI = [];
                    let unavailableSelectedValues = [];
                    let selectedValuesfromAPI = [];
                    result1.forEach(eachVal => {
                        allDropdownValuesFromAPI.push({
                            equityHolderAttributeValue: eachVal.equityHolderAttributeValue,
                            disabled: false
                        });
                    });
                    let unavailableValues = each.participantAttributeValues.filter(selectedValue =>
                        !allDropdownValuesFromAPI.some(val =>
                            val.equityHolderAttributeValue === selectedValue));
                    unavailableValues.forEach(eachDelVal => {
                        unavailableSelectedValues.push({
                            equityHolderAttributeValue: eachDelVal,
                            disabled: true
                        });
                    });
                    each.participantAttributeDropdownValues = [...allDropdownValuesFromAPI, ...unavailableSelectedValues];

                    each.participantAttributeValues = each.participantAttributeValues.map(selectedValue => {
                        let valueAvailable = allDropdownValuesFromAPI.find(val => val.equityHolderAttributeValue === selectedValue.equityHolderAttributeValue);
                        return valueAvailable
                            ? { equityHolderAttributeValue: valueAvailable.equityHolderAttributeValue, disabled: false }
                            : { equityHolderAttributeValue: selectedValue, disabled: true };
                    });
                }).catch(() => {
                    apiresponse++;
                    vm.isProcessing = false;
                });
            });
            vm.isProcessing = false;
        };

        vm.init();
        //vm.attributes = [
        //    { categoryDetails: vm.getCategoryName }
        //];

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
        vm.handleCategorySelect = (index, participantAttributeID) => {
            let selectedPA = this.attributes[index];
            let selectedCat = vm.getCategoryName.find(cat => cat.id === participantAttributeID);
            let allDropdownValuesFromAPI = [];
            if (participantAttributeID && selectedCat.name !== selectedPA.participantAttributeName)//
            {
                this.isLoading = true;
                selectedPA.participantAttributeName = selectedCat.name;
                if (selectedPA.participantAttributeValues !== undefined) { selectedPA.participantAttributeValues = [] };
                let paDropdownValues = vm.customAttributeService.getSelectedCategoryValues(participantAttributeID);
                paDropdownValues.then(eachItem => {
                    allDropdownValuesFromAPI = [];
                    eachItem.map(eachval =>
                        allDropdownValuesFromAPI.push({
                            equityHolderAttributeValue: eachval.equityHolderAttributeValue ?? eachval.grantAttributeValue,
                            disabled: false
                        })
                    );

                    selectedPA.participantAttributeDropdownValues = allDropdownValuesFromAPI;
                }).finally(() => this.isLoading = false);

                vm.attributes.forEach(
                    (each) => {
                        each.categoryDetails = this.getCategoryName?.filter(r =>
                            !vm.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                        );
                        //each.participantAttributeDropdownValues = allDropdownValuesFromAPI
                    });
            }

        }
        vm.add = () => {
            let participantAttribute: any = {};
            participantAttribute.categoryDetails = vm.getCategoryName?.filter(r =>
                !this.attributes?.some(cat => cat.participantAttributeId === r.id)
            );
            if (this.attributes === undefined)
                this.attributes = [];
            this.attributes.push(participantAttribute);
        };
        vm.deleteRow = (i) => {
            this.attributes.splice(i, 1);
            this.attributes.forEach(
                (each) => {
                    each.categoryDetails = this.getCategoryName?.filter(r =>
                        !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                    );
                });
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
            var result = {} as any;
            if (vm.isParticipantName) {
                result.selectedItems = vm.preselectedItems;
                result.filterItems = $scope.data;
            }
            else {
                result.selectedItems = this.attributes;
                result.filterItems = $scope.data;
            }
           
            $uibModalInstance.close(result);
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }
    }


})();