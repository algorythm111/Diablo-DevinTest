(function () {
    'use strict';

    angular.module('admin.documentManagement').service('docMgmtGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

        me.gatewaySvc = gatewaySvc;

        me.uploadDocument = function (documentId, document) {
            var apiResource = gatewaySvc.createPostWithMultipleFiles('/em/api/documentmanagement/:documentId/upload', { documentId: documentId });
            var postPromise = apiResource.set(document).$promise;
            return postPromise;
        }
    }

}) ();