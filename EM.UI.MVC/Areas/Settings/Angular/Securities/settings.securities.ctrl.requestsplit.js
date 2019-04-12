(function() {
    angular.module('settings.securities').controller('settingsSecuritiesRequestSplitController', ctrlFn);

    ctrlFn.$inject = ['$uibModal', '$uibModalInstance', "$scope", "validationService", "split", "$localStorage", "modalAlertService", "securitySvc", "splitIndex"];

    function ctrlFn($uibModal, $uibModalInstance, $scope, validationService, split, $localStorage, modalAlertService, securitySvc, splitIndex) {

        modalAlertService.clearAlerts();

        var vm = this;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.split = angular.copy(split);

        vm.isViewOnly = vm.split.processingEndDate != null;
        vm.validationContext = {}
        vm.alerts = [];
        vm.validationContext.requestSplitForm = true;
        vm.validationService = validationService;
        vm.securitySvc = securitySvc;
        vm.isLoading = false;
        vm.saveAndClose = function () {
            var isValid = vm.validationContext.requestSplitForm;
            var alert = {
                type: "info",
                message: "Saving changes..."
            }
            if (isValid) {
                if (vm.securitySvc.isCreatingNewSecurity) {
                    $uibModalInstance.close({ split: vm.split });
                } else {
                    vm.isLoading = true;
                    modalAlertService.clearAlerts();
                    modalAlertService.addNewAlert(alert);
                    var latestSplits = angular.copy(vm.securitySvc.securityDetail.stockSplits);
                    if (angular.isDefined(splitIndex)) {
                        latestSplits[splitIndex] = vm.split;
                    } else {
                        latestSplits.push(vm.split);
                    }

                    var promise = vm.securitySvc.saveStockSplits(vm.securitySvc.securityId, latestSplits);
                    promise.then(function (result) {
                        vm.split.id = result.createdIds[0];
                        $uibModalInstance.close({split: vm.split, updatedSuccessful: true}); // or we can just pass latedstSplits
                    });
                    promise.catch(function (err) {
                        modalAlertService.clearAlerts();
                        modalAlertService.createErrorAlert(err);
                    });
                    promise.finally(function () {
                        vm.isLoading = false;
                    });
                }
                

            } else {
                vm.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                vm.alerts.push(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }

        vm.cancel = function() {
            $uibModalInstance.dismiss('cancel');
        }
        $scope.$watch('requestSplitForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.requestSplitForm = value;

                //Force the field validation
                if (vm.validationContext.persistTabErrors) {
                    vm.validationService.setFormDirty($scope.requestSplitForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.validationService.setFormDirty($scope.requestSplitForm);
        });
    }
})();