(function () {

    'use strict';

    angular.module('admin.grants').controller('adminISOProcessAdjustmentController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance"];

    function ctrlFn($uibModalInstance) {

        var vm = this;

        vm.processAdjustment = function () {
            $uibModalInstance.close(true);

        }
        vm.cancel = function () {
            $uibModalInstance.dismiss();

        }

    }


})();