(function () {
    "use strict";
    // this is the modal detail controller for performance cycle segment detail
    angular.module("admin.grants").controller("adminGrantsPerfCycleSegmentDetailsController", ctrlFn);

    ctrlFn.$inject = ["perfCycleSegment", "validationService", "$uibModalInstance", "modalAlertService", "$scope", "grantService"];

    function ctrlFn(perfCycleSegment, validationService, $uibModalInstance, modalAlertService, $scope, grantService) {
        var vm = this;
        vm.pcs = angular.copy(perfCycleSegment);
        vm.pcs.vestDate = new Date(vm.pcs.vestDate);
        vm.grantService = grantService;
        vm.valSvc = validationService;
        vm.alerts = [];

        vm.validationContext = {
            updatePerformanceCycleSegmentForm: true
        };

        if (vm.pcs.accountingEffectiveDate) {
            vm.pcs.accountingEffectiveDate = new Date(vm.pcs.accountingEffectiveDate);
        }

        vm.saveAndClose = function () {

            var alert = {};
            modalAlertService.clearAlerts();

            if (vm.pcs.accountingEffectiveDate && vm.pcs.vestDate > vm.pcs.accountingEffectiveDate) {
                alert = {
                    type: 'danger',
                    message: 'Accounting Effective Date should be greater than or equal to Vest Date. The Vest Date is ' + vm.pcs.vestDate.toLocaleDateString() +  '.'
            };
                modalAlertService.addNewAlert(alert);
                return;
            }

            var isValid = vm.validationContext.updatePerformanceCycleSegmentForm;
            if (isValid) {
                $uibModalInstance.close(vm.pcs);
            } else {
                alert = {
                    type: 'danger',
                    message: 'Please fix all the issues before updating Performance Cycle Segment.'
                };
                modalAlertService.addNewAlert(alert);
                $scope.$broadcast("updatePerformanceCycleSegmentForm", true);
            }
        };

        vm.cancel = function () {
            modalAlertService.clearAlerts();
            $uibModalInstance.dismiss('cancel');
        };

        // validation
        $scope.$watch('updatePerformanceCycleSegmentForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.updatePerformanceCycleSegmentForm = value;
            }
        });

        $scope.$on("updatePerformanceCycleSegmentForm", function (event, data) {
            vm.valSvc.setFormDirty($scope.updatePerformanceCycleSegmentForm);
        });
    }
})();