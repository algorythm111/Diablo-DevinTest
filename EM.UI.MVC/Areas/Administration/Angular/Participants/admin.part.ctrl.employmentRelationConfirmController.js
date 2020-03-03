(function () {

    'use strict';

    angular.module('admin.participants').controller('employmentRelationConfirmController', controllerFn);

    controllerFn.$inject = ["$uibModalInstance", "participantSvc"];

    function controllerFn($uibModalInstance, participantSvc) {

        var vm = this;
        vm.participantService = participantSvc;

        vm.ok = function () {
            $uibModalInstance.close(true);
            vm.participantService.reloadAndReinitializeData();
        };

        vm.cancel = function () {
            $uibModalInstance.dismiss();
            vm.participantService.reloadAndReinitializeData();
        };

        vm.okAndRedirect = function () {
            $uibModalInstance.dismiss();
        }

    };

})();