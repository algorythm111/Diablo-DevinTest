(function () {

    'use strict';

    angular.module('admin.transactions').controller('adminDEUWarningForPSU', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance"];

    function ctrlFn($uibModalInstance) {

        var vm = this;

        vm.ok = function () {
            $uibModalInstance.dismiss();

        }

    }


})();