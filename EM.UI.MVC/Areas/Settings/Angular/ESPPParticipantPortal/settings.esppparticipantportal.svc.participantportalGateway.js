(function () {
    angular.module("settings.esppparticipantportal").service("settingsEsppParticipantPortalGateway", svcFn);

    svcFn.$inject = ["gatewaySvc", "$q"];

    function svcFn(gatewaySvc, $q) {
        var me = this;

        me.updateEsppParticipantPortalPromise = function (participantportal) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/participantportal');
            return resource.update(participantportal).$promise;
        }

        me.getEsppParticipantPortalDetailPromise = function () {
            var resource = gatewaySvc.createResource('/EM/api/espp/participantportal');
            return resource.query().$promise;
        }
      

    }
})();