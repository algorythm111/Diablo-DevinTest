
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditFiltersController', dirFn);

    dirFn.$inject = ["$state", "auditSvc", "$scope"];

    function dirFn($state, auditSvc, $scope) {
        var vm = this;
        vm.service = auditSvc;
        vm.service.currentState = $state;
        vm.nodeItem = vm.service.currentNode.nodeDataItem;
        vm.service.filters = [];

        while (vm.nodeItem != null) {
            vm.service.filters.push(vm.nodeItem.data);
            vm.service.filters.reverse();
            vm.nodeItem = vm.nodeItem.parent;
        }

    }
})();