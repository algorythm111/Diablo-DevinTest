(function () {

    'use strict';

    angular.module('admin.participants').controller('employmentRelationConfirmController', controllerFn);

    controllerFn.$inject = ["$uibModalInstance"];

    function controllerFn($uibModalInstance) {

        var vm = this;

        vm.ok = function () {
            $uibModalInstance.close(true);
            window.location.reload(true);
        };

        vm.cancel = function () {
            $uibModalInstance.dismiss();
            window.location.reload(true);
        };

        vm.okAndRedirect = function () {
            $uibModalInstance.dismiss();
        }

    };

})();