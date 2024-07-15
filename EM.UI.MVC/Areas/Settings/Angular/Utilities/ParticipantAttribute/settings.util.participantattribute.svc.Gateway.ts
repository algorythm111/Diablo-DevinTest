namespace settings.utilities {
    export class ParticipantAttributeGatewayService {

        private participantAttributeUrl: string = '/em/api/equityholderattribute';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getParticipantAttributes() {
            const getParticipantAttributesPromise = this.gatewaySvc.createResource(this.participantAttributeUrl);
            return getParticipantAttributesPromise.query().$promise;
        }
        createParticipantAttribute = function (participantAttribute) {
            const createParticipantAttributePromise = this.gatewaySvc.createResource(this.participantAttributeUrl);
            return createParticipantAttributePromise.set(participantAttribute).$promise;
        }
        updateParticipantAttribute = function (participantAttribute) {
            const updateParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id");
            return updateParticipantAttributePromise.update(participantAttribute).$promise;
        }

        updateParticipantAttributeReordering = function (participantAttributeReorderList) {
            const updateParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/displayorder");
            return updateParticipantAttributePromise.update(participantAttributeReorderList).$promise;
        }

        getParticipantAttribute(participantAttributeId) {
            const getParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id", { id: participantAttributeId });
            return getParticipantAttributePromise.query().$promise;
        }
        deleteParticipantAttribute = function (participantAttributeId) {
            const deleteParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id", { id: participantAttributeId });
            return deleteParticipantAttributePromise.delete().$promise;
        }

    }
    angular.module('settings.util')
        .service('participantAttributeGatewaySvc', ParticipantAttributeGatewayService);
}