(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsBankingCancellationWarningCtrl', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance"];

    function ctrlFn($uibModalInstance) {

        var vm = this;

        vm.ok = function() {
            $uibModalInstance.dismiss();
        };

    }


})();