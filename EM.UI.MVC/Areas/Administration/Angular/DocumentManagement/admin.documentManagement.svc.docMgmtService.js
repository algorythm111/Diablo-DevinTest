(function () {
    'use strict';

    angular.module('admin.documentManagement').service('docMgmtSvc', docMgmtSvcFunction);

    docMgmtSvcFunction.$inject = ["docMgmtGatewaySvc", "$uibModal", "uiAlertsService", "deleteService", "$state"];
    function accountingSvcFunction(docMgmtGatewaySvc, $uibModal, uiAlertsService, deleteService, $state) {
        var me = this;



    }
})();