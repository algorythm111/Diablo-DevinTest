namespace settings.utilities {
    export class ParticipantAttributeGatewayService {

        private participantAttributeUrl: string = '/em/api/participantattribute';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getParticipantAttributes() {
            let getParticipantAttributesPromise = this.gatewaySvc.createResource(this.participantAttributeUrl);
            return getParticipantAttributesPromise.query().$promise;
        }
        createParticipantAttribute = function (participantAttribute) {
            let createParticipantAttributePromise = this.gatewaySvc.createResource(this.participantAttributeUrl);
            return createParticipantAttributePromise.set(participantAttribute).$promise;
        }
        updateParticipantAttribute = function (participantAttribute) {
            let updateParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id");
            return updateParticipantAttributePromise.update(participantAttribute).$promise;
        }

        updateParticipantAttributeReordering = function (participantAttributeReorderList) {
            let updateParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/displayorder");
            return updateParticipantAttributePromise.update(participantAttributeReorderList).$promise;
        }

        getParticipantAttribute(participantAttributeId) {
            let getParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id", { id: participantAttributeId });
            return getParticipantAttributePromise.query().$promise;
        }
        deleteParticipantAttribute = function (participantAttributeId) {
            let deleteParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.participantAttributeUrl + "/:id", { id: participantAttributeId });
            return deleteParticipantAttributePromise.delete().$promise;
        }

    }
    angular.module('settings.util')
        .service('participantAttributeGatewaySvc', ParticipantAttributeGatewayService);
}