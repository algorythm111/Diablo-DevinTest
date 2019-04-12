(function () {

    'use strict';

    angular.module('settings.plans').controller('settingsplansprorateContinueVestConfirmController', controllerFn);

    controllerFn.$inject = ["$uibModalInstance"];

    function controllerFn($uibModalInstance) {

        var vm = this;

        vm.ok = function () {
            $uibModalInstance.close(true);
        };

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        };

        vm.okAndRedirect = function () {
            $uibModalInstance.dismiss();
        }

    };

})();