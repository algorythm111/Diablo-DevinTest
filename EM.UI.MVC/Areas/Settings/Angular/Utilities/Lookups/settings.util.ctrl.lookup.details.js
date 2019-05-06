(function () {
    angular.module("settings.util")
    .controller("settingsLookupDetailsController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["$stateParams", "lookupSvc", "uiAlertsService", "$state", "$scope", "validationService", "$confirm"];
    function ctrlFn($stateParams, lookupSvc, uiAlertsService, $state, $scope, validationService, $confirm) {

        var vm = this;

        vm.lookupValueId = $stateParams.id;
        vm.lookupService = lookupSvc;
        vm.valSvc = validationService;
        vm.disableLookupValue = false;

        uiAlertsService.clearAlerts();


        if (vm.lookupValueId === "") vm.lookupValueId = 0;

        vm.saveLookup = function () {
            vm.lookupService.utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            if (vm.lookupValueId === 0) {
                vm.persistLookup(false, true);
            } else {
                vm.persistLookup(false, false);
            };
        };

        vm.saveLookupAndExit = function () {
            vm.lookupService.utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.persistLookup(true, true);
        };

        vm.addAll = function () {
            $confirm({ text: 'Saving all records in drop down. Depending on the number of lookups it may take a long time to save. Continue?' },
                { size: 'sm' })
                .then(function () {
                    vm.lookupService.utilitiesMainService.isInitialized.intialized = false;

                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavingAlert();

                    vm.lookupService.lookupDetail.id = vm.lookupService.lookupDetail.categorySelection;
                    var promise = vm.lookupService.saveAllLookupChanges(vm.lookupService.lookupDetail);

                    promise.then(function result() {
                        vm.lookupService.lookupDetail = {};
                        $state.go("LookupTables", null, { reload: true });
                        vm.lookupService.isNewLookup = false;
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                    });
                    promise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                    promise.finally(function () {
                        vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
                    });
                });
        };

        vm.persistLookup = function (shouldExit, isNew) {
            var isValid = vm.lookupService.validationContext.isValid();
            //variable to store alerts
            if (isValid) {
                vm.lookupService.lookupDetail.id = vm.lookupService.lookupDetail.categorySelection;

                if (vm.lookupService.lookupDetail.categorySelection === 21) {
                    //if ($scope.categorySelection === 21) {
                    vm.lookupService.lookupDetail
                        .description = vm.lookupService.lookupDetail.countryCurrency.symbol +
                        '|' +
                        vm.lookupService.lookupDetail.countryCurrency.abbreviation +
                        '|' +
                        vm.lookupService.lookupDetail.countryCurrency.name;
                }

                var promise = vm.lookupService.saveLookupChanges(vm.lookupService.lookupDetail);
                promise.then(function result(resp) {

                    if (shouldExit) {
                        vm.lookupService.lookupDetail = {};
                        $state.go("LookupTables", null, { reload: true });
                    }
                    if (isNew) {
                        var category = vm.lookupService.lookupDetail.categorySelection;
                        vm.lookupService.lookupDetail = {};
                        vm.lookupService.isNewLookup = true;
                        vm.lookupService.lookupDetail.categorySelection = category;
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        $scope.lookupDetailForm.$setPristine();
                    } else {
                        vm.lookupService.lookupDetail.lookupValueId = resp.createdIds[0];
                        vm.lookupService.lookupValueId = resp.createdIds[0];
                        vm.lookupService.isNewLookup = false;
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                    }
                });
                promise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
                });
            } else {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are a missing fields or fields that should be entered in a correct format before saving.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }

            vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
        };

        vm.exit = function () {
            $state.go("LookupTables", null, { reload: true });
        };


        vm.deleteLookup = function () {
            uiAlertsService.clearAlerts();
            $confirm({ text: 'Deleting this lookup cannot be reversed. Continue?' },
                { size: 'sm' })
                .then(function () {
                    vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
                    var alert = {
                        type: 'info',
                        message: 'Deleting ...'
                    };
                    uiAlertsService.addNewAlert(alert);

                    var promise = vm.lookupService.deleteLookupChanges(vm.lookupService.lookupDetail.lookupValueId);
                    promise.then(function result() {
                        vm.lookupService.lookupDetail = {};
                        $state.go("LookupTables", null, { reload: true });
                        uiAlertsService.clearAlerts();
                        var alert = {
                            type: 'success',
                            message: 'Deleted ...'
                        };
                        uiAlertsService.addNewAlert(alert);
                    });
                    promise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                    promise.finally(function () {
                        vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
                    });
                });
        };

        vm.onChangeOfCategory = function () {
            vm.lookupService.lookupDetail.value = "";
            vm.lookupService.lookupDetail.description = "";
            vm.lookupService.lookupDetail.parentLookupValueId = "";
            vm.lookupService.lookupDetail.parentLookupValue = "";
            if (!vm.lookupService.lookupDetail.lookupValueId) {
                vm.lookupService.lookupDetail.countrySelection = undefined;
                vm.lookupService.lookupDetail.countryCurrenySelection = undefined;
                vm.lookupService.lookupDetail.stateSelection = undefined;
                vm.lookupService.lookupDetail.stateCountrySelection = undefined;
                vm.lookupService.lookupDetail.districtSelection = undefined;
                vm.lookupService.lookupDetail.stockExchanges = undefined;
            }
        };

        vm.getCountryLookupValue = function () {
            vm.lookupService.lookupDetail.value = vm.lookupService.lookupDetail.countrySelection.id.toUpperCase();
            vm.lookupService.lookupDetail.description = vm.lookupService.lookupDetail.countrySelection.value;
        };

        vm.getCountryLoogetCountryCurrencyLookupValuekupValue = function () {
            vm.lookupService.lookupDetail.value = vm.lookupService.lookupDetail.countryCurrenySelection.id.toUpperCase();
        };

        vm.getStateCountryLookupValue = function () {

            vm.lookupService.lookupDetail.value = "";
            vm.lookupService.lookupDetail.description = "";

            vm.lookupService.lookupDetail.stateSelection = undefined;

            vm.lookupService.lookupDetail.parentLookupValueId = vm.lookupService.lookupDetail.stateCountrySelection.id;
            vm.lookupService.lookupDetail.parentLookupValue = vm.lookupService.lookupDetail.stateCountrySelection.value;
        };

        vm.getStateLookupValue = function () {
            vm.lookupService.lookupDetail.value = vm.lookupService.lookupDetail.stateSelection.id.toUpperCase();
            vm.lookupService.lookupDetail.description = vm.lookupService.lookupDetail.stateSelection.value;
        };

        vm.getDistrictStateCountryValue = function () {
            vm.lookupService.lookupDetail.parentLookupValueId = vm.lookupService.lookupDetail.districtSelection.id;
            vm.lookupService.lookupDetail.parentLookupValue = vm.lookupService.lookupDetail.districtSelection.value;
        };

        vm.getStockExchangeValue = function () {
            vm.lookupService.lookupDetail.value = vm.lookupService.lookupDetail.stockExchangeSelection.id.toUpperCase();
            vm.lookupService.lookupDetail.description = vm.lookupService.lookupDetail.stockExchangeSelection.value;
        };


        vm.actionList = [
            {
                displayName: "Save",
                action: vm.saveLookup,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: vm.saveLookupAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            },
            {
                displayName: "Delete Lookup",
                action: vm.deleteLookup,
                safeForReadOnly: false
            }
        ];

        vm.lookupService.initializeData(vm.lookupValueId);

        //add watch for validation
        $scope.$watch('lookupDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.lookupService.validationContext.lookupDetailForm = value;
            }
        });

        ////broadcast
        $scope.$on("manualValidation", function () {
            vm.valSvc.setFormDirty($scope.lookupDetailForm);
        });

        $scope.$watch(function () {
            return vm.lookupService.lookupDetail.categorySelection;
        }, function () {
            if ((vm.lookupService.lookupDetail.categorySelection === 1 || vm.lookupService.lookupDetail.categorySelection === 6 || vm.lookupService.lookupDetail.categorySelection === 16) &&
                    vm.lookupService.lookupDetail.lookupValueId) {
                vm.disableLookupValue = true;
            } else if (vm.lookupService.lookupDetail.categorySelection === 21 && !vm.lookupService.lookupDetail.lookupValueId) {
                vm.actionList.forEach(function (item) {
                   if (item.displayName === 'SAVE' || item.displayName === 'SAVE & EXIT') {
                       item.disabled = true;
                   }

                   if (vm.lookupService.lookupDetail.categorySelection === 21) {
                       if (item.displayName === 'DELETE LOOKUP') {
                            item.disabled = true;
                       }
                   }

                });
            } else {
                vm.actionList.forEach(function (item) {
                    if (item.displayName === 'SAVE' || item.displayName === 'SAVE & EXIT' || item.displayName === 'DELETE LOOKUP') {
                        item.disabled = false;
                    }
                });
            }
        });

        $scope.$watch(function() {
            return vm.lookupService.lookupDetail.lookupValueId;
        }, function() {
            if (vm.lookupService.lookupDetail.lookupValueId) {
                vm.actionList.forEach(function(item) {
                    if (item.displayName === 'DELETE LOOKUP') {
                        item.disabled = false;
                    }
                });
            } else {
                vm.actionList.forEach(function (item) {
                    if (item.displayName === 'DELETE LOOKUP') {
                        item.disabled = true;
                    }
                });
            }
        });
    }
})();
