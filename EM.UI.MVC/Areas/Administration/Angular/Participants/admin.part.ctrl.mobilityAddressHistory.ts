(function () {
    angular.module('admin.participants').controller('mobilityAddressHistoryController', editEmployeeInfoControllerFn);

    editEmployeeInfoControllerFn.$inject = ["$uibModalInstance", "$q", "gatewaySvc", "$scope", "historicalItems", "availableOptions", "label", "$timeout"];
    function editEmployeeInfoControllerFn($uibModalInstance, $q, gatewaySvc, $scope, historicalItemsPromise, availableOptions, label, $timeout: ng.ITimeoutService) {
        var vm = this;

        vm.historicalItemsPromise = historicalItemsPromise;
        vm.availableOptions = availableOptions;
        vm.label = label;
        vm.historicalItems = [];
        vm.historicalItem = null;
        vm.spinner = { active: true };
        vm.deletedItems = [];
        vm.changedItems = [];
        vm.isDateError = false;
        // contact options for UI. 
        vm.contactOptions = {};
        vm.contactOptions.addressStates = [];
        vm.contactOptions.addressDistricts = [];
        vm.contactOptions.addressCountries = [];
        vm.contactOptions.taxGroups = [];
        vm.historicalItemsMasterData = [];
        vm.updateDropdownsBasedOnSelection = function (index) {
            var historicalItem = vm.historicalItems[index];
            var currentCountry = historicalItem.country;
            var currentState = historicalItem.state;
            var possibleStates = [];
            var possibleDistricts = [];
            if (currentCountry) {
                vm.availableOptions.addressStates.forEach(function (state) {
                    if (state.parentLookupValue && state.parentLookupValue.description === currentCountry) {
                        possibleStates.push(state);
                    }
                });
            }

            if (currentState) {
                vm.availableOptions.addressDistricts.forEach(function (district) {
                    if (district.parentLookupValue && district.parentLookupValue.description === currentState) {
                        possibleDistricts.push(district);
                    }
                });
            }
            historicalItem.contactOptions.addressStates = possibleStates;
            historicalItem.contactOptions.addressDistricts = possibleDistricts;
        }

        $q.when(vm.historicalItemsPromise).then(function (result) {
            vm.historicalItems = result.data;
            vm.historicalItemsMasterData = angular.copy(result.data);
            vm.historicalItems.forEach(function (item) {
                // fix the date formatting from .net
                item.asOfDate = convertDateToUTC(new Date(item.asOfDate));
                item.toDate = convertDateToUTC(new Date(item.toDate));
                item.contactOptions = {};
                item.contactOptions.addressCountries = angular.copy(availableOptions.addressCountries);
                item.contactOptions.addressDistricts = angular.copy(availableOptions.addressDistricts);
                item.contactOptions.addressStates = angular.copy(availableOptions.addressStates);
            });

            for (var i = 0, m = vm.historicalItems.length; i < m; i++) {
                vm.updateDropdownsBasedOnSelection(i);
            }
            vm.spinner.active = false;
        });
        vm.onDateChange = function (item, index) {
            $timeout(() => {
                var originalItem = vm.historicalItemsMasterData[index];
                var modifiedItem = vm.historicalItems[index];
                // Compare dates
                var asOfDateChanged = originalItem.asOfDate !== modifiedItem.asOfDate;
                var toDateChanged = originalItem.toDate !== modifiedItem.toDate;
                if (asOfDateChanged || toDateChanged) {
                    modifiedItem.isDateModified = true;
                    // Store old  date values for tracking
                    modifiedItem.oldAsOfDate = originalItem.asOfDate;
                } else {
                    modifiedItem.isDateModified = false;
                    delete modifiedItem.dateChanges; // Clean up if reverted back
                }
                // Remove old entry with same hashKey if exists
                var lookupIndex = _.findLastIndex(vm.changedItems, index);
                if (lookupIndex > -1) {
                    vm.changedItems.splice(lookupIndex, 1);
                }
                // Push updated item to changedItems
                vm.changedItems.push(modifiedItem); // use modifiedItem instead of item for full tracking
            });

        };

        vm.onChange = function (item) {

            var lookupIndex = _.findLastIndex(vm.changedItems, { $$hashKey: item.$$hashKey });
            //item.value = vm.availableOptions[lookupIndex].value;
            item.oldAsOfDate = item.asOfDate;
            
            //var index = vm.changedItems.indexOf(item);
            //var index = _.findLastIndex(vm.changedItems, { asOfDate: item.asOfDate });
            if (lookupIndex > -1) {
                vm.changedItems.splice(lookupIndex, 1);
            }
            vm.changedItems.push(item);
        }
        
        vm.delete = function (item, index) {
            //var index = _.findLastIndex(vm.historicalItems, { $$hashKey: item.$$hashKey });
            vm.deletedItems.push(item);
            vm.historicalItems.splice(index, 1);
        }

        vm.save = function () {

            // scrub deleted items out of the changed items list
            vm.deletedItems.forEach(function (item) {
                var index = _.findLastIndex(vm.changedItems, { $$hashKey: item.$$hashKey });
                if (index > -1) {
                    vm.changedItems.splice(index, 1);
                }
            });

            var allItemsSorted = _.sortBy(vm.historicalItems, 'asOfDate');
            //vm.changedItems = _.uniq(vm.changedItems, 'id');
            var result = {
                deletedItems: vm.deletedItems,
                changedItems: _.sortBy(vm.changedItems, 'asOfDate'),
                currentItem: _.last(allItemsSorted)
            };

            $uibModalInstance.close(result);
        }
        
        vm.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }

        function convertDateToUTC(date) {
            return new Date(date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate(), date.getUTCHours(), date.getUTCMinutes(), date.getUTCSeconds());
        }
    }
})();
