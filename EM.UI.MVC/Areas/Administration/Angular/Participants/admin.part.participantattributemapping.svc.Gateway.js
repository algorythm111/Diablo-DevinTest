"use strict";
var admin;
(function (admin) {
    var participants;
    (function (participants) {
        var ParticipantAttributeMappingGatewayService = /** @class */ (function () {
            function ParticipantAttributeMappingGatewayService(gatewaySvc) {
                this.gatewaySvc = gatewaySvc;
                this.url = '/em/api/pamapping';
            }
            ParticipantAttributeMappingGatewayService.prototype.getParticipantAttributesForAutocomplete = function () {
                var getPAMappingPromise = this.gatewaySvc.createResource(this.url);
                return getPAMappingPromise.query().$promise;
            };
            ParticipantAttributeMappingGatewayService.$inject = ['gatewaySvc'];
            return ParticipantAttributeMappingGatewayService;
        }());
        participants.ParticipantAttributeMappingGatewayService = ParticipantAttributeMappingGatewayService;
        angular.module('admin.participants')
            .service('participantAttributeMappingGatewaySvc', ParticipantAttributeMappingGatewayService);
    })(participants = admin.participants || (admin.participants = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.part.participantattributemapping.svc.Gateway.js.map