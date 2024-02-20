"use strict";
(function () {
    angular.module('settings.util').controller('settingsUtilRetirementEligibilityParticpantAttributeController', ctrlFn);
    ctrlFn.$inject = ['$uibModalInstance', "retirementEligibilitySvc", "$scope", "validationService", "modalAlertService"];
    function ctrlFn($uibModalInstance, retirementEligibilitySvc, $scope, validationService, modalAlertService) {
        modalAlertService.clearAlerts();
        var vm = this;
        vm.validationContext = {};
        vm.alerts = [];
        vm.validationContext.participantAttributeForm = true;
        vm.validationService = validationService;
        vm.retirementEligibilitySvc = retirementEligibilitySvc;
        vm.isLoading = false;
        vm.saveAndClose = function () {
            var isValid = vm.validationContext.participantAttributeForm;
            var alert = {
                type: "info",
                message: "Saving changes..."
            };
            if (isValid) {
                if (vm.securitySvc.isCreatingNewSecurity) {
                    $uibModalInstance.close({ split: vm.split });
                }
                else {
                    vm.isLoading = true;
                    modalAlertService.clearAlerts();
                    modalAlertService.addNewAlert(alert);
                    //var latestSplits = angular.copy(vm.securitySvc.securityDetail.stockSplits);
                    //if (angular.isDefined(splitIndex)) {
                    //    latestSplits[splitIndex] = vm.split;
                    //} else {
                    //    latestSplits.push(vm.split);
                    //}
                    //var promise = vm.securitySvc.saveStockSplits(vm.securitySvc.securityId, latestSplits);
                    //promise.then(function (result) {
                    //    vm.split.id = result.createdIds[0];
                    //    $uibModalInstance.close({split: vm.split, updatedSuccessful: true});
                    //});
                    //promise.catch(function (err) {
                    //    modalAlertService.clearAlerts();
                    //    modalAlertService.createErrorAlert(err);
                    //});
                    //promise.finally(function () {
                    //    vm.isLoading = false;
                    //});
                }
            }
            else {
                vm.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                vm.alerts.push(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };
        vm.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        };
        $scope.$watch('participantAttributeForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.participantAttributeForm = value;
                //Force the field validation
                if (vm.validationContext.persistTabErrors) {
                    vm.validationService.setFormDirty($scope.participantAttributeForm);
                }
            }
        });
        $scope.$on("manualValidation", function (_event) {
            vm.validationService.setFormDirty($scope.participantAttributeForm);
        });
    }
})();
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.participateAttribute.js.map