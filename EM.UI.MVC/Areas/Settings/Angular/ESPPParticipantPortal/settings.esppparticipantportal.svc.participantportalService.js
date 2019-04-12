(function () {
    angular.module("settings.esppparticipantportal").service("settingsEsppParticipantPortalService", svcFn);

    svcFn.$inject = ["settingsEsppParticipantPortalGateway", "$q"];

    function svcFn(settingsEsppParticipantPortalGateway, $q) {
        var me = this;
        me.isInitialized = { intialized: false };
        me.gateway = settingsEsppParticipantPortalGateway;

        me.isLoading = true; // spinner

        // api calls
        me.updateEsppParticipantPortal = function (participantportal) {
            return me.gateway.updateEsppParticipantPortalPromise(participantportal);
        }

        me.getEsppParticipantPortalDetail = function () {
            return me.gateway.getEsppParticipantPortalDetailPromise();
        }
    }
})();