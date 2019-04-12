(function () {
    'use strict';

    angular.module('settings.securities').controller('settingsSecuritiesAuthorizedSharesController', controllerFn);

    controllerFn.$inject = ["securitySvc", "uiAlertsService", "$scope", "validationService", "deleteService", "$localStorage"];

    function controllerFn(securitySvc, uiAlertsService, $scope, validationService, deleteService, $localStorage) {
        var vm = this;
        vm.securitySvc = securitySvc;
        vm.authShare = {};
        vm.validationService = validationService;

        vm.securitySvc.validationContext.activeForm = "AuthorizedShares";

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.addNew = function () {
            var isValid = vm.securitySvc.validationContext.newAuthShareForm;

            var alert = {};
            if (isValid) {
                uiAlertsService.clearAlerts();
                var duplicate = false;
                vm.securitySvc.securityDetail.authorizedShares.some(function (share) {
                    if (share.authorizationDate.getTime() === vm.authShare.authorizationDate.getTime()) {
                        duplicate = true;
                        var alert = {
                            type: "warning",
                            message:
                                "There exists a record for the same authorization date. Please update that record or choose a different date."
                        }
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                    }
                    return duplicate;
                });
                if (!duplicate) {
                    vm.authShare.securityId = vm.securitySvc.securityDetail.id; // Security Id is missing in the newly added object. SO add it from securityDetail object
                    securitySvc.securityDetail.authorizedShares.push(vm.authShare);
                    vm.authShare = {}
                    $scope.newAuthShareForm.$setPristine();
                }
            } else {
                uiAlertsService.clearAlerts();
                vm.securitySvc.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are missing or invalid fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("subManualValidation", true);  // subManualValidation to ONLY the NEW auth share form dirty
            }
        }

        vm.deleteShare = function (index) {
            var result = deleteService.spliceConfirmAndDelete(
                    'Deleting the selected authorized share cannot be reversed. Continue?',
                    'sm',
                    vm.securitySvc.securityDetail.authorizedShares,
                    index, 
                    1
                    );
        }

        // validation
        $scope.$watch('authsharesForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.securitySvc.validationContext.authsharesForm = value;

                //Force the field validation
                if (vm.securitySvc.validationContext.persistTabErrors) {
                    vm.validationService.setFormDirty($scope.authsharesForm);
                }
            }
        });

        $scope.$watch('newAuthShareForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.securitySvc.validationContext.newAuthShareForm = value;
            }
        });

        $scope.$on("subManualValidation", function (event, data) {
            vm.validationService.setFormDirty($scope.newAuthShareForm);
        });
        $scope.$on("manualValidation", function (event, data) {
            vm.validationService.setFormDirty($scope.authsharesForm);
        });
    }

})();