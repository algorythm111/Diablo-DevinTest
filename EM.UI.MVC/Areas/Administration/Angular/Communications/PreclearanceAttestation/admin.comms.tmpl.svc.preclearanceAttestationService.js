"use strict";
(function () {
    'use strict';
    angular.module('admin.comms').service('preclearanceAttestationSvc', preclearanceAttestationSvcFn);
    preclearanceAttestationSvcFn.$inject = ['preclearanceAttestationGatewaySvc', 'gatewaySvc', 'profileState', '$q'];
    function preclearanceAttestationSvcFn(preclearanceAttestationGatewaySvc, gatewaySvc, profileState, $q) {
        var me = this;
        me.gateway = preclearanceAttestationGatewaySvc;
        me.profile = profileState;
        me.document = {};
        me.options = {};
        me.isPostSave = false;
        me.isInitialized = true;
        me.documentNameList = [];
        me.attestationMessage = {};
        me.selectedDocumentId = null;
        // DOC LIST
        me.getDocList = function () {
            me.isInitialized = false;
            var promise = me.gateway.getDocList();
            promise.then(function (response) {
                var documents = response.data;
                documents.forEach(function (item) {
                    item.id = item.id;
                    item.fileName = item.fileName;
                    me.documentNameList.push(item);
                });
            });
            promise.finally(function () {
                me.isInitialized = true;
            });
            return promise;
        };
        me.getAttestationMessage = function () {
            me.isInitialized = false;
            var promise = me.gateway.getAttestationMessage();
            promise.then(function (response) {
                var result = response.attestationMessage;
                me.attestationMessage = result.message;
                me.selectedDocumentId = result.documentId;
            });
            promise.finally(function () {
                me.isInitialized = true;
            });
            return promise;
        };
    }
})();
//# sourceMappingURL=admin.comms.tmpl.svc.preclearanceAttestationService.js.map