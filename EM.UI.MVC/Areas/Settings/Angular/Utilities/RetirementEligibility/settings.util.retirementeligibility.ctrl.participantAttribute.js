"use strict";
(function () {
    angular.module('settings.util').controller('settingsUtilParticpantAttributeController', ctrlFn);
    ctrlFn.$inject = ['$uibModalInstance', "retirementEligibilitySvc", "$scope", "validationService", "modalAlertService"];
    function ctrlFn($uibModalInstance, retirementEligibilitySvc, $scope, validationService, modalAlertService) {
        debugger;
        modalAlertService.clearAlerts();
        var vm = this;
        vm.validationContext = {};
        vm.alerts = [];
        vm.validationContext.participantAttributeForm = true;
        vm.validationService = validationService;
        vm.retirementEligibilitySvc = retirementEligibilitySvc;
        vm.isLoading = false;
        vm.atrributes = [{ category: 'Department', value: 'USA' }, { category: 'Alternate Email', value: 'abc@abcabc.com' }];
        vm.retirementEligibilitySvc.participantAttributes = vm.atrributes;
        vm.add = function () {
            debugger;
            var participantAtrribute = {};
            participantAtrribute.category = '';
            ;
            participantAtrribute.value = '';
            vm.atrributes.push(participantAtrribute);
        };
        vm.deleteRow = function (i) {
            debugger;
            vm.atrributes.splice(i, 1);
        };
        vm.saveAndClose = function () {
            var isValid = vm.validationContext.participantAttributeForm;
            var alert = {
                type: "info",
                message: "Saving changes..."
            };
            if (isValid) {
                //TODO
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
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.participantAttribute.js.map