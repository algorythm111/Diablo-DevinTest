"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var ParticipantAttributeGatewayService = /** @class */ (function () {
            function ParticipantAttributeGatewayService(gatewaySvc) {
                this.gatewaySvc = gatewaySvc;
                this.participantAttributeUrl = '/em/api/equityholderattribute';
                this.createParticipantAttribute = function (participantAttribute) {
                    var createParticipantAttributePromise = this.gatewaySvc.createResource(this.participantAttributeUrl);
                    return createParticipantAttributePromise.set(participantAttribute).$promise;
                };
                this.updateParticipantAttribute = function (participantAttribute) {
                    var updateParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id");
                    return updateParticipantAttributePromise.update(participantAttribute).$promise;
                };
                this.updateParticipantAttributeReordering = function (participantAttributeReorderList) {
                    var updateParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/displayorder");
                    return updateParticipantAttributePromise.update(participantAttributeReorderList).$promise;
                };
                this.deleteParticipantAttribute = function (participantAttributeId) {
                    var deleteParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id", { id: participantAttributeId });
                    return deleteParticipantAttributePromise.delete().$promise;
                };
            }
            //Methods: Public
            ParticipantAttributeGatewayService.prototype.getParticipantAttributes = function () {
                var getParticipantAttributesPromise = this.gatewaySvc.createResource(this.participantAttributeUrl);
                return getParticipantAttributesPromise.query().$promise;
            };
            ParticipantAttributeGatewayService.prototype.getParticipantAttribute = function (participantAttributeId) {
                var getParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id", { id: participantAttributeId });
                return getParticipantAttributePromise.query().$promise;
            };
            ParticipantAttributeGatewayService.$inject = ['gatewaySvc'];
            return ParticipantAttributeGatewayService;
        }());
        utilities.ParticipantAttributeGatewayService = ParticipantAttributeGatewayService;
        angular.module('settings.util')
            .service('participantAttributeGatewaySvc', ParticipantAttributeGatewayService);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.participantattribute.svc.Gateway.js.map