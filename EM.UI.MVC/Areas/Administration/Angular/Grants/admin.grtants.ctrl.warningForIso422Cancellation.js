(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsIso4ddValidationCancellationWarningCtrl', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance"];

    function ctrlFn($uibModalInstance) {

        var vm = this;

        vm.ok = function() {
            $uibModalInstance.dismiss();
        };

    }


})();