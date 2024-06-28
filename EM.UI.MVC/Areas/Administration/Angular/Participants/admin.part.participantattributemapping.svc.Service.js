"use strict";
var admin;
(function (admin) {
    var participants;
    (function (participants) {
        var ParticipantAttributeMappingService = /** @class */ (function () {
            function ParticipantAttributeMappingService(participantAttributeMappingGateway) {
                this.participantAttributeMappingGateway = participantAttributeMappingGateway;
            }
            ParticipantAttributeMappingService.prototype.getParticipantAttributesForAutocomplete = function () {
                var getPAMappingPromise = this.participantAttributeMappingGateway.getParticipantAttributesForAutocomplete();
                return getPAMappingPromise;
            };
            ParticipantAttributeMappingService.$inject = [
                "participantAttributeMappingGatewaySvc"
            ];
            return ParticipantAttributeMappingService;
        }());
        participants.ParticipantAttributeMappingService = ParticipantAttributeMappingService;
        angular.module('admin.participants').service('participantAttributeMappingSvc', ParticipantAttributeMappingService);
    })(participants = admin.participants || (admin.participants = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.part.participantattributemapping.svc.Service.js.map