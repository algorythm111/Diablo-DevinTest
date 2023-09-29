"use strict";
(function () {
    'use strict';
    angular.module('admin.participants').controller('cancellationNotification', controllerFn);
    controllerFn.$inject = ["$uibModalInstance"];
    function controllerFn($uibModalInstance) {
        var vm = this;
        vm.continue = function () {
            $uibModalInstance.close(true);
        };
        vm.cancel = function () {
            $uibModalInstance.dismiss();
        };
    }
    ;
})();
//# sourceMappingURL=admin.part.ctrl.cancellationNotification.js.map