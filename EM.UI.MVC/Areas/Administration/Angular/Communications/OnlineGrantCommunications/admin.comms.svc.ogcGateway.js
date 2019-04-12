(function () {
    'use strict';

    angular.module('admin.comms').service('ogcGatewayService', ogcSvcFn);

    ogcSvcFn.$inject = ["$resource", "gatewaySvc"];
    function ogcSvcFn($resource, gatewaySvc) {
        var me = this;

        me.getOptionsForOGC = function() {
            var apiResource = gatewaySvc.createResource('/em/api/communication/ogc/options');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getDocuments = function (grantPackageCodeId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/grantpackagedetails/:id', { id: grantPackageCodeId });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.releaseGrantPackageCodeForAll = function (id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/grantpackagecode/release/:id', { id: id });
            var putPromise = apiResource.update().$promise;
            return putPromise;
        }

        me.unreleaseGrantPackageCodeForAll = function(id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/grantpackagecode/unrelease/:id', { id: id });
            var putPromise = apiResource.update().$promise;
            return putPromise;
        }

        me.sendGrantPackageNotification = function(ogcNotificationDTO, id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/grantpackagecode/:id/notification', { id: id });
            var postPromise = apiResource.set(ogcNotificationDTO).$promise;
            return postPromise;
        }

        // reset grants 
        me.resetStockOptionStatus = function(id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/stockoption/status/:id', { id: id});
            var putPromise = apiResource.update().$promise;
            return putPromise;
        }

        me.resetPerfStockOptionStatus = function(id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/perfoption/status/:id', { id: id });
            var putPromise = apiResource.update().$promise;
            return putPromise;
        }

        me.resetRestrictedAwardStatus = function(id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/rs/status/:id', { id: id });
            var putPromise = apiResource.update().$promise;
            return putPromise;
        }

        me.resetPerformanceRestrictedAwardStatus = function (id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/perfrs/status/:id', { id: id });
            var putPromise = apiResource.update().$promise;
            return putPromise;
        }

        // get grants by using filter
        me.getRestrictedAwards = function (pageSize, page, filters, useFilterCount) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/rs', { page: page, pageSize: pageSize, filters: filters, useFilterCount: useFilterCount });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getPerformanceRestrictedAwards = function (pageSize, page, filters, useFilterCount) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs', { page: page, pageSize: pageSize, filters: filters, useFilterCount: useFilterCount });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getPerformanceGrants = function (pageSize, page, filters, useFilterCount) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions', { page: page, pageSize: pageSize, filters: filters, useFilterCount: useFilterCount });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getOptionGrants = function (pageSize, page, filters, useFilterCount) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/options', { page: page, pageSize: pageSize, filters: filters, useFilterCount: useFilterCount });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        // document apis
        me.uploadDocument = function(documentId, document) {
            var apiResource = gatewaySvc.createPostWithFile('/em/api/communication/ogc/:documentId/upload', { documentId: documentId });
            var postPromise = apiResource.set(document).$promise;
            return postPromise;
        }

        me.deleteDocument = function(documentId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/:documentId', { documentId: documentId });
            var deletePromise = apiResource.delete().$promise;
            return deletePromise;
        }

        me.getDocumentFile = function(documentId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/:documentId/file', { documentId: documentId }, false, false, true);
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

    }

})();