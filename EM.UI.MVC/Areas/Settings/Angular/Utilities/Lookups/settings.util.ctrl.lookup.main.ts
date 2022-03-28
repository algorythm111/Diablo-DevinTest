(function () {
    angular.module("settings.util")
    .controller("settingsLookupCategoryListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["lookupSvc", "$state", "$q", "$scope", "$confirm", "uiAlertsService", "$localStorage"];
    function ctrlFn(lookupSvc, $state, $q, $scope, $confirm, uiAlertsService, $localStorage) {

        var vm = this;
        vm.lookupService = lookupSvc;
        vm.categories = [];
        vm.selectedCategoryIndex = -1;

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        $scope.selectedValues = { rows: [] };

        // column definitions to be passed into the list page directive
        var columnDefs = [
            { field: 'value', displayName: 'LOOKUP VALUE', visible: true, enableColumnMenu: false },
            { field: 'description', displayName: 'LOOKUP DESCRIPTION', visible: true, enableColumnMenu: false },
            { field: 'parentLookupValue.value', displayName: 'PARENT LOOKUP VALUE', visible: true, enableColumnMenu: false },
            { field: 'parentLookupValue.description', displayName: 'PARENT LOOKUP DESCRIPTION', visible: true, enableColumnMenu: false }
        ];

        vm.gridOptions = {
            columnDefs: columnDefs
        };

        vm.lookupService.utilitiesMainService.isInitialized.intialized = false;
        loadData();

        function loadData() {
            var categoriesPromise = vm.lookupService.getlookupCategories();
            $q.all([categoriesPromise]).then(function (results) {
                vm.categories = results[0].data;
            }).finally(function() {
                vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
            });
        };

        vm.loadLookupValues = function (id, index) {
            vm.lookupService.utilitiesMainService.isInitialized.intialized = false;
            vm.selectedCategoryIndex = index;

            if (vm.categories[index].lookupValues.length === 0) {
                var promise = vm.lookupService.getlookupListByCategoryId(id);
                promise.then(function(result) {
                    vm.categories[index].lookupValues = result.data.lookupValues;
                    vm.gridOptions.data = vm.categories[index].lookupValues;
                }).catch(function(err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                }).finally(function() {
                    vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
                });
            } else {
                vm.gridOptions.data = vm.categories[index].lookupValues;
                vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
            }
        };

        vm.viewDetail = function (rowEntity) {
            $state.go("LookupTables.Details", { id: rowEntity.id });
        };

        vm.addNew = function () {
            $state.go("LookupTables.Details");
        };

        vm.exchangeRates = function () {
            $state.go("LookupTables.ExchangeRates");
        };

        vm.deleteSelected = function () {
            uiAlertsService.clearAlerts();
            $confirm({ text: 'Deleting the selected lookups cannot be reversed. Depending on the number of lookups it may take a long time to delete. Continue?' },
                    { size: 'sm' })
                .then(function () {
                    vm.lookupService.utilitiesMainService.isInitialized.intialized = false;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + $scope.selectedValues.rows.length + ' lookup(s).'
                    };
                    uiAlertsService.addNewAlert(alert);

                    var promises = [];

                    var lookupIds = [];
                    $scope.selectedValues.rows.forEach(function (lookup) {
                        lookupIds.push(lookup.id);
                    });

                    vm.lookupService.lookupsVallidation(lookupIds).then(function (result) {
                        $scope.selectedValues.rows.forEach(function (lookup) {
                            promises.push(vm.lookupService.deleteLookupChanges(lookup.id));
                        });
                        $q.all(promises)
                            .then(function (results) {
                                var successCount = 0;

                                results.forEach(function (result) {
                                    if (result.successful) successCount++;
                                });

                                if (successCount === $scope.selectedValues.rows.length) {
                                    alert.type = 'success';
                                    alert.message = 'Deleted ' + successCount + ' lookup(s).';
                                }

                                uiAlertsService.clearAlerts();
                                uiAlertsService.addNewAlert(alert);

                                $scope.selectedValues = { rows: [] };
                                vm.categories[vm.selectedCategoryIndex].lookupValues = [];
                                vm.loadLookupValues(vm.categories[vm.selectedCategoryIndex].id, vm.selectedCategoryIndex);
                            }, function (err) {
                                uiAlertsService.clearAlerts();
                                uiAlertsService.createErrorAlert(err);
                                vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
                            });
                    }, function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err.data);
                        vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
                    });

                });
        };

        //set up action lists
        vm.actionList = [
            {
                displayName: "NEW LOOKUP",
                action: vm.addNew,
                safeForReadOnly: false
            }, {
                displayName: "DELETE SELECTED",
                action: vm.deleteSelected,
                disabled: true
            }

            //TODO
            //commented as it is not decided whether to include it as of 11/01/2016 - vinay
            //the functionality still exists in the code. if the functionality is required
            //just uncomment this section
            //,
            //{
            //    displayName: "EXCHANGE RATES",
            //    action: vm.exchangeRates
            //}
        ];

        $scope.$watch('selectedValues.rows', function () {
            if (!vm.safeForReadOnly) return;
            if ($scope.selectedValues.rows.length === 0) {
                vm.actionList.every(function (item) {
                    if (item.displayName === 'DELETE SELECTED') {
                        item.disabled = true;
                        return false;
                    }
                    return true;
                });
            } else {
                vm.actionList.every(function (item) {
                    if (item.displayName === 'DELETE SELECTED') {
                        item.disabled = false;
                        return false;
                    }
                    return true;
                });
            }
        });

    }
})();
