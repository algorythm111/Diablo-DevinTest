(function () {
    'use strict';

    angular.module('admin.documentManagement').service('docMgmtSvc', docMgmtSvcFunction);

    docMgmtSvcFunction.$inject = ["docMgmtGatewaySvc", "$uibModal", "uiAlertsService", "deleteService", "$state"];
    function docMgmtSvcFunction(docMgmtGatewaySvc, $uibModal, uiAlertsService, deleteService, $state) {
        var me = this;

        me.gateway = docMgmtGatewaySvc;

        me.uploadDocument = function (documentId, document) {
            var postPromise = docMgmtGatewaySvc.uploadDocument(documentId, document);
            return postPromise;
        }


      
    };


})();