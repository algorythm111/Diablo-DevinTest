"use strict";
(function () {
    'use strict';
    angular.module("devops.schemaProperties").controller("devopsSchemaPropertiesListController", ctrlFn);
    ctrlFn.$inject = ["devopsSchemaPropertiesService"];
    function ctrlFn(devopsSchemaPropertiesService) {
        var vm = this;
        vm.devopsSchemaPropertiesService = devopsSchemaPropertiesService;
        vm.gridOptions = {};
        vm.tableArray = [];
        vm.gridOptions.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
            { field: 'displayValue', displayName: 'VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
            { field: 'masterId', displayName: 'MASTER ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
            { field: 'valueId', displayName: 'VALUE ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 }
        ];
        vm.generateSchemaProperties = function () {
            vm.tableArray = [];
            var promise = vm.devopsSchemaPropertiesService.getSchemaPropertiesPromise(vm.selectedSchemaName);
            promise.then(function (result) {
                vm.tableArray = result.data;
            });
        };
    }
})();
//# sourceMappingURL=devops.schemaProperties.ctrl.list.js.map