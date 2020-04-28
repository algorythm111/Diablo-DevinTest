(function () {
    'use strict';

    angular.module('admin.documentManagement').service('docMgmtGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

        me.gatewaySvc = gatewaySvc;

        me.createPackage = function (packageId, docPackage) {
            var apiResource = gatewaySvc.createPostWithMultipleFiles('/em/api/documentmanagement/:packageId/upload', { packageId: packageId });
            var postPromise = apiResource.set(docPackage).$promise;
            return postPromise;
        }
    }

}) ();