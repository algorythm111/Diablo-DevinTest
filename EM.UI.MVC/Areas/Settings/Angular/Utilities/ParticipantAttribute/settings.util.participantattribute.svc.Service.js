"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var ParticipantAttributeService = /** @class */ (function () {
            function ParticipantAttributeService(participantAttributeGatewaySvc) {
                this.participantAttributeGatewaySvc = participantAttributeGatewaySvc;
            }
            ParticipantAttributeService.prototype.getParticipantAttributes = function () {
                var getParticipantAttributesPromise = this.participantAttributeGatewaySvc.getParticipantAttributes();
                return getParticipantAttributesPromise;
            };
            ParticipantAttributeService.prototype.createParticipantAttribute = function (participantAttribute) {
                var createGatewaySvcPromise = this.participantAttributeGatewaySvc.createParticipantAttribute(participantAttribute);
                return createGatewaySvcPromise;
            };
            ParticipantAttributeService.prototype.getParticipantAttribute = function (participantAttributeId) {
                var getDetailPromise = this.participantAttributeGatewaySvc.getParticipantAttribute(participantAttributeId);
                return getDetailPromise;
            };
            ParticipantAttributeService.prototype.updateParticipantAttribute = function (participantAttribute) {
                var updateGatewaySvcPromise = this.participantAttributeGatewaySvc.updateParticipantAttribute(participantAttribute);
                return updateGatewaySvcPromise;
            };
            ParticipantAttributeService.prototype.updateParticipantAttributeReordering = function (participantAttributesReorderList) {
                var updateGatewaySvcPromise = this.participantAttributeGatewaySvc.updateParticipantAttributeReordering(participantAttributesReorderList);
                return updateGatewaySvcPromise;
            };
            ParticipantAttributeService.prototype.deleteParticipantAttribute = function (participantAttributeId) {
                var deletePromise = this.participantAttributeGatewaySvc.deleteParticipantAttribute(participantAttributeId);
                return deletePromise;
            };
            ParticipantAttributeService.$inject = [
                "participantAttributeGatewaySvc"
            ];
            return ParticipantAttributeService;
        }());
        utilities.ParticipantAttributeService = ParticipantAttributeService;
        angular.module('settings.util').service('participantAttributeSvc', ParticipantAttributeService);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.participantattribute.svc.Service.js.map