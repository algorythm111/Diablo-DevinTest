(function () {

    'use strict';

    angular.module('settings.securities').controller('settingsSecuritiesStockCurrencyWarningCtrl', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance"];

    function ctrlFn($uibModalInstance) {

        var vm = this;

        vm.ok = function() {
            $uibModalInstance.dismiss();
        };

    }


})();