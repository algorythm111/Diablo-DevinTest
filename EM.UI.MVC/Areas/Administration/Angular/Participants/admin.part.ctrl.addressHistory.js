(function () {
    angular.module('admin.participants').controller('addressHistoryController', editEmployeeInfoControllerFn);

    editEmployeeInfoControllerFn.$inject = ["$uibModalInstance", "$q", "gatewaySvc", "$scope", "historicalItems", "availableOptions", "label" ];
    function editEmployeeInfoControllerFn($uibModalInstance, $q, gatewaySvc, $scope, historicalItemsPromise, availableOptions, label) {
        var me = this;

        me.historicalItemsPromise = historicalItemsPromise;
        me.availableOptions = availableOptions;
        me.label = label;
        me.historicalItems = [];
        me.spinner = { active: true };
        me.deletedItems = [];
        me.changedItems = [];

        // contact options for UI. 
        me.contactOptions = {};
        me.contactOptions.addressStates = [];
        me.contactOptions.addressDistricts = [];
        me.contactOptions.addressCountries = [];

        me.updateDropdownsBasedOnSelection = function (index) {
            var historicalItem = me.historicalItems[index];
            var currentCountry = historicalItem.country;
            var currentState = historicalItem.state;
            var possibleStates = [];
            var possibleDistricts = [];
            if (currentCountry) {
                me.availableOptions.addressStates.forEach(function (state) {
                    if (state.parentLookupValue && state.parentLookupValue.description === currentCountry) {
                        possibleStates.push(state);
                    }
                });
            }

            if (currentState) {
                me.availableOptions.addressDistricts.forEach(function (district) {
                    if (district.parentLookupValue && district.parentLookupValue.description === currentState) {
                        possibleDistricts.push(district);
                    }
                });
            }
            historicalItem.contactOptions.addressStates = possibleStates;
            historicalItem.contactOptions.addressDistricts = possibleDistricts;
        }
       
        $q.when(me.historicalItemsPromise).then(function(result) {
            me.historicalItems = result.data;
            me.historicalItems.forEach(function (item) {
                // fix the date formatting from .net
                item.asOfDate = convertDateToUTC(new Date(item.asOfDate));
                item.contactOptions = {};
                item.contactOptions.addressCountries = angular.copy(availableOptions.addressCountries);
                item.contactOptions.addressDistricts = angular.copy(availableOptions.addressDistricts);
                item.contactOptions.addressStates = angular.copy(availableOptions.addressStates);
            });

            for (var i = 0, m = me.historicalItems.length; i < m; i++) {
                me.updateDropdownsBasedOnSelection(i);
            }

            me.spinner.active = false;
        });

        me.onChange = function(item) {

            var lookupIndex = _.findLastIndex(me.changedItems, { $$hashKey: item.$$hashKey });
            //item.value = me.availableOptions[lookupIndex].value;

            //var index = me.changedItems.indexOf(item);
            //var index = _.findLastIndex(me.changedItems, { asOfDate: item.asOfDate });
            if (lookupIndex > -1) {
                me.changedItems.splice(lookupIndex, 1);
            }
            me.changedItems.push(item);
        }

        me.delete = function (item) {
            var index = _.findLastIndex(me.historicalItems, { $$hashKey: item.$$hashKey });
            me.deletedItems.push(item);
            me.historicalItems.splice(index, 1);
        }

        me.save = function () {

            // scrub deleted items out of the changed items list
            me.deletedItems.forEach(function(item) {
                var index = _.findLastIndex(me.changedItems, { $$hashKey: item.$$hashKey });
                if (index > -1) {
                    me.changedItems.splice(index, 1);
                }
            });

            var result = {};
            result.deletedItems = me.deletedItems;
            result.changedItems = _.sortBy(me.changedItems, 'asOfDate');
            var allItemsSorted = _.sortBy(me.historicalItems, 'asOfDate');
            result.currentItem = _.last(allItemsSorted);
            $uibModalInstance.close(result);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }

        function convertDateToUTC(date) {
            return new Date(date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate(), date.getUTCHours(), date.getUTCMinutes(), date.getUTCSeconds());
        }
    }
})();
