(function () {
    'use strict';

    angular.module('settings.securities').controller('settingsSecuritiesSplitsController', controllerFn);

    controllerFn.$inject = ["securitySvc", "$uibModal", "$scope", "validationService", "$localStorage", "uiAlertsService", "$confirm"];

    function controllerFn(securitySvc, $uibModal, $scope, validationService, $localStorage, uiAlertsService, $confirm) {
        var vm = this;
        vm.securitySvc = securitySvc;

        vm.securitySvc.validationContext.activeForm = "Splits";

        vm.valSvc = validationService;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.requestNewSplit = function() {
            var modalInstance = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Securities/settings.securities.tmpl.requestsplit.html",
                controller: "settingsSecuritiesRequestSplitController",
                controllerAs: 'ctrl',
                size: 'lg',
                resolve: {
                    split: function() {
                        return {};
                    },
                    splitIndex: function () {
                        return ;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                vm.securitySvc.securityDetail.stockSplits.push(result.split);
                if (result.updateSuccessful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
        }

        vm.editSplit = function (split, index) {
            var modalInstance = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Securities/settings.securities.tmpl.requestsplit.html",
                controller: "settingsSecuritiesRequestSplitController",
                controllerAs: 'ctrl',
                size: 'lg',
                resolve: {
                    split: function() {
                        return split;
                    },
                    splitIndex: function() {
                        return index;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                vm.securitySvc.securityDetail.stockSplits[index] = result.split;
                if (result.updatedSuccessful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
        }
        
        vm.deleteSplit = function (index) {



            $confirm({ text: 'Selected stock split will be deleted. This cannot be reversed.' }, { size: 'sm' }).then(function () {


                if (vm.securitySvc.isCreatingNewSecurity) {
                    vm.securitySvc.securityDetail.stockSplits.splice(index, 1);

                } else {
                    uiAlertsService.clearAlerts();
                    vm.securitySvc.isInitialized.initialized = false;
                    var originalStockSplits = angular.copy(vm.securitySvc.securityDetail.stockSplits); // save this in case delete fails
                    vm.securitySvc.securityDetail.stockSplits.splice(index, 1);

                    uiAlertsService.clearAlerts();
                    var alert = {
                        type: "info",
                        message: "Deleting stock split..."
                    }
                    uiAlertsService.addNewAlert(alert);

                    var promise = vm.securitySvc.saveStockSplits(vm.securitySvc.securityId, vm.securitySvc.securityDetail.stockSplits);
                    promise.then(function (result) {
                        uiAlertsService.clearAlerts();
                        alert.type = "success";
                        alert.message = "Stock split deleted.";
                        uiAlertsService.addNewAlert(alert);
                    });
                    promise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        vm.securitySvc.securityDetail.stockSplits = originalStockSplits;
                    });
                    promise.finally(function () {
                        vm.securitySvc.isInitialized.initialized = true;
                    });
                }
                
            });


        }

        // validation
        $scope.$watch('splitsForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.securitySvc.validationContext.splitsForm = value;

                //Force the field validation
                if (vm.securitySvc.validationContext.persistTabErrors) {
                    vm.valSvc.setFormDirty($scope.splitsForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.splitsForm);
        });
    }

})();