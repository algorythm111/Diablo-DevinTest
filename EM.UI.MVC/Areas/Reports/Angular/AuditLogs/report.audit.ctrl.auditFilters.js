
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditFiltersController', dirFn);

    dirFn.$inject = ["$uibModalInstance", "event"];

    function dirFn($uibModalInstance, event) {
        var vm = this;
        vm.nodeItem = event.nodeDataItem;
        vm.filters = [];

        while (vm.nodeItem != null) {
            vm.filters.push(vm.nodeItem.data);
            vm.filters.reverse();
            vm.nodeItem = vm.nodeItem.parent;
        }


        vm.continue = function () {

           
            
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }  
    }

})();