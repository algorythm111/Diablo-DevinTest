(function () {
    'use strict';

    angular.module('admin.comms').service('ogcService', ctrlFn);

    ctrlFn.$inject = ['ogcGatewayService', 'gatewaySvc', 'downloadFileSvc'];
    function ctrlFn(ogcGatewayService, gatewaySvc, downloadFileSvc) {
        var me = this;

        me.getGrantPackageCodeListOptions = [];
        me.isInitialized = true;

        me.getOptionsForOGC = function() {
            var getPromise = ogcGatewayService.getOptionsForOGC();
            return getPromise;
        }

        me.getDocuments = function (grantPackageCodeId) {
            var getPromise = ogcGatewayService.getDocuments(grantPackageCodeId);
            return getPromise;
        }

        // release/unrelease grant package code, id is grant package code id
        me.releaseGrantPackageCodeForAll = function (id) {
            var putPromise = ogcGatewayService.releaseGrantPackageCodeForAll(id);
            return putPromise;
        }

        me.unreleaseGrantPackageCodeForAll = function (id) {
            var putPromise = ogcGatewayService.unreleaseGrantPackageCodeForAll(id);
            return putPromise;
        }

        me.sendGrantPackageNotification = function(ogcNotificationDTO, id) { 
            var postPromise = ogcGatewayService.sendGrantPackageNotification(ogcNotificationDTO, id);
            return postPromise;
        }

        // reset grants, id is grant id
        me.resetStockOptionStatus = function (id) {
            var putPromise = ogcGatewayService.resetStockOptionStatus(id);
            return putPromise;
        }

        me.resetPerfStockOptionStatus = function (id) {
            var putPromise = ogcGatewayService.resetPerfStockOptionStatus(id);
            return putPromise;
        }

        me.resetRestrictedAwardStatus = function (id) {
            var putPromise = ogcGatewayService.resetRestrictedAwardStatus(id);
            return putPromise;
        }

        me.resetPerformanceRestrictedAwardStatus = function(id) {
            var putPromise = ogcGatewayService.resetPerformanceRestrictedAwardStatus(id);
            return putPromise;
        }

        // get grants by using filter 
        me.getRestrictedAwards = function (pageSize, page, filters, useFilterCount) {
            var getPromise = ogcGatewayService.getRestrictedAwards(pageSize, page, filters, useFilterCount);
            return getPromise;
        }

        me.getPerformanceRestrictedAwards = function (pageSize, page, filters, useFilterCount) {
            var getPromise = ogcGatewayService.getPerformanceRestrictedAwards(pageSize, page, filters, useFilterCount);
            return getPromise;
        }

        me.getPerformanceGrants = function (pageSize, page, filters, useFilterCount) {
            var getPromise = ogcGatewayService.getPerformanceGrants(pageSize, page, filters, useFilterCount);
            return getPromise;
        }

        me.getOptionGrants = function (pageSize, page, filters, useFilterCount) {
            var getPromise = ogcGatewayService.getOptionGrants(pageSize, page, filters, useFilterCount);
            return getPromise;
        }

        // document apis
        me.uploadDocument = function(documentId, document) {
            var postPromise = ogcGatewayService.uploadDocument(documentId, document);
            return postPromise;
        }

        me.deleteDocument = function (documentId) {
            var deletePromise = ogcGatewayService.deleteDocument(documentId);
            return deletePromise;
        }

        me.getDocumentFile = function (documentId) {
            var getPromise = ogcGatewayService.getDocumentFile(documentId);
            getPromise.then(function (data) {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];

                downloadFileSvc.downloadFile(data.data, fileName, contentType);
            });
        }

        // delete grant function switcher
        me.resetStatusMethodCaller = function (awardType, grantId) {
            switch (awardType) {
                case 'ISO':
                case 'NQSO':
                case 'SSAR':
                case 'CSAR':
                    return me.resetStockOptionStatus(grantId);
                case 'RSA':
                case 'RSP':
                case 'RSU':
                case 'CRSU':
                    return me.resetRestrictedAwardStatus(grantId);
                case 'PSS':
                case 'PSSM':
                case 'PSSB':
                case 'PSU':
                case 'PSUM':
                case 'PSUB':
                case 'CPSU':
                case 'CPSUM':
                case 'CPSUB':
                case 'PIU':
                    return me.resetPerformanceRestrictedAwardStatus(grantId);
                case 'PNQ':
                    return me.resetPerfStockOptionStatus(grantId);
            }
            return null;
        };

        me.initOptions = function() {
            me.isInitialized = false;
            me.getGrantPackageCodeListOptions = [];
            var getPromise = ogcGatewayService.getOptionsForOGC();
            getPromise.then(function(result) {
                var grantPackageCodes = gatewaySvc.propToArray(result.grantPackageCodes);
                grantPackageCodes.forEach(function (item) {
                    item.id = item.id;
                    me.getGrantPackageCodeListOptions.push(item);
                });
            });
            getPromise.finally(function() {
                me.isInitialized = true;

            });
        }

    }

})();