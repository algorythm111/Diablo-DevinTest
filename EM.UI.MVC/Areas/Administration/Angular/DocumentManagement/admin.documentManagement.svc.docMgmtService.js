(function () {
    'use strict';

    angular.module('admin.documentManagement').service('docMgmtSvc', docMgmtSvcFunction);

    docMgmtSvcFunction.$inject = ["docMgmtGatewaySvc", "$uibModal", "uiAlertsService", "deleteService", "$state"];
    function docMgmtSvcFunction(docMgmtGatewaySvc, $uibModal, uiAlertsService, deleteService, $state) {
        var me = this;

        me.gateway = docMgmtGatewaySvc;

        me.createPackage = function (packageId, docPackage) {
            var postPromise = docMgmtGatewaySvc.createPackage(packageId, docPackage);
            return postPromise;
        }      
    };


})();