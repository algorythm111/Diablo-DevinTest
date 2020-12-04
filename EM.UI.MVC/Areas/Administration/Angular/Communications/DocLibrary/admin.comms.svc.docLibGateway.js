(function () {
    'use strict';

    angular.module('admin.comms').service('docLibGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;
        me.propToArray = function (data) {
            return gatewaySvc.propToArray(data);
        }
        // LIST
        me.getDocList = function () {
            var getDocList = gatewaySvc.createResourceWithParams("/EM/api/documents", null, false);
            return getDocList.query().$promise;
        };

        me.searchDocList = function (linkedTo, linkDescription, documentName) {
            var getDocList = gatewaySvc.createResourceWithParams("/EM/api/documents/search", {link: linkedTo, description: linkDescription, name: documentName}, false);
            return getDocList.query().$promise;
        };
        // 

        // DOC DETAILS
        me.getDocumentDetails = function (docId) {
            var getDocumentDetails = gatewaySvc.createResourceWithParams("/EM/api/documents/:documentId", { documentId: docId }, false);
            return getDocumentDetails.query().$promise;
        };

        me.getDocumentLinks = function (docId) {
            var getDocumentLinks = gatewaySvc.createResourceWithParams("/EM/api/documents/:documentId", { documentId: docId }, false);
            return getDocumentLinks.query().$promise;
        }

        me.getDocumentOptionDefaults = function () {
            var getDocumentOptionDefaults = gatewaySvc.createResourceWithParams("/EM/api/documents/options", null, false);
            return getDocumentOptionDefaults.query().$promise;
        }

        me.updateDocument = function (docId, document) {
            var postForm = gatewaySvc.createPostWithFile("/EM/api/documents/:documentId/upload", { documentId: docId }, false);
            return postForm.set(document).$promise;
        };
        
        me.deleteDocument = function (docId) {
            var deleteDocument = gatewaySvc.createResourceWithParams("/EM/api/documents/:documentId", { documentId: docId }, false);
            return deleteDocument.delete().$promise;
        };

        me.showDocument = function(documentId) {
            var showDocument = gatewaySvc.createResourceWithParams("/EM/api/documents/:documentId/file", { documentId: documentId }, false, false, true);
            return showDocument.query().$promise;
        };

        // DOC LINKS
        me.addLink = function (documentId, linkTypeId, linkId) {
            var addLinks = gatewaySvc.createResourceWithParams("/EM/api/document/:id/:linkType/:linkId", { id: documentId, linkType: linkTypeId, linkId: linkId }, false);
            return addLinks.update().$promise;
        };

        // PARTICIPANT OPTIONS
        me.getParticipantFilterOptions = function () {
            var getParticipantOptions = gatewaySvc.createResourceWithParams("/EM/api/equityholder/options", null, false);
            return getParticipantOptions.query().$promise;
        };

        me.getParticipantListPromise = function (pageSize, pageNum, asOfDate, filters, sort) {
            var parsedDate = asOfDate.toJSON().slice(0, 10);
            var participantListResource = gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var actualPromise = participantListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        };


        // SEARCH
        me.runSearch = function (selection, searchText) {
            var search = gatewaySvc.createResourceWithParams("/EM/api/search/" + selection, { searchText: searchText });
            return search.query().$promise;
        };
    }

})();