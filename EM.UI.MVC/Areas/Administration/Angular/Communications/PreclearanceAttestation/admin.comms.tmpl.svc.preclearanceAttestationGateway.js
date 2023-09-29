"use strict";
(function () {
    'use strict';
    angular.module('admin.comms').service('preclearanceAttestationGatewaySvc', gatewaySvcFunction);
    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc"];
    function gatewaySvcFunction($resource, gatewaySvc) {
        var me = this;
        me.propToArray = function (data) {
            return gatewaySvc.propToArray(data);
        };
        // LIST
        me.getDocList = function () {
            var getDocList = gatewaySvc.createResourceWithParams("/EM/api/preclearance/preclearancedocument", null, false);
            return getDocList.query().$promise;
        };
        me.getAttestationMessage = function () {
            var getAttestationMessage = gatewaySvc.createResourceWithParams("/em/api/preclearance/preclearanceRequestAttestationMessage", null, false);
            return getAttestationMessage.query().$promise;
        };
        me.saveAttesationInfo = function (preclearanceAttestationInfo) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/preclearance/updatepreclearanceattestation');
            return brokerResource.update({
                AttestationMessage: preclearanceAttestationInfo.message,
                documentId: preclearanceAttestationInfo.documentid
            }).$promise;
        };
    }
})();
//# sourceMappingURL=admin.comms.tmpl.svc.preclearanceAttestationGateway.js.map