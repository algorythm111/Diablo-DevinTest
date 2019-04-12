(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsVestingScheduleNewController', ctrlFn);

    ctrlFn.$inject = ["grantService", "$uibModalInstance", "$scope", "validationService", "dates"];
    function ctrlFn(grantService, $uibModalInstance, $scope, validationService, dates) {

        var vm = this;
        vm.grantService = grantService;
        vm.valSvc = validationService;

        //set validation context
        vm.validationContext = {};
        vm.validationContext.adminGrantNewVestingScheduleForm = true;
        vm.validationContext.isValid = function() {
            return vm.validationContext.adminGrantNewVestingScheduleForm;
        };

        vm.asOf = new Date();

        vm.results = {
            alerts: []
        };

        vm.data = dates;


        vm.save = function () {
            var alert = {};

            if (vm.results.alerts.length > 0) {
                vm.results.alerts.splice(0, vm.results.alerts.length);
            }

            var originalCancellation = angular.copy(vm.grantService.grant.cancellations);
            if (originalCancellation.length > 0) {
                originalCancellation.forEach(function (item) { item.cancellationDate = new Date(item.cancellationDate); });
                //sort to get the latest date at the top
                originalCancellation.sort(function (a, b) { return b.cancellationDate - a.cancellationDate; });

                if (vm.asOf.setHours(0, 0, 0, 0) <= originalCancellation[0].cancellationDate) {
                    alert.type = "danger";
                    alert.message = "The as of date is prior to or equal to the latest cancellation - " + originalCancellation[0].cancellationDate.toLocaleDateString() + ". Please enter a different as of date to proceed.";
                    vm.results.alerts.push(alert);
                }
            }

            vm.data.every(function (date) {
                if (date === vm.asOf.setHours(0, 0, 0, 0)) {
                    alert.type = "danger";
                    alert.message = "The date selected is already used for a schedule.";
                    vm.results.alerts.push(alert);
                    return false;
                }
                return true;
            });

            if (vm.results.alerts.length > 0) return;

            var isValid = vm.validationContext.isValid();
            if (isValid) {
                alert = {};
                alert.type = "info";
                alert.message = "Saving  ...";
                vm.results.alerts.push(alert);
                $uibModalInstance.close(vm.asOf);
            } else {
                alert = {};
                alert.type = "danger";
                alert.message = "Please fix all the issues before saving the modified schedule.";
                vm.results.alerts.push(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };

        //add watch for validation
        $scope.$watch('adminGrantNewVestingScheduleForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.adminGrantNewVestingScheduleForm = value;
            }
        });

        ////broadcast
        $scope.$on("manualValidation", function () {
            vm.valSvc.setFormDirty($scope.adminGrantNewVestingScheduleForm);
        });


        //exit notificaion ui
        vm.exit = function () {
            $uibModalInstance.dismiss();
        };

    };

})();