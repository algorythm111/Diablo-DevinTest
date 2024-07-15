namespace settings.utilities {
    export class ParticipantAttributeService {
        public static readonly $inject = [
            "participantAttributeGatewaySvc"
        ];

        constructor(private participantAttributeGatewaySvc: ParticipantAttributeGatewayService) {
        }


        public getParticipantAttributes() {
            const getParticipantAttributesPromise = this.participantAttributeGatewaySvc.getParticipantAttributes();
            return getParticipantAttributesPromise;
        }

        public createParticipantAttribute(participantAttribute) {
            const createGatewaySvcPromise = this.participantAttributeGatewaySvc.createParticipantAttribute(participantAttribute);
            return createGatewaySvcPromise;
        }

        public getParticipantAttribute(participantAttributeId) {
            const getDetailPromise = this.participantAttributeGatewaySvc.getParticipantAttribute(participantAttributeId);
            return getDetailPromise;
        }

        public updateParticipantAttribute(participantAttribute) {
            const updateGatewaySvcPromise = this.participantAttributeGatewaySvc.updateParticipantAttribute(participantAttribute);
            return updateGatewaySvcPromise;
        }

        public updateParticipantAttributeReordering(participantAttributesReorderList) {
            const updateGatewaySvcPromise = this.participantAttributeGatewaySvc.updateParticipantAttributeReordering(participantAttributesReorderList);
            return updateGatewaySvcPromise;
        }

        public deleteParticipantAttribute(participantAttributeId) {
            const deletePromise = this.participantAttributeGatewaySvc.deleteParticipantAttribute(participantAttributeId);
            return deletePromise;
        }
    }

    angular.module('settings.util').service('participantAttributeSvc', ParticipantAttributeService);
}