"use strict";
(function () {
    'use strict';
    angular.module("devops.auditTable").controller("devopsAuditTableHeaderController", headerControlFunction);
    headerControlFunction.$inject = ["devopsAuditTableService", "$scope", "uiAlertsService", "$uibModal"];
    function headerControlFunction(devopsAuditTableService, $scope, uiAlertsService, $uibModal) {
        var vm = this;
        vm.columnDefs = [];
        var pathArray = window.location.pathname.split('/');
        vm.devopsAuditTableService = devopsAuditTableService;
        vm.title = pathArray.pop();
        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
            var promise = vm.devopsAuditTableService.getAuditTableRecords(vm.title, pageSize, pageNum, filters, sort);
            return promise;
        };
        vm.goToDetails = function (rowEntity) {
            uiAlertsService.clearAlerts();
            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/DeveloperOperations/Angular/AuditTable/devops.auditTable.tmpl.auditDetail.html",
                controller: "devopsAuditDetailController",
                controllerAs: "ctrl",
                size: "enrollment-period",
                backdrop: 'static',
                keyboard: false,
                resolve: {
                    audid: function () {
                        return rowEntity.audid;
                    }
                }
            });
            uibModalInsance.result.then(function () {
            });
        };
    }
})();
//# sourceMappingURL=devops.auditTable.ctrl.header.js.map