"use strict";
(function () {
    'use strict';
    angular.module('admin.transactions').controller('adminDEUWarningForPSU', ctrlFn);
    ctrlFn.$inject = ["$uibModalInstance"];
    function ctrlFn($uibModalInstance) {
        var vm = this;
        vm.ok = function () {
            $uibModalInstance.dismiss();
        };
    }
})();
//# sourceMappingURL=admin.transactions.ctrl.warningForPSU.js.map