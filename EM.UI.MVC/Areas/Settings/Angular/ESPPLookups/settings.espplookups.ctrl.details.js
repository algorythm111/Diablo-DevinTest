(function () {
    angular.module("settings.espplookups").controller("settingsEsppLookupDetailsController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["$stateParams", "settingsEsppLookupsService", "uiAlertsService", "$state", "$scope", "validationService", "$confirm"];
    function ctrlFn($stateParams, settingsEsppLookupsService, uiAlertsService, $state, $scope, validationService, $confirm) {

        var vm = this;
        vm.settingsEsppLookupsService = settingsEsppLookupsService;
        vm.valSvc = validationService;
        uiAlertsService.clearAlerts();
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPLOOKUPS.ESPPLOOKUPSDETAIL") }, 10);

        if (hasNoId()) {
            vm.lookupValueId = 0;
        } else {
            var pathArray = window.location.pathname.split('/');
            vm.lookupValueId = pathArray.pop();

        }


        vm.saveLookup = function () {
            vm.settingsEsppLookupsService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            if (vm.lookupValueId === 0) {
                vm.persistLookup(false, true);
            } else {
                vm.persistLookup(false, false);
            };
        };

        function hasNoId() {
            var currentPathArray = window.location.pathname.split('/');
            var pathId = currentPathArray.pop();
            if (isNaN(pathId)) {
                return true;
            } else if (pathId > 0) {
                return false;
            }
            return true;
        }

        vm.saveLookupAndExit = function () {
            vm.settingsEsppLookupsService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.persistLookup(true, true);
        };

        vm.persistLookup = function (shouldExit, isNew) {
            var isValid = vm.settingsEsppLookupsService.validationContext.isValid();
            //variable to store alerts
            if (isValid) {
                vm.settingsEsppLookupsService.lookupDetail.id = vm.settingsEsppLookupsService.lookupDetail.categorySelection;

                var promise = vm.settingsEsppLookupsService.saveLookupChanges(vm.settingsEsppLookupsService.lookupDetail);
                promise.then(function result(resp) {

                    if (shouldExit) {
                        vm.settingsEsppLookupsService.lookupDetail = {};
                        vm.exit();
                        //$state.go("LookupTables", null, { reload: true });
                    } else {
                        window.location.href = '/em/Settings/EsppLookups/Detail/' + resp.createdIds[0];
                    }
                    
                });
                promise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    vm.settingsEsppLookupsService.isInitialized.intialized = true;
                });
            } else {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are a missing fields or fields that should be entered in a correct format before saving.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }

            vm.settingsEsppLookupsService.isInitialized.intialized = true;
        };

        vm.exit = function () {
            if (hasNoId()) {
                window.location.href = './Index';
            } else {
                window.location.href = '../Index';
            }

        }


        vm.deleteLookup = function () {
            uiAlertsService.clearAlerts();
            $confirm({ text: 'Deleting this lookup cannot be reversed. Continue?' },
                { size: 'sm' })
                .then(function () {
                    vm.settingsEsppLookupsService.isInitialized.intialized = true;
                    var alert = {
                        type: 'info',
                        message: 'Deleting ...'
                    };
                    uiAlertsService.addNewAlert(alert);

                    var promise = vm.settingsEsppLookupsService.deleteLookupChanges(vm.settingsEsppLookupsService.lookupDetail.lookupValueId);
                    promise.then(function result() {
                        vm.settingsEsppLookupsService.lookupDetail = {};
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
                        vm.settingsEsppLookupsService.isInitialized.intialized = true;
                    });
                });
        };

        vm.onChangeOfCategory = function () {
            vm.settingsEsppLookupsService.lookupDetail.value = "";
            vm.settingsEsppLookupsService.lookupDetail.description = "";
            vm.settingsEsppLookupsService.lookupDetail.parentLookupValueId = "";
            vm.settingsEsppLookupsService.lookupDetail.parentLookupValue = "";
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

        vm.settingsEsppLookupsService.initializeData(vm.lookupValueId);

        //add watch for validation
        $scope.$watch('lookupDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.settingsEsppLookupsService.validationContext.lookupDetailForm = value;
            }
        });

        ////broadcast
        $scope.$on("manualValidation", function () {
            vm.valSvc.setFormDirty($scope.lookupDetailForm);
        });

        $scope.$watch(function () {
            return vm.settingsEsppLookupsService.lookupDetail.lookupValueId;
        }, function () {
            if (vm.settingsEsppLookupsService.lookupDetail.lookupValueId) {
                vm.actionList.forEach(function (item) {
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
