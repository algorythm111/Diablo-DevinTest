(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsProcessRSEventsConfrimMarketPriceZeroController', controllerFn);

    controllerFn.$inject = ["$uibModalInstance", "param"];

    function controllerFn($uibModalInstance, param) {

        var vm = this;
        vm.data = {};
        vm.data = angular.copy(param);

        vm.marketPriceZeroDates = [];

        vm.data.marketPriceZeros.forEach(function(date) {
            vm.marketPriceZeroDates.push(new Date(date));
        });

        vm.ok = function() {
            $uibModalInstance.close(true);
        };

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        };

    };

})();