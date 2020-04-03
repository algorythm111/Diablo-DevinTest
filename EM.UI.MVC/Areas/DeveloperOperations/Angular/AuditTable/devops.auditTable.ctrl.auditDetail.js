"use strict";
(function () {
    'use strict';
    angular.module("devops.auditTable").controller("devopsAuditDetailController", ctrlFn);
    ctrlFn.$inject = ["devopsAuditTableService", "modalAlertService", "$timeout", "$uibModalInstance", "audid"];
    function ctrlFn(devopsAuditTableService, modalAlertService, $timeout, $uibModalInstance, audid) {
        modalAlertService.clearAlerts();
        var vm = this;
        vm.devopsAuditTableService = devopsAuditTableService;
        //vm.isLoadingModal = false;
        vm.auditDetail = {};
        var promise = vm.devopsAuditTableService.getDetailOfAuditById(audid);
        //vm.isLoadingModal = true;
        promise.then(function (result) {
            vm.auditDetail = result.data.data;
        });
        promise.catch(function (err) {
        });
        promise.finally(function () {
            vm.isLoadingModal = false;
        });
        vm.cancel = function () {
            $uibModalInstance.dismiss();
        };
    }
})();
//# sourceMappingURL=devops.auditTable.ctrl.auditDetail.js.map