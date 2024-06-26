namespace settings.utilities {
    export class ParticipantAttributeService {
        public static readonly $inject = [
            "participantAttributeGatewaySvc"
        ];

        constructor(private participantAttributeGatewaySvc: ParticipantAttributeGatewayService) {
        }


        public getParticipantAttributes() {
            let getParticipantAttributesPromise = this.participantAttributeGatewaySvc.getParticipantAttributes();
            return getParticipantAttributesPromise;
        }

        public createParticipantAttribute(participantAttribute) {
            let createGatewaySvcPromise = this.participantAttributeGatewaySvc.createParticipantAttribute(participantAttribute);
            return createGatewaySvcPromise;
        }

        public getParticipantAttribute(participantAttributeId) {
            let getDetailPromise = this.participantAttributeGatewaySvc.getParticipantAttribute(participantAttributeId);
            return getDetailPromise;
        }

        public updateParticipantAttribute(participantAttribute) {
            let updateGatewaySvcPromise = this.participantAttributeGatewaySvc.updateParticipantAttribute(participantAttribute);
            return updateGatewaySvcPromise;
        }

        public updateParticipantAttributeReordering(participantAttributesReorderList) {
            let updateGatewaySvcPromise = this.participantAttributeGatewaySvc.updateParticipantAttributeReordering(participantAttributesReorderList);
            return updateGatewaySvcPromise;
        }

        public deleteParticipantAttribute(participantAttributeId) {
            let deletePromise = this.participantAttributeGatewaySvc.deleteParticipantAttribute(participantAttributeId);
            return deletePromise;
        }
    }

    angular.module('settings.util').service('participantAttributeSvc', ParticipantAttributeService);
}