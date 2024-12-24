(function () {
    "use strict";

    angular.module("admin.grants").controller("adminGrantsUpdateCancellationDetailsController", ctrlFn);

    ctrlFn.$inject = ["cancellationInfo", "validationService", "$uibModalInstance", "modalAlertService", "$scope", 'grantConstants'];

    function ctrlFn(cancellationInfo, validationService, $uibModalInstance, modalAlertService, $scope, grantConstants) {
        var vm = this;
        vm.constants = grantConstants;
        vm.cancellationInfo = cancellationInfo;
        vm.valSvc = validationService;
        vm.alerts = [];

        vm.validationContext = {
            updateCancellationDetailForm: true
        };

        vm.saveAndClose = function () {
            if (vm.cancellationInfo.cancellationDetail.cancellationDate > vm.cancellationInfo.cancellationDetail.effectiveDate) {
                modalAlertService.clearAndError('Cancellation', 'Effective date should be greater than or equal to Cancellation date.');
                return;
            }

            var isValid = vm.validationContext.updateCancellationDetailForm;
            if (isValid) {
                $uibModalInstance.close(vm.cancellationInfo);
            } else {
                modalAlertService.clearAlerts();
                var alert = {
                    type: 'danger',
                    message: 'Please fix all of the issues before updating Cancellation Details.'
                };
                modalAlertService.addNewAlert(alert);
                $scope.$broadcast("updateCancellationDetailFormValidation", true);
            }
        };

        vm.cancel = function () {
            modalAlertService.clearAlerts();
            $uibModalInstance.dismiss('cancel');
        };

        // validation
        $scope.$watch('updateCancellationDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.updateCancellationDetailForm = value;
            }
        });

        $scope.$on("updateCancellationDetailFormValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.updateCancellationDetailForm);
        });
    }
})();