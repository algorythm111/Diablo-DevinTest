(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsVestingScheduleEditController', ctrlFn);

    ctrlFn.$inject = ["grantService", "$uibModalInstance", "$scope", "validationService", "param"];
    function ctrlFn(grantService, $uibModalInstance, $scope, validationService, param) {

        var vm = this;
        vm.grantService = grantService;
        vm.valSvc = validationService;

        //set validation context
        vm.validationContext = {};
        vm.validationContext.adminGrantVestingScheduleModificationForm = true;
        vm.validationContext.isValid = function () {
            return vm.validationContext.adminGrantVestingScheduleModificationForm;
        }

        vm.data = {};

        vm.results = {
            alerts: []
        };

        vm.data = angular.copy(param);
        vm.noOfRows = 0;
        vm.isOriginal = true;

        vm.getIconClass = function (type) {
            switch (type) {
                case "warning":
                case "danger":
                    return "exclamation-triangle";
                case "success":
                    return vm.check;
                case "info":
                    return "spinner fa-spin";
            }
        }

        vm.onSharesChange = function (index) {
            const total = _.initial(vm.data.schedule.vestingSegments).reduce((a, b) => add(a, b.shares), 0);
            vm.remainingShares = sub(vm.data.schedule.shares, total);
            if (vm.remainingShares < 0) {
                vm.data.schedule.vestingSegments[index].shares = add(vm.data.schedule.vestingSegments[index].shares, vm.remainingShares);
                vm.remainingShares = 0;
                vm.onSharesChange(index);
                return;
            } else {
                vm.data.schedule.vestingSegments[vm.data.schedule.vestingSegments.length - 1]
                    .shares = vm.remainingShares;
            }
            vm.totalShares = add(total, vm.remainingShares);
        };

        vm.onSharesChange();


        vm.save = function () {

            if (vm.results.alerts.length > 0) {
                vm.results.alerts.splice(0, vm.results.alerts.length);
            }

            var alert = {} as IAlert;

            if (vm.totalShares !== vm.data.schedule.shares) {
                alert.type = "danger";
                alert.message = "The total shares should be equal to the shares granted";
                vm.results.alerts.push(alert);
                return;
            }

            vm.data.schedule.vestingSegments = _.reject(vm.data.schedule.vestingSegments, function (item) { return item.shares === 0; });

            var i = 0;
            vm.data.schedule.vestingSegments.forEach(function (item) {
                i++;
                item.segmentNumber = i;
            });

            for (i = 0; i < vm.data.schedule.vestingSegments.length - 1; i++) {
                var date1 = vm.data.schedule.vestingSegments[i].vestDate;
                var date2 = vm.data.schedule.vestingSegments[i + 1].vestDate;

                if ((date1 && date2) && (date1.getTime() >= date2.getTime())) {
                    alert = {} as IAlert;
                    alert.type = "danger";
                    alert.message = "The vestdate for segment - " + vm.data.schedule.vestingSegments[i].segmentNumber + " should be less than vestdate for segment " + vm.data.schedule.vestingSegments[i + 1].segmentNumber + ".";
                    vm.results.alerts.push(alert);
                    return;
                }
            }


            var isValid = vm.validationContext.isValid();
            if (isValid) {
                alert = {} as IAlert;
                alert.type = "info";
                alert.message = "Saving  ...";
                vm.results.alerts.push(alert);
                $uibModalInstance.close(vm.data);
            } else {
                alert = {} as IAlert;
                alert.type = "danger";
                alert.message = "Please fix all the issues before saving the modified schedule.";
                vm.results.alerts.push(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };

        vm.addRow = function () {

            if (vm.results.alerts.length > 0) {
                vm.results.alerts.splice(0, vm.results.alerts.length);
            }

            var maxSegmentNo = vm.data.schedule.vestingSegments.length;
            var segment;

            var i = 0;
            while (i < vm.noOfRows) {
                maxSegmentNo++;
                i++;
                segment = {};
                segment.segmentNumber = maxSegmentNo;
                segment.shares = 0;
                segment.vestDate = null;
                segment.process = false;
                segment.vestFrequency = "Once at End";
                segment.datePerformanceFactorApplied = null;
                segment.noDeleteRequired = true;
                vm.data.schedule.vestingSegments.push(segment);
            }
            vm.isOriginal = false;
            vm.noOfRows = 0;
            $scope.adminGrantVestingScheduleModificationForm.$setPristine();
        };

        vm.deleteSegment = function (index) {

            if (vm.data.schedule.vestingSegments.length > 0) {
                vm.data.schedule.vestingSegments.splice(index, 1);

                for (var i = index; i < vm.data.schedule.vestingSegments.length; i++) {
                    vm.data.schedule.vestingSegments[i].segmentNumber = i + 1;
                }
            }

            vm.onSharesChange();

        }

        //exit notificaion ui
        vm.exit = function () {
            $uibModalInstance.dismiss();
        };

        //add watch for validation
        $scope.$watch('adminGrantVestingScheduleModificationForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.adminGrantVestingScheduleModificationForm = value;
            }
        });

        ////broadcast
        $scope.$on("manualValidation", function () {
            vm.valSvc.setFormDirty($scope.adminGrantVestingScheduleModificationForm);
        });

    };

    // TODO For financial operations, consider using libs like big.js, decimal.js, bignumber.js, etc.

    function add(a, b) {
        return Number((Number(a) + Number(b)).toFixed(Math.max(decimalPlaces(a), decimalPlaces(b))));
    }

    function sub(a, b) {
        return Number((Number(a) - Number(b)).toFixed(Math.max(decimalPlaces(a), decimalPlaces(b))));
    }

    function decimalPlaces(n) {
        const s = "" + (+n);
        const match = /(?:\.(\d+))?(?:[eE]([+\-]?\d+))?$/.exec(s);
        if (!match) { return 0; }
        return Math.max(0, (match[1] == '0' ? 0 : (match[1] || '').length) - (Number(match[2]) || 0));
    }

})();