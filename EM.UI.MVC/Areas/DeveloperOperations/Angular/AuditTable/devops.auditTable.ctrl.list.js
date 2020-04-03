"use strict";
(function () {
    'use strict';
    angular.module("devops.auditTable").controller("devopsAuditTableListController", headerControlFunction);
    headerControlFunction.$inject = ["devopsAuditTableService", "$scope"];
    function headerControlFunction(devopsAuditTableService, $scope) {
        var vm = this;
        vm.devopsAuditTableService = devopsAuditTableService;
        vm.columnDefs = [];
        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
            var promise = vm.devopsAuditTableService.getAuditTableLookups(pageSize, pageNum, filters, sort);
            return promise;
        };
        vm.goToDetails = function (rowEntity) {
            window.location.href = '/em/DeveloperOperations/AuditTable/Detail/' + rowEntity.tblhist;
        };
        vm.pageName = "Audit Table";
    }
})();
//# sourceMappingURL=devops.auditTable.ctrl.list.js.map