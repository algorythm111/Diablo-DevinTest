(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsRSEventLotsConfirmController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance"];
    function ctrlFn($uibModalInstance) {

        var vm = this;

        vm.proceed = function () {
            $uibModalInstance.close(true);
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }
    }

})();