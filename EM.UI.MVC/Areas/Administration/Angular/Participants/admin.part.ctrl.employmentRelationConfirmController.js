"use strict";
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
            vm.participantService.isInitialized.initialized = false;
        };
        vm.cancel = function () {
            $uibModalInstance.dismiss();
            vm.participantService.reloadAndReinitializeData();
            vm.participantService.isInitialized.initialized = false;
        };
        vm.okAndRedirect = function () {
            $uibModalInstance.dismiss();
        };
    }
    ;
})();
//# sourceMappingURL=admin.part.ctrl.employmentRelationConfirmController.js.map